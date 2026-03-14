using System.Security.Claims;
using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Reports;
using DecisionFlow.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Services;

public class ReportingService(ApplicationDbContext dbContext) : IReportingService
{
    private static readonly DecisionStatus[] StatusOrder =
    [
        DecisionStatus.Draft,
        DecisionStatus.Open,
        DecisionStatus.InProgress,
        DecisionStatus.Blocked,
        DecisionStatus.Completed,
        DecisionStatus.Cancelled,
        DecisionStatus.Overdue
    ];

    private static readonly DecisionPriority[] PriorityOrder =
    [
        DecisionPriority.Low,
        DecisionPriority.Medium,
        DecisionPriority.High,
        DecisionPriority.Critical
    ];

    public async Task<DashboardSummaryReportDto> GetDashboardSummaryAsync(ReportDateRangeQueryDto query, ClaimsPrincipal user)
    {
        var utcNow = DateTime.UtcNow;
        var window = ResolveWindow(query, utcNow);
        var decisions = await LoadFilteredDecisionsAsync(window);
        var recentUpdates = await LoadRecentUpdatesAsync(window);
        var activeDecisions = decisions
            .Where(x => GetEffectiveStatus(x, utcNow) is not DecisionStatus.Completed and not DecisionStatus.Cancelled)
            .ToList();

        return new DashboardSummaryReportDto
        {
            WelcomeMessage = $"Live portfolio view for {user.Identity?.Name ?? "your team"}",
            RangeLabel = window.Label,
            RangeStartUtc = window.StartUtc,
            RangeEndUtc = window.EndUtcExclusive?.AddTicks(-1),
            GeneratedAtUtc = utcNow,
            OpenDecisions = activeDecisions.Count,
            OverdueDecisions = decisions.Count(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Overdue),
            BlockedDecisions = decisions.Count(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Blocked),
            CompletedThisMonth = await CountCompletedAsync(window),
            MeetingsThisMonth = await CountMeetingsAsync(window),
            UpcomingDeadlines = decisions
                .Where(x => x.DueDate.HasValue)
                .Where(x => x.DueDate!.Value >= utcNow)
                .Where(x => GetEffectiveStatus(x, utcNow) is not DecisionStatus.Completed and not DecisionStatus.Cancelled)
                .OrderBy(x => x.DueDate)
                .Take(5)
                .Select(x => new DashboardDeadlineDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    OwnerName = x.Owner?.FullName ?? string.Empty,
                    MeetingTitle = x.Meeting?.Title ?? string.Empty,
                    Status = GetEffectiveStatus(x, utcNow).ToString(),
                    Priority = x.Priority.ToString(),
                    DueDate = x.DueDate!.Value
                })
                .ToList(),
            RecentUpdates = recentUpdates,
            BlockedDecisionItems = decisions
                .Where(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Blocked)
                .OrderByDescending(x => x.UpdatedAt)
                .Take(5)
                .Select(x => new DashboardBlockedDecisionDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    OwnerName = x.Owner?.FullName ?? string.Empty,
                    MeetingTitle = x.Meeting?.Title ?? string.Empty,
                    Priority = x.Priority.ToString(),
                    UpdatedAt = x.UpdatedAt
                })
                .ToList()
        };
    }

    public async Task<IReadOnlyList<ReportBreakdownItemDto>> GetDecisionsByStatusAsync(ReportDateRangeQueryDto query)
    {
        var utcNow = DateTime.UtcNow;
        var decisions = await LoadFilteredDecisionsAsync(ResolveWindow(query, utcNow));
        var counts = decisions
            .GroupBy(x => GetEffectiveStatus(x, utcNow))
            .ToDictionary(x => x.Key, x => x.Count());

        return StatusOrder
            .Select(status => new ReportBreakdownItemDto
            {
                Label = status.ToString(),
                Value = counts.GetValueOrDefault(status)
            })
            .ToList();
    }

    public async Task<IReadOnlyList<ReportBreakdownItemDto>> GetDecisionsByOwnerAsync(ReportDateRangeQueryDto query)
    {
        var decisions = await LoadFilteredDecisionsAsync(ResolveWindow(query, DateTime.UtcNow));

        return decisions
            .GroupBy(x => x.Owner?.FullName ?? "Unassigned")
            .Select(group => new ReportBreakdownItemDto
            {
                Label = group.Key,
                Value = group.Count()
            })
            .OrderByDescending(x => x.Value)
            .ThenBy(x => x.Label)
            .Take(8)
            .ToList();
    }

    public async Task<IReadOnlyList<ReportBreakdownItemDto>> GetPriorityDistributionAsync(ReportDateRangeQueryDto query)
    {
        var decisions = await LoadFilteredDecisionsAsync(ResolveWindow(query, DateTime.UtcNow));
        var counts = decisions
            .GroupBy(x => x.Priority)
            .ToDictionary(x => x.Key, x => x.Count());

        return PriorityOrder
            .Select(priority => new ReportBreakdownItemDto
            {
                Label = priority.ToString(),
                Value = counts.GetValueOrDefault(priority)
            })
            .ToList();
    }

    public async Task<IReadOnlyList<ReportTrendPointDto>> GetCompletionTrendAsync(ReportDateRangeQueryDto query)
    {
        var utcNow = DateTime.UtcNow;
        var window = ResolveWindow(query, utcNow);
        var completedQuery = dbContext.Decisions
            .AsNoTracking()
            .Where(x => x.Status == DecisionStatus.Completed);

        if (window.StartUtc.HasValue)
        {
            completedQuery = completedQuery.Where(x => x.UpdatedAt >= window.StartUtc.Value);
        }

        if (window.EndUtcExclusive.HasValue)
        {
            completedQuery = completedQuery.Where(x => x.UpdatedAt < window.EndUtcExclusive.Value);
        }

        var completedDates = await completedQuery
            .OrderBy(x => x.UpdatedAt)
            .Select(x => x.UpdatedAt)
            .ToListAsync();

        if (completedDates.Count == 0)
        {
            var start = window.StartUtc ?? utcNow.Date.AddDays(-6);
            return BuildTrendSeries([], start, window.EndUtcExclusive ?? utcNow.Date.AddDays(1));
        }

        var rangeStart = window.StartUtc ?? completedDates.First().Date;
        var rangeEndExclusive = window.EndUtcExclusive ?? completedDates.Last().Date.AddDays(1);

        return BuildTrendSeries(completedDates, rangeStart, rangeEndExclusive);
    }

    public async Task<AccountabilitySummaryDto> GetAccountabilitySummaryAsync(ReportDateRangeQueryDto query)
    {
        var window = ResolveWindow(query, DateTime.UtcNow);
        var metrics = await BuildOwnerPerformanceAsync(window);
        var ownersWithAssignments = metrics.Count(x => x.DecisionsAssigned > 0);

        return new AccountabilitySummaryDto
        {
            RangeLabel = window.Label,
            OwnersWithAssignments = ownersWithAssignments,
            DecisionsAssigned = metrics.Sum(x => x.DecisionsAssigned),
            OverdueDecisions = metrics.Sum(x => x.OverdueCount),
            BlockedDecisions = metrics.Sum(x => x.BlockedCount),
            AverageCompletionRate = ownersWithAssignments == 0
                ? 0
                : Math.Round(metrics.Where(x => x.DecisionsAssigned > 0).Average(x => x.CompletionRate), 1)
        };
    }

    public async Task<IReadOnlyList<OwnerPerformanceDto>> GetOwnerPerformanceAsync(ReportDateRangeQueryDto query)
    {
        var window = ResolveWindow(query, DateTime.UtcNow);
        return await BuildOwnerPerformanceAsync(window);
    }

    public async Task<IReadOnlyList<OwnerPerformanceDto>> GetOwnersReportAsync(AdvancedReportQueryDto query)
    {
        var decisions = await LoadAdvancedDecisionsAsync(query);
        return BuildOwnerPerformance(decisions);
    }

    public async Task<IReadOnlyList<DecisionReportRowDto>> GetOverdueReportAsync(AdvancedReportQueryDto query)
    {
        var utcNow = DateTime.UtcNow;
        var decisions = await LoadAdvancedDecisionsAsync(query);

        return decisions
            .Where(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Overdue)
            .OrderBy(x => x.DueDate ?? DateTime.MaxValue)
            .ThenBy(x => x.Title)
            .Select(x => MapDecisionReportRow(x, utcNow))
            .ToList();
    }

    public async Task<IReadOnlyList<PerformanceReportRowDto>> GetPerformanceReportAsync(AdvancedReportQueryDto query)
    {
        var decisions = await LoadAdvancedDecisionsAsync(query);
        return BuildOwnerPerformance(decisions)
            .Select(x => new PerformanceReportRowDto
            {
                OwnerId = x.OwnerId,
                OwnerName = x.OwnerName,
                DecisionsAssigned = x.DecisionsAssigned,
                CompletedCount = x.CompletedCount,
                OverdueCount = x.OverdueCount,
                BlockedCount = x.BlockedCount,
                CompletionRate = x.CompletionRate
            })
            .OrderByDescending(x => x.CompletionRate)
            .ThenByDescending(x => x.CompletedCount)
            .ThenBy(x => x.OwnerName)
            .ToList();
    }

    public async Task<IReadOnlyList<MeetingActivityReportDto>> GetMeetingsReportAsync(AdvancedReportQueryDto query)
    {
        var utcNow = DateTime.UtcNow;
        var window = ResolveWindow(query, utcNow);
        var filteredMeetingId = Guid.TryParse(query.MeetingId, out var meetingId) ? meetingId : Guid.Empty;
        var filteredPriority = ParsePriority(query.Priority);
        var filteredStatus = ParseStatus(query.Status);

        var meetingsQuery = dbContext.Meetings
            .AsNoTracking()
            .Include(x => x.Organizer)
            .Include(x => x.Participants)
            .Include(x => x.Decisions)
                .ThenInclude(x => x.Owner)
            .Include(x => x.Decisions)
                .ThenInclude(x => x.Comments)
            .Include(x => x.Decisions)
                .ThenInclude(x => x.HistoryEntries)
            .AsQueryable();

        if (window.StartUtc.HasValue)
        {
            meetingsQuery = meetingsQuery.Where(x => x.MeetingDate >= window.StartUtc.Value);
        }

        if (window.EndUtcExclusive.HasValue)
        {
            meetingsQuery = meetingsQuery.Where(x => x.MeetingDate < window.EndUtcExclusive.Value);
        }

        if (filteredMeetingId != Guid.Empty)
        {
            meetingsQuery = meetingsQuery.Where(x => x.Id == filteredMeetingId);
        }

        var meetings = await meetingsQuery.ToListAsync();

        return meetings
            .Select(meeting =>
            {
                var filteredDecisions = meeting.Decisions
                    .Where(x => string.IsNullOrWhiteSpace(query.OwnerId) || x.OwnerId == query.OwnerId)
                    .Where(x => filteredPriority is null || x.Priority == filteredPriority.Value)
                    .Where(x => filteredStatus is null || GetEffectiveStatus(x, utcNow) == filteredStatus.Value)
                    .ToList();

                var commentCount = filteredDecisions.Sum(x => x.Comments.Count);
                var historyCount = filteredDecisions.Sum(x => x.HistoryEntries.Count);
                var decisionCount = filteredDecisions.Count;
                var activityScore = decisionCount + commentCount + historyCount;

                return new MeetingActivityReportDto
                {
                    MeetingId = meeting.Id,
                    MeetingTitle = meeting.Title,
                    OrganizerName = meeting.Organizer?.FullName ?? string.Empty,
                    MeetingDate = meeting.MeetingDate,
                    ParticipantCount = meeting.Participants.Count,
                    DecisionCount = decisionCount,
                    CommentCount = commentCount,
                    HistoryCount = historyCount,
                    ActivityScore = activityScore
                };
            })
            .Where(x =>
                string.IsNullOrWhiteSpace(query.OwnerId) &&
                string.IsNullOrWhiteSpace(query.Priority) &&
                string.IsNullOrWhiteSpace(query.Status)
                    ? true
                    : x.DecisionCount > 0)
            .OrderByDescending(x => x.ActivityScore)
            .ThenByDescending(x => x.MeetingDate)
            .ToList();
    }

    public async Task<IReadOnlyList<DecisionReportRowDto>> GetBlockedReportAsync(AdvancedReportQueryDto query)
    {
        var utcNow = DateTime.UtcNow;
        var decisions = await LoadAdvancedDecisionsAsync(query);

        return decisions
            .Where(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Blocked)
            .OrderByDescending(x => x.UpdatedAt)
            .ThenBy(x => x.Title)
            .Select(x => MapDecisionReportRow(x, utcNow))
            .ToList();
    }

    private async Task<List<Decision>> LoadFilteredDecisionsAsync(DateRangeWindow window)
    {
        var query = dbContext.Decisions
            .AsNoTracking()
            .Include(x => x.Meeting)
            .Include(x => x.Owner)
            .AsQueryable();

        if (window.StartUtc.HasValue)
        {
            query = query.Where(x => x.CreatedAt >= window.StartUtc.Value);
        }

        if (window.EndUtcExclusive.HasValue)
        {
            query = query.Where(x => x.CreatedAt < window.EndUtcExclusive.Value);
        }

        return await query
            .OrderByDescending(x => x.UpdatedAt)
            .ToListAsync();
    }

    private async Task<List<Decision>> LoadAdvancedDecisionsAsync(AdvancedReportQueryDto query)
    {
        var utcNow = DateTime.UtcNow;
        var decisions = await LoadFilteredDecisionsAsync(ResolveWindow(query, utcNow));
        var filteredMeetingId = Guid.TryParse(query.MeetingId, out var meetingId) ? meetingId : Guid.Empty;
        var filteredPriority = ParsePriority(query.Priority);
        var filteredStatus = ParseStatus(query.Status);

        return decisions
            .Where(x => string.IsNullOrWhiteSpace(query.OwnerId) || x.OwnerId == query.OwnerId)
            .Where(x => filteredPriority is null || x.Priority == filteredPriority.Value)
            .Where(x => filteredMeetingId == Guid.Empty || x.MeetingId == filteredMeetingId)
            .Where(x => filteredStatus is null || GetEffectiveStatus(x, utcNow) == filteredStatus.Value)
            .ToList();
    }

    private async Task<int> CountMeetingsAsync(DateRangeWindow window)
    {
        var query = dbContext.Meetings.AsNoTracking().AsQueryable();

        if (window.StartUtc.HasValue)
        {
            query = query.Where(x => x.MeetingDate >= window.StartUtc.Value);
        }

        if (window.EndUtcExclusive.HasValue)
        {
            query = query.Where(x => x.MeetingDate < window.EndUtcExclusive.Value);
        }

        return await query.CountAsync();
    }

    private async Task<int> CountCompletedAsync(DateRangeWindow window)
    {
        var query = dbContext.Decisions
            .AsNoTracking()
            .Where(x => x.Status == DecisionStatus.Completed);

        if (window.StartUtc.HasValue)
        {
            query = query.Where(x => x.UpdatedAt >= window.StartUtc.Value);
        }

        if (window.EndUtcExclusive.HasValue)
        {
            query = query.Where(x => x.UpdatedAt < window.EndUtcExclusive.Value);
        }

        return await query.CountAsync();
    }

    private async Task<IList<DashboardRecentUpdateDto>> LoadRecentUpdatesAsync(DateRangeWindow window)
    {
        var commentsQuery = dbContext.DecisionComments
            .AsNoTracking()
            .Include(x => x.User)
            .Include(x => x.Decision)
                .ThenInclude(x => x!.Meeting)
            .AsQueryable();

        if (window.StartUtc.HasValue)
        {
            commentsQuery = commentsQuery.Where(x => x.CreatedAt >= window.StartUtc.Value);
        }

        if (window.EndUtcExclusive.HasValue)
        {
            commentsQuery = commentsQuery.Where(x => x.CreatedAt < window.EndUtcExclusive.Value);
        }

        var comments = await commentsQuery
            .OrderByDescending(x => x.CreatedAt)
            .Take(8)
            .ToListAsync();

        var historyQuery = dbContext.DecisionHistory
            .AsNoTracking()
            .Include(x => x.ChangedByUser)
            .Include(x => x.Decision)
                .ThenInclude(x => x!.Meeting)
            .AsQueryable();

        if (window.StartUtc.HasValue)
        {
            historyQuery = historyQuery.Where(x => x.ChangedAt >= window.StartUtc.Value);
        }

        if (window.EndUtcExclusive.HasValue)
        {
            historyQuery = historyQuery.Where(x => x.ChangedAt < window.EndUtcExclusive.Value);
        }

        var historyEntries = await historyQuery
            .OrderByDescending(x => x.ChangedAt)
            .Take(8)
            .ToListAsync();

        return comments
            .Select(x => new DashboardRecentUpdateDto
            {
                Id = $"comment-{x.Id}",
                Type = "Comment",
                DecisionId = x.DecisionId,
                DecisionTitle = x.Decision?.Title ?? string.Empty,
                MeetingTitle = x.Decision?.Meeting?.Title ?? string.Empty,
                ActorName = x.User?.FullName ?? string.Empty,
                Summary = x.Comment,
                Timestamp = x.CreatedAt
            })
            .Concat(historyEntries.Select(x => new DashboardRecentUpdateDto
            {
                Id = $"history-{x.Id}",
                Type = "History",
                DecisionId = x.DecisionId,
                DecisionTitle = x.Decision?.Title ?? string.Empty,
                MeetingTitle = x.Decision?.Meeting?.Title ?? string.Empty,
                ActorName = x.ChangedByUser?.FullName ?? string.Empty,
                Summary = $"{x.FieldChanged}: {FormatHistoryValue(x.OldValue)} -> {FormatHistoryValue(x.NewValue)}",
                Timestamp = x.ChangedAt
            }))
            .OrderByDescending(x => x.Timestamp)
            .Take(6)
            .ToList();
    }

    private async Task<IReadOnlyList<OwnerPerformanceDto>> BuildOwnerPerformanceAsync(DateRangeWindow window)
    {
        var decisions = await LoadFilteredDecisionsAsync(window);
        return BuildOwnerPerformance(decisions);
    }

    private IReadOnlyList<OwnerPerformanceDto> BuildOwnerPerformance(IEnumerable<Decision> decisions)
    {
        var utcNow = DateTime.UtcNow;

        return decisions
            .GroupBy(x => new
            {
                x.OwnerId,
                OwnerName = x.Owner != null ? x.Owner.FullName : "Unassigned"
            })
            .Select(group =>
            {
                var decisionCount = group.Count();
                var overdueCount = group.Count(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Overdue);
                var blockedCount = group.Count(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Blocked);
                var completedCount = group.Count(x => x.Status == DecisionStatus.Completed);

                return new OwnerPerformanceDto
                {
                    OwnerId = group.Key.OwnerId,
                    OwnerName = group.Key.OwnerName,
                    DecisionsAssigned = decisionCount,
                    OpenCount = group.Count(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.Open),
                    InProgressCount = group.Count(x => GetEffectiveStatus(x, utcNow) == DecisionStatus.InProgress),
                    BlockedCount = blockedCount,
                    OverdueCount = overdueCount,
                    CompletedCount = completedCount,
                    CompletionRate = decisionCount == 0
                        ? 0
                        : Math.Round((double)completedCount / decisionCount * 100, 1)
                };
            })
            .OrderByDescending(x => x.DecisionsAssigned)
            .ThenByDescending(x => x.OverdueCount)
            .ThenBy(x => x.OwnerName)
            .ToList();
    }

    private static DecisionReportRowDto MapDecisionReportRow(Decision decision, DateTime utcNow)
    {
        return new DecisionReportRowDto
        {
            Id = decision.Id,
            Title = decision.Title,
            OwnerName = decision.Owner?.FullName ?? string.Empty,
            MeetingTitle = decision.Meeting?.Title ?? string.Empty,
            Priority = decision.Priority.ToString(),
            Status = GetEffectiveStatus(decision, utcNow).ToString(),
            DueDate = decision.DueDate,
            UpdatedAt = decision.UpdatedAt
        };
    }

    private static DecisionPriority? ParsePriority(string value)
    {
        return Enum.TryParse<DecisionPriority>(value, true, out var parsedPriority)
            ? parsedPriority
            : null;
    }

    private static DecisionStatus? ParseStatus(string value)
    {
        return Enum.TryParse<DecisionStatus>(value, true, out var parsedStatus)
            ? parsedStatus
            : null;
    }

    private static IReadOnlyList<ReportTrendPointDto> BuildTrendSeries(
        IReadOnlyCollection<DateTime> completedDates,
        DateTime rangeStartUtc,
        DateTime rangeEndExclusiveUtc)
    {
        var useMonthlyBuckets = (rangeEndExclusiveUtc - rangeStartUtc).TotalDays > 62;
        var bucketStarts = new List<DateTime>();
        var current = useMonthlyBuckets
            ? new DateTime(rangeStartUtc.Year, rangeStartUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc)
            : rangeStartUtc.Date;

        while (current < rangeEndExclusiveUtc)
        {
            bucketStarts.Add(current);
            current = useMonthlyBuckets ? current.AddMonths(1) : current.AddDays(1);
        }

        if (bucketStarts.Count == 0)
        {
            bucketStarts.Add(useMonthlyBuckets
                ? new DateTime(rangeStartUtc.Year, rangeStartUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc)
                : rangeStartUtc.Date);
        }

        return bucketStarts.Select(bucketStart =>
        {
            var bucketEnd = useMonthlyBuckets ? bucketStart.AddMonths(1) : bucketStart.AddDays(1);
            return new ReportTrendPointDto
            {
                Label = useMonthlyBuckets ? bucketStart.ToString("MMM yyyy") : bucketStart.ToString("dd MMM"),
                PeriodStartUtc = bucketStart,
                CompletedCount = completedDates.Count(date => date >= bucketStart && date < bucketEnd)
            };
        }).ToList();
    }

    private static DateRangeWindow ResolveWindow(ReportDateRangeQueryDto query, DateTime utcNow)
    {
        var range = query.Range.Trim().ToLowerInvariant();
        var thisMonthStart = new DateTime(utcNow.Year, utcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        return range switch
        {
            "all" or "alltime" => new DateRangeWindow(null, null, "All time"),
            "last30" or "last30days" or "last30-days" => new DateRangeWindow(
                utcNow.Date.AddDays(-29),
                utcNow.Date.AddDays(1),
                "Last 30 days"),
            "custom" => BuildCustomWindow(query, utcNow),
            _ => new DateRangeWindow(thisMonthStart, thisMonthStart.AddMonths(1), "This month")
        };
    }

    private static DateRangeWindow BuildCustomWindow(ReportDateRangeQueryDto query, DateTime utcNow)
    {
        var start = query.StartDate?.Date;
        var endExclusive = query.EndDate?.Date.AddDays(1);

        if (!start.HasValue && !endExclusive.HasValue)
        {
            return new DateRangeWindow(null, null, "All time");
        }

        start ??= utcNow.Date.AddDays(-29);
        endExclusive ??= utcNow.Date.AddDays(1);

        if (start > endExclusive)
        {
            (start, endExclusive) = (endExclusive.Value.AddDays(-1), start.Value.AddDays(1));
        }

        var inclusiveEnd = endExclusive.Value.AddTicks(-1);
        return new DateRangeWindow(start, endExclusive, $"{start:dd MMM yyyy} - {inclusiveEnd:dd MMM yyyy}");
    }

    private static DecisionStatus GetEffectiveStatus(Decision decision, DateTime utcNow)
    {
        return decision.DueDate.HasValue &&
               decision.DueDate.Value < utcNow &&
               decision.Status is not DecisionStatus.Completed and not DecisionStatus.Cancelled
            ? DecisionStatus.Overdue
            : decision.Status;
    }

    private static string FormatHistoryValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "not set";
        }

        return DateTime.TryParse(value, out var parsedDate)
            ? parsedDate.ToString("dd MMM yyyy")
            : value;
    }

    private sealed record DateRangeWindow(DateTime? StartUtc, DateTime? EndUtcExclusive, string Label);
}

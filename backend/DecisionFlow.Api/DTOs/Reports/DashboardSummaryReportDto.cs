namespace DecisionFlow.Api.DTOs.Reports;

public class DashboardSummaryReportDto
{
    public string WelcomeMessage { get; set; } = string.Empty;
    public string RangeLabel { get; set; } = string.Empty;
    public DateTime? RangeStartUtc { get; set; }
    public DateTime? RangeEndUtc { get; set; }
    public DateTime GeneratedAtUtc { get; set; }
    public int OpenDecisions { get; set; }
    public int OverdueDecisions { get; set; }
    public int BlockedDecisions { get; set; }
    public int CompletedThisMonth { get; set; }
    public int MeetingsThisMonth { get; set; }
    public IList<DashboardDeadlineDto> UpcomingDeadlines { get; set; } = [];
    public IList<DashboardRecentUpdateDto> RecentUpdates { get; set; } = [];
    public IList<DashboardBlockedDecisionDto> BlockedDecisionItems { get; set; } = [];
}

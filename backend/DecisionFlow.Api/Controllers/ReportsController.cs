using DecisionFlow.Api.Auth;
using DecisionFlow.Api.DTOs.Reports;
using DecisionFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ReportsController(IReportingService reportingService) : ControllerBase
{
    [HttpGet("dashboard-summary")]
    [ProducesResponseType(typeof(DashboardSummaryReportDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryReportDto>> GetDashboardSummary([FromQuery] ReportDateRangeQueryDto query)
    {
        return Ok(await reportingService.GetDashboardSummaryAsync(query, User));
    }

    [HttpGet("decisions-by-status")]
    [ProducesResponseType(typeof(IEnumerable<ReportBreakdownItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReportBreakdownItemDto>>> GetDecisionsByStatus([FromQuery] ReportDateRangeQueryDto query)
    {
        return Ok(await reportingService.GetDecisionsByStatusAsync(query));
    }

    [HttpGet("decisions-by-owner")]
    [ProducesResponseType(typeof(IEnumerable<ReportBreakdownItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReportBreakdownItemDto>>> GetDecisionsByOwner([FromQuery] ReportDateRangeQueryDto query)
    {
        return Ok(await reportingService.GetDecisionsByOwnerAsync(query));
    }

    [HttpGet("priority-distribution")]
    [ProducesResponseType(typeof(IEnumerable<ReportBreakdownItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReportBreakdownItemDto>>> GetPriorityDistribution([FromQuery] ReportDateRangeQueryDto query)
    {
        return Ok(await reportingService.GetPriorityDistributionAsync(query));
    }

    [HttpGet("completion-trend")]
    [ProducesResponseType(typeof(IEnumerable<ReportTrendPointDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReportTrendPointDto>>> GetCompletionTrend([FromQuery] ReportDateRangeQueryDto query)
    {
        return Ok(await reportingService.GetCompletionTrendAsync(query));
    }

    [HttpGet("accountability")]
    [ProducesResponseType(typeof(AccountabilitySummaryDto), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<AccountabilitySummaryDto>> GetAccountability([FromQuery] ReportDateRangeQueryDto query)
    {
        return Ok(await reportingService.GetAccountabilitySummaryAsync(query));
    }

    [HttpGet("owner-performance")]
    [ProducesResponseType(typeof(IEnumerable<OwnerPerformanceDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<IEnumerable<OwnerPerformanceDto>>> GetOwnerPerformance([FromQuery] ReportDateRangeQueryDto query)
    {
        return Ok(await reportingService.GetOwnerPerformanceAsync(query));
    }

    [HttpGet("owners")]
    [ProducesResponseType(typeof(IEnumerable<OwnerPerformanceDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<IEnumerable<OwnerPerformanceDto>>> GetOwnersReport([FromQuery] AdvancedReportQueryDto query)
    {
        return Ok(await reportingService.GetOwnersReportAsync(query));
    }

    [HttpGet("overdue")]
    [ProducesResponseType(typeof(IEnumerable<DecisionReportRowDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<IEnumerable<DecisionReportRowDto>>> GetOverdueReport([FromQuery] AdvancedReportQueryDto query)
    {
        return Ok(await reportingService.GetOverdueReportAsync(query));
    }

    [HttpGet("performance")]
    [ProducesResponseType(typeof(IEnumerable<PerformanceReportRowDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<IEnumerable<PerformanceReportRowDto>>> GetPerformanceReport([FromQuery] AdvancedReportQueryDto query)
    {
        return Ok(await reportingService.GetPerformanceReportAsync(query));
    }

    [HttpGet("meetings")]
    [ProducesResponseType(typeof(IEnumerable<MeetingActivityReportDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<IEnumerable<MeetingActivityReportDto>>> GetMeetingsReport([FromQuery] AdvancedReportQueryDto query)
    {
        return Ok(await reportingService.GetMeetingsReportAsync(query));
    }

    [HttpGet("blocked")]
    [ProducesResponseType(typeof(IEnumerable<DecisionReportRowDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<IEnumerable<DecisionReportRowDto>>> GetBlockedReport([FromQuery] AdvancedReportQueryDto query)
    {
        return Ok(await reportingService.GetBlockedReportAsync(query));
    }

    [HttpGet("{type}/csv")]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<IActionResult> ExportCsv(string type, [FromQuery] AdvancedReportQueryDto query)
    {
        var normalizedType = type.Trim().ToLowerInvariant();

        return normalizedType switch
        {
            "owners" => BuildCsvFile(
                "owners-report.csv",
                ["Owner", "Assigned", "Open", "In Progress", "Blocked", "Overdue", "Completed", "Completion Rate"],
                (await reportingService.GetOwnersReportAsync(query)).Select(row =>
                new[]
                {
                    row.OwnerName,
                    row.DecisionsAssigned.ToString(),
                    row.OpenCount.ToString(),
                    row.InProgressCount.ToString(),
                    row.BlockedCount.ToString(),
                    row.OverdueCount.ToString(),
                    row.CompletedCount.ToString(),
                    $"{row.CompletionRate}%"
                })),
            "overdue" => BuildCsvFile(
                "overdue-decisions.csv",
                ["Title", "Owner", "Meeting", "Priority", "Status", "Due Date", "Updated"],
                (await reportingService.GetOverdueReportAsync(query)).Select(row =>
                new[]
                {
                    row.Title,
                    row.OwnerName,
                    row.MeetingTitle,
                    row.Priority,
                    row.Status,
                    row.DueDate?.ToString("u") ?? string.Empty,
                    row.UpdatedAt.ToString("u")
                })),
            "performance" => BuildCsvFile(
                "completion-performance.csv",
                ["Owner", "Assigned", "Completed", "Overdue", "Blocked", "Completion Rate"],
                (await reportingService.GetPerformanceReportAsync(query)).Select(row =>
                new[]
                {
                    row.OwnerName,
                    row.DecisionsAssigned.ToString(),
                    row.CompletedCount.ToString(),
                    row.OverdueCount.ToString(),
                    row.BlockedCount.ToString(),
                    $"{row.CompletionRate}%"
                })),
            "meetings" => BuildCsvFile(
                "most-active-meetings.csv",
                ["Meeting", "Organizer", "Meeting Date", "Participants", "Decisions", "Comments", "History", "Activity Score"],
                (await reportingService.GetMeetingsReportAsync(query)).Select(row =>
                new[]
                {
                    row.MeetingTitle,
                    row.OrganizerName,
                    row.MeetingDate.ToString("u"),
                    row.ParticipantCount.ToString(),
                    row.DecisionCount.ToString(),
                    row.CommentCount.ToString(),
                    row.HistoryCount.ToString(),
                    row.ActivityScore.ToString()
                })),
            "blocked" => BuildCsvFile(
                "blocked-decisions.csv",
                ["Title", "Owner", "Meeting", "Priority", "Status", "Due Date", "Updated"],
                (await reportingService.GetBlockedReportAsync(query)).Select(row =>
                new[]
                {
                    row.Title,
                    row.OwnerName,
                    row.MeetingTitle,
                    row.Priority,
                    row.Status,
                    row.DueDate?.ToString("u") ?? string.Empty,
                    row.UpdatedAt.ToString("u")
                })),
            _ => NotFound()
        };
    }

    [HttpGet("summary")]
    [ProducesResponseType(typeof(IEnumerable<ReportSummaryDto>), StatusCodes.Status200OK)]
    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    public async Task<ActionResult<IEnumerable<ReportSummaryDto>>> GetSummary([FromQuery] ReportDateRangeQueryDto query)
    {
        var summary = await reportingService.GetDashboardSummaryAsync(query, User);
        var report = new List<ReportSummaryDto>
        {
            new() { Label = "Open Decisions", Value = summary.OpenDecisions.ToString() },
            new() { Label = "Overdue Decisions", Value = summary.OverdueDecisions.ToString() },
            new() { Label = "Blocked Decisions", Value = summary.BlockedDecisions.ToString() },
            new() { Label = "Completed In Range", Value = summary.CompletedThisMonth.ToString() },
            new() { Label = "Meetings In Range", Value = summary.MeetingsThisMonth.ToString() }
        };

        return Ok(report);
    }

    private FileContentResult BuildCsvFile(string fileName, IEnumerable<string> headers, IEnumerable<IEnumerable<string>> rows)
    {
        var builder = new StringBuilder();
        builder.AppendLine(string.Join(",", headers.Select(EscapeCsv)));

        foreach (var row in rows)
        {
            builder.AppendLine(string.Join(",", row.Select(EscapeCsv)));
        }

        return File(Encoding.UTF8.GetBytes(builder.ToString()), "text/csv", fileName);
    }

    private static string EscapeCsv(string value)
    {
        var normalized = value.Replace("\"", "\"\"");
        return $"\"{normalized}\"";
    }
}

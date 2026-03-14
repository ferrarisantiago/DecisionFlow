using DecisionFlow.Api.Auth;
using DecisionFlow.Api.DTOs.Reports;
using DecisionFlow.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
}

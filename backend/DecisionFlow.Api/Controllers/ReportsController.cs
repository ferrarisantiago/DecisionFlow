using DecisionFlow.Api.Auth;
using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Reports;
using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
[Route("api/[controller]")]
public class ReportsController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet("summary")]
    [ProducesResponseType(typeof(IEnumerable<ReportSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ReportSummaryDto>>> GetSummary()
    {
        var report = new List<ReportSummaryDto>
        {
            new() { Label = "Meetings This Week", Value = (await dbContext.Meetings.CountAsync(x => x.MeetingDate >= DateTime.UtcNow.Date && x.MeetingDate < DateTime.UtcNow.Date.AddDays(7))).ToString() },
            new() { Label = "Open Decisions", Value = (await dbContext.Decisions.CountAsync(x => x.Status != DecisionStatus.Completed && x.Status != DecisionStatus.Cancelled)).ToString() },
            new() { Label = "Pending Tasks", Value = (await dbContext.ActionTasks.CountAsync(x => x.Status != "Completed")).ToString() }
        };

        return Ok(report);
    }
}

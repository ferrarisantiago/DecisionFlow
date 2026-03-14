using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DashboardController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet("summary")]
    [ProducesResponseType(typeof(DashboardSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        var upcomingMeeting = await dbContext.Meetings
            .Where(x => x.ScheduledForUtc >= DateTime.UtcNow)
            .OrderBy(x => x.ScheduledForUtc)
            .Select(x => new { x.Title, x.ScheduledForUtc })
            .FirstOrDefaultAsync();

        var summary = new DashboardSummaryDto
        {
            WelcomeMessage = $"Welcome back, {User.Identity?.Name ?? "team member"}",
            TotalMeetings = await dbContext.Meetings.CountAsync(),
            OpenDecisions = await dbContext.Decisions.CountAsync(x => x.Status != "Completed"),
            PendingTasks = await dbContext.ActionTasks.CountAsync(x => x.Status != "Completed"),
            NextMeetingTitle = upcomingMeeting?.Title ?? "No upcoming meetings",
            NextMeetingUtc = upcomingMeeting?.ScheduledForUtc
        };

        return Ok(summary);
    }
}

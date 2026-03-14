using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Dashboard;
using DecisionFlow.Api.Entities;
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
            .Where(x => x.MeetingDate >= DateTime.UtcNow)
            .OrderBy(x => x.MeetingDate)
            .Select(x => new { x.Title, x.MeetingDate })
            .FirstOrDefaultAsync();

        var summary = new DashboardSummaryDto
        {
            WelcomeMessage = $"Welcome back, {User.Identity?.Name ?? "team member"}",
            TotalMeetings = await dbContext.Meetings.CountAsync(),
            OpenDecisions = await dbContext.Decisions.CountAsync(x => x.Status != DecisionStatus.Completed && x.Status != DecisionStatus.Cancelled),
            PendingTasks = await dbContext.ActionTasks.CountAsync(x => x.Status != "Completed"),
            NextMeetingTitle = upcomingMeeting?.Title ?? "No upcoming meetings",
            NextMeetingUtc = upcomingMeeting?.MeetingDate
        };

        return Ok(summary);
    }
}

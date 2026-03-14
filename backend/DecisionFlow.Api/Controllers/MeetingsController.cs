using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Meetings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MeetingsController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MeetingSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MeetingSummaryDto>>> GetMeetings()
    {
        var meetings = await dbContext.Meetings
            .AsNoTracking()
            .OrderBy(x => x.ScheduledForUtc)
            .Select(x => new MeetingSummaryDto
            {
                Id = x.Id,
                Title = x.Title,
                Agenda = x.Agenda,
                ScheduledForUtc = x.ScheduledForUtc,
                Location = x.Location,
                DecisionCount = x.Decisions.Count
            })
            .ToListAsync();

        return Ok(meetings);
    }
}

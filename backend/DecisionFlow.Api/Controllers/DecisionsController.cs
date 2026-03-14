using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Decisions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DecisionsController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DecisionSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DecisionSummaryDto>>> GetDecisions()
    {
        var decisions = await dbContext.Decisions
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new DecisionSummaryDto
            {
                Id = x.Id,
                Summary = x.Summary,
                Status = x.Status,
                MeetingTitle = x.Meeting!.Title,
                OwnerName = x.Owner!.FullName,
                DueDateUtc = x.DueDateUtc
            })
            .ToListAsync();

        return Ok(decisions);
    }
}

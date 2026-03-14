using System.Security.Claims;
using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TasksController(ApplicationDbContext dbContext) : ControllerBase
{
    [HttpGet("mine")]
    [ProducesResponseType(typeof(IEnumerable<TaskSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskSummaryDto>>> GetMyTasks()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var tasks = await dbContext.ActionTasks
            .AsNoTracking()
            .Where(x => x.AssignedToId == userId)
            .OrderBy(x => x.DueDateUtc)
            .Select(x => new TaskSummaryDto
            {
                Id = x.Id,
                Title = x.Title,
                Status = x.Status,
                DecisionSummary = x.Decision != null ? x.Decision.Summary : "General follow-up",
                AssignedToName = x.AssignedTo != null ? x.AssignedTo.FullName : string.Empty,
                DueDateUtc = x.DueDateUtc
            })
            .ToListAsync();

        return Ok(tasks);
    }
}

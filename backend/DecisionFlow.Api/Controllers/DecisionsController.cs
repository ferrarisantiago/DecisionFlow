using System.Security.Claims;
using DecisionFlow.Api.Auth;
using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Decisions;
using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DecisionsController(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DecisionSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DecisionSummaryDto>>> GetDecisions([FromQuery] DecisionQueryDto query)
    {
        var decisionsQuery = dbContext.Decisions
            .AsNoTracking()
            .Include(x => x.Meeting)
            .Include(x => x.Owner)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.OwnerId))
        {
            decisionsQuery = decisionsQuery.Where(x => x.OwnerId == query.OwnerId);
        }

        if (!string.IsNullOrWhiteSpace(query.Priority) &&
            Enum.TryParse<DecisionPriority>(query.Priority, true, out var priority))
        {
            decisionsQuery = decisionsQuery.Where(x => x.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(query.Status) &&
            !string.Equals(query.Status, DecisionStatus.Overdue.ToString(), StringComparison.OrdinalIgnoreCase) &&
            Enum.TryParse<DecisionStatus>(query.Status, true, out var status))
        {
            decisionsQuery = decisionsQuery.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var searchTerm = query.Search.Trim().ToLower();
            decisionsQuery = decisionsQuery.Where(x => x.Title.ToLower().Contains(searchTerm));
        }

        var decisions = await decisionsQuery
            .OrderBy(x => x.DueDate ?? DateTime.MaxValue)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();

        var filtered = decisions
            .Where(x => !query.OverdueOnly || IsOverdue(x))
            .Where(x =>
                string.IsNullOrWhiteSpace(query.Status) ||
                string.Equals(GetEffectiveStatus(x).ToString(), query.Status, StringComparison.OrdinalIgnoreCase))
            .Select(MapDecisionSummary)
            .ToList();

        return Ok(filtered);
    }

    [HttpGet("my")]
    [ProducesResponseType(typeof(IEnumerable<DecisionSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DecisionSummaryDto>>> GetMyDecisions()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Unauthorized();
        }

        var decisions = await dbContext.Decisions
            .AsNoTracking()
            .Include(x => x.Meeting)
            .Include(x => x.Owner)
            .Where(x => x.OwnerId == userId)
            .OrderBy(x => x.DueDate ?? DateTime.MaxValue)
            .ThenByDescending(x => x.UpdatedAt)
            .ToListAsync();

        return Ok(decisions.Select(MapDecisionSummary));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DecisionDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DecisionDetailDto>> GetDecision(Guid id)
    {
        var decision = await dbContext.Decisions
            .AsNoTracking()
            .Include(x => x.Meeting)
            .Include(x => x.Owner)
            .SingleOrDefaultAsync(x => x.Id == id);

        if (decision is null)
        {
            return NotFound();
        }

        return Ok(MapDecisionDetail(decision));
    }

    [HttpGet("{id:guid}/comments")]
    [ProducesResponseType(typeof(IEnumerable<DecisionCommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<DecisionCommentDto>>> GetComments(Guid id)
    {
        var decisionExists = await dbContext.Decisions.AnyAsync(x => x.Id == id);
        if (!decisionExists)
        {
            return NotFound();
        }

        var comments = await dbContext.DecisionComments
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.DecisionId == id)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new DecisionCommentDto
            {
                Id = x.Id,
                UserId = x.UserId,
                UserName = x.User != null ? x.User.FullName : string.Empty,
                UserEmail = x.User != null ? x.User.Email ?? string.Empty : string.Empty,
                Comment = x.Comment,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();

        return Ok(comments);
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager},{ApplicationRoles.Contributor}")]
    [HttpPost("{id:guid}/comments")]
    [ProducesResponseType(typeof(DecisionCommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DecisionCommentDto>> AddComment(Guid id, [FromBody] CreateDecisionCommentRequestDto request)
    {
        var decision = await dbContext.Decisions.SingleOrDefaultAsync(x => x.Id == id);
        if (decision is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(request.Comment))
        {
            ModelState.AddModelError(nameof(request.Comment), "Comment is required.");
            return ValidationProblem(ModelState);
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return Unauthorized();
        }

        var comment = new DecisionComment
        {
            Id = Guid.NewGuid(),
            DecisionId = id,
            UserId = currentUserId,
            Comment = request.Comment.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        dbContext.DecisionComments.Add(comment);
        await dbContext.SaveChangesAsync();

        var createdComment = await dbContext.DecisionComments
            .AsNoTracking()
            .Include(x => x.User)
            .SingleAsync(x => x.Id == comment.Id);

        return CreatedAtAction(nameof(GetComments), new { id }, new DecisionCommentDto
        {
            Id = createdComment.Id,
            UserId = createdComment.UserId,
            UserName = createdComment.User?.FullName ?? string.Empty,
            UserEmail = createdComment.User?.Email ?? string.Empty,
            Comment = createdComment.Comment,
            CreatedAt = createdComment.CreatedAt
        });
    }

    [HttpGet("{id:guid}/history")]
    [ProducesResponseType(typeof(IEnumerable<DecisionHistoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<DecisionHistoryDto>>> GetHistory(Guid id)
    {
        var decisionExists = await dbContext.Decisions.AnyAsync(x => x.Id == id);
        if (!decisionExists)
        {
            return NotFound();
        }

        var history = await dbContext.DecisionHistory
            .AsNoTracking()
            .Include(x => x.ChangedByUser)
            .Where(x => x.DecisionId == id)
            .OrderByDescending(x => x.ChangedAt)
            .Select(x => new DecisionHistoryDto
            {
                Id = x.Id,
                ChangedBy = x.ChangedBy,
                ChangedByName = x.ChangedByUser != null ? x.ChangedByUser.FullName : string.Empty,
                FieldChanged = x.FieldChanged,
                OldValue = x.OldValue,
                NewValue = x.NewValue,
                ChangedAt = x.ChangedAt
            })
            .ToListAsync();

        return Ok(history);
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager},{ApplicationRoles.Contributor}")]
    [HttpPost]
    [ProducesResponseType(typeof(DecisionDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<DecisionDetailDto>> CreateDecision([FromBody] SaveDecisionRequestDto request)
    {
        var validationResult = await ValidateDecisionRequestAsync(request);
        if (validationResult is not null)
        {
            return validationResult;
        }

        var decision = new Decision
        {
            Id = Guid.NewGuid(),
            MeetingId = request.MeetingId!.Value,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            OwnerId = request.OwnerId,
            Priority = request.Priority!.Value,
            Status = request.Status!.Value,
            DueDate = request.DueDate,
            ImpactLevel = request.ImpactLevel!.Value,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        dbContext.Decisions.Add(decision);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetDecision), new { id = decision.Id }, await BuildDecisionDetailAsync(decision.Id));
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager},{ApplicationRoles.Contributor}")]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(DecisionDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DecisionDetailDto>> UpdateDecision(Guid id, [FromBody] SaveDecisionRequestDto request)
    {
        var decision = await dbContext.Decisions.SingleOrDefaultAsync(x => x.Id == id);
        if (decision is null)
        {
            return NotFound();
        }

        if (!CanModifyDecision(decision.OwnerId, request.OwnerId))
        {
            return Forbid();
        }

        var validationResult = await ValidateDecisionRequestAsync(request);
        if (validationResult is not null)
        {
            return validationResult;
        }

        await CreateHistoryEntriesAsync(decision, request);

        decision.MeetingId = request.MeetingId!.Value;
        decision.Title = request.Title.Trim();
        decision.Description = request.Description.Trim();
        decision.OwnerId = request.OwnerId;
        decision.Priority = request.Priority!.Value;
        decision.Status = request.Status!.Value;
        decision.DueDate = request.DueDate;
        decision.ImpactLevel = request.ImpactLevel!.Value;
        decision.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();

        return Ok(await BuildDecisionDetailAsync(id));
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteDecision(Guid id)
    {
        var decision = await dbContext.Decisions.SingleOrDefaultAsync(x => x.Id == id);
        if (decision is null)
        {
            return NotFound();
        }

        dbContext.Decisions.Remove(decision);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    private async Task<ActionResult?> ValidateDecisionRequestAsync(SaveDecisionRequestDto request)
    {
        if (request.MeetingId is null || request.MeetingId == Guid.Empty)
        {
            ModelState.AddModelError(nameof(request.MeetingId), "Decision must belong to a meeting.");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "Title is required.");
        }

        if (string.IsNullOrWhiteSpace(request.OwnerId))
        {
            ModelState.AddModelError(nameof(request.OwnerId), "Owner is required.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (request.Status == DecisionStatus.Overdue)
        {
            ModelState.AddModelError(nameof(request.Status), "Overdue is calculated automatically from the due date and workflow status.");
            return ValidationProblem(ModelState);
        }

        var meetingExists = await dbContext.Meetings.AnyAsync(x => x.Id == request.MeetingId);
        if (!meetingExists)
        {
            ModelState.AddModelError(nameof(request.MeetingId), "The selected meeting could not be found.");
        }

        var owner = await userManager.FindByIdAsync(request.OwnerId);
        if (owner is null)
        {
            ModelState.AddModelError(nameof(request.OwnerId), "The selected owner could not be found.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (User.IsInRole(ApplicationRoles.Contributor))
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.Equals(currentUserId, request.OwnerId, StringComparison.Ordinal))
            {
                return Forbid();
            }
        }

        return null;
    }

    private bool CanModifyDecision(string existingOwnerId, string requestedOwnerId)
    {
        if (User.IsInRole(ApplicationRoles.Admin) || User.IsInRole(ApplicationRoles.Manager))
        {
            return true;
        }

        if (!User.IsInRole(ApplicationRoles.Contributor))
        {
            return false;
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.Equals(currentUserId, existingOwnerId, StringComparison.Ordinal) &&
               string.Equals(currentUserId, requestedOwnerId, StringComparison.Ordinal);
    }

    private async Task<DecisionDetailDto> BuildDecisionDetailAsync(Guid id)
    {
        var decision = await dbContext.Decisions
            .AsNoTracking()
            .Include(x => x.Meeting)
            .Include(x => x.Owner)
            .SingleAsync(x => x.Id == id);

        return MapDecisionDetail(decision);
    }

    private async Task CreateHistoryEntriesAsync(Decision decision, SaveDecisionRequestDto request)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(currentUserId))
        {
            return;
        }

        var oldOwner = await userManager.FindByIdAsync(decision.OwnerId);
        var newOwner = await userManager.FindByIdAsync(request.OwnerId);

        var changes = new (string Field, string OldValue, string NewValue)[]
        {
            ("Title", decision.Title, request.Title.Trim()),
            ("Owner", oldOwner?.FullName ?? decision.OwnerId, newOwner?.FullName ?? request.OwnerId),
            ("Priority", decision.Priority.ToString(), request.Priority!.Value.ToString()),
            ("Status", decision.Status.ToString(), request.Status!.Value.ToString()),
            ("DueDate", FormatHistoryValue(decision.DueDate), FormatHistoryValue(request.DueDate))
        };

        foreach (var change in changes.Where(x => !string.Equals(x.OldValue, x.NewValue, StringComparison.Ordinal)))
        {
            dbContext.DecisionHistory.Add(new DecisionHistory
            {
                Id = Guid.NewGuid(),
                DecisionId = decision.Id,
                ChangedBy = currentUserId,
                FieldChanged = change.Field,
                OldValue = change.OldValue,
                NewValue = change.NewValue,
                ChangedAt = DateTime.UtcNow
            });
        }
    }

    private static string FormatHistoryValue(DateTime? value)
    {
        return value?.ToString("O") ?? string.Empty;
    }

    internal static DecisionSummaryDto MapDecisionSummary(Decision decision)
    {
        return new DecisionSummaryDto
        {
            Id = decision.Id,
            MeetingId = decision.MeetingId,
            MeetingTitle = decision.Meeting?.Title ?? string.Empty,
            Title = decision.Title,
            Description = decision.Description,
            OwnerId = decision.OwnerId,
            OwnerName = decision.Owner?.FullName ?? string.Empty,
            Priority = decision.Priority.ToString(),
            Status = GetEffectiveStatus(decision).ToString(),
            DueDate = decision.DueDate,
            ImpactLevel = decision.ImpactLevel.ToString()
        };
    }

    internal static DecisionDetailDto MapDecisionDetail(Decision decision)
    {
        return new DecisionDetailDto
        {
            Id = decision.Id,
            MeetingId = decision.MeetingId,
            MeetingTitle = decision.Meeting?.Title ?? string.Empty,
            Title = decision.Title,
            Description = decision.Description,
            OwnerId = decision.OwnerId,
            OwnerName = decision.Owner?.FullName ?? string.Empty,
            Priority = decision.Priority.ToString(),
            Status = GetEffectiveStatus(decision).ToString(),
            WorkflowStatus = decision.Status.ToString(),
            DueDate = decision.DueDate,
            ImpactLevel = decision.ImpactLevel.ToString(),
            CreatedAt = decision.CreatedAt,
            UpdatedAt = decision.UpdatedAt
        };
    }

    internal static DecisionStatus GetEffectiveStatus(Decision decision)
    {
        if (IsOverdue(decision))
        {
            return DecisionStatus.Overdue;
        }

        return decision.Status;
    }

    internal static bool IsOverdue(Decision decision)
    {
        return decision.DueDate.HasValue &&
               decision.DueDate.Value < DateTime.UtcNow &&
               decision.Status is not DecisionStatus.Completed and not DecisionStatus.Cancelled;
    }
}

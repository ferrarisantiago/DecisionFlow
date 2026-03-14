using DecisionFlow.Api.Auth;
using DecisionFlow.Api.Data;
using DecisionFlow.Api.DTOs.Decisions;
using DecisionFlow.Api.DTOs.Meetings;
using DecisionFlow.Api.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecisionFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class MeetingsController(
    ApplicationDbContext dbContext,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MeetingSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MeetingSummaryDto>>> GetMeetings()
    {
        var meetings = await dbContext.Meetings
            .AsNoTracking()
            .Include(x => x.Organizer)
            .Include(x => x.Participants)
            .Include(x => x.Decisions)
            .OrderBy(x => x.MeetingDate)
            .Select(x => new MeetingSummaryDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                MeetingDate = x.MeetingDate,
                OrganizerId = x.OrganizerId,
                OrganizerName = x.Organizer != null ? x.Organizer.FullName : string.Empty,
                ParticipantCount = x.Participants.Count,
                DecisionCount = x.Decisions.Count
            })
            .ToListAsync();

        return Ok(meetings);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MeetingDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeetingDetailDto>> GetMeeting(Guid id)
    {
        var meeting = await dbContext.Meetings
            .AsNoTracking()
            .Include(x => x.Organizer)
            .Include(x => x.Decisions)
                .ThenInclude(x => x.Owner)
            .Include(x => x.Participants)
                .ThenInclude(x => x.User)
            .SingleOrDefaultAsync(x => x.Id == id);

        if (meeting is null)
        {
            return NotFound();
        }

        var participants = await MapParticipantsAsync(meeting.Participants);

        return Ok(new MeetingDetailDto
        {
            Id = meeting.Id,
            Title = meeting.Title,
            Description = meeting.Description,
            MeetingDate = meeting.MeetingDate,
            OrganizerId = meeting.OrganizerId,
            OrganizerName = meeting.Organizer?.FullName ?? string.Empty,
            CreatedAt = meeting.CreatedAt,
            UpdatedAt = meeting.UpdatedAt,
            DecisionCount = meeting.Decisions.Count,
            Participants = participants,
            Decisions = meeting.Decisions
                .OrderBy(x => x.DueDate ?? DateTime.MaxValue)
                .ThenBy(x => x.Title)
                .Select(DecisionsController.MapDecisionSummary)
                .ToList()
        });
    }

    [HttpGet("{id:guid}/decisions")]
    [ProducesResponseType(typeof(IEnumerable<DecisionSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<DecisionSummaryDto>>> GetMeetingDecisions(Guid id)
    {
        var meetingExists = await dbContext.Meetings.AnyAsync(x => x.Id == id);
        if (!meetingExists)
        {
            return NotFound();
        }

        var decisions = await dbContext.Decisions
            .AsNoTracking()
            .Include(x => x.Meeting)
            .Include(x => x.Owner)
            .Where(x => x.MeetingId == id)
            .OrderBy(x => x.DueDate ?? DateTime.MaxValue)
            .ThenBy(x => x.Title)
            .ToListAsync();

        return Ok(decisions.Select(DecisionsController.MapDecisionSummary));
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [HttpPost]
    [ProducesResponseType(typeof(MeetingDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MeetingDetailDto>> CreateMeeting([FromBody] SaveMeetingRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "Title is required.");
            return ValidationProblem(ModelState);
        }

        var organizer = await userManager.FindByIdAsync(request.OrganizerId);
        if (organizer is null)
        {
            ModelState.AddModelError(nameof(request.OrganizerId), "Organizer is required.");
            return ValidationProblem(ModelState);
        }

        var meeting = new Meeting
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            MeetingDate = request.MeetingDate!.Value,
            OrganizerId = request.OrganizerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        dbContext.Meetings.Add(meeting);
        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMeeting), new { id = meeting.Id }, await BuildMeetingDetailAsync(meeting.Id));
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(MeetingDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeetingDetailDto>> UpdateMeeting(Guid id, [FromBody] SaveMeetingRequestDto request)
    {
        var meeting = await dbContext.Meetings.SingleOrDefaultAsync(x => x.Id == id);
        if (meeting is null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            ModelState.AddModelError(nameof(request.Title), "Title is required.");
            return ValidationProblem(ModelState);
        }

        var organizer = await userManager.FindByIdAsync(request.OrganizerId);
        if (organizer is null)
        {
            ModelState.AddModelError(nameof(request.OrganizerId), "Organizer is required.");
            return ValidationProblem(ModelState);
        }

        meeting.Title = request.Title.Trim();
        meeting.Description = request.Description.Trim();
        meeting.MeetingDate = request.MeetingDate!.Value;
        meeting.OrganizerId = request.OrganizerId;
        meeting.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();

        return Ok(await BuildMeetingDetailAsync(id));
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteMeeting(Guid id)
    {
        var meeting = await dbContext.Meetings.SingleOrDefaultAsync(x => x.Id == id);
        if (meeting is null)
        {
            return NotFound();
        }

        dbContext.Meetings.Remove(meeting);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [HttpPost("{id:guid}/participants")]
    [ProducesResponseType(typeof(MeetingDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeetingDetailDto>> AddParticipants(Guid id, [FromBody] UpdateParticipantsRequestDto request)
    {
        var meeting = await dbContext.Meetings
            .Include(x => x.Participants)
            .SingleOrDefaultAsync(x => x.Id == id);

        if (meeting is null)
        {
            return NotFound();
        }

        var normalizedIds = request.UserIds
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct()
            .ToList();

        var users = await userManager.Users
            .Where(x => normalizedIds.Contains(x.Id))
            .ToListAsync();

        if (users.Count != normalizedIds.Count)
        {
            ModelState.AddModelError(nameof(request.UserIds), "One or more selected participants could not be found.");
            return ValidationProblem(ModelState);
        }

        var existingIds = meeting.Participants.Select(x => x.UserId).ToHashSet();

        foreach (var user in users.Where(x => !existingIds.Contains(x.Id)))
        {
            dbContext.MeetingParticipants.Add(new MeetingParticipant
            {
                Id = Guid.NewGuid(),
                MeetingId = id,
                UserId = user.Id
            });
        }

        meeting.UpdatedAt = DateTime.UtcNow;
        await dbContext.SaveChangesAsync();

        return Ok(await BuildMeetingDetailAsync(id));
    }

    [Authorize(Roles = $"{ApplicationRoles.Admin},{ApplicationRoles.Manager}")]
    [HttpDelete("{id:guid}/participants/{userId}")]
    [ProducesResponseType(typeof(MeetingDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MeetingDetailDto>> RemoveParticipant(Guid id, string userId)
    {
        var participant = await dbContext.MeetingParticipants
            .SingleOrDefaultAsync(x => x.MeetingId == id && x.UserId == userId);

        if (participant is null)
        {
            return NotFound();
        }

        dbContext.MeetingParticipants.Remove(participant);

        var meeting = await dbContext.Meetings.SingleAsync(x => x.Id == id);
        meeting.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync();

        return Ok(await BuildMeetingDetailAsync(id));
    }

    private async Task<MeetingDetailDto> BuildMeetingDetailAsync(Guid id)
    {
        var meeting = await dbContext.Meetings
            .AsNoTracking()
            .Include(x => x.Organizer)
            .Include(x => x.Decisions)
                .ThenInclude(x => x.Owner)
            .Include(x => x.Participants)
                .ThenInclude(x => x.User)
            .SingleAsync(x => x.Id == id);

        return new MeetingDetailDto
        {
            Id = meeting.Id,
            Title = meeting.Title,
            Description = meeting.Description,
            MeetingDate = meeting.MeetingDate,
            OrganizerId = meeting.OrganizerId,
            OrganizerName = meeting.Organizer?.FullName ?? string.Empty,
            CreatedAt = meeting.CreatedAt,
            UpdatedAt = meeting.UpdatedAt,
            DecisionCount = meeting.Decisions.Count,
            Participants = await MapParticipantsAsync(meeting.Participants),
            Decisions = meeting.Decisions
                .OrderBy(x => x.DueDate ?? DateTime.MaxValue)
                .ThenBy(x => x.Title)
                .Select(DecisionsController.MapDecisionSummary)
                .ToList()
        };
    }

    private async Task<List<MeetingParticipantDto>> MapParticipantsAsync(IEnumerable<MeetingParticipant> participants)
    {
        var result = new List<MeetingParticipantDto>();

        foreach (var participant in participants.OrderBy(x => x.User?.FullName ?? x.User?.Email))
        {
            var user = participant.User ?? await userManager.FindByIdAsync(participant.UserId);
            if (user is null)
            {
                continue;
            }

            var roles = await userManager.GetRolesAsync(user);
            result.Add(new MeetingParticipantDto
            {
                Id = participant.Id,
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? string.Empty
            });
        }

        return result;
    }
}

using DecisionFlow.Api.DTOs.Decisions;

namespace DecisionFlow.Api.DTOs.Meetings;

public class MeetingDetailDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime MeetingDate { get; set; }
    public string OrganizerId { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int DecisionCount { get; set; }
    public List<MeetingParticipantDto> Participants { get; set; } = [];
    public List<DecisionSummaryDto> Decisions { get; set; } = [];
}

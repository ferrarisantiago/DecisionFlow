namespace DecisionFlow.Api.DTOs.Meetings;

public class MeetingSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime MeetingDate { get; set; }
    public string OrganizerId { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public int ParticipantCount { get; set; }
    public int DecisionCount { get; set; }
}

namespace DecisionFlow.Api.Entities;

public class Meeting
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime MeetingDate { get; set; }
    public string OrganizerId { get; set; } = string.Empty;
    public ApplicationUser? Organizer { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<MeetingParticipant> Participants { get; set; } = new List<MeetingParticipant>();
    public ICollection<Decision> Decisions { get; set; } = new List<Decision>();
}

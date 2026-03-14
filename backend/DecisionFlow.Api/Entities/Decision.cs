namespace DecisionFlow.Api.Entities;

public class Decision
{
    public Guid Id { get; set; }
    public Guid MeetingId { get; set; }
    public Meeting? Meeting { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }
    public DateTime? DueDateUtc { get; set; }
    public ICollection<ActionTaskItem> Tasks { get; set; } = new List<ActionTaskItem>();
}

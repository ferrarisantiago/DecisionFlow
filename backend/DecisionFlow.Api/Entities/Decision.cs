namespace DecisionFlow.Api.Entities;

public class Decision
{
    public Guid Id { get; set; }
    public Guid MeetingId { get; set; }
    public Meeting? Meeting { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string OwnerId { get; set; } = string.Empty;
    public ApplicationUser? Owner { get; set; }
    public DecisionPriority Priority { get; set; }
    public DecisionStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public ImpactLevel ImpactLevel { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<DecisionComment> Comments { get; set; } = new List<DecisionComment>();
    public ICollection<DecisionHistory> HistoryEntries { get; set; } = new List<DecisionHistory>();
    public ICollection<NotificationItem> Notifications { get; set; } = new List<NotificationItem>();
    public ICollection<ActionTaskItem> Tasks { get; set; } = new List<ActionTaskItem>();
}

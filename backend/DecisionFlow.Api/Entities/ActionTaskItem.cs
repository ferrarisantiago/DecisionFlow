namespace DecisionFlow.Api.Entities;

public class ActionTaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid? DecisionId { get; set; }
    public Decision? Decision { get; set; }
    public string AssignedToId { get; set; } = string.Empty;
    public ApplicationUser? AssignedTo { get; set; }
    public DateTime? DueDateUtc { get; set; }
}

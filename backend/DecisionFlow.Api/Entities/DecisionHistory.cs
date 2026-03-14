namespace DecisionFlow.Api.Entities;

public class DecisionHistory
{
    public Guid Id { get; set; }
    public Guid DecisionId { get; set; }
    public Decision? Decision { get; set; }
    public string ChangedBy { get; set; } = string.Empty;
    public ApplicationUser? ChangedByUser { get; set; }
    public string FieldChanged { get; set; } = string.Empty;
    public string OldValue { get; set; } = string.Empty;
    public string NewValue { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}

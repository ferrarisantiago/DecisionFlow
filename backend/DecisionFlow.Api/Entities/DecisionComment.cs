namespace DecisionFlow.Api.Entities;

public class DecisionComment
{
    public Guid Id { get; set; }
    public Guid DecisionId { get; set; }
    public Decision? Decision { get; set; }
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

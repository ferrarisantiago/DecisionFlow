namespace DecisionFlow.Api.DTOs.Decisions;

public class DecisionQueryDto
{
    public string? Status { get; set; }
    public string? Priority { get; set; }
    public string? OwnerId { get; set; }
    public bool OverdueOnly { get; set; }
    public string? Search { get; set; }
}

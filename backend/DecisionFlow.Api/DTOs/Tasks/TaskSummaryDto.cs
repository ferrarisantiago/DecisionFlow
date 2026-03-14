namespace DecisionFlow.Api.DTOs.Tasks;

public class TaskSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DecisionSummary { get; set; } = string.Empty;
    public string AssignedToName { get; set; } = string.Empty;
    public DateTime? DueDateUtc { get; set; }
}

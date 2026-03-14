namespace DecisionFlow.Api.DTOs.Reports;

public class OwnerPerformanceDto
{
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int DecisionsAssigned { get; set; }
    public int OpenCount { get; set; }
    public int InProgressCount { get; set; }
    public int BlockedCount { get; set; }
    public int OverdueCount { get; set; }
    public int CompletedCount { get; set; }
    public double CompletionRate { get; set; }
}

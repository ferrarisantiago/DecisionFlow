namespace DecisionFlow.Api.DTOs.Reports;

public class PerformanceReportRowDto
{
    public string OwnerId { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int DecisionsAssigned { get; set; }
    public int CompletedCount { get; set; }
    public int OverdueCount { get; set; }
    public int BlockedCount { get; set; }
    public double CompletionRate { get; set; }
}

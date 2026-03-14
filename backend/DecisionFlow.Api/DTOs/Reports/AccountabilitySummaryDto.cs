namespace DecisionFlow.Api.DTOs.Reports;

public class AccountabilitySummaryDto
{
    public string RangeLabel { get; set; } = string.Empty;
    public int OwnersWithAssignments { get; set; }
    public int DecisionsAssigned { get; set; }
    public int OverdueDecisions { get; set; }
    public int BlockedDecisions { get; set; }
    public double AverageCompletionRate { get; set; }
}

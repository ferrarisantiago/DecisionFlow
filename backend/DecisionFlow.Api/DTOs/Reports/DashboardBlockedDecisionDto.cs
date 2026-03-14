namespace DecisionFlow.Api.DTOs.Reports;

public class DashboardBlockedDecisionDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public string MeetingTitle { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
}

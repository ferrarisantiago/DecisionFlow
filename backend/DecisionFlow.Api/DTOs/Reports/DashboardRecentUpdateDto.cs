namespace DecisionFlow.Api.DTOs.Reports;

public class DashboardRecentUpdateDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public Guid DecisionId { get; set; }
    public string DecisionTitle { get; set; } = string.Empty;
    public string MeetingTitle { get; set; } = string.Empty;
    public string ActorName { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

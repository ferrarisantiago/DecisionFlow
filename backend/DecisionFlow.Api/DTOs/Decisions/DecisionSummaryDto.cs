namespace DecisionFlow.Api.DTOs.Decisions;

public class DecisionSummaryDto
{
    public Guid Id { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string MeetingTitle { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public DateTime? DueDateUtc { get; set; }
}

namespace DecisionFlow.Api.DTOs.Meetings;

public class MeetingSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Agenda { get; set; } = string.Empty;
    public DateTime ScheduledForUtc { get; set; }
    public string Location { get; set; } = string.Empty;
    public int DecisionCount { get; set; }
}

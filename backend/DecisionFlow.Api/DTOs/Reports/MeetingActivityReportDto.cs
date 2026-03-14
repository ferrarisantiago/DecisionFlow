namespace DecisionFlow.Api.DTOs.Reports;

public class MeetingActivityReportDto
{
    public Guid MeetingId { get; set; }
    public string MeetingTitle { get; set; } = string.Empty;
    public string OrganizerName { get; set; } = string.Empty;
    public DateTime MeetingDate { get; set; }
    public int ParticipantCount { get; set; }
    public int DecisionCount { get; set; }
    public int CommentCount { get; set; }
    public int HistoryCount { get; set; }
    public int ActivityScore { get; set; }
}

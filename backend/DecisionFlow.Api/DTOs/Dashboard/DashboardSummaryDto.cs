namespace DecisionFlow.Api.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public string WelcomeMessage { get; set; } = string.Empty;
    public int TotalMeetings { get; set; }
    public int OpenDecisions { get; set; }
    public int PendingTasks { get; set; }
    public string NextMeetingTitle { get; set; } = string.Empty;
    public DateTime? NextMeetingUtc { get; set; }
}

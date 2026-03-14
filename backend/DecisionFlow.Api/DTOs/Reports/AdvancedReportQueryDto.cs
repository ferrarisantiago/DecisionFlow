namespace DecisionFlow.Api.DTOs.Reports;

public class AdvancedReportQueryDto : ReportDateRangeQueryDto
{
    public string OwnerId { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string MeetingId { get; set; } = string.Empty;
}

namespace DecisionFlow.Api.DTOs.Reports;

public class ReportDateRangeQueryDto
{
    public string Range { get; set; } = "thisMonth";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

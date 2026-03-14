namespace DecisionFlow.Api.DTOs.Reports;

public class ReportTrendPointDto
{
    public string Label { get; set; } = string.Empty;
    public DateTime PeriodStartUtc { get; set; }
    public int CompletedCount { get; set; }
}

using System.Security.Claims;
using DecisionFlow.Api.DTOs.Reports;

namespace DecisionFlow.Api.Services;

public interface IReportingService
{
    Task<DashboardSummaryReportDto> GetDashboardSummaryAsync(ReportDateRangeQueryDto query, ClaimsPrincipal user);
    Task<IReadOnlyList<ReportBreakdownItemDto>> GetDecisionsByStatusAsync(ReportDateRangeQueryDto query);
    Task<IReadOnlyList<ReportBreakdownItemDto>> GetDecisionsByOwnerAsync(ReportDateRangeQueryDto query);
    Task<IReadOnlyList<ReportBreakdownItemDto>> GetPriorityDistributionAsync(ReportDateRangeQueryDto query);
    Task<IReadOnlyList<ReportTrendPointDto>> GetCompletionTrendAsync(ReportDateRangeQueryDto query);
    Task<AccountabilitySummaryDto> GetAccountabilitySummaryAsync(ReportDateRangeQueryDto query);
    Task<IReadOnlyList<OwnerPerformanceDto>> GetOwnerPerformanceAsync(ReportDateRangeQueryDto query);
    Task<IReadOnlyList<OwnerPerformanceDto>> GetOwnersReportAsync(AdvancedReportQueryDto query);
    Task<IReadOnlyList<DecisionReportRowDto>> GetOverdueReportAsync(AdvancedReportQueryDto query);
    Task<IReadOnlyList<PerformanceReportRowDto>> GetPerformanceReportAsync(AdvancedReportQueryDto query);
    Task<IReadOnlyList<MeetingActivityReportDto>> GetMeetingsReportAsync(AdvancedReportQueryDto query);
    Task<IReadOnlyList<DecisionReportRowDto>> GetBlockedReportAsync(AdvancedReportQueryDto query);
}

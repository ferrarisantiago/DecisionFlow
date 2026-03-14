import { apiRequest } from './httpClient'
import type {
  AccountabilitySummary,
  CompletionTrendPoint,
  DashboardFilters,
  DashboardSummary,
  OwnerPerformance,
  ReportBreakdownItem,
} from '../types/api'

function buildReportQuery(filters: DashboardFilters) {
  const params = new URLSearchParams()

  switch (filters.range) {
    case 'all':
      params.set('range', 'all')
      break
    case 'last30Days':
      params.set('range', 'last30Days')
      break
    case 'custom':
      params.set('range', 'custom')
      if (filters.startDate) {
        params.set('startDate', filters.startDate)
      }
      if (filters.endDate) {
        params.set('endDate', filters.endDate)
      }
      break
    default:
      params.set('range', 'thisMonth')
      break
  }

  const query = params.toString()
  return query ? `?${query}` : ''
}

export const reportsApi = {
  buildReportQuery,

  dashboardSummary(filters: DashboardFilters, token: string) {
    return apiRequest<DashboardSummary>(`/reports/dashboard-summary${buildReportQuery(filters)}`, {}, token)
  },

  decisionsByStatus(filters: DashboardFilters, token: string) {
    return apiRequest<ReportBreakdownItem[]>(
      `/reports/decisions-by-status${buildReportQuery(filters)}`,
      {},
      token,
    )
  },

  decisionsByOwner(filters: DashboardFilters, token: string) {
    return apiRequest<ReportBreakdownItem[]>(
      `/reports/decisions-by-owner${buildReportQuery(filters)}`,
      {},
      token,
    )
  },

  priorityDistribution(filters: DashboardFilters, token: string) {
    return apiRequest<ReportBreakdownItem[]>(
      `/reports/priority-distribution${buildReportQuery(filters)}`,
      {},
      token,
    )
  },

  completionTrend(filters: DashboardFilters, token: string) {
    return apiRequest<CompletionTrendPoint[]>(
      `/reports/completion-trend${buildReportQuery(filters)}`,
      {},
      token,
    )
  },

  accountability(filters: DashboardFilters, token: string) {
    return apiRequest<AccountabilitySummary>(
      `/reports/accountability${buildReportQuery(filters)}`,
      {},
      token,
    )
  },

  ownerPerformance(filters: DashboardFilters, token: string) {
    return apiRequest<OwnerPerformance[]>(
      `/reports/owner-performance${buildReportQuery(filters)}`,
      {},
      token,
    )
  },
}

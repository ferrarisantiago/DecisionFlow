import { apiRequest } from './httpClient'
import type {
  AccountabilitySummary,
  CompletionTrendPoint,
  DecisionReportRow,
  DashboardFilters,
  DashboardSummary,
  MeetingActivityReport,
  OwnerPerformance,
  PerformanceReportRow,
  ReportBreakdownItem,
  ReportFilters,
} from '../types/api'

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? '/api'

function buildReportQuery(filters: DashboardFilters | ReportFilters) {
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
  if ('ownerId' in filters && filters.ownerId) {
    params.set('ownerId', filters.ownerId)
  }
  if ('priority' in filters && filters.priority) {
    params.set('priority', filters.priority)
  }
  if ('status' in filters && filters.status) {
    params.set('status', filters.status)
  }
  if ('meetingId' in filters && filters.meetingId) {
    params.set('meetingId', filters.meetingId)
  }

  const finalQuery = params.toString()
  return finalQuery ? `?${finalQuery}` : ''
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

  owners(filters: ReportFilters, token: string) {
    return apiRequest<OwnerPerformance[]>(`/reports/owners${buildReportQuery(filters)}`, {}, token)
  },

  overdue(filters: ReportFilters, token: string) {
    return apiRequest<DecisionReportRow[]>(`/reports/overdue${buildReportQuery(filters)}`, {}, token)
  },

  performance(filters: ReportFilters, token: string) {
    return apiRequest<PerformanceReportRow[]>(
      `/reports/performance${buildReportQuery(filters)}`,
      {},
      token,
    )
  },

  meetings(filters: ReportFilters, token: string) {
    return apiRequest<MeetingActivityReport[]>(
      `/reports/meetings${buildReportQuery(filters)}`,
      {},
      token,
    )
  },

  blocked(filters: ReportFilters, token: string) {
    return apiRequest<DecisionReportRow[]>(`/reports/blocked${buildReportQuery(filters)}`, {}, token)
  },

  async downloadCsv(type: string, filters: ReportFilters, token: string) {
    const response = await fetch(`${apiBaseUrl}/reports/${type}/csv${buildReportQuery(filters)}`, {
      headers: {
        Authorization: `Bearer ${token}`,
      },
    })

    if (!response.ok) {
      throw new Error(`CSV export failed with status ${response.status}`)
    }

    const blob = await response.blob()
    const downloadUrl = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    const contentDisposition = response.headers.get('Content-Disposition')
    const fileNameMatch = contentDisposition?.match(/filename="?([^"]+)"?/)
    link.href = downloadUrl
    link.download = fileNameMatch?.[1] ?? `${type}-report.csv`
    document.body.appendChild(link)
    link.click()
    link.remove()
    window.URL.revokeObjectURL(downloadUrl)
  },
}

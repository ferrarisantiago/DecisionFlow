import { useEffect, useMemo, useState, type ReactNode } from 'react'
import { meetingsApi } from '../api/meetingsApi'
import { reportsApi } from '../api/reportsApi'
import { usersApi } from '../api/usersApi'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import { useApiResource } from '../hooks/useApiResource'
import type {
  DecisionReportRow,
  MeetingActivityReport,
  MeetingSummary,
  OwnerPerformance,
  PerformanceReportRow,
  ReportFilters,
  UserLookup,
} from '../types/api'

const initialFilters: ReportFilters = {
  range: 'thisMonth',
  startDate: '',
  endDate: '',
  ownerId: '',
  priority: '',
  status: '',
  meetingId: '',
}

const priorityOptions = ['Low', 'Medium', 'High', 'Critical']
const statusOptions = ['Draft', 'Open', 'InProgress', 'Blocked', 'Completed', 'Cancelled', 'Overdue']

function ReportsPage() {
  const [filters, setFilters] = useState<ReportFilters>(initialFilters)
  const [owners, setOwners] = useState<UserLookup[]>([])
  const [meetings, setMeetings] = useState<MeetingSummary[]>([])
  const [filterError, setFilterError] = useState<string | null>(null)
  const [exportingType, setExportingType] = useState<string | null>(null)
  const { run } = useAuthorizedRequest()
  const query = useMemo(() => reportsApi.buildReportQuery(filters), [filters])

  const ownersReport = useApiResource<OwnerPerformance[]>(`/reports/owners${query}`, [])
  const overdueReport = useApiResource<DecisionReportRow[]>(`/reports/overdue${query}`, [])
  const performanceReport = useApiResource<PerformanceReportRow[]>(`/reports/performance${query}`, [])
  const meetingsReport = useApiResource<MeetingActivityReport[]>(`/reports/meetings${query}`, [])
  const blockedReport = useApiResource<DecisionReportRow[]>(`/reports/blocked${query}`, [])

  useEffect(() => {
    let isActive = true
    setFilterError(null)

    run(async (token) => {
      const [ownerLookup, meetingList] = await Promise.all([
        usersApi.lookup(token),
        meetingsApi.list(token),
      ])

      if (!isActive) {
        return
      }

      setOwners(ownerLookup)
      setMeetings(meetingList)
    }).catch((error: unknown) => {
      if (!isActive) {
        return
      }

      setFilterError(error instanceof Error ? error.message : 'Unable to load report filters.')
    })

    return () => {
      isActive = false
    }
  }, [run])

  const isLoading =
    ownersReport.isLoading ||
    overdueReport.isLoading ||
    performanceReport.isLoading ||
    meetingsReport.isLoading ||
    blockedReport.isLoading

  const error =
    filterError ||
    ownersReport.error ||
    overdueReport.error ||
    performanceReport.error ||
    meetingsReport.error ||
    blockedReport.error

  const summaryCards = useMemo(() => {
    const averageCompletionRate =
      performanceReport.data.length === 0
        ? 0
        : Math.round(
            (performanceReport.data.reduce((total, row) => total + row.completionRate, 0) /
              performanceReport.data.length) *
              10,
          ) / 10

    return [
      { label: 'Owners In Scope', value: ownersReport.data.length, tone: 'blue' as const },
      { label: 'Overdue Decisions', value: overdueReport.data.length, tone: 'amber' as const },
      { label: 'Avg Completion Rate', value: `${averageCompletionRate}%`, tone: 'green' as const },
      { label: 'Active Meetings', value: meetingsReport.data.length, tone: 'slate' as const },
      { label: 'Blocked Decisions', value: blockedReport.data.length, tone: 'rose' as const },
    ]
  }, [blockedReport.data, meetingsReport.data, overdueReport.data, ownersReport.data, performanceReport.data])

  async function handleExport(type: string) {
    setExportingType(type)

    try {
      await run((token) => reportsApi.downloadCsv(type, filters, token))
    } catch (error) {
      window.alert(error instanceof Error ? error.message : 'CSV export failed.')
    } finally {
      setExportingType(null)
    }
  }

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">Reports</span>
          <h3>Advanced reporting and export</h3>
        </div>
        <p>Analyze ownership, overdue work, completion performance, meeting activity, and blocked decisions.</p>
      </div>

      <article className="content-card">
        <div className="section-heading section-heading--compact">
          <div>
            <span className="eyebrow">Filter panel</span>
            <h3>Refine all reports</h3>
          </div>
          <p>Every table and CSV export respects the same filter set.</p>
        </div>

        <div className="dashboard-filter-group">
          <button
            className={filters.range === 'all' ? 'filter-chip filter-chip--active' : 'filter-chip'}
            onClick={() => setFilters((current) => ({ ...current, range: 'all', startDate: '', endDate: '' }))}
            type="button"
          >
            All time
          </button>
          <button
            className={filters.range === 'thisMonth' ? 'filter-chip filter-chip--active' : 'filter-chip'}
            onClick={() =>
              setFilters((current) => ({ ...current, range: 'thisMonth', startDate: '', endDate: '' }))
            }
            type="button"
          >
            This month
          </button>
          <button
            className={filters.range === 'last30Days' ? 'filter-chip filter-chip--active' : 'filter-chip'}
            onClick={() =>
              setFilters((current) => ({ ...current, range: 'last30Days', startDate: '', endDate: '' }))
            }
            type="button"
          >
            Last 30 days
          </button>
          <button
            className={filters.range === 'custom' ? 'filter-chip filter-chip--active' : 'filter-chip'}
            onClick={() => setFilters((current) => ({ ...current, range: 'custom' }))}
            type="button"
          >
            Custom range
          </button>
        </div>

        <div className="report-filter-grid">
          {filters.range === 'custom' ? (
            <>
              <label className="field">
                <span>Start date</span>
                <input
                  className="field__input"
                  onChange={(event) =>
                    setFilters((current) => ({ ...current, startDate: event.target.value }))
                  }
                  type="date"
                  value={filters.startDate}
                />
              </label>
              <label className="field">
                <span>End date</span>
                <input
                  className="field__input"
                  onChange={(event) =>
                    setFilters((current) => ({ ...current, endDate: event.target.value }))
                  }
                  type="date"
                  value={filters.endDate}
                />
              </label>
            </>
          ) : null}

          <label className="field">
            <span>Owner</span>
            <select
              className="field__select"
              onChange={(event) =>
                setFilters((current) => ({ ...current, ownerId: event.target.value }))
              }
              value={filters.ownerId}
            >
              <option value="">All owners</option>
              {owners.map((owner) => (
                <option key={owner.id} value={owner.id}>
                  {owner.fullName}
                </option>
              ))}
            </select>
          </label>

          <label className="field">
            <span>Priority</span>
            <select
              className="field__select"
              onChange={(event) =>
                setFilters((current) => ({ ...current, priority: event.target.value }))
              }
              value={filters.priority}
            >
              <option value="">All priorities</option>
              {priorityOptions.map((priority) => (
                <option key={priority} value={priority}>
                  {priority}
                </option>
              ))}
            </select>
          </label>

          <label className="field">
            <span>Status</span>
            <select
              className="field__select"
              onChange={(event) =>
                setFilters((current) => ({ ...current, status: event.target.value }))
              }
              value={filters.status}
            >
              <option value="">All statuses</option>
              {statusOptions.map((status) => (
                <option key={status} value={status}>
                  {status}
                </option>
              ))}
            </select>
          </label>

          <label className="field">
            <span>Meeting</span>
            <select
              className="field__select"
              onChange={(event) =>
                setFilters((current) => ({ ...current, meetingId: event.target.value }))
              }
              value={filters.meetingId}
            >
              <option value="">All meetings</option>
              {meetings.map((meeting) => (
                <option key={meeting.id} value={meeting.id}>
                  {meeting.title}
                </option>
              ))}
            </select>
          </label>
        </div>
      </article>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="stats-grid stats-grid--accountability">
        {summaryCards.map((card) => (
          <article key={card.label} className={`stat-card stat-card--${card.tone}`}>
            <span>{card.label}</span>
            <strong>{isLoading ? '...' : card.value}</strong>
          </article>
        ))}
      </div>

      <ReportSection
        exportingType={exportingType}
        isLoading={ownersReport.isLoading}
        onExport={handleExport}
        title="Decisions by owner"
        type="owners"
      >
        {ownersReport.data.length === 0 ? (
          <EmptyReportState message="No owner data matches the selected filters." />
        ) : (
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Owner</th>
                  <th>Assigned</th>
                  <th>Open</th>
                  <th>In Progress</th>
                  <th>Blocked</th>
                  <th>Overdue</th>
                  <th>Completed</th>
                  <th>Completion Rate</th>
                </tr>
              </thead>
              <tbody>
                {ownersReport.data.map((row) => (
                  <tr key={row.ownerId}>
                    <td>{row.ownerName}</td>
                    <td>{row.decisionsAssigned}</td>
                    <td>{row.openCount}</td>
                    <td>{row.inProgressCount}</td>
                    <td>{row.blockedCount}</td>
                    <td>{row.overdueCount}</td>
                    <td>{row.completedCount}</td>
                    <td>{row.completionRate}%</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </ReportSection>

      <ReportSection
        exportingType={exportingType}
        isLoading={overdueReport.isLoading}
        onExport={handleExport}
        title="Overdue decisions"
        type="overdue"
      >
        <DecisionReportTable rows={overdueReport.data} emptyMessage="No overdue decisions match the selected filters." />
      </ReportSection>

      <ReportSection
        exportingType={exportingType}
        isLoading={performanceReport.isLoading}
        onExport={handleExport}
        title="Completion performance"
        type="performance"
      >
        {performanceReport.data.length === 0 ? (
          <EmptyReportState message="No completion performance data matches the selected filters." />
        ) : (
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Owner</th>
                  <th>Assigned</th>
                  <th>Completed</th>
                  <th>Overdue</th>
                  <th>Blocked</th>
                  <th>Completion Rate</th>
                </tr>
              </thead>
              <tbody>
                {performanceReport.data.map((row) => (
                  <tr key={row.ownerId}>
                    <td>{row.ownerName}</td>
                    <td>{row.decisionsAssigned}</td>
                    <td>{row.completedCount}</td>
                    <td>{row.overdueCount}</td>
                    <td>{row.blockedCount}</td>
                    <td>{row.completionRate}%</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </ReportSection>

      <ReportSection
        exportingType={exportingType}
        isLoading={meetingsReport.isLoading}
        onExport={handleExport}
        title="Most active meetings"
        type="meetings"
      >
        {meetingsReport.data.length === 0 ? (
          <EmptyReportState message="No meetings match the selected filters." />
        ) : (
          <div className="table-scroll">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Meeting</th>
                  <th>Organizer</th>
                  <th>Date</th>
                  <th>Participants</th>
                  <th>Decisions</th>
                  <th>Comments</th>
                  <th>History</th>
                  <th>Activity Score</th>
                </tr>
              </thead>
              <tbody>
                {meetingsReport.data.map((row) => (
                  <tr key={row.meetingId}>
                    <td>{row.meetingTitle}</td>
                    <td>{row.organizerName}</td>
                    <td>{formatDate(row.meetingDate)}</td>
                    <td>{row.participantCount}</td>
                    <td>{row.decisionCount}</td>
                    <td>{row.commentCount}</td>
                    <td>{row.historyCount}</td>
                    <td>{row.activityScore}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </ReportSection>

      <ReportSection
        exportingType={exportingType}
        isLoading={blockedReport.isLoading}
        onExport={handleExport}
        title="Blocked decisions report"
        type="blocked"
      >
        <DecisionReportTable rows={blockedReport.data} emptyMessage="No blocked decisions match the selected filters." />
      </ReportSection>
    </section>
  )
}

export default ReportsPage

function ReportSection({
  title,
  type,
  isLoading,
  exportingType,
  onExport,
  children,
}: {
  title: string
  type: string
  isLoading: boolean
  exportingType: string | null
  onExport: (type: string) => Promise<void>
  children: ReactNode
}) {
  return (
    <article className="table-card">
      <div className="section-heading section-heading--compact">
        <div>
          <span className="eyebrow">Advanced report</span>
          <h3>{title}</h3>
        </div>
        <button className="secondary-button" onClick={() => void onExport(type)} type="button">
          {exportingType === type ? 'Exporting...' : 'Export CSV'}
        </button>
      </div>

      {isLoading ? <div className="content-card">Loading report...</div> : children}
    </article>
  )
}

function DecisionReportTable({
  rows,
  emptyMessage,
}: {
  rows: DecisionReportRow[]
  emptyMessage: string
}) {
  if (rows.length === 0) {
    return <EmptyReportState message={emptyMessage} />
  }

  return (
    <div className="table-scroll">
      <table className="data-table">
        <thead>
          <tr>
            <th>Title</th>
            <th>Owner</th>
            <th>Meeting</th>
            <th>Priority</th>
            <th>Status</th>
            <th>Due Date</th>
            <th>Updated</th>
          </tr>
        </thead>
        <tbody>
          {rows.map((row) => (
            <tr key={row.id}>
              <td>{row.title}</td>
              <td>{row.ownerName}</td>
              <td>{row.meetingTitle}</td>
              <td>{row.priority}</td>
              <td>{row.status}</td>
              <td>{row.dueDate ? formatDate(row.dueDate) : 'Not set'}</td>
              <td>{formatDate(row.updatedAt)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

function EmptyReportState({ message }: { message: string }) {
  return <div className="content-card report-empty-state">{message}</div>
}

function formatDate(value: string) {
  return new Date(value).toLocaleDateString()
}

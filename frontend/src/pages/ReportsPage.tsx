import { useMemo, useState } from 'react'
import { reportsApi } from '../api/reportsApi'
import { useApiResource } from '../hooks/useApiResource'
import type {
  AccountabilitySummary,
  DashboardFilters,
  OwnerPerformance,
} from '../types/api'

const initialFilters: DashboardFilters = {
  range: 'thisMonth',
  startDate: '',
  endDate: '',
}

const emptySummary: AccountabilitySummary = {
  rangeLabel: 'This month',
  ownersWithAssignments: 0,
  decisionsAssigned: 0,
  overdueDecisions: 0,
  blockedDecisions: 0,
  averageCompletionRate: 0,
}

function ReportsPage() {
  const [filters, setFilters] = useState<DashboardFilters>(initialFilters)
  const query = useMemo(() => reportsApi.buildReportQuery(filters), [filters])
  const summary = useApiResource<AccountabilitySummary>(`/reports/accountability${query}`, emptySummary)
  const ownerPerformance = useApiResource<OwnerPerformance[]>(`/reports/owner-performance${query}`, [])

  const isLoading = summary.isLoading || ownerPerformance.isLoading
  const error = summary.error || ownerPerformance.error

  const topOwners = [...ownerPerformance.data]
    .sort((left, right) => right.decisionsAssigned - left.decisionsAssigned)
    .slice(0, 4)

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">Reports</span>
          <h3>Accountability performance</h3>
        </div>
        <p>Leadership view of ownership load, delays, blocked work, and completion discipline.</p>
      </div>

      <section className="dashboard-filter-bar">
        <div className="dashboard-filter-group">
          <button
            className={filters.range === 'all' ? 'filter-chip filter-chip--active' : 'filter-chip'}
            onClick={() => setFilters({ range: 'all', startDate: '', endDate: '' })}
            type="button"
          >
            All time
          </button>
          <button
            className={
              filters.range === 'thisMonth' ? 'filter-chip filter-chip--active' : 'filter-chip'
            }
            onClick={() => setFilters({ range: 'thisMonth', startDate: '', endDate: '' })}
            type="button"
          >
            This month
          </button>
          <button
            className={
              filters.range === 'last30Days' ? 'filter-chip filter-chip--active' : 'filter-chip'
            }
            onClick={() => setFilters({ range: 'last30Days', startDate: '', endDate: '' })}
            type="button"
          >
            Last 30 days
          </button>
          <button
            className={filters.range === 'custom' ? 'filter-chip filter-chip--active' : 'filter-chip'}
            onClick={() =>
              setFilters((current) => ({
                range: 'custom',
                startDate: current.startDate,
                endDate: current.endDate,
              }))
            }
            type="button"
          >
            Custom range
          </button>
        </div>

        {filters.range === 'custom' ? (
          <div className="dashboard-custom-range">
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
          </div>
        ) : null}
      </section>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="stats-grid stats-grid--accountability">
        <article className="stat-card stat-card--blue">
          <span>Owners With Assignments</span>
          <strong>{isLoading ? '...' : summary.data.ownersWithAssignments}</strong>
        </article>
        <article className="stat-card stat-card--slate">
          <span>Decisions Assigned</span>
          <strong>{isLoading ? '...' : summary.data.decisionsAssigned}</strong>
        </article>
        <article className="stat-card stat-card--amber">
          <span>Overdue By Owner</span>
          <strong>{isLoading ? '...' : summary.data.overdueDecisions}</strong>
        </article>
        <article className="stat-card stat-card--rose">
          <span>Blocked By Owner</span>
          <strong>{isLoading ? '...' : summary.data.blockedDecisions}</strong>
        </article>
        <article className="stat-card stat-card--green">
          <span>Avg Completion Rate</span>
          <strong>{isLoading ? '...' : `${summary.data.averageCompletionRate}%`}</strong>
        </article>
      </div>

      <div className="dashboard-grid">
        <article className="content-card dashboard-chart-card">
          <span className="eyebrow">Ownership load</span>
          <h3>Decisions per owner</h3>
          {isLoading ? (
            <p>Loading accountability metrics...</p>
          ) : topOwners.length === 0 ? (
            <p>No owner metrics found in this range.</p>
          ) : (
            <div className="chart-stack">
              {topOwners.map((owner) => (
                <OwnerMetricRow
                  key={owner.ownerId}
                  label={owner.ownerName}
                  value={owner.decisionsAssigned}
                  max={Math.max(...topOwners.map((item) => item.decisionsAssigned), 1)}
                  tone="blue"
                />
              ))}
            </div>
          )}
        </article>

        <article className="content-card dashboard-chart-card">
          <span className="eyebrow">Delivery discipline</span>
          <h3>Completion rate by owner</h3>
          {isLoading ? (
            <p>Loading accountability metrics...</p>
          ) : topOwners.length === 0 ? (
            <p>No completion metrics found in this range.</p>
          ) : (
            <div className="chart-stack">
              {topOwners.map((owner) => (
                <OwnerMetricRow
                  key={owner.ownerId}
                  label={owner.ownerName}
                  value={owner.completionRate}
                  max={100}
                  tone="green"
                  suffix="%"
                />
              ))}
            </div>
          )}
        </article>
      </div>

      <article className="table-card">
        <div className="section-heading section-heading--compact">
          <div>
            <span className="eyebrow">Owner performance</span>
            <h3>Accountability breakdown for {summary.data.rangeLabel}</h3>
          </div>
          <p>Compare assigned decisions, overdue items, blocked work, and completion rates by owner.</p>
        </div>

        {isLoading ? (
          <div className="content-card">Loading owner performance...</div>
        ) : ownerPerformance.data.length === 0 ? (
          <div className="content-card">No owner performance data is available for this range.</div>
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
                {ownerPerformance.data.map((owner) => (
                  <tr key={owner.ownerId}>
                    <td>
                      <div className="table-primary">
                        <strong>{owner.ownerName}</strong>
                        <span>{summary.data.rangeLabel}</span>
                      </div>
                    </td>
                    <td>{owner.decisionsAssigned}</td>
                    <td>{owner.openCount}</td>
                    <td>{owner.inProgressCount}</td>
                    <td>{owner.blockedCount}</td>
                    <td>{owner.overdueCount}</td>
                    <td>{owner.completedCount}</td>
                    <td>{owner.completionRate}%</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </article>
    </section>
  )
}

export default ReportsPage

function OwnerMetricRow({
  label,
  value,
  max,
  tone,
  suffix = '',
}: {
  label: string
  value: number
  max: number
  tone: 'blue' | 'green'
  suffix?: string
}) {
  return (
    <div className="chart-row">
      <div className="chart-row__label">
        <strong>{label}</strong>
        <span>{`${value}${suffix}`}</span>
      </div>
      <div className="chart-track">
        <div
          className={`chart-track__fill chart-track__fill--${tone}`}
          style={{ width: `${(value / Math.max(max, 1)) * 100}%` }}
        />
      </div>
    </div>
  )
}

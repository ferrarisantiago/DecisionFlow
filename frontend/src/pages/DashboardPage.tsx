import { Link } from 'react-router-dom'
import { useMemo, useState, type ReactNode } from 'react'
import { useApiResource } from '../hooks/useApiResource'
import type {
  CompletionTrendPoint,
  DashboardBlockedDecision,
  DashboardDeadline,
  DashboardFilters,
  DashboardRecentUpdate,
  DashboardSummary,
  ReportBreakdownItem,
} from '../types/api'
import { reportsApi } from '../api/reportsApi'

const emptySummary: DashboardSummary = {
  welcomeMessage: 'Live portfolio view',
  rangeLabel: 'This month',
  rangeStartUtc: null,
  rangeEndUtc: null,
  generatedAtUtc: '',
  openDecisions: 0,
  overdueDecisions: 0,
  blockedDecisions: 0,
  completedThisMonth: 0,
  meetingsThisMonth: 0,
  upcomingDeadlines: [],
  recentUpdates: [],
  blockedDecisionItems: [],
}

const initialFilters: DashboardFilters = {
  range: 'thisMonth',
  startDate: '',
  endDate: '',
}

function DashboardPage() {
  const [filters, setFilters] = useState<DashboardFilters>(initialFilters)
  const query = useMemo(() => reportsApi.buildReportQuery(filters), [filters])
  const summary = useApiResource<DashboardSummary>(`/reports/dashboard-summary${query}`, emptySummary)
  const statusChart = useApiResource<ReportBreakdownItem[]>(`/reports/decisions-by-status${query}`, [])
  const ownerChart = useApiResource<ReportBreakdownItem[]>(`/reports/decisions-by-owner${query}`, [])
  const priorityChart = useApiResource<ReportBreakdownItem[]>(`/reports/priority-distribution${query}`, [])
  const trendChart = useApiResource<CompletionTrendPoint[]>(`/reports/completion-trend${query}`, [])

  const isLoading =
    summary.isLoading ||
    statusChart.isLoading ||
    ownerChart.isLoading ||
    priorityChart.isLoading ||
    trendChart.isLoading

  const error =
    summary.error ||
    statusChart.error ||
    ownerChart.error ||
    priorityChart.error ||
    trendChart.error

  const kpis = [
    {
      label: 'Open Decisions',
      value: summary.data.openDecisions,
      tone: 'blue',
      helper: `${summary.data.rangeLabel} snapshot`,
    },
    {
      label: 'Overdue Decisions',
      value: summary.data.overdueDecisions,
      tone: 'amber',
      helper: 'Past due and still active',
    },
    {
      label: 'Blocked Decisions',
      value: summary.data.blockedDecisions,
      tone: 'rose',
      helper: 'Requires escalation or unblock',
    },
    {
      label: 'Completed This Month',
      value: summary.data.completedThisMonth,
      tone: 'green',
      helper: 'Closed inside selected range',
    },
    {
      label: 'Meetings This Month',
      value: summary.data.meetingsThisMonth,
      tone: 'slate',
      helper: 'Scheduled inside selected range',
    },
  ]

  return (
    <section className="page-stack dashboard-page">
      <div className="hero-panel hero-panel--dashboard">
        <div>
          <span className="eyebrow">Executive dashboard</span>
          <h3>{summary.data.welcomeMessage}</h3>
          <p>
            Monitor decision flow, delivery risk, ownership concentration, and completion momentum
            without leaving the workspace.
          </p>
        </div>

        <div className="hero-panel__meta dashboard-meta">
          <span className="hero-panel__label">Reporting window</span>
          <strong>{summary.data.rangeLabel}</strong>
          <span>
            {summary.data.generatedAtUtc
              ? `Updated ${formatDateTime(summary.data.generatedAtUtc)}`
              : 'Analytics will appear here once loaded'}
          </span>
        </div>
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

      <div className="stats-grid stats-grid--dashboard">
        {kpis.map((stat) => (
          <article key={stat.label} className={`stat-card stat-card--${stat.tone}`}>
            <span>{stat.label}</span>
            <strong>{isLoading ? '...' : stat.value}</strong>
            <small>{stat.helper}</small>
          </article>
        ))}
      </div>

      <div className="dashboard-grid">
        <ChartCard title="Decisions by status" eyebrow="Workflow mix">
          <HorizontalBarChart data={statusChart.data} tone="blue" />
        </ChartCard>

        <ChartCard title="Decisions by owner" eyebrow="Ownership spread">
          <HorizontalBarChart data={ownerChart.data} tone="green" />
        </ChartCard>

        <ChartCard title="Decisions by priority" eyebrow="Risk distribution">
          <ColumnChart data={priorityChart.data} />
        </ChartCard>

        <ChartCard title="Completion trend over time" eyebrow="Delivery momentum">
          <TrendChart data={trendChart.data} />
        </ChartCard>
      </div>

      <div className="dashboard-widgets">
        <WidgetCard title="Upcoming deadlines" eyebrow="Next due items">
          <DeadlineList items={summary.data.upcomingDeadlines} />
        </WidgetCard>

        <WidgetCard title="Recent updates" eyebrow="Latest activity">
          <RecentUpdatesList items={summary.data.recentUpdates} />
        </WidgetCard>

        <WidgetCard title="Blocked decisions" eyebrow="Needs attention">
          <BlockedDecisionList items={summary.data.blockedDecisionItems} />
        </WidgetCard>
      </div>
    </section>
  )
}

export default DashboardPage

function ChartCard({
  title,
  eyebrow,
  children,
}: {
  title: string
  eyebrow: string
  children: ReactNode
}) {
  return (
    <article className="content-card dashboard-chart-card">
      <span className="eyebrow">{eyebrow}</span>
      <h3>{title}</h3>
      {children}
    </article>
  )
}

function WidgetCard({
  title,
  eyebrow,
  children,
}: {
  title: string
  eyebrow: string
  children: ReactNode
}) {
  return (
    <article className="content-card dashboard-widget-card">
      <span className="eyebrow">{eyebrow}</span>
      <h3>{title}</h3>
      {children}
    </article>
  )
}

function HorizontalBarChart({
  data,
  tone,
}: {
  data: ReportBreakdownItem[]
  tone: 'blue' | 'green'
}) {
  const maxValue = Math.max(...data.map((item) => item.value), 1)

  return (
    <div className="chart-stack">
      {data.map((item) => (
        <div key={item.label} className="chart-row">
          <div className="chart-row__label">
            <strong>{item.label}</strong>
            <span>{item.value}</span>
          </div>
          <div className="chart-track">
            <div
              className={`chart-track__fill chart-track__fill--${tone}`}
              style={{ width: `${(item.value / maxValue) * 100}%` }}
            />
          </div>
        </div>
      ))}
    </div>
  )
}

function ColumnChart({ data }: { data: ReportBreakdownItem[] }) {
  const maxValue = Math.max(...data.map((item) => item.value), 1)

  return (
    <div className="column-chart">
      {data.map((item) => (
        <div key={item.label} className="column-chart__item">
          <span className="column-chart__value">{item.value}</span>
          <div className="column-chart__track">
            <div
              className="column-chart__fill"
              style={{ height: `${(item.value / maxValue) * 100}%` }}
            />
          </div>
          <strong>{item.label}</strong>
        </div>
      ))}
    </div>
  )
}

function TrendChart({ data }: { data: CompletionTrendPoint[] }) {
  if (data.length === 0) {
    return <p className="empty-state-copy">No completed decisions in the selected range.</p>
  }

  const width = 100
  const height = 44
  const padding = 6
  const maxValue = Math.max(...data.map((point) => point.completedCount), 1)
  const step = data.length === 1 ? 0 : (width - padding * 2) / (data.length - 1)

  const points = data
    .map((point, index) => {
      const x = padding + step * index
      const y =
        height - padding - ((point.completedCount / maxValue) * (height - padding * 2) || 0)
      return `${x},${y}`
    })
    .join(' ')

  return (
    <div className="trend-chart">
      <svg className="trend-chart__graphic" viewBox={`0 0 ${width} ${height}`} preserveAspectRatio="none">
        <polyline
          className="trend-chart__line"
          fill="none"
          points={points}
          strokeLinecap="round"
          strokeLinejoin="round"
        />
        {data.map((point, index) => {
          const x = padding + step * index
          const y =
            height - padding - ((point.completedCount / maxValue) * (height - padding * 2) || 0)
          return <circle key={point.periodStartUtc} className="trend-chart__dot" cx={x} cy={y} r="1.4" />
        })}
      </svg>

      <div className="trend-chart__axis">
        {data.map((point) => (
          <span key={point.periodStartUtc}>{point.label}</span>
        ))}
      </div>
    </div>
  )
}

function DeadlineList({ items }: { items: DashboardDeadline[] }) {
  if (items.length === 0) {
    return <p className="empty-state-copy">No upcoming deadlines in the selected range.</p>
  }

  return (
    <div className="widget-list">
      {items.map((item) => (
        <Link key={item.id} className="widget-list__item" to={`/decisions/${item.id}`}>
          <div>
            <strong>{item.title}</strong>
            <span>
              {item.ownerName} | {item.meetingTitle}
            </span>
          </div>
          <div className="widget-list__meta">
            <span className={`status-pill status-pill--${item.status.toLowerCase()}`}>{item.status}</span>
            <time>{formatDateTime(item.dueDate)}</time>
          </div>
        </Link>
      ))}
    </div>
  )
}

function RecentUpdatesList({ items }: { items: DashboardRecentUpdate[] }) {
  if (items.length === 0) {
    return <p className="empty-state-copy">No recent comments or change history in this range.</p>
  }

  return (
    <div className="widget-list">
      {items.map((item) => (
        <Link key={item.id} className="widget-list__item widget-list__item--activity" to={`/decisions/${item.decisionId}`}>
          <div>
            <span className="widget-badge">{item.type}</span>
            <strong>{item.decisionTitle}</strong>
            <span>
              {item.actorName} | {item.meetingTitle}
            </span>
          </div>
          <div className="widget-list__meta widget-list__meta--stacked">
            <span>{item.summary}</span>
            <time>{formatDateTime(item.timestamp)}</time>
          </div>
        </Link>
      ))}
    </div>
  )
}

function BlockedDecisionList({ items }: { items: DashboardBlockedDecision[] }) {
  if (items.length === 0) {
    return <p className="empty-state-copy">No blocked decisions in the selected range.</p>
  }

  return (
    <div className="widget-list">
      {items.map((item) => (
        <Link key={item.id} className="widget-list__item" to={`/decisions/${item.id}`}>
          <div>
            <strong>{item.title}</strong>
            <span>
              {item.ownerName} | {item.meetingTitle}
            </span>
          </div>
          <div className="widget-list__meta">
            <span className="status-pill status-pill--blocked">{item.priority}</span>
            <time>{formatDateTime(item.updatedAt)}</time>
          </div>
        </Link>
      ))}
    </div>
  )
}

function formatDateTime(value: string) {
  return new Date(value).toLocaleString()
}

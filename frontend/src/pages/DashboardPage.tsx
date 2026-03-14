import { useApiResource } from '../hooks/useApiResource'
import type { DashboardSummary } from '../types/api'

const emptySummary: DashboardSummary = {
  welcomeMessage: 'Welcome back',
  totalMeetings: 0,
  openDecisions: 0,
  pendingTasks: 0,
  nextMeetingTitle: 'No upcoming meetings',
  nextMeetingUtc: null,
}

function DashboardPage() {
  const { data, isLoading, error } = useApiResource('/dashboard/summary', emptySummary)
  const stats = [
    { label: 'Meetings', value: data.totalMeetings, tone: 'blue' },
    { label: 'Open Decisions', value: data.openDecisions, tone: 'amber' },
    { label: 'Pending Tasks', value: data.pendingTasks, tone: 'green' },
  ]

  return (
    <section className="page-stack">
      <div className="hero-panel">
        <div>
          <span className="eyebrow">Operational snapshot</span>
          <h3>{data.welcomeMessage}</h3>
          <p>
            DecisionFlow keeps meetings, approvals, and accountability visible
            across leadership and delivery teams.
          </p>
        </div>

        <div className="hero-panel__meta">
          <span className="hero-panel__label">Next meeting</span>
          <strong>{data.nextMeetingTitle}</strong>
          <span>
            {data.nextMeetingUtc
              ? new Date(data.nextMeetingUtc).toLocaleString()
              : 'Nothing scheduled yet'}
          </span>
        </div>
      </div>

      <div className="stats-grid">
        {stats.map((stat) => (
          <article key={stat.label} className={`stat-card stat-card--${stat.tone}`}>
            <span>{stat.label}</span>
            <strong>{isLoading ? '...' : stat.value}</strong>
          </article>
        ))}
      </div>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="content-grid">
        <article className="content-card">
          <span className="eyebrow">Phase 1 modules</span>
          <h3>Foundation delivered</h3>
          <ul className="simple-list">
            <li>JWT login and session restore</li>
            <li>Protected navigation with role-aware access</li>
            <li>Seeded meetings, decisions, and tasks for demo flows</li>
          </ul>
        </article>

        <article className="content-card">
          <span className="eyebrow">Next build steps</span>
          <h3>Recommended Phase 2 focus</h3>
          <ul className="simple-list">
            <li>Create and edit meetings with agenda owners</li>
            <li>Add decision lifecycle workflows and approvals</li>
            <li>Expand reporting, exports, and audit history</li>
          </ul>
        </article>
      </div>
    </section>
  )
}

export default DashboardPage

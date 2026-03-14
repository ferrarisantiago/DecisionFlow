import { Link } from 'react-router-dom'
import { useMemo } from 'react'
import { useApiResource } from '../hooks/useApiResource'
import { useAuth } from '../context/AuthContext'
import type { DecisionSummary } from '../types/api'

const taskSections = [
  { key: 'Open', title: 'Open', description: 'New decisions that need active follow-through.' },
  {
    key: 'InProgress',
    title: 'In Progress',
    description: 'Decisions currently being advanced with stakeholders.',
  },
  { key: 'Blocked', title: 'Blocked', description: 'Items waiting on an unblock or escalation.' },
  { key: 'Overdue', title: 'Overdue', description: 'Past due decisions that still need action.' },
  { key: 'Completed', title: 'Completed', description: 'Closed decisions you have already delivered.' },
] as const

function MyTasksPage() {
  const { user } = useAuth()
  const { data, isLoading, error } = useApiResource<DecisionSummary[]>('/decisions/my', [])

  const groupedDecisions = useMemo(() => {
    return taskSections.map((section) => ({
      ...section,
      items: data.filter((decision) => decision.status === section.key),
    }))
  }, [data])

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">My Tasks</span>
          <h3>{user?.fullName ? `${user.fullName}'s decision queue` : 'Decision accountability view'}</h3>
        </div>
        <p>Only decisions assigned to the currently logged-in user appear here.</p>
      </div>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="stats-grid stats-grid--tasks">
        {taskSections.map((section) => {
          const count = groupedDecisions.find((item) => item.key === section.key)?.items.length ?? 0
          return (
            <article key={section.key} className="stat-card stat-card--blue">
              <span>{section.title}</span>
              <strong>{isLoading ? '...' : count}</strong>
            </article>
          )
        })}
      </div>

      <div className="my-tasks-sections">
        {groupedDecisions.map((section) => (
          <article key={section.key} className="content-card">
            <div className="section-heading section-heading--compact">
              <div>
                <span className="eyebrow">{section.title}</span>
                <h3>{section.items.length} assigned decisions</h3>
              </div>
              <p>{section.description}</p>
            </div>

            {isLoading ? (
              <p>Loading your assigned decisions...</p>
            ) : section.items.length === 0 ? (
              <p>No decisions in this section.</p>
            ) : (
              <div className="task-decision-list">
                {section.items.map((decision) => (
                  <article key={decision.id} className="task-decision-card">
                    <div className="task-decision-card__header">
                      <div>
                        <strong>{decision.title}</strong>
                        <span>{decision.meetingTitle}</span>
                      </div>
                      <span className={`status-pill status-pill--${decision.status.toLowerCase()}`}>
                        {decision.status}
                      </span>
                    </div>

                    <dl className="detail-list detail-list--compact">
                      <div>
                        <dt>Due date</dt>
                        <dd>{decision.dueDate ? formatDate(decision.dueDate) : 'Not set'}</dd>
                      </div>
                      <div>
                        <dt>Priority</dt>
                        <dd>{decision.priority}</dd>
                      </div>
                      <div>
                        <dt>Impact</dt>
                        <dd>{decision.impactLevel}</dd>
                      </div>
                      <div>
                        <dt>Owner</dt>
                        <dd>{decision.ownerName}</dd>
                      </div>
                    </dl>

                    <div className="button-row">
                      <Link className="table-link" to={`/decisions/${decision.id}`}>
                        View details
                      </Link>
                      <Link className="table-link" to={`/meetings/${decision.meetingId}`}>
                        Open meeting
                      </Link>
                    </div>
                  </article>
                ))}
              </div>
            )}
          </article>
        ))}
      </div>
    </section>
  )
}

export default MyTasksPage

function formatDate(value: string) {
  return new Date(value).toLocaleDateString()
}

import { useApiResource } from '../hooks/useApiResource'
import type { TaskSummary } from '../types/api'

function MyTasksPage() {
  const { data, isLoading, error } = useApiResource<TaskSummary[]>('/tasks/mine', [])

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">My Tasks</span>
          <h3>Assigned follow-up actions</h3>
        </div>
        <p>Each seeded role receives a focused task view after sign-in.</p>
      </div>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="cards-grid">
        {isLoading ? (
          <article className="content-card">Loading tasks...</article>
        ) : data.length === 0 ? (
          <article className="content-card">No tasks are assigned to you yet.</article>
        ) : (
          data.map((task) => (
            <article key={task.id} className="content-card">
              <div className="content-card__row">
                <span className="eyebrow">Task</span>
                <span className="status-pill">{task.status}</span>
              </div>
              <h3>{task.title}</h3>
              <p>{task.decisionSummary}</p>
              <dl className="detail-list">
                <div>
                  <dt>Assigned to</dt>
                  <dd>{task.assignedToName}</dd>
                </div>
                <div>
                  <dt>Due</dt>
                  <dd>
                    {task.dueDateUtc
                      ? new Date(task.dueDateUtc).toLocaleDateString()
                      : 'Not set'}
                  </dd>
                </div>
              </dl>
            </article>
          ))
        )}
      </div>
    </section>
  )
}

export default MyTasksPage

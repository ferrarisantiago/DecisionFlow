import { useApiResource } from '../hooks/useApiResource'
import type { DecisionSummary } from '../types/api'

function DecisionsPage() {
  const { data, isLoading, error } = useApiResource<DecisionSummary[]>('/decisions', [])

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">Decisions</span>
          <h3>Decision register</h3>
        </div>
        <p>Owners, due dates, and status are surfaced from the API seed set.</p>
      </div>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="cards-grid">
        {isLoading ? (
          <article className="content-card">Loading decisions...</article>
        ) : data.length === 0 ? (
          <article className="content-card">No decisions are available yet.</article>
        ) : (
          data.map((decision) => (
            <article key={decision.id} className="content-card">
              <div className="content-card__row">
                <span className="eyebrow">Decision</span>
                <span className="status-pill">{decision.status}</span>
              </div>
              <h3>{decision.summary}</h3>
              <p>{decision.meetingTitle}</p>
              <dl className="detail-list">
                <div>
                  <dt>Owner</dt>
                  <dd>{decision.ownerName}</dd>
                </div>
                <div>
                  <dt>Due</dt>
                  <dd>
                    {decision.dueDateUtc
                      ? new Date(decision.dueDateUtc).toLocaleDateString()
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

export default DecisionsPage

import { Link, useNavigate, useParams } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import { useApiResource } from '../hooks/useApiResource'
import type { DecisionDetail } from '../types/api'

const emptyDecision: DecisionDetail = {
  id: '',
  meetingId: '',
  meetingTitle: '',
  title: '',
  description: '',
  ownerId: '',
  ownerName: '',
  priority: '',
  status: '',
  workflowStatus: '',
  dueDate: null,
  impactLevel: '',
  createdAt: '',
  updatedAt: '',
}

function DecisionDetailsPage() {
  const navigate = useNavigate()
  const { decisionId } = useParams()
  const { user } = useAuth()
  const { data, isLoading, error } = useApiResource<DecisionDetail>(
    `/decisions/${decisionId}`,
    emptyDecision,
  )

  const canEdit =
    user &&
    (['Admin', 'Manager'].includes(user.role) ||
      (user.role === 'Contributor' && user.id === data.ownerId))

  if (isLoading) {
    return (
      <section className="page-stack">
        <article className="content-card">Loading decision details...</article>
      </section>
    )
  }

  if (error) {
    return (
      <section className="page-stack">
        <div className="error-banner">{error}</div>
      </section>
    )
  }

  return (
    <section className="page-stack">
      <div className="section-heading section-heading--actions">
        <div>
          <span className="eyebrow">Decision details</span>
          <h3>{data.title}</h3>
          <p>{data.description || 'No additional description has been recorded yet.'}</p>
        </div>

        <div className="button-row">
          <Link className="secondary-button primary-button--linkless" to="/decisions">
            Back to decisions
          </Link>
          {canEdit ? (
            <button
              className="primary-button"
              onClick={() => navigate(`/decisions/${data.id}/edit`)}
              type="button"
            >
              Edit decision
            </button>
          ) : null}
        </div>
      </div>

      <div className="content-grid content-grid--meeting">
        <article className="content-card">
          <span className="eyebrow">Decision status</span>
          <h3>{data.status}</h3>
          <dl className="detail-list">
            <div>
              <dt>Priority</dt>
              <dd>{data.priority}</dd>
            </div>
            <div>
              <dt>Impact level</dt>
              <dd>{data.impactLevel}</dd>
            </div>
            <div>
              <dt>Owner</dt>
              <dd>{data.ownerName}</dd>
            </div>
            <div>
              <dt>Due date</dt>
              <dd>{data.dueDate ? formatDateTime(data.dueDate) : 'Not set'}</dd>
            </div>
          </dl>
        </article>

        <article className="content-card">
          <span className="eyebrow">Linked meeting</span>
          <h3>{data.meetingTitle}</h3>
          <p>This decision is attached to a specific meeting and tracked from there as well.</p>
          <dl className="detail-list">
            <div>
              <dt>Created</dt>
              <dd>{formatDateTime(data.createdAt)}</dd>
            </div>
            <div>
              <dt>Updated</dt>
              <dd>{formatDateTime(data.updatedAt)}</dd>
            </div>
          </dl>
          <div className="form-actions">
            <Link
              className="secondary-button primary-button--linkless"
              to={`/meetings/${data.meetingId}`}
            >
              Open meeting
            </Link>
          </div>
        </article>
      </div>
    </section>
  )
}

export default DecisionDetailsPage

function formatDateTime(value: string) {
  return new Date(value).toLocaleString()
}

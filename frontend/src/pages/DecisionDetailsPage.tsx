import { useMemo, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { decisionsApi } from '../api/decisionsApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import { useApiResource } from '../hooks/useApiResource'
import type { DecisionComment, DecisionDetail, DecisionHistoryEntry } from '../types/api'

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
  const { run } = useAuthorizedRequest()
  const {
    data: decision,
    isLoading: isDecisionLoading,
    error: decisionError,
  } = useApiResource<DecisionDetail>(`/decisions/${decisionId}`, emptyDecision)
  const {
    data: comments,
    setData: setComments,
    isLoading: areCommentsLoading,
    error: commentsError,
    refresh: refreshComments,
  } = useApiResource<DecisionComment[]>(`/decisions/${decisionId}/comments`, [])
  const {
    data: history,
    isLoading: isHistoryLoading,
    error: historyError,
    refresh: refreshHistory,
  } = useApiResource<DecisionHistoryEntry[]>(`/decisions/${decisionId}/history`, [])
  const [commentDraft, setCommentDraft] = useState('')
  const [commentError, setCommentError] = useState<string | null>(null)
  const [isSubmittingComment, setIsSubmittingComment] = useState(false)

  const canEdit =
    user &&
    (['Admin', 'Manager'].includes(user.role) ||
      (user.role === 'Contributor' && user.id === decision.ownerId))

  const canComment = user && ['Admin', 'Manager', 'Contributor'].includes(user.role)

  const recentActivity = useMemo(() => {
    const commentEvents = comments.map((comment) => ({
      id: `comment-${comment.id}`,
      kind: 'comment' as const,
      title: `${comment.userName} added a comment`,
      description: comment.comment,
      timestamp: comment.createdAt,
    }))

    const historyEvents = history.map((entry) => ({
      id: `history-${entry.id}`,
      kind: 'history' as const,
      title: `${entry.changedByName || 'User'} changed ${entry.fieldChanged}`,
      description: `${formatHistoryValue(entry.oldValue)} -> ${formatHistoryValue(entry.newValue)}`,
      timestamp: entry.changedAt,
    }))

    return [...commentEvents, ...historyEvents]
      .sort((left, right) => Date.parse(right.timestamp) - Date.parse(left.timestamp))
      .slice(0, 6)
  }, [comments, history])

  async function handleSubmitComment(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    if (!decisionId || !commentDraft.trim()) {
      setCommentError('Comment is required.')
      return
    }

    setIsSubmittingComment(true)
    setCommentError(null)

    try {
      const newComment = await run((token) =>
        decisionsApi.addComment(decisionId, { comment: commentDraft.trim() }, token),
      )

      setComments((currentComments) => [newComment, ...currentComments])
      setCommentDraft('')
      refreshHistory()
    } catch (requestError) {
      setCommentError(
        requestError instanceof Error ? requestError.message : 'Unable to add the comment.',
      )
    } finally {
      setIsSubmittingComment(false)
    }
  }

  if (isDecisionLoading) {
    return (
      <section className="page-stack">
        <article className="content-card">Loading decision details...</article>
      </section>
    )
  }

  if (decisionError) {
    return (
      <section className="page-stack">
        <div className="error-banner">{decisionError}</div>
      </section>
    )
  }

  return (
    <section className="page-stack">
      <div className="section-heading section-heading--actions">
        <div>
          <span className="eyebrow">Decision details</span>
          <h3>{decision.title}</h3>
          <p>{decision.description || 'No additional description has been recorded yet.'}</p>
        </div>

        <div className="button-row">
          <Link className="secondary-button primary-button--linkless" to="/decisions">
            Back to decisions
          </Link>
          {canEdit ? (
            <button
              className="primary-button"
              onClick={() => navigate(`/decisions/${decision.id}/edit`)}
              type="button"
            >
              Edit decision
            </button>
          ) : null}
        </div>
      </div>

      <div className="content-grid content-grid--decision-detail">
        <article className="content-card">
          <span className="eyebrow">Decision status</span>
          <h3>{decision.status}</h3>
          <dl className="detail-list">
            <div>
              <dt>Priority</dt>
              <dd>{decision.priority}</dd>
            </div>
            <div>
              <dt>Impact level</dt>
              <dd>{decision.impactLevel}</dd>
            </div>
            <div>
              <dt>Owner</dt>
              <dd>{decision.ownerName}</dd>
            </div>
            <div>
              <dt>Due date</dt>
              <dd>{decision.dueDate ? formatDateTime(decision.dueDate) : 'Not set'}</dd>
            </div>
          </dl>
        </article>

        <article className="content-card">
          <span className="eyebrow">Recent activity</span>
          <h3>Latest updates</h3>
          <div className="activity-list">
            {recentActivity.length === 0 ? (
              <p>No activity has been recorded yet.</p>
            ) : (
              recentActivity.map((activity) => (
                <div key={activity.id} className={`activity-card activity-card--${activity.kind}`}>
                  <strong>{activity.title}</strong>
                  <span>{activity.description}</span>
                  <time>{formatDateTime(activity.timestamp)}</time>
                </div>
              ))
            )}
          </div>
        </article>
      </div>

      <div className="content-grid content-grid--decision-detail">
        <article className="content-card">
          <span className="eyebrow">Comments</span>
          <h3>Discussion</h3>

          {canComment ? (
            <form className="comment-form" onSubmit={handleSubmitComment}>
              <label className="field field--full">
                <span>Add comment</span>
                <textarea
                  className="field__textarea"
                  onChange={(event) => setCommentDraft(event.target.value)}
                  placeholder="Share an update, risk, or decision note."
                  rows={4}
                  value={commentDraft}
                />
              </label>

              {commentError ? <div className="error-banner">{commentError}</div> : null}

              <div className="form-actions">
                <button className="primary-button" disabled={isSubmittingComment} type="submit">
                  {isSubmittingComment ? 'Posting...' : 'Add comment'}
                </button>
              </div>
            </form>
          ) : null}

          {commentsError ? <div className="error-banner">{commentsError}</div> : null}

          <div className="comment-list">
            {areCommentsLoading ? (
              <p>Loading comments...</p>
            ) : comments.length === 0 ? (
              <p>No comments have been added yet.</p>
            ) : (
              comments.map((comment) => (
                <article key={comment.id} className="comment-card">
                  <div className="comment-card__header">
                    <strong>{comment.userName}</strong>
                    <span>{comment.userEmail}</span>
                    <time>{formatDateTime(comment.createdAt)}</time>
                  </div>
                  <p>{comment.comment}</p>
                </article>
              ))
            )}
          </div>
        </article>

        <article className="content-card">
          <span className="eyebrow">Audit trail</span>
          <h3>History timeline</h3>
          {historyError ? <div className="error-banner">{historyError}</div> : null}

          <div className="timeline">
            {isHistoryLoading ? (
              <p>Loading history...</p>
            ) : history.length === 0 ? (
              <p>No tracked field changes yet.</p>
            ) : (
              history.map((entry) => (
                <div key={entry.id} className="timeline-item">
                  <div className="timeline-item__dot" aria-hidden="true" />
                  <div className="timeline-item__content">
                    <strong>{entry.changedByName || 'User'}</strong>
                    <span>
                      changed {entry.fieldChanged} from {formatHistoryValue(entry.oldValue)} to{' '}
                      {formatHistoryValue(entry.newValue)}
                    </span>
                    <time>{formatDateTime(entry.changedAt)}</time>
                  </div>
                </div>
              ))
            )}
          </div>
        </article>
      </div>

      <article className="content-card">
        <span className="eyebrow">Linked meeting</span>
        <h3>{decision.meetingTitle}</h3>
        <p>This decision remains linked to its originating meeting for traceability.</p>
        <dl className="detail-list">
          <div>
            <dt>Created</dt>
            <dd>{formatDateTime(decision.createdAt)}</dd>
          </div>
          <div>
            <dt>Updated</dt>
            <dd>{formatDateTime(decision.updatedAt)}</dd>
          </div>
        </dl>
        <div className="form-actions">
          <Link
            className="secondary-button primary-button--linkless"
            to={`/meetings/${decision.meetingId}`}
          >
            Open meeting
          </Link>
          <button
            className="table-link table-link--button"
            onClick={() => {
              refreshComments()
              refreshHistory()
            }}
            type="button"
          >
            Refresh activity
          </button>
        </div>
      </article>
    </section>
  )
}

export default DecisionDetailsPage

function formatDateTime(value: string) {
  return new Date(value).toLocaleString()
}

function formatHistoryValue(value: string) {
  if (!value) {
    return 'not set'
  }

  const parsedValue = Date.parse(value)
  if (!Number.isNaN(parsedValue) && /^\d{4}-\d{2}-\d{2}T/.test(value)) {
    return formatDateTime(value)
  }

  return value
}

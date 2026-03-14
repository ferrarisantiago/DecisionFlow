import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { decisionsApi } from '../api/decisionsApi'
import { usersApi } from '../api/usersApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import type { DecisionFilters, DecisionSummary, UserLookup } from '../types/api'

const initialFilters: DecisionFilters = {
  status: '',
  priority: '',
  ownerId: '',
  overdueOnly: false,
  search: '',
}

const statusOptions = ['Draft', 'Open', 'InProgress', 'Blocked', 'Completed', 'Cancelled', 'Overdue']
const priorityOptions = ['Low', 'Medium', 'High', 'Critical']

function DecisionsPage() {
  const navigate = useNavigate()
  const { user } = useAuth()
  const { run } = useAuthorizedRequest()
  const [filters, setFilters] = useState<DecisionFilters>(initialFilters)
  const [decisions, setDecisions] = useState<DecisionSummary[]>([])
  const [owners, setOwners] = useState<UserLookup[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [deletingDecisionId, setDeletingDecisionId] = useState<string | null>(null)
  const canCreate = user ? user.role !== 'Viewer' : false
  const canDelete = user ? ['Admin', 'Manager'].includes(user.role) : false

  useEffect(() => {
    let isActive = true

    async function loadOwners() {
      try {
        const directory = await run((token) => usersApi.lookup(token))
        if (isActive) {
          setOwners(directory)
        }
      } catch (requestError) {
        if (isActive) {
          setError(
            requestError instanceof Error
              ? requestError.message
              : 'Unable to load decision owners.',
          )
        }
      }
    }

    void loadOwners()

    return () => {
      isActive = false
    }
  }, [run])

  useEffect(() => {
    let isActive = true

    setIsLoading(true)
    setError(null)

    run((token) => decisionsApi.list(filters, token))
      .then((result) => {
        if (isActive) {
          setDecisions(result)
        }
      })
      .catch((requestError) => {
        if (isActive) {
          setError(
            requestError instanceof Error
              ? requestError.message
              : 'Unable to load decisions right now.',
          )
        }
      })
      .finally(() => {
        if (isActive) {
          setIsLoading(false)
        }
      })

    return () => {
      isActive = false
    }
  }, [filters, run])

  async function handleDelete(decision: DecisionSummary) {
    const confirmed = window.confirm(`Delete "${decision.title}"?`)
    if (!confirmed) {
      return
    }

    setDeletingDecisionId(decision.id)
    setError(null)

    try {
      await run((token) => decisionsApi.remove(decision.id, token))
      setDecisions((currentDecisions) =>
        currentDecisions.filter((currentDecision) => currentDecision.id !== decision.id),
      )
    } catch (requestError) {
      setError(
        requestError instanceof Error ? requestError.message : 'Unable to delete the decision.',
      )
    } finally {
      setDeletingDecisionId(null)
    }
  }

  return (
    <section className="page-stack">
      <div className="section-heading section-heading--actions">
        <div>
          <span className="eyebrow">Decisions</span>
          <h3>Decision tracking workspace</h3>
          <p>
            Search, filter, and follow decision ownership across meetings,
            priorities, due dates, and operational status.
          </p>
        </div>

        {canCreate ? (
          <button
            className="primary-button"
            onClick={() => navigate('/decisions/new')}
            type="button"
          >
            Create decision
          </button>
        ) : null}
      </div>

      <article className="content-card form-card">
        <div className="form-grid form-grid--filters">
          <label className="field">
            <span>Search title</span>
            <input
              onChange={(event) =>
                setFilters((currentFilters) => ({
                  ...currentFilters,
                  search: event.target.value,
                }))
              }
              placeholder="Search by title"
              type="text"
              value={filters.search}
            />
          </label>

          <label className="field">
            <span>Status</span>
            <select
              className="field__select"
              onChange={(event) =>
                setFilters((currentFilters) => ({
                  ...currentFilters,
                  status: event.target.value,
                }))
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
            <span>Priority</span>
            <select
              className="field__select"
              onChange={(event) =>
                setFilters((currentFilters) => ({
                  ...currentFilters,
                  priority: event.target.value,
                }))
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
            <span>Owner</span>
            <select
              className="field__select"
              onChange={(event) =>
                setFilters((currentFilters) => ({
                  ...currentFilters,
                  ownerId: event.target.value,
                }))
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

          <label className="checkbox-field">
            <input
              checked={filters.overdueOnly}
              onChange={(event) =>
                setFilters((currentFilters) => ({
                  ...currentFilters,
                  overdueOnly: event.target.checked,
                }))
              }
              type="checkbox"
            />
            <span>Overdue only</span>
          </label>
        </div>
      </article>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="table-card">
        <table className="data-table">
          <thead>
            <tr>
              <th>Title</th>
              <th>Owner</th>
              <th>Priority</th>
              <th>Due date</th>
              <th>Status</th>
              <th>Meeting</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={7}>Loading decisions...</td>
              </tr>
            ) : decisions.length === 0 ? (
              <tr>
                <td colSpan={7}>No decisions matched the current filters.</td>
              </tr>
            ) : (
              decisions.map((decision) => {
                const canEdit =
                  user &&
                  (['Admin', 'Manager'].includes(user.role) ||
                    (user.role === 'Contributor' && user.id === decision.ownerId))

                return (
                  <tr key={decision.id}>
                    <td>
                      <div className="table-primary">
                        <strong>{decision.title}</strong>
                        <span>{decision.description || 'No description provided yet.'}</span>
                      </div>
                    </td>
                    <td>{decision.ownerName}</td>
                    <td>{decision.priority}</td>
                    <td>{decision.dueDate ? formatDate(decision.dueDate) : 'Not set'}</td>
                    <td>
                      <span className={`status-pill status-pill--${decision.status.toLowerCase()}`}>
                        {decision.status}
                      </span>
                    </td>
                    <td>{decision.meetingTitle}</td>
                    <td>
                      <div className="table-actions">
                        <Link className="table-link" to={`/decisions/${decision.id}`}>
                          View
                        </Link>
                        {canEdit ? (
                          <Link className="table-link" to={`/decisions/${decision.id}/edit`}>
                            Edit
                          </Link>
                        ) : null}
                        {canDelete ? (
                          <button
                            className="table-link table-link--button"
                            disabled={deletingDecisionId === decision.id}
                            onClick={() => void handleDelete(decision)}
                            type="button"
                          >
                            {deletingDecisionId === decision.id ? 'Deleting...' : 'Delete'}
                          </button>
                        ) : null}
                      </div>
                    </td>
                  </tr>
                )
              })
            )}
          </tbody>
        </table>
      </div>
    </section>
  )
}

export default DecisionsPage

function formatDate(value: string) {
  return new Date(value).toLocaleDateString()
}

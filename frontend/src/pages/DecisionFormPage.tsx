import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { decisionsApi } from '../api/decisionsApi'
import { meetingsApi } from '../api/meetingsApi'
import { usersApi } from '../api/usersApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import type {
  DecisionDetail,
  MeetingSummary,
  SaveDecisionRequest,
  UserLookup,
} from '../types/api'

const priorityOptions = ['Low', 'Medium', 'High', 'Critical']
const statusOptions = ['Draft', 'Open', 'InProgress', 'Blocked', 'Completed', 'Cancelled']
const impactOptions = ['Low', 'Medium', 'High']

interface DecisionFormState {
  meetingId: string
  title: string
  description: string
  ownerId: string
  priority: string
  status: string
  dueDate: string
  impactLevel: string
}

const initialFormState: DecisionFormState = {
  meetingId: '',
  title: '',
  description: '',
  ownerId: '',
  priority: 'Medium',
  status: 'Draft',
  dueDate: '',
  impactLevel: 'Medium',
}

function DecisionFormPage() {
  const navigate = useNavigate()
  const { decisionId } = useParams()
  const [searchParams] = useSearchParams()
  const { user } = useAuth()
  const { run } = useAuthorizedRequest()
  const isEditMode = Boolean(decisionId)
  const [formState, setFormState] = useState<DecisionFormState>(initialFormState)
  const [meetings, setMeetings] = useState<MeetingSummary[]>([])
  const [owners, setOwners] = useState<UserLookup[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let isActive = true

    async function loadPage() {
      setIsLoading(true)
      setError(null)

      try {
        const [meetingList, ownerList, existingDecision] = await Promise.all([
          run((token) => meetingsApi.list(token)),
          run((token) => usersApi.lookup(token)),
          isEditMode && decisionId
            ? run((token) => decisionsApi.getById(decisionId, token))
            : Promise.resolve<DecisionDetail | null>(null),
        ])

        if (!isActive) {
          return
        }

        setMeetings(meetingList)
        setOwners(ownerList)

        if (existingDecision) {
          setFormState({
            meetingId: existingDecision.meetingId,
            title: existingDecision.title,
            description: existingDecision.description,
            ownerId: existingDecision.ownerId,
            priority: existingDecision.priority,
            status: existingDecision.workflowStatus,
            dueDate: existingDecision.dueDate ? toInputDateTime(existingDecision.dueDate) : '',
            impactLevel: existingDecision.impactLevel,
          })
        } else {
          const requestedMeetingId = searchParams.get('meetingId') ?? ''
          const defaultMeetingId = meetingList.some((meeting) => meeting.id === requestedMeetingId)
            ? requestedMeetingId
            : meetingList[0]?.id ?? ''

          const defaultOwnerId =
            user?.role === 'Contributor'
              ? user.id
              : ownerList.find((owner) => owner.id === user?.id)?.id ?? ownerList[0]?.id ?? ''

          setFormState((currentState) => ({
            ...currentState,
            meetingId: currentState.meetingId || defaultMeetingId,
            ownerId: currentState.ownerId || defaultOwnerId,
          }))
        }
      } catch (requestError) {
        if (isActive) {
          setError(
            requestError instanceof Error
              ? requestError.message
              : 'Unable to load the decision form.',
          )
        }
      } finally {
        if (isActive) {
          setIsLoading(false)
        }
      }
    }

    void loadPage()

    return () => {
      isActive = false
    }
  }, [decisionId, isEditMode, run, searchParams, user?.id, user?.role])

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    if (!formState.meetingId) {
      setError('Decision must belong to a meeting.')
      return
    }

    if (!formState.title.trim()) {
      setError('Title is required.')
      return
    }

    if (!formState.ownerId) {
      setError('Owner is required.')
      return
    }

    setIsSaving(true)
    setError(null)

    const payload: SaveDecisionRequest = {
      meetingId: formState.meetingId,
      title: formState.title.trim(),
      description: formState.description.trim(),
      ownerId: formState.ownerId,
      priority: formState.priority,
      status: formState.status,
      dueDate: formState.dueDate ? new Date(formState.dueDate).toISOString() : null,
      impactLevel: formState.impactLevel,
    }

    try {
      const decision = isEditMode && decisionId
        ? await run((token) => decisionsApi.update(decisionId, payload, token))
        : await run((token) => decisionsApi.create(payload, token))

      navigate(`/decisions/${decision.id}`, { replace: true })
    } catch (requestError) {
      setError(
        requestError instanceof Error ? requestError.message : 'Unable to save the decision.',
      )
    } finally {
      setIsSaving(false)
    }
  }

  if (isLoading) {
    return (
      <section className="page-stack">
        <article className="content-card">Loading decision form...</article>
      </section>
    )
  }

  const ownerOptions =
    user?.role === 'Contributor' ? owners.filter((owner) => owner.id === user.id) : owners

  return (
    <section className="page-stack">
      <div className="section-heading section-heading--actions">
        <div>
          <span className="eyebrow">{isEditMode ? 'Edit decision' : 'Create decision'}</span>
          <h3>
            {isEditMode ? 'Update decision ownership and delivery status' : 'Record a new decision'}
          </h3>
          <p>
            Track the linked meeting, ownership, due date, impact, and status in
            a consistent decision record.
          </p>
        </div>

        <Link className="secondary-button primary-button--linkless" to="/decisions">
          Cancel
        </Link>
      </div>

      <article className="content-card form-card">
        <form className="meeting-form" onSubmit={handleSubmit}>
          <div className="form-grid">
            <label className="field">
              <span>Title</span>
              <input
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    title: event.target.value,
                  }))
                }
                placeholder="Approve customer pilot scope"
                type="text"
                value={formState.title}
              />
            </label>

            <label className="field">
              <span>Meeting</span>
              <select
                className="field__select"
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    meetingId: event.target.value,
                  }))
                }
                value={formState.meetingId}
              >
                <option value="">Select a meeting</option>
                {meetings.map((meeting) => (
                  <option key={meeting.id} value={meeting.id}>
                    {meeting.title}
                  </option>
                ))}
              </select>
            </label>

            <label className="field field--full">
              <span>Description</span>
              <textarea
                className="field__textarea"
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    description: event.target.value,
                  }))
                }
                rows={6}
                value={formState.description}
              />
            </label>

            <label className="field">
              <span>Owner</span>
              <select
                className="field__select"
                disabled={user?.role === 'Contributor'}
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    ownerId: event.target.value,
                  }))
                }
                value={formState.ownerId}
              >
                <option value="">Select an owner</option>
                {ownerOptions.map((owner) => (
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
                  setFormState((currentState) => ({
                    ...currentState,
                    priority: event.target.value,
                  }))
                }
                value={formState.priority}
              >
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
                  setFormState((currentState) => ({
                    ...currentState,
                    status: event.target.value,
                  }))
                }
                value={formState.status}
              >
                {statusOptions.map((status) => (
                  <option key={status} value={status}>
                    {status}
                  </option>
                ))}
              </select>
            </label>

            <label className="field">
              <span>Due date</span>
              <input
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    dueDate: event.target.value,
                  }))
                }
                type="datetime-local"
                value={formState.dueDate}
              />
            </label>

            <label className="field">
              <span>Impact level</span>
              <select
                className="field__select"
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    impactLevel: event.target.value,
                  }))
                }
                value={formState.impactLevel}
              >
                {impactOptions.map((impact) => (
                  <option key={impact} value={impact}>
                    {impact}
                  </option>
                ))}
              </select>
            </label>
          </div>

          {error ? <div className="error-banner">{error}</div> : null}

          <div className="form-actions">
            <button className="primary-button" disabled={isSaving} type="submit">
              {isSaving
                ? 'Saving...'
                : isEditMode
                  ? 'Save decision changes'
                  : 'Create decision'}
            </button>
          </div>
        </form>
      </article>
    </section>
  )
}

export default DecisionFormPage

function toInputDateTime(value: string) {
  const decisionDate = new Date(value)
  const timezoneOffset = decisionDate.getTimezoneOffset() * 60000
  return new Date(decisionDate.getTime() - timezoneOffset).toISOString().slice(0, 16)
}

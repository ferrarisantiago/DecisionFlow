import { useEffect, useMemo, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { meetingsApi } from '../api/meetingsApi'
import { usersApi } from '../api/usersApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import { useApiResource } from '../hooks/useApiResource'
import type { MeetingDetail, UserLookup } from '../types/api'

const emptyMeeting: MeetingDetail = {
  id: '',
  title: '',
  description: '',
  meetingDate: '',
  organizerId: '',
  organizerName: '',
  createdAt: '',
  updatedAt: '',
  decisionCount: 0,
  participants: [],
  decisions: [],
}

function MeetingDetailsPage() {
  const navigate = useNavigate()
  const { meetingId } = useParams()
  const { user } = useAuth()
  const { run } = useAuthorizedRequest()
  const canManage = user ? ['Admin', 'Manager'].includes(user.role) : false
  const canCreateDecision = user ? user.role !== 'Viewer' : false
  const { data, setData, isLoading, error } = useApiResource<MeetingDetail>(
    `/meetings/${meetingId}`,
    emptyMeeting,
  )
  const [directory, setDirectory] = useState<UserLookup[]>([])
  const [selectedUserIds, setSelectedUserIds] = useState<string[]>([])
  const [actionError, setActionError] = useState<string | null>(null)
  const [isUpdatingParticipants, setIsUpdatingParticipants] = useState(false)

  useEffect(() => {
    if (!canManage) {
      return
    }

    let isActive = true

    run((token) => usersApi.lookup(token))
      .then((users) => {
        if (isActive) {
          setDirectory(users)
        }
      })
      .catch((requestError) => {
        if (isActive) {
          setActionError(
            requestError instanceof Error
              ? requestError.message
              : 'Unable to load the user directory.',
          )
        }
      })

    return () => {
      isActive = false
    }
  }, [canManage, run])

  const availableParticipants = useMemo(
    () =>
      directory.filter(
        (directoryUser) =>
          !data.participants.some((participant) => participant.userId === directoryUser.id),
      ),
    [data.participants, directory],
  )

  async function handleAddParticipants() {
    if (!meetingId || selectedUserIds.length === 0) {
      return
    }

    setIsUpdatingParticipants(true)
    setActionError(null)

    try {
      const updatedMeeting = await run((token) =>
        meetingsApi.addParticipants(meetingId, { userIds: selectedUserIds }, token),
      )
      setData(updatedMeeting)
      setSelectedUserIds([])
    } catch (requestError) {
      setActionError(
        requestError instanceof Error
          ? requestError.message
          : 'Unable to add participants to the meeting.',
      )
    } finally {
      setIsUpdatingParticipants(false)
    }
  }

  async function handleRemoveParticipant(userId: string) {
    if (!meetingId) {
      return
    }

    setIsUpdatingParticipants(true)
    setActionError(null)

    try {
      const updatedMeeting = await run((token) =>
        meetingsApi.removeParticipant(meetingId, userId, token),
      )
      setData(updatedMeeting)
    } catch (requestError) {
      setActionError(
        requestError instanceof Error
          ? requestError.message
          : 'Unable to remove the participant from the meeting.',
      )
    } finally {
      setIsUpdatingParticipants(false)
    }
  }

  if (isLoading) {
    return (
      <section className="page-stack">
        <article className="content-card">Loading meeting details...</article>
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
          <span className="eyebrow">Meeting details</span>
          <h3>{data.title}</h3>
          <p>{data.description || 'No description has been added for this meeting yet.'}</p>
        </div>

        <div className="button-row">
          <Link className="secondary-button primary-button--linkless" to="/meetings">
            Back to meetings
          </Link>
          {canManage ? (
            <button
              className="primary-button"
              onClick={() => navigate(`/meetings/${data.id}/edit`)}
              type="button"
            >
              Edit meeting
            </button>
          ) : null}
        </div>
      </div>

      {actionError ? <div className="error-banner">{actionError}</div> : null}

      <div className="content-grid content-grid--meeting">
        <article className="content-card">
          <span className="eyebrow">Schedule</span>
          <h3>{formatDateTime(data.meetingDate)}</h3>
          <dl className="detail-list">
            <div>
              <dt>Organizer</dt>
              <dd>{data.organizerName}</dd>
            </div>
            <div>
              <dt>Decisions</dt>
              <dd>{data.decisionCount}</dd>
            </div>
            <div>
              <dt>Created</dt>
              <dd>{formatDateTime(data.createdAt)}</dd>
            </div>
            <div>
              <dt>Updated</dt>
              <dd>{formatDateTime(data.updatedAt)}</dd>
            </div>
          </dl>
        </article>

        <article className="content-card">
          <span className="eyebrow">Participants</span>
          <h3>{data.participants.length} assigned</h3>
          <div className="participant-list">
            {data.participants.length === 0 ? (
              <p>No participants have been assigned yet.</p>
            ) : (
              data.participants.map((participant) => (
                <div key={participant.id} className="participant-card">
                  <div>
                    <strong>{participant.fullName}</strong>
                    <span>
                      {participant.email} | {participant.role}
                    </span>
                  </div>

                  {canManage ? (
                    <button
                      className="table-link table-link--button"
                      disabled={isUpdatingParticipants}
                      onClick={() => void handleRemoveParticipant(participant.userId)}
                      type="button"
                    >
                      Remove
                    </button>
                  ) : null}
                </div>
              ))
            )}
          </div>
        </article>
      </div>

      {canManage ? (
        <article className="content-card">
          <div className="section-heading section-heading--compact">
            <div>
              <span className="eyebrow">Participant assignment</span>
              <h3>Add people to this meeting</h3>
            </div>
          </div>

          <div className="form-grid">
            <label className="field">
              <span>Select one or more users</span>
              <select
                className="field__select field__select--multi"
                multiple
                onChange={(event) =>
                  setSelectedUserIds(
                    Array.from(event.target.selectedOptions, (option) => option.value),
                  )
                }
                value={selectedUserIds}
              >
                {availableParticipants.map((directoryUser) => (
                  <option key={directoryUser.id} value={directoryUser.id}>
                    {directoryUser.fullName} ({directoryUser.role})
                  </option>
                ))}
              </select>
            </label>

            <div className="form-actions">
              <button
                className="primary-button"
                disabled={isUpdatingParticipants || availableParticipants.length === 0}
                onClick={() => void handleAddParticipants()}
                type="button"
              >
                {isUpdatingParticipants ? 'Updating...' : 'Add participants'}
              </button>
            </div>
          </div>
        </article>
      ) : null}

      <article className="content-card">
        <div className="section-heading section-heading--actions section-heading--compact">
          <div>
            <span className="eyebrow">Linked decisions</span>
            <h3>{data.decisionCount} tracked decisions</h3>
          </div>

          {canCreateDecision ? (
            <button
              className="secondary-button"
              onClick={() => navigate(`/decisions/new?meetingId=${data.id}`)}
              type="button"
            >
              Add decision
            </button>
          ) : null}
        </div>

        <div className="participant-list">
          {data.decisions.length === 0 ? (
            <p>No decisions have been linked to this meeting yet.</p>
          ) : (
            data.decisions.map((decision) => (
              <div key={decision.id} className="participant-card">
                <div>
                  <strong>{decision.title}</strong>
                  <span>
                    {decision.ownerName} | {decision.priority} | {decision.status}
                  </span>
                </div>

                <Link className="table-link" to={`/decisions/${decision.id}`}>
                  View
                </Link>
              </div>
            ))
          )}
        </div>
      </article>
    </section>
  )
}

export default MeetingDetailsPage

function formatDateTime(value: string) {
  return new Date(value).toLocaleString()
}

import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { meetingsApi } from '../api/meetingsApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import { useApiResource } from '../hooks/useApiResource'
import type { MeetingSummary } from '../types/api'

function MeetingsPage() {
  const navigate = useNavigate()
  const { user } = useAuth()
  const { run } = useAuthorizedRequest()
  const { data, setData, isLoading, error } = useApiResource<MeetingSummary[]>('/meetings', [])
  const [actionError, setActionError] = useState<string | null>(null)
  const [deletingMeetingId, setDeletingMeetingId] = useState<string | null>(null)
  const canManage = user ? ['Admin', 'Manager'].includes(user.role) : false

  async function handleDelete(meeting: MeetingSummary) {
    const confirmed = window.confirm(`Delete "${meeting.title}"?`)
    if (!confirmed) {
      return
    }

    setDeletingMeetingId(meeting.id)
    setActionError(null)

    try {
      await run((token) => meetingsApi.remove(meeting.id, token))
      setData((currentMeetings) =>
        currentMeetings.filter((currentMeeting) => currentMeeting.id !== meeting.id),
      )
    } catch (requestError) {
      setActionError(
        requestError instanceof Error ? requestError.message : 'Unable to delete the meeting.',
      )
    } finally {
      setDeletingMeetingId(null)
    }
  }

  return (
    <section className="page-stack">
      <div className="section-heading section-heading--actions">
        <div>
          <span className="eyebrow">Meetings</span>
          <h3>Manage planning and governance sessions</h3>
          <p>
            View the full meeting register, inspect participants, and maintain
            upcoming sessions from one workspace.
          </p>
        </div>

        {canManage ? (
          <button
            className="primary-button"
            onClick={() => navigate('/meetings/new')}
            type="button"
          >
            Create meeting
          </button>
        ) : null}
      </div>

      {error ? <div className="error-banner">{error}</div> : null}
      {actionError ? <div className="error-banner">{actionError}</div> : null}

      <div className="table-card">
        <table className="data-table">
          <thead>
            <tr>
              <th>Title</th>
              <th>Date</th>
              <th>Organizer</th>
              <th>Participants</th>
              <th>Decisions</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={6}>Loading meetings...</td>
              </tr>
            ) : data.length === 0 ? (
              <tr>
                <td colSpan={6}>No meetings available yet.</td>
              </tr>
            ) : (
              data.map((meeting) => (
                <tr key={meeting.id}>
                  <td>
                    <div className="table-primary">
                      <strong>{meeting.title}</strong>
                      <span>{meeting.description || 'No description provided yet.'}</span>
                    </div>
                  </td>
                  <td>{formatDateTime(meeting.meetingDate)}</td>
                  <td>{meeting.organizerName}</td>
                  <td>{meeting.participantCount}</td>
                  <td>{meeting.decisionCount}</td>
                  <td>
                    <div className="table-actions">
                      <Link className="table-link" to={`/meetings/${meeting.id}`}>
                        View
                      </Link>
                      {canManage ? (
                        <>
                          <Link className="table-link" to={`/meetings/${meeting.id}/edit`}>
                            Edit
                          </Link>
                          <button
                            className="table-link table-link--button"
                            disabled={deletingMeetingId === meeting.id}
                            onClick={() => void handleDelete(meeting)}
                            type="button"
                          >
                            {deletingMeetingId === meeting.id ? 'Deleting...' : 'Delete'}
                          </button>
                        </>
                      ) : null}
                    </div>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </section>
  )
}

export default MeetingsPage

function formatDateTime(value: string) {
  return new Date(value).toLocaleString()
}

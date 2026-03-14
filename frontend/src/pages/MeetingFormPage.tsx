import { useEffect, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { meetingsApi } from '../api/meetingsApi'
import { usersApi } from '../api/usersApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import type { SaveMeetingRequest, UserLookup } from '../types/api'

interface MeetingFormState {
  title: string
  description: string
  meetingDate: string
  organizerId: string
}

const initialFormState: MeetingFormState = {
  title: '',
  description: '',
  meetingDate: '',
  organizerId: '',
}

function MeetingFormPage() {
  const navigate = useNavigate()
  const { meetingId } = useParams()
  const { user } = useAuth()
  const { run } = useAuthorizedRequest()
  const isEditMode = Boolean(meetingId)
  const [formState, setFormState] = useState<MeetingFormState>(initialFormState)
  const [userDirectory, setUserDirectory] = useState<UserLookup[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let isActive = true

    async function loadPage() {
      setIsLoading(true)
      setError(null)

      try {
        const [users, existingMeeting] = await Promise.all([
          run((token) => usersApi.lookup(token)),
          isEditMode && meetingId
            ? run((token) => meetingsApi.getById(meetingId, token))
            : Promise.resolve(null),
        ])

        if (!isActive) {
          return
        }

        setUserDirectory(users)

        if (existingMeeting) {
          setFormState({
            title: existingMeeting.title,
            description: existingMeeting.description,
            meetingDate: toInputDateTime(existingMeeting.meetingDate),
            organizerId: existingMeeting.organizerId,
          })
        } else {
          const defaultOrganizer =
            users.find((directoryUser) => directoryUser.id === user?.id)?.id ?? users[0]?.id ?? ''

          setFormState((currentState) => ({
            ...currentState,
            organizerId: currentState.organizerId || defaultOrganizer,
          }))
        }
      } catch (requestError) {
        if (isActive) {
          setError(
            requestError instanceof Error
              ? requestError.message
              : 'Unable to load the meeting form.',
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
  }, [isEditMode, meetingId, run, user?.id])

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    const trimmedTitle = formState.title.trim()
    if (!trimmedTitle) {
      setError('Title is required.')
      return
    }

    if (!formState.meetingDate) {
      setError('Meeting date is required.')
      return
    }

    if (!formState.organizerId) {
      setError('Organizer is required.')
      return
    }

    setIsSaving(true)
    setError(null)

    const payload: SaveMeetingRequest = {
      title: trimmedTitle,
      description: formState.description.trim(),
      meetingDate: new Date(formState.meetingDate).toISOString(),
      organizerId: formState.organizerId,
    }

    try {
      const meeting = isEditMode && meetingId
        ? await run((token) => meetingsApi.update(meetingId, payload, token))
        : await run((token) => meetingsApi.create(payload, token))

      navigate(`/meetings/${meeting.id}`, { replace: true })
    } catch (requestError) {
      setError(
        requestError instanceof Error ? requestError.message : 'Unable to save the meeting.',
      )
    } finally {
      setIsSaving(false)
    }
  }

  if (isLoading) {
    return (
      <section className="page-stack">
        <article className="content-card">Loading meeting form...</article>
      </section>
    )
  }

  return (
    <section className="page-stack">
      <div className="section-heading section-heading--actions">
        <div>
          <span className="eyebrow">{isEditMode ? 'Edit meeting' : 'Create meeting'}</span>
          <h3>
            {isEditMode ? 'Update the meeting plan and ownership' : 'Set up a new meeting'}
          </h3>
          <p>
            Capture the title, schedule, organizer, and context now. Participants
            can be assigned from the details page after save.
          </p>
        </div>

        <Link className="secondary-button primary-button--linkless" to="/meetings">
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
                placeholder="Quarterly governance review"
                type="text"
                value={formState.title}
              />
            </label>

            <label className="field">
              <span>Meeting date</span>
              <input
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    meetingDate: event.target.value,
                  }))
                }
                type="datetime-local"
                value={formState.meetingDate}
              />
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
                placeholder="Outline the meeting purpose, expected outcomes, and any preparation needed."
                rows={6}
                value={formState.description}
              />
            </label>

            <label className="field">
              <span>Organizer</span>
              <select
                className="field__select"
                onChange={(event) =>
                  setFormState((currentState) => ({
                    ...currentState,
                    organizerId: event.target.value,
                  }))
                }
                value={formState.organizerId}
              >
                <option value="">Select an organizer</option>
                {userDirectory.map((directoryUser) => (
                  <option key={directoryUser.id} value={directoryUser.id}>
                    {directoryUser.fullName} ({directoryUser.role})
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
                  ? 'Save meeting changes'
                  : 'Create meeting'}
            </button>
          </div>
        </form>
      </article>
    </section>
  )
}

export default MeetingFormPage

function toInputDateTime(value: string) {
  const meetingDate = new Date(value)
  const timezoneOffset = meetingDate.getTimezoneOffset() * 60000
  return new Date(meetingDate.getTime() - timezoneOffset).toISOString().slice(0, 16)
}

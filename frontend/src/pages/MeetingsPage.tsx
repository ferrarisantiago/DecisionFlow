import { useApiResource } from '../hooks/useApiResource'
import type { MeetingSummary } from '../types/api'

function MeetingsPage() {
  const { data, isLoading, error } = useApiResource<MeetingSummary[]>('/meetings', [])

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">Meetings</span>
          <h3>Upcoming and seeded steering sessions</h3>
        </div>
        <p>Phase 1 includes read-only meeting visibility wired to the API.</p>
      </div>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="table-card">
        <table className="data-table">
          <thead>
            <tr>
              <th>Title</th>
              <th>Agenda</th>
              <th>Scheduled</th>
              <th>Location</th>
              <th>Decisions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={5}>Loading meetings...</td>
              </tr>
            ) : data.length === 0 ? (
              <tr>
                <td colSpan={5}>No meetings available yet.</td>
              </tr>
            ) : (
              data.map((meeting) => (
                <tr key={meeting.id}>
                  <td>{meeting.title}</td>
                  <td>{meeting.agenda}</td>
                  <td>{new Date(meeting.scheduledForUtc).toLocaleString()}</td>
                  <td>{meeting.location}</td>
                  <td>{meeting.decisionCount}</td>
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

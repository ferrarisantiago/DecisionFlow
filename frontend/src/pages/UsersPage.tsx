import { useApiResource } from '../hooks/useApiResource'
import type { UsersResponse } from '../types/api'

function UsersPage() {
  const { data, isLoading, error } = useApiResource<UsersResponse>('/users', [])

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">Users</span>
          <h3>Seeded access roles</h3>
        </div>
        <p>This admin-only page confirms the seeded accounts and role assignments.</p>
      </div>

      {error ? <div className="error-banner">{error}</div> : null}

      <div className="table-card">
        <table className="data-table">
          <thead>
            <tr>
              <th>Name</th>
              <th>Email</th>
              <th>Role</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={3}>Loading users...</td>
              </tr>
            ) : data.length === 0 ? (
              <tr>
                <td colSpan={3}>No users available.</td>
              </tr>
            ) : (
              data.map((user) => (
                <tr key={user.id}>
                  <td>{user.fullName}</td>
                  <td>{user.email}</td>
                  <td>{user.role}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </section>
  )
}

export default UsersPage

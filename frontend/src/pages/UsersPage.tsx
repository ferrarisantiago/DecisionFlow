import { useState, type FormEvent } from 'react'
import { usersApi } from '../api/usersApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import { useApiResource } from '../hooks/useApiResource'
import type { CreateUserRequest, UsersResponse } from '../types/api'

const roleOptions = ['Admin', 'Manager', 'Contributor', 'Viewer']
const emptyCreateForm: CreateUserRequest = {
  fullName: '',
  email: '',
  password: '',
  role: 'Viewer',
}

function UsersPage() {
  const { user } = useAuth()
  const { run } = useAuthorizedRequest()
  const { data, setData, isLoading, error } = useApiResource<UsersResponse>('/users', [])
  const [isCreateModalOpen, setIsCreateModalOpen] = useState(false)
  const [createForm, setCreateForm] = useState<CreateUserRequest>(emptyCreateForm)
  const [formError, setFormError] = useState<string | null>(null)
  const [actionError, setActionError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)
  const [busyUserId, setBusyUserId] = useState<string | null>(null)

  async function handleCreateUser(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setFormError(null)
    setIsSubmitting(true)

    try {
      const createdUser = await run((token) => usersApi.create(createForm, token))
      setData((currentUsers) =>
        [...currentUsers, createdUser].sort((left, right) => left.fullName.localeCompare(right.fullName)),
      )
      setCreateForm(emptyCreateForm)
      setIsCreateModalOpen(false)
    } catch (requestError) {
      setFormError(requestError instanceof Error ? requestError.message : 'Unable to create the user.')
    } finally {
      setIsSubmitting(false)
    }
  }

  async function handleRoleChange(userId: string, role: string) {
    setBusyUserId(userId)
    setActionError(null)

    try {
      const updatedUser = await run((token) => usersApi.updateRole(userId, { role }, token))
      replaceUser(updatedUser)
    } catch (requestError) {
      setActionError(
        requestError instanceof Error ? requestError.message : 'Unable to update the user role.',
      )
    } finally {
      setBusyUserId(null)
    }
  }

  async function handleToggleActive(userId: string, isActive: boolean) {
    setBusyUserId(userId)
    setActionError(null)

    try {
      const updatedUser = await run((token) =>
        isActive ? usersApi.deactivate(userId, token) : usersApi.activate(userId, token),
      )
      replaceUser(updatedUser)
    } catch (requestError) {
      setActionError(
        requestError instanceof Error ? requestError.message : 'Unable to update the user status.',
      )
    } finally {
      setBusyUserId(null)
    }
  }

  function replaceUser(updatedUser: UsersResponse[number]) {
    setData((currentUsers) =>
      currentUsers.map((currentUser) =>
        currentUser.id === updatedUser.id ? updatedUser : currentUser,
      ),
    )
  }

  return (
    <section className="page-stack">
      <div className="section-heading">
        <div>
          <span className="eyebrow">Users</span>
          <h3>User administration</h3>
        </div>
        <div className="button-row">
          <p>Manage active accounts, roles, and access for the DecisionFlow workspace.</p>
          <button className="primary-button" onClick={() => setIsCreateModalOpen(true)} type="button">
            Create user
          </button>
        </div>
      </div>

      {error ? <div className="error-banner">{error}</div> : null}
      {actionError ? <div className="error-banner">{actionError}</div> : null}

      <div className="stats-grid stats-grid--accountability">
        <article className="stat-card stat-card--blue">
          <span>Total users</span>
          <strong>{isLoading ? '...' : data.length}</strong>
        </article>
        <article className="stat-card stat-card--green">
          <span>Active users</span>
          <strong>{isLoading ? '...' : data.filter((account) => account.isActive).length}</strong>
        </article>
        <article className="stat-card stat-card--slate">
          <span>Inactive users</span>
          <strong>{isLoading ? '...' : data.filter((account) => !account.isActive).length}</strong>
        </article>
        <article className="stat-card stat-card--amber">
          <span>Admins</span>
          <strong>{isLoading ? '...' : data.filter((account) => account.role === 'Admin').length}</strong>
        </article>
        <article className="stat-card stat-card--rose">
          <span>Your role</span>
          <strong>{user?.role ?? 'Admin'}</strong>
        </article>
      </div>

      <article className="table-card">
        <div className="table-scroll">
          <table className="data-table">
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Role</th>
                <th>Status</th>
                <th>Created</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr>
                  <td colSpan={6}>Loading users...</td>
                </tr>
              ) : data.length === 0 ? (
                <tr>
                  <td colSpan={6}>No users available.</td>
                </tr>
              ) : (
                data.map((account) => (
                  <tr key={account.id}>
                    <td>
                      <div className="table-primary">
                        <strong>{account.fullName}</strong>
                        <span>{account.id}</span>
                      </div>
                    </td>
                    <td>{account.email}</td>
                    <td>
                      <select
                        className="field__select field__select--compact"
                        disabled={busyUserId === account.id || account.id === user?.id}
                        onChange={(event) => void handleRoleChange(account.id, event.target.value)}
                        value={account.role}
                      >
                        {roleOptions.map((role) => (
                          <option key={role} value={role}>
                            {role}
                          </option>
                        ))}
                      </select>
                    </td>
                    <td>
                      <span className={account.isActive ? 'status-pill status-pill--completed' : 'status-pill status-pill--draft'}>
                        {account.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </td>
                    <td>{formatDate(account.createdAt)}</td>
                    <td>
                      <div className="button-row">
                        <button
                          className="table-link table-link--button"
                          disabled={busyUserId === account.id || account.id === user?.id}
                          onClick={() => void handleToggleActive(account.id, account.isActive)}
                          type="button"
                        >
                          {account.isActive ? 'Deactivate' : 'Activate'}
                        </button>
                      </div>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        </div>
      </article>

      {isCreateModalOpen ? (
        <div className="modal-backdrop" onClick={() => !isSubmitting && setIsCreateModalOpen(false)} role="presentation">
          <article
            className="content-card modal-panel"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="section-heading section-heading--compact">
              <div>
                <span className="eyebrow">Create user</span>
                <h3>Add a new workspace account</h3>
              </div>
              <button
                className="secondary-button"
                disabled={isSubmitting}
                onClick={() => setIsCreateModalOpen(false)}
                type="button"
              >
                Close
              </button>
            </div>

            <form className="meeting-form" onSubmit={handleCreateUser}>
              <div className="form-grid">
                <label className="field">
                  <span>Full name</span>
                  <input
                    className="field__input"
                    onChange={(event) =>
                      setCreateForm((current) => ({ ...current, fullName: event.target.value }))
                    }
                    required
                    type="text"
                    value={createForm.fullName}
                  />
                </label>

                <label className="field">
                  <span>Email</span>
                  <input
                    className="field__input"
                    onChange={(event) =>
                      setCreateForm((current) => ({ ...current, email: event.target.value }))
                    }
                    required
                    type="email"
                    value={createForm.email}
                  />
                </label>

                <label className="field">
                  <span>Password</span>
                  <input
                    className="field__input"
                    minLength={8}
                    onChange={(event) =>
                      setCreateForm((current) => ({ ...current, password: event.target.value }))
                    }
                    required
                    type="password"
                    value={createForm.password}
                  />
                </label>

                <label className="field">
                  <span>Role</span>
                  <select
                    className="field__select"
                    onChange={(event) =>
                      setCreateForm((current) => ({ ...current, role: event.target.value }))
                    }
                    value={createForm.role}
                  >
                    {roleOptions.map((role) => (
                      <option key={role} value={role}>
                        {role}
                      </option>
                    ))}
                  </select>
                </label>
              </div>

              {formError ? <div className="error-banner">{formError}</div> : null}

              <div className="form-actions">
                <button className="primary-button" disabled={isSubmitting} type="submit">
                  {isSubmitting ? 'Creating...' : 'Create user'}
                </button>
              </div>
            </form>
          </article>
        </div>
      ) : null}
    </section>
  )
}

export default UsersPage

function formatDate(value: string) {
  return new Date(value).toLocaleDateString()
}

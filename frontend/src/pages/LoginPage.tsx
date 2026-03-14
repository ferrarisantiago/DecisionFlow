import { useState, type FormEvent } from 'react'
import { useLocation, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'

const demoCredentials = [
  { role: 'Admin', email: 'admin@local', password: 'Password123!' },
  { role: 'Manager', email: 'manager@local', password: 'Password123!' },
  { role: 'Contributor', email: 'contributor@local', password: 'Password123!' },
  { role: 'Viewer', email: 'viewer@local', password: 'Password123!' },
]

function LoginPage() {
  const navigate = useNavigate()
  const location = useLocation()
  const { login } = useAuth()
  const [email, setEmail] = useState('admin@local')
  const [password, setPassword] = useState('Password123!')
  const [error, setError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setIsSubmitting(true)

    try {
      await login(email, password)

      const state = location.state as { from?: { pathname?: string } } | null
      navigate(state?.from?.pathname ?? '/', { replace: true })
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Login failed.')
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <div className="login-shell">
      <section className="login-shell__hero">
        <span className="eyebrow">DecisionFlow Phase 1</span>
        <h1>Enterprise meeting decisions, aligned and auditable.</h1>
        <p>
          Establish a secure control center for meetings, approvals, tasks, and
          reporting with role-based access from day one.
        </p>

        <div className="highlight-grid">
          <article className="highlight-card">
            <strong>Secure foundation</strong>
            <span>JWT authentication, protected routes, and seeded enterprise roles.</span>
          </article>
          <article className="highlight-card">
            <strong>Operational clarity</strong>
            <span>Track meeting outcomes, decision owners, and follow-up actions.</span>
          </article>
          <article className="highlight-card">
            <strong>Ready to extend</strong>
            <span>Structured frontend and backend scaffolds for the next delivery phases.</span>
          </article>
        </div>
      </section>

      <section className="login-panel">
        <div className="login-panel__intro">
          <span className="eyebrow">Sign in</span>
          <h2>Access your workspace</h2>
          <p>Use one of the seeded demo accounts below to explore the app.</p>
        </div>

        <form className="login-form" onSubmit={handleSubmit}>
          <label className="field">
            <span>Email</span>
            <input
              autoComplete="username"
              onChange={(event) => setEmail(event.target.value)}
              type="email"
              value={email}
            />
          </label>

          <label className="field">
            <span>Password</span>
            <input
              autoComplete="current-password"
              onChange={(event) => setPassword(event.target.value)}
              type="password"
              value={password}
            />
          </label>

          {error ? <div className="error-banner">{error}</div> : null}

          <button className="primary-button" disabled={isSubmitting} type="submit">
            {isSubmitting ? 'Signing in...' : 'Sign in to DecisionFlow'}
          </button>
        </form>

        <div className="credential-list">
          {demoCredentials.map((credential) => (
            <button
              key={credential.role}
              className="credential-card"
              onClick={() => {
                setEmail(credential.email)
                setPassword(credential.password)
              }}
              type="button"
            >
              <strong>{credential.role}</strong>
              <span>{credential.email}</span>
              <code>{credential.password}</code>
            </button>
          ))}
        </div>
      </section>
    </div>
  )
}

export default LoginPage

import { Link } from 'react-router-dom'

function UnauthorizedPage() {
  return (
    <div className="screen-state">
      <div className="screen-state__panel">
        <span className="eyebrow">Restricted area</span>
        <h1>Additional permissions are required.</h1>
        <p>
          Your account is authenticated, but this section is limited to a higher
          access role in the current phase.
        </p>
        <Link className="primary-button primary-button--link" to="/">
          Return to dashboard
        </Link>
      </div>
    </div>
  )
}

export default UnauthorizedPage

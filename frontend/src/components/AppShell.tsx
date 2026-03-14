import { NavLink, Outlet, useLocation } from 'react-router-dom'
import { useAuth } from '../context/AuthContext'
import type { UserRole } from '../types/auth'

interface NavigationItem {
  label: string
  to: string
  roles?: UserRole[]
}

const navigationItems: NavigationItem[] = [
  { label: 'Dashboard', to: '/' },
  { label: 'Meetings', to: '/meetings' },
  { label: 'Decisions', to: '/decisions' },
  { label: 'My Tasks', to: '/tasks' },
  { label: 'Reports', to: '/reports', roles: ['Admin', 'Manager'] },
  { label: 'Users', to: '/users', roles: ['Admin'] },
]

function AppShell() {
  const { user, logout } = useAuth()
  const location = useLocation()
  const currentTitle = getPageTitle(location.pathname)
  const visibleNavigation = navigationItems.filter(
    (item) => !item.roles || (user ? item.roles.includes(user.role) : false),
  )

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="sidebar__brand">
          <span className="eyebrow">Enterprise Workspace</span>
          <h1>DecisionFlow</h1>
          <p>Track meetings, decisions, action items, and accountability in one place.</p>
        </div>

        <nav className="sidebar__nav" aria-label="Primary">
          {visibleNavigation.map((item) => (
            <NavLink
              key={item.to}
              to={item.to}
              end={item.to === '/'}
              className={({ isActive }) =>
                isActive ? 'sidebar__link sidebar__link--active' : 'sidebar__link'
              }
            >
              {item.label}
            </NavLink>
          ))}
        </nav>

        <div className="sidebar__footer">
          <div className="sidebar__footer-card">
            <span className="sidebar__footer-label">Current role</span>
            <strong>{user?.role ?? 'Signed out'}</strong>
          </div>
        </div>
      </aside>

      <div className="content-shell">
        <header className="topbar">
          <div>
            <span className="eyebrow">Meeting Decision Tracking System</span>
            <h2>{currentTitle}</h2>
          </div>

          <div className="topbar__actions">
            <div className="user-chip">
              <div className="user-chip__avatar" aria-hidden="true">
                {user?.fullName?.slice(0, 1) ?? 'U'}
              </div>
              <div>
                <strong>{user?.fullName}</strong>
                <span>
                  {user?.email} | {user?.role}
                </span>
              </div>
            </div>

            <button className="secondary-button" onClick={logout} type="button">
              Log out
            </button>
          </div>
        </header>

        <main className="page-content">
          <Outlet />
        </main>
      </div>
    </div>
  )
}

export default AppShell

function getPageTitle(pathname: string) {
  if (pathname === '/') {
    return 'Dashboard'
  }

  if (pathname === '/meetings') {
    return 'Meetings'
  }

  if (pathname === '/meetings/new') {
    return 'Create Meeting'
  }

  if (pathname.startsWith('/meetings/') && pathname.endsWith('/edit')) {
    return 'Edit Meeting'
  }

  if (pathname.startsWith('/meetings/')) {
    return 'Meeting Details'
  }

  if (pathname === '/decisions') {
    return 'Decisions'
  }

  if (pathname === '/decisions/new') {
    return 'Create Decision'
  }

  if (pathname.startsWith('/decisions/') && pathname.endsWith('/edit')) {
    return 'Edit Decision'
  }

  if (pathname.startsWith('/decisions/')) {
    return 'Decision Details'
  }

  if (pathname === '/tasks') {
    return 'My Tasks'
  }

  if (pathname === '/reports') {
    return 'Reports'
  }

  if (pathname === '/users') {
    return 'Users'
  }

  if (pathname === '/unauthorized') {
    return 'Access Required'
  }

  return 'DecisionFlow'
}

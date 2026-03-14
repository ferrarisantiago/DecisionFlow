import { Link, NavLink, Outlet, useLocation } from 'react-router-dom'
import { useEffect, useMemo, useRef, useState } from 'react'
import { notificationsApi } from '../api/notificationsApi'
import { useAuth } from '../context/AuthContext'
import { useAuthorizedRequest } from '../hooks/useAuthorizedRequest'
import { useApiResource } from '../hooks/useApiResource'
import type { NotificationItem } from '../types/api'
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
  const { run } = useAuthorizedRequest()
  const location = useLocation()
  const [isNotificationPanelOpen, setIsNotificationPanelOpen] = useState(false)
  const notificationPanelRef = useRef<HTMLDivElement | null>(null)
  const currentTitle = getPageTitle(location.pathname)
  const {
    data: notifications,
    setData: setNotifications,
    refresh: refreshNotifications,
  } = useApiResource<NotificationItem[]>('/notifications/my', [])
  const visibleNavigation = navigationItems.filter(
    (item) => !item.roles || (user ? item.roles.includes(user.role) : false),
  )
  const unreadCount = useMemo(
    () => notifications.filter((notification) => !notification.isRead).length,
    [notifications],
  )

  useEffect(() => {
    function handlePointerDown(event: MouseEvent) {
      if (!notificationPanelRef.current?.contains(event.target as Node)) {
        setIsNotificationPanelOpen(false)
      }
    }

    if (isNotificationPanelOpen) {
      document.addEventListener('mousedown', handlePointerDown)
    }

    return () => {
      document.removeEventListener('mousedown', handlePointerDown)
    }
  }, [isNotificationPanelOpen])

  async function handleMarkRead(notificationId: string) {
    try {
      const updatedNotification = await run((token) =>
        notificationsApi.markRead(notificationId, token),
      )

      setNotifications((currentNotifications) =>
        currentNotifications.map((notification) =>
          notification.id === updatedNotification.id ? updatedNotification : notification,
        ),
      )
    } catch {
      refreshNotifications()
    }
  }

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
            <div className="notification-shell" ref={notificationPanelRef}>
              <button
                className="notification-button"
                onClick={() => setIsNotificationPanelOpen((current) => !current)}
                type="button"
              >
                <svg
                  aria-hidden="true"
                  className="notification-button__icon"
                  fill="none"
                  viewBox="0 0 24 24"
                >
                  <path
                    d="M12 4a4 4 0 0 0-4 4v2.1c0 .7-.2 1.4-.6 2L6 14.5h12l-1.4-2.4c-.4-.6-.6-1.3-.6-2V8a4 4 0 0 0-4-4Z"
                    stroke="currentColor"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="1.8"
                  />
                  <path
                    d="M10 18a2 2 0 0 0 4 0"
                    stroke="currentColor"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="1.8"
                  />
                </svg>
                {unreadCount > 0 ? <span className="notification-badge">{unreadCount}</span> : null}
              </button>

              {isNotificationPanelOpen ? (
                <div className="notification-panel">
                  <div className="notification-panel__header">
                    <div>
                      <span className="eyebrow">Notifications</span>
                      <strong>{unreadCount} unread</strong>
                    </div>
                  </div>

                  <div className="notification-list">
                    {notifications.length === 0 ? (
                      <p className="notification-empty">No reminders right now.</p>
                    ) : (
                      notifications.map((notification) => (
                        <article
                          key={notification.id}
                          className={
                            notification.isRead
                              ? 'notification-card notification-card--read'
                              : 'notification-card'
                          }
                        >
                          <div className="notification-card__header">
                            <span
                              className={`status-pill status-pill--${notification.type.toLowerCase()}`}
                            >
                              {formatNotificationType(notification.type)}
                            </span>
                            <time>{formatDateTime(notification.createdAt)}</time>
                          </div>
                          <strong>{notification.title}</strong>
                          <p>{notification.message}</p>
                          <span>{notification.meetingTitle}</span>
                          <div className="button-row">
                            <Link
                              className="table-link"
                              onClick={() => setIsNotificationPanelOpen(false)}
                              to={`/decisions/${notification.decisionId}`}
                            >
                              Open decision
                            </Link>
                            {!notification.isRead ? (
                              <button
                                className="table-link table-link--button"
                                onClick={() => void handleMarkRead(notification.id)}
                                type="button"
                              >
                                Mark as read
                              </button>
                            ) : null}
                          </div>
                        </article>
                      ))
                    )}
                  </div>
                </div>
              ) : null}
            </div>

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

function formatDateTime(value: string) {
  return new Date(value).toLocaleString()
}

function formatNotificationType(value: string) {
  if (value === 'DueSoon') {
    return 'Due soon'
  }

  if (value === 'BlockedStale') {
    return 'Blocked stale'
  }

  return value
}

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

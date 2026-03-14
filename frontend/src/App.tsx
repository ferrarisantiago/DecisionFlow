import { Navigate, Route, Routes } from 'react-router-dom'
import AppShell from './components/AppShell'
import ProtectedRoute from './components/ProtectedRoute'
import { useAuth } from './context/AuthContext'
import DashboardPage from './pages/DashboardPage'
import DecisionDetailsPage from './pages/DecisionDetailsPage'
import DecisionFormPage from './pages/DecisionFormPage'
import DecisionsPage from './pages/DecisionsPage'
import LoginPage from './pages/LoginPage'
import MeetingDetailsPage from './pages/MeetingDetailsPage'
import MeetingFormPage from './pages/MeetingFormPage'
import MeetingsPage from './pages/MeetingsPage'
import MyTasksPage from './pages/MyTasksPage'
import ReportsPage from './pages/ReportsPage'
import UnauthorizedPage from './pages/UnauthorizedPage'
import UsersPage from './pages/UsersPage'
import './App.css'

function App() {
  const { isAuthenticated } = useAuth()

  return (
    <Routes>
      <Route
        path="/login"
        element={isAuthenticated ? <Navigate to="/" replace /> : <LoginPage />}
      />
      <Route path="/unauthorized" element={<UnauthorizedPage />} />

      <Route element={<ProtectedRoute />}>
        <Route element={<AppShell />}>
          <Route index element={<DashboardPage />} />
          <Route path="/meetings" element={<MeetingsPage />} />
          <Route path="/meetings/:meetingId" element={<MeetingDetailsPage />} />
          <Route path="/decisions" element={<DecisionsPage />} />
          <Route path="/decisions/:decisionId" element={<DecisionDetailsPage />} />
          <Route path="/tasks" element={<MyTasksPage />} />

          <Route element={<ProtectedRoute allowedRoles={['Admin', 'Manager']} />}>
            <Route path="/meetings/new" element={<MeetingFormPage />} />
            <Route path="/meetings/:meetingId/edit" element={<MeetingFormPage />} />
          </Route>

          <Route
            element={<ProtectedRoute allowedRoles={['Admin', 'Manager', 'Contributor']} />}
          >
            <Route path="/decisions/new" element={<DecisionFormPage />} />
            <Route path="/decisions/:decisionId/edit" element={<DecisionFormPage />} />
          </Route>

          <Route
            element={<ProtectedRoute allowedRoles={['Admin', 'Manager']} />}
          >
            <Route path="/reports" element={<ReportsPage />} />
          </Route>

          <Route element={<ProtectedRoute allowedRoles={['Admin']} />}>
            <Route path="/users" element={<UsersPage />} />
          </Route>
        </Route>
      </Route>

      <Route path="*" element={<Navigate to={isAuthenticated ? '/' : '/login'} replace />} />
    </Routes>
  )
}

export default App

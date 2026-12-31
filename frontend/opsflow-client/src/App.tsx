
import {
  BrowserRouter,
  Routes,
  Route,
  Navigate,
} from 'react-router-dom'

import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import MyWorkPage from './pages/MyWorkPage'
import TicketDetailsPage from './pages/TicketDetailsPage'

import ProtectedRoute from './components/ProtectedRoute'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* Default route */}
        <Route
          path="/"
          element={<Navigate to="/login" replace />}
        />

        {/* Login */}
        <Route
          path="/login"
          element={<LoginPage />}
        />

        {/* Dashboard - All logged-in users */}
        <Route
          path="/dashboard"
          element={
            <ProtectedRoute>
              <DashboardPage />
            </ProtectedRoute>
          }
        />

        {/* User Management - Admin only */}
        <Route
          path="/users"
          element={
            <ProtectedRoute allowedRoles={['Admin']}>
              <h1>User Management</h1>
            </ProtectedRoute>
          }
        />

        {/* My Work - Support Engineer only */}
        <Route
          path="/my-work"
          element={
            <ProtectedRoute allowedRoles={['SupportEngineer']}>
              <MyWorkPage />
            </ProtectedRoute>
          }
        />

        {/* Tickets list */}
        <Route
          path="/tickets"
          element={
            <ProtectedRoute
              allowedRoles={[
                'Employee',
                'SupportManager',
                'SupportEngineer',
              ]}
            >
              <h1>Tickets</h1>
            </ProtectedRoute>
          }
        />

        {/* Individual ticket details */}
        <Route
          path="/tickets/:id"
          element={
            <ProtectedRoute
              allowedRoles={[
                'Employee',
                'SupportManager',
                'SupportEngineer',
                'Admin',
              ]}
            >
              <TicketDetailsPage />
            </ProtectedRoute>
          }
        />

        {/* Unknown routes */}
        <Route
          path="*"
          element={<Navigate to="/dashboard" replace />}
        />
      </Routes>
    </BrowserRouter>
  )
}

export default App

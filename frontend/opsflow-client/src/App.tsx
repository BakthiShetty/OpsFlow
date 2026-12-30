
import {
  BrowserRouter,
  Routes,
  Route,
  Navigate,
} from 'react-router-dom'

import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import ProtectedRoute from './components/ProtectedRoute'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route
          path="/"
          element={<Navigate to="/login" replace />}
        />

        <Route
          path="/login"
          element={<LoginPage />}
        />

        {/* All logged-in users */}
        <Route
          path="/dashboard"
          element={
            <ProtectedRoute>
              <DashboardPage />
            </ProtectedRoute>
          }
        />

        {/* Admin only */}
        <Route
          path="/users"
          element={
            <ProtectedRoute allowedRoles={['Admin']}>
              <h1>User Management</h1>
            </ProtectedRoute>
          }
        />

        {/* Support Engineer only */}
        <Route
          path="/my-work"
          element={
            <ProtectedRoute allowedRoles={['SupportEngineer']}>
              <h1>My Assigned Tickets</h1>
            </ProtectedRoute>
          }
        />

        {/* Employee, Support Manager and Support Engineer */}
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

        <Route
          path="*"
          element={<Navigate to="/dashboard" replace />}
        />
      </Routes>
    </BrowserRouter>
  )
}

export default App

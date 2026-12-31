
import {
  BrowserRouter,
  Routes,
  Route,
  Navigate,
} from 'react-router-dom'

import TicketsPage from './pages/TicketsPage'
import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import MyWorkPage from './pages/MyWorkPage'
import TicketDetailsPage from './pages/TicketDetailsPage'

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

        <Route
          path="/dashboard"
          element={
            <ProtectedRoute>
              <DashboardPage />
            </ProtectedRoute>
          }
        />

        <Route
          path="/users"
          element={
            <ProtectedRoute allowedRoles={['Admin']}>
              <h1>User Management</h1>
            </ProtectedRoute>
          }
        />

        <Route
          path="/my-work"
          element={
            <ProtectedRoute allowedRoles={['SupportEngineer']}>
              <MyWorkPage />
            </ProtectedRoute>
          }
        />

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
              <TicketsPage />
            </ProtectedRoute>
          }
        />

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

        <Route
          path="*"
          element={<Navigate to="/dashboard" replace />}
        />
      </Routes>
    </BrowserRouter>
  )
}

export default App

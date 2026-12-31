import {
  BrowserRouter,
  Routes,
  Route,
  Navigate,
} from 'react-router-dom'

import UsersPage from './pages/UsersPage'
import TicketsPage from './pages/TicketsPage'
import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import MyWorkPage from './pages/MyWorkPage'
import TicketDetailsPage from './pages/TicketDetailsPage'

import ProtectedRoute from './components/ProtectedRoute'
import MainLayout from './layouts/MainLayout'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        {/* Public route */}
        <Route path="/login" element={<LoginPage />} />

        {/* Shared layout for authenticated users */}
        <Route
          element={
            <ProtectedRoute>
              <MainLayout />
            </ProtectedRoute>
          }
        >
          <Route
            path="/dashboard"
            element={<DashboardPage />}
          />

          <Route
            path="/users"
            element={
              <ProtectedRoute allowedRoles={['Admin']}>
                <UsersPage />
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
        </Route>

        {/* Default routes */}
        <Route
          path="/"
          element={<Navigate to="/login" replace />}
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
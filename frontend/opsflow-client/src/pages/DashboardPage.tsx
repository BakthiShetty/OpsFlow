
import { useNavigate } from 'react-router-dom'
import { Button } from '@mui/material'
import { useAuth } from '../hooks/useAuth'

function DashboardPage() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  const handleLogout = async () => {
    await logout()
    navigate('/login')
  }

  return (
    <div>
      <h1>Welcome, {user?.fullName}</h1>

      <Button onClick={handleLogout}>
        Logout
      </Button>
    </div>
  )
}

export default DashboardPage

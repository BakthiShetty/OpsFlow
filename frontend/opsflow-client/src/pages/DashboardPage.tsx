import { Typography, Paper, Box } from '@mui/material'
import { useAuth } from '../hooks/useAuth'

function DashboardPage() {
  const { user } = useAuth()

  return (
    <Box>
      <Typography variant="h4" sx={{ fontWeight: 'bold', mb: 1 }}>
        Welcome, {user?.fullName}
      </Typography>

      <Typography color="text.secondary" sx={{ mb: 3 }}>
        Welcome to your OpsFlow dashboard.
      </Typography>

      <Paper sx={{ p: 3 }}>
        <Typography variant="h6" sx={{ mb: 1 }}>
          Your Account
        </Typography>

        <Typography>
          Name: {user?.fullName}
        </Typography>

        <Typography>
          Email: {user?.email}
        </Typography>

        <Typography>
          Role: {user?.roles.join(', ')}
        </Typography>
      </Paper>
    </Box>
  )
}

export default DashboardPage
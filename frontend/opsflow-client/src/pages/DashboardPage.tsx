
import { useEffect, useState } from 'react'
import {
  Alert,
  Box,
  CircularProgress,
  Paper,
  Typography,
} from '@mui/material'

import ConfirmationNumberOutlinedIcon from '@mui/icons-material/ConfirmationNumberOutlined'
import HourglassEmptyOutlinedIcon from '@mui/icons-material/HourglassEmptyOutlined'
import AssignmentTurnedInOutlinedIcon from '@mui/icons-material/AssignmentTurnedInOutlined'
import AutorenewOutlinedIcon from '@mui/icons-material/AutorenewOutlined'
import CheckCircleOutlineOutlinedIcon from '@mui/icons-material/CheckCircleOutlineOutlined'
import LockOutlinedIcon from '@mui/icons-material/LockOutlined'

import { useAuth } from '../hooks/useAuth'
import { getDashboardStats } from '../services/dashboardService'
import type { DashboardStats } from '../types/dashboard'

const DashboardPage = () => {
  const { user } = useAuth()

  const [stats, setStats] = useState<DashboardStats | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const canViewStats = user?.roles.some(
    role => role === 'Admin' || role === 'SupportManager'
  ) ?? false

  useEffect(() => {
    const fetchStats = async () => {
      if (!canViewStats) {
        setLoading(false)
        return
      }

      try {
        setLoading(true)
        setError('')

        const data = await getDashboardStats()
        setStats(data)
      } catch {
        setError('Unable to load dashboard statistics.')
      } finally {
        setLoading(false)
      }
    }

    fetchStats()
  }, [canViewStats])

  const dashboardCards = [
    {
      title: 'Total Tickets',
      value: stats?.totalTickets ?? 0,
      icon: <ConfirmationNumberOutlinedIcon />,
      color: '#2563eb',
      background: '#dbeafe',
    },
    {
      title: 'Open Tickets',
      value: stats?.openTickets ?? 0,
      icon: <HourglassEmptyOutlinedIcon />,
      color: '#d97706',
      background: '#fef3c7',
    },
    {
      title: 'Assigned Tickets',
      value: stats?.assignedTickets ?? 0,
      icon: <AssignmentTurnedInOutlinedIcon />,
      color: '#7c3aed',
      background: '#ede9fe',
    },
    {
      title: 'In Progress',
      value: stats?.inProgressTickets ?? 0,
      icon: <AutorenewOutlinedIcon />,
      color: '#0891b2',
      background: '#cffafe',
    },
    {
      title: 'Resolved Tickets',
      value: stats?.resolvedTickets ?? 0,
      icon: <CheckCircleOutlineOutlinedIcon />,
      color: '#16a34a',
      background: '#dcfce7',
    },
    {
      title: 'Closed Tickets',
      value: stats?.closedTickets ?? 0,
      icon: <LockOutlinedIcon />,
      color: '#475569',
      background: '#e2e8f0',
    },
  ]

  return (
    <Box>
      <Typography variant="h4" sx={{ fontWeight: 'bold', mb: 1 }}>
        Welcome, {user?.fullName}
      </Typography>

      <Typography color="text.secondary" sx={{ mb: 4 }}>
        Here's an overview of your OpsFlow workspace.
      </Typography>

      {!canViewStats && (
        <Paper sx={{ p: 3 }}>
          <Typography variant="h6" sx={{ mb: 1 }}>
            Your Account
          </Typography>

          <Typography>Name: {user?.fullName}</Typography>
          <Typography>Email: {user?.email}</Typography>
          <Typography>Role: {user?.roles.join(', ')}</Typography>
        </Paper>
      )}

      {canViewStats && loading && (
        <Box sx={{ display: 'flex', justifyContent: 'center', py: 5 }}>
          <CircularProgress />
        </Box>
      )}

      {canViewStats && error && (
        <Alert severity="error">{error}</Alert>
      )}

      {canViewStats && !loading && !error && stats && (
        <Box
          sx={{
            display: 'grid',
            gridTemplateColumns: {
              xs: '1fr',
              sm: 'repeat(2, 1fr)',
              lg: 'repeat(3, 1fr)',
            },
            gap: 3,
          }}
        >
          {dashboardCards.map(card => (
            <Paper
              key={card.title}
              elevation={1}
              sx={{
                p: 3,
                borderRadius: 3,
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'space-between',
              }}
            >
              <Box>
                <Typography color="text.secondary" variant="body2">
                  {card.title}
                </Typography>

                <Typography
                  variant="h4"
                  sx={{ fontWeight: 'bold', mt: 1 }}
                >
                  {card.value}
                </Typography>
              </Box>

              <Box
                sx={{
                  width: 52,
                  height: 52,
                  borderRadius: 2,
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  color: card.color,
                  backgroundColor: card.background,
                  '& svg': { fontSize: 30 },
                }}
              >
                {card.icon}
              </Box>
            </Paper>
          ))}
        </Box>
      )}
    </Box>
  )
}

export default DashboardPage

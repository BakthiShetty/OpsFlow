
import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'

import {
  Alert,
  Box,
  CircularProgress,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
  Chip,
} from '@mui/material'

import { getMyAssignedTickets } from '../services/ticketService'
import type { Ticket } from '../types/ticket'

import {
  getPriorityName,
  getStatusName,
} from '../utils/ticketLookups'

function MyWorkPage() {
  const [tickets, setTickets] = useState<Ticket[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const navigate = useNavigate()

  useEffect(() => {
    const fetchTickets = async () => {
      try {
        setError('')

        const data = await getMyAssignedTickets()
        setTickets(data)
      } catch (err) {
        console.error('Failed to fetch assigned tickets:', err)
        setError('Unable to load your assigned tickets.')
      } finally {
        setLoading(false)
      }
    }

    fetchTickets()
  }, [])

  if (loading) {
    return (
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          minHeight: '60vh',
        }}
      >
        <CircularProgress />
      </Box>
    )
  }

  return (
    <Box sx={{ p: 3 }}>
      <Typography
        variant="h4"
        gutterBottom
        sx={{ fontWeight: 'bold' }}
      >
        My Work
      </Typography>

      <Typography
        variant="body1"
        color="text.secondary"
        sx={{ mb: 3 }}
      >
        View and manage tickets assigned to you.
      </Typography>

      {error && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {error}
        </Alert>
      )}

      {!error && tickets.length === 0 && (
        <Paper sx={{ p: 5, textAlign: 'center' }}>
          <Typography variant="h6" sx={{ mb: 1 }}>
            No tickets assigned
          </Typography>

          <Typography color="text.secondary">
            Tickets assigned to you will appear here.
          </Typography>
        </Paper>
      )}

      {!error && tickets.length > 0 && (
        <TableContainer component={Paper}>
          <Table>
            <TableHead>
              <TableRow>
                <TableCell>
                  <strong>Ticket ID</strong>
                </TableCell>

                <TableCell>
                  <strong>Title</strong>
                </TableCell>

                <TableCell>
                  <strong>Description</strong>
                </TableCell>

                <TableCell>
                  <strong>Priority</strong>
                </TableCell>

                <TableCell>
                  <strong>Status</strong>
                </TableCell>

                <TableCell>
                  <strong>Created At</strong>
                </TableCell>
              </TableRow>
            </TableHead>

            <TableBody>
              {tickets.map((ticket) => (
                <TableRow
                  key={ticket.ticketId}
                  hover
                  sx={{ cursor: 'pointer' }}
                  onClick={() =>
                    navigate(`/tickets/${ticket.ticketId}`)
                  }
                >
                  <TableCell>
                    #{ticket.ticketId}
                  </TableCell>

                  <TableCell>
                    {ticket.title}
                  </TableCell>

                  <TableCell>
                    {ticket.description}
                  </TableCell>

                  <TableCell>
                    <Chip
                      label={getPriorityName(ticket.priorityId)}
                      size="small"
                    />
                  </TableCell>

                  <TableCell>
                    <Chip
                      label={getStatusName(ticket.statusId)}
                      size="small"
                      color="primary"
                    />
                  </TableCell>

                  <TableCell>
                    {ticket.createdAt
                      ? new Date(ticket.createdAt).toLocaleDateString()
                      : '-'}
                  </TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </TableContainer>
      )}
    </Box>
  )
}

export default MyWorkPage

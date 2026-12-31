
import { useEffect, useState } from 'react'
import {
  Box,
  Typography,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  MenuItem,
  Chip,
  TablePagination,
  CircularProgress,
  Alert,
} from '@mui/material'
import { useNavigate } from 'react-router-dom'
import { getAllTickets } from '../services/ticketService'
import type { Ticket } from '../types/ticket'
import {
  getPriorityName,
  getStatusName,
  getCategoryName,
} from '../utils/ticketLookups'

const TicketsPage = () => {
  const navigate = useNavigate()

  const [tickets, setTickets] = useState<Ticket[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [search, setSearch] = useState('')
  const [statusId, setStatusId] = useState('')
  const [priorityId, setPriorityId] = useState('')
  const [categoryId, setCategoryId] = useState('')

  const [page, setPage] = useState(0)
  const [rowsPerPage, setRowsPerPage] = useState(10)
  const [totalCount, setTotalCount] = useState(0)

  useEffect(() => {
    const loadTickets = async () => {
      try {
        setLoading(true)
        setError('')

        const result = await getAllTickets({
          search: search || undefined,
          statusId: statusId ? Number(statusId) : undefined,
          priorityId: priorityId ? Number(priorityId) : undefined,
          categoryId: categoryId ? Number(categoryId) : undefined,
          pageNumber: page + 1,
          pageSize: rowsPerPage,
        })

        setTickets(result.items)
        setTotalCount(result.totalCount)
      } catch {
        setError('Unable to load tickets. Please try again.')
      } finally {
        setLoading(false)
      }
    }

    loadTickets()
  }, [search, statusId, priorityId, categoryId, page, rowsPerPage])

  const handleFilterChange = () => {
    setPage(0)
  }

  return (
    <Box>
    <Typography
  variant="h4"
  sx={{
    fontWeight: 'bold',
    mb: 1,
  }}
>
  Tickets Management
</Typography>

      <Typography color="text.secondary" sx={{ mb: 3 }}>
        View, search and manage service tickets.
      </Typography>

      <Paper sx={{ p: 2, mb: 3 }}>
        <Box
          sx={{
            display: 'flex',
            gap: 2,
            flexWrap: 'wrap',
          }}
        >
          <TextField
            label="Search tickets"
            placeholder="Search by title"
            value={search}
            onChange={(e) => {
              setSearch(e.target.value)
              setPage(0)
            }}
            size="small"
            sx={{ minWidth: 200, flex: 1 }}
          />

          <TextField
            select
            label="Status"
            value={statusId}
            onChange={(e) => {
              setStatusId(e.target.value)
              handleFilterChange()
            }}
            size="small"
            sx={{ minWidth: 150 }}
          >
            <MenuItem value="">All Statuses</MenuItem>
            <MenuItem value="1">Open</MenuItem>
            <MenuItem value="2">Assigned</MenuItem>
            <MenuItem value="3">In Progress</MenuItem>
            <MenuItem value="4">Resolved</MenuItem>
            <MenuItem value="5">Closed</MenuItem>
          </TextField>

          <TextField
            select
            label="Priority"
            value={priorityId}
            onChange={(e) => {
              setPriorityId(e.target.value)
              handleFilterChange()
            }}
            size="small"
            sx={{ minWidth: 150 }}
          >
            <MenuItem value="">All Priorities</MenuItem>
            <MenuItem value="1">Low</MenuItem>
            <MenuItem value="2">Medium</MenuItem>
            <MenuItem value="3">High</MenuItem>
            <MenuItem value="4">Critical</MenuItem>
          </TextField>

          <TextField
            select
            label="Category"
            value={categoryId}
            onChange={(e) => {
              setCategoryId(e.target.value)
              handleFilterChange()
            }}
            size="small"
            sx={{ minWidth: 150 }}
          >
            <MenuItem value="">All Categories</MenuItem>
            <MenuItem value="1">Hardware</MenuItem>
            <MenuItem value="2">Software</MenuItem>
            <MenuItem value="3">Network</MenuItem>
            <MenuItem value="4">Access</MenuItem>
            <MenuItem value="5">Other</MenuItem>
          </TextField>
        </Box>
      </Paper>

      {error && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {error}
        </Alert>
      )}

      <Paper>
        {loading ? (
          <Box
            sx={{
              display: 'flex',
              justifyContent: 'center',
              p: 5,
            }}
          >
            <CircularProgress />
          </Box>
        ) : (
          <>
            <TableContainer>
              <Table>
                <TableHead>
                  <TableRow>
                    <TableCell>Ticket ID</TableCell>
                    <TableCell>Title</TableCell>
                    <TableCell>Category</TableCell>
                    <TableCell>Priority</TableCell>
                    <TableCell>Status</TableCell>
                    <TableCell>Created At</TableCell>
                  </TableRow>
                </TableHead>

                <TableBody>
                  {tickets.length === 0 ? (
                    <TableRow>
                      <TableCell colSpan={6} align="center">
                        No tickets found.
                      </TableCell>
                    </TableRow>
                  ) : (
                    tickets.map((ticket) => (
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
                          {getCategoryName(ticket.categoryId)}
                        </TableCell>

                        <TableCell>
                          {getPriorityName(ticket.priorityId)}
                        </TableCell>

                        <TableCell>
                          <Chip
                            label={getStatusName(ticket.statusId)}
                            size="small"
                          />
                        </TableCell>

                        <TableCell>
                          {new Date(
                            ticket.createdAt
                          ).toLocaleDateString()}
                        </TableCell>
                      </TableRow>
                    ))
                  )}
                </TableBody>
              </Table>
            </TableContainer>

            <TablePagination
              component="div"
              count={totalCount}
              page={page}
              onPageChange={(_, newPage) => setPage(newPage)}
              rowsPerPage={rowsPerPage}
              onRowsPerPageChange={(e) => {
                setRowsPerPage(Number(e.target.value))
                setPage(0)
              }}
              rowsPerPageOptions={[5, 10, 20, 50]}
            />
          </>
        )}
      </Paper>
    </Box>
  )
}

export default TicketsPage

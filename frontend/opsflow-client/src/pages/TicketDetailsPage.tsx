
import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'

import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  Divider,
  List,
  ListItem,
  ListItemText,
  MenuItem,
  TextField,
  Typography,
} from '@mui/material'

import {
  addTicketComment,
  getTicketById,
  getTicketComments,
  getTicketHistory,
  updateTicketStatus,
} from '../services/ticketService'

import type {
  Ticket,
  TicketComment,
  TicketHistory,
} from '../types/ticket'

import {
  getPriorityName,
  getStatusName,
  getCategoryName,
} from '../utils/ticketLookups'

function TicketDetailsPage() {
  const { id } = useParams()
  const navigate = useNavigate()

  const ticketId = Number(id)
  const invalidTicketId =
    !Number.isInteger(ticketId) || ticketId <= 0

  const [ticket, setTicket] = useState<Ticket | null>(null)
  const [comments, setComments] = useState<TicketComment[]>([])
  const [history, setHistory] = useState<TicketHistory[]>([])

  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [commentText, setCommentText] = useState('')
  const [statusId, setStatusId] = useState('')

  const [savingComment, setSavingComment] = useState(false)
  const [updatingStatus, setUpdatingStatus] = useState(false)

  const [actionMessage, setActionMessage] = useState('')
  const [actionError, setActionError] = useState('')

  const loadTicketData = async () => {
    try {
      setLoading(true)
      setError('')

      const [ticketData, commentsData, historyData] =
        await Promise.all([
          getTicketById(ticketId),
          getTicketComments(ticketId),
          getTicketHistory(ticketId),
        ])

      setTicket(ticketData)
      setComments(commentsData)
      setHistory(historyData)
      setStatusId(String(ticketData.statusId))
    } catch (err) {
      console.error('Failed to load ticket:', err)
      setError('Unable to load ticket details.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    if (invalidTicketId) {
      return
    }

    const fetchData = async () => {
      await loadTicketData()
    }

    fetchData()
  }, [ticketId, invalidTicketId])

  const handleAddComment = async () => {
    if (!commentText.trim()) {
      setActionError('Please enter a comment.')
      return
    }

    try {
      setSavingComment(true)
      setActionError('')
      setActionMessage('')

      await addTicketComment(ticketId, commentText.trim())

      setCommentText('')
      setActionMessage('Comment added successfully.')

      await loadTicketData()
    } catch (err) {
      console.error('Failed to add comment:', err)
      setActionError('Unable to add comment.')
    } finally {
      setSavingComment(false)
    }
  }

  const handleUpdateStatus = async () => {
    const newStatusId = Number(statusId)

    if (!Number.isInteger(newStatusId) || newStatusId <= 0) {
      setActionError('Please select a valid status.')
      return
    }

    if (newStatusId === ticket?.statusId) {
      setActionError('This is already the current status.')
      return
    }

    try {
      setUpdatingStatus(true)
      setActionError('')
      setActionMessage('')

      await updateTicketStatus(ticketId, newStatusId)

      setActionMessage('Ticket status updated successfully.')

      await loadTicketData()
    } catch (err) {
      console.error('Failed to update ticket status:', err)
      setActionError('Unable to update ticket status.')
    } finally {
      setUpdatingStatus(false)
    }
  }

  if (invalidTicketId) {
    return (
      <Box sx={{ p: 3 }}>
        <Alert severity="error">
          Invalid ticket ID.
        </Alert>

        <Button
          sx={{ mt: 2 }}
          onClick={() => navigate('/dashboard')}
        >
          Back to Dashboard
        </Button>
      </Box>
    )
  }

  if (loading) {
    return (
      <Box
        sx={{
          minHeight: '60vh',
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
        }}
      >
        <CircularProgress />
      </Box>
    )
  }

  if (error || !ticket) {
    return (
      <Box sx={{ p: 3 }}>
        <Alert severity="error">
          {error || 'Ticket not found.'}
        </Alert>

        <Button
          sx={{ mt: 2 }}
          onClick={() => navigate(-1)}
        >
          Go Back
        </Button>
      </Box>
    )
  }

  return (
    <Box sx={{ p: { xs: 2, md: 4 } }}>
      {/* Page heading */}
      <Box
        sx={{
          display: 'flex',
          flexDirection: { xs: 'column', sm: 'row' },
          alignItems: { xs: 'flex-start', sm: 'center' },
          justifyContent: 'space-between',
          gap: 2,
          mb: 3,
        }}
      >
        <Box>
          <Typography
            variant="h4"
            sx={{ fontWeight: 'bold' }}
          >
            Ticket #{ticket.ticketId}
          </Typography>

          <Typography color="text.secondary">
            Ticket details and activity
          </Typography>
        </Box>

        <Button
          variant="outlined"
          onClick={() => navigate(-1)}
        >
          Back
        </Button>
      </Box>

      {/* Success and error messages */}
      {actionMessage && (
        <Alert severity="success" sx={{ mb: 2 }}>
          {actionMessage}
        </Alert>
      )}

      {actionError && (
        <Alert severity="error" sx={{ mb: 2 }}>
          {actionError}
        </Alert>
      )}

      {/* Ticket information */}
      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Typography
            variant="h5"
            sx={{ fontWeight: 'bold', mb: 2 }}
          >
            {ticket.title}
          </Typography>

          <Typography sx={{ mb: 3 }}>
            {ticket.description}
          </Typography>

          <Divider sx={{ mb: 2 }} />

          <Box
            sx={{
              display: 'flex',
              flexWrap: 'wrap',
              gap: 3,
            }}
          >
            <Box>
              <Typography color="text.secondary" variant="body2">
                Priority
              </Typography>
              <Typography sx={{ fontWeight: 'bold' }}>
                {getPriorityName(ticket.priorityId)}
              </Typography>
            </Box>

            <Box>
              <Typography color="text.secondary" variant="body2">
                Status
              </Typography>
              <Typography sx={{ fontWeight: 'bold' }}>
                {getStatusName(ticket.statusId)}
              </Typography>
            </Box>

            <Box>
              <Typography color="text.secondary" variant="body2">
                Category
              </Typography>
              <Typography sx={{ fontWeight: 'bold' }}>
                {getCategoryName(ticket.categoryId)}
              </Typography>
            </Box>

            <Box>
              <Typography color="text.secondary" variant="body2">
                Created By
              </Typography>
              <Typography sx={{ fontWeight: 'bold' }}>
                {ticket.createdByName ?? 'Unknown User'}
              </Typography>
            </Box>

            <Box>
              <Typography color="text.secondary" variant="body2">
                Assigned To
              </Typography>
              <Typography sx={{ fontWeight: 'bold' }}>
                {ticket.assignedToName ?? 'Not assigned'}
              </Typography>
            </Box>
          </Box>

          <Divider sx={{ my: 2 }} />

          <Typography variant="body2" color="text.secondary">
            Created: {new Date(ticket.createdAt).toLocaleString()}
          </Typography>

          <Typography variant="body2" color="text.secondary">
            Last Updated: {new Date(ticket.updatedAt).toLocaleString()}
          </Typography>

          <Typography variant="body2" color="text.secondary">
            Resolved: {
              ticket.resolvedAt
                ? new Date(ticket.resolvedAt).toLocaleString()
                : 'Not resolved'
            }
          </Typography>
        </CardContent>
      </Card>

      {/* Update ticket status */}
      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Typography
            variant="h6"
            sx={{ fontWeight: 'bold', mb: 2 }}
          >
            Update Ticket Status
          </Typography>

          <Box
            sx={{
              display: 'flex',
              flexDirection: { xs: 'column', sm: 'row' },
              alignItems: 'flex-start',
              gap: 2,
            }}
          >
            <TextField
              select
              label="New Status"
              value={statusId}
              onChange={(event) => setStatusId(event.target.value)}
              size="small"
              sx={{ minWidth: 200 }}
            >
              <MenuItem value="1">Open</MenuItem>
              <MenuItem value="2">Assigned</MenuItem>
              <MenuItem value="3">In Progress</MenuItem>
              <MenuItem value="4">Resolved</MenuItem>
              <MenuItem value="5">Closed</MenuItem>
            </TextField>

            <Button
              variant="contained"
              onClick={handleUpdateStatus}
              disabled={updatingStatus}
            >
              {updatingStatus ? 'Updating...' : 'Update Status'}
            </Button>
          </Box>
        </CardContent>
      </Card>

      {/* Comments */}
      <Card sx={{ mb: 3 }}>
        <CardContent>
          <Typography
            variant="h6"
            sx={{ fontWeight: 'bold', mb: 2 }}
          >
            Comments
          </Typography>

          {comments.length === 0 ? (
            <Typography color="text.secondary">
              No comments available.
            </Typography>
          ) : (
            <List>
              {comments.map((comment) => (
                <ListItem
                  key={comment.commentId}
                  divider
                  alignItems="flex-start"
                >
                  <ListItemText
                    primary={comment.commentText}
                    secondary={
                      `${comment.userName ?? `User ${comment.userId}`} • ${
                        new Date(comment.createdAt).toLocaleString()
                      }`
                    }
                  />
                </ListItem>
              ))}
            </List>
          )}

          <Divider sx={{ my: 2 }} />

          <TextField
            label="Write a comment"
            value={commentText}
            onChange={(event) => setCommentText(event.target.value)}
            fullWidth
            multiline
            minRows={3}
          />

          <Button
            variant="contained"
            sx={{ mt: 2 }}
            onClick={handleAddComment}
            disabled={savingComment}
          >
            {savingComment ? 'Adding...' : 'Add Comment'}
          </Button>
        </CardContent>
      </Card>

      {/* Ticket history */}
      <Card>
        <CardContent>
          <Typography
            variant="h6"
            sx={{ fontWeight: 'bold', mb: 2 }}
          >
            Ticket History
          </Typography>

          {history.length === 0 ? (
            <Typography color="text.secondary">
              No history available.
            </Typography>
          ) : (
            <List>
              {history.map((item) => (
                <ListItem
                  key={item.historyId}
                  divider
                >
                  <ListItemText
                    primary={item.fieldChanged}
                    secondary={
                      `Changed by ${item.changedByName ?? `User ${item.changedByUserId}`} • ` +
                      `${item.oldValue ?? 'None'} → ${item.newValue ?? 'None'} • ` +
                      `${new Date(item.changedAt).toLocaleString()}`
                    }
                  />
                </ListItem>
              ))}
            </List>
          )}
        </CardContent>
      </Card>
    </Box>
  )
}

export default TicketDetailsPage

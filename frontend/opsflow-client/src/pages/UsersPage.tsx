
import { useCallback, useEffect, useState } from 'react'
import {
  Alert,
  Box,
  Button,
  Chip,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  MenuItem,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TextField,
  Typography,
} from '@mui/material'

import {
  getAllUsers,
  getAllRoles,
  createUser,
  assignRole,
} from '../services/userService'

import type { User, Role } from '../types/user'

const UsersPage = () => {
  const [users, setUsers] = useState<User[]>([])
  const [roles, setRoles] = useState<Role[]>([])

  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const [search, setSearch] = useState('')

  const [openDialog, setOpenDialog] = useState(false)
  const [saving, setSaving] = useState(false)

  const [fullName, setFullName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [roleId, setRoleId] = useState<number | ''>('')

 const loadData = useCallback(async () => {
  try {
    setLoading(true)
    setError('')

    const [usersData, rolesData] = await Promise.all([
      getAllUsers(),
      getAllRoles(),
    ])

    setUsers(usersData)
    setRoles(rolesData)
  } catch {
    setError('Unable to load users. Please try again.')
  } finally {
    setLoading(false)
  }
}, [])

useEffect(() => {
  const fetchData = async () => {
    try {
      const [usersData, rolesData] = await Promise.all([
        getAllUsers(),
        getAllRoles(),
      ])

      setUsers(usersData)
      setRoles(rolesData)
    } catch {
      setError('Unable to load users. Please try again.')
    } finally {
      setLoading(false)
    }
  }

  fetchData()
}, [])

  const handleCreateUser = async () => {
    if (!fullName.trim() || !email.trim() || !password || roleId === '') {
      setError('Please fill in all fields.')
      return
    }

    try {
      setSaving(true)
      setError('')

      const newUser = await createUser({
        fullName,
        email,
        password,
      })

      await assignRole(newUser.userId, roleId)

      setOpenDialog(false)

      setFullName('')
      setEmail('')
      setPassword('')
      setRoleId('')

      await loadData()
    } catch {
      setError(
        'Unable to complete user creation. Check the details and try again. If the user was created but role assignment failed, refresh the user list before retrying.'
      )
    } finally {
      setSaving(false)
    }
  }

  const filteredUsers = users.filter(
    (user) =>
      user.fullName.toLowerCase().includes(search.toLowerCase()) ||
      user.email.toLowerCase().includes(search.toLowerCase())
  )

  return (
    <Box>
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          mb: 3,
        }}
      >
        <Box>
          <Typography
            variant="h4"
            sx={{ fontWeight: 'bold', mb: 1 }}
          >
            User Management
          </Typography>

          <Typography color="text.secondary">
            View and manage application users.
          </Typography>
        </Box>

        <Button
          variant="contained"
          onClick={() => setOpenDialog(true)}
        >
          Add User
        </Button>
      </Box>

      {error && (
        <Alert
          severity="error"
          sx={{ mb: 2 }}
          onClose={() => setError('')}
        >
          {error}
        </Alert>
      )}

      <TextField
        fullWidth
        label="Search users"
        value={search}
        onChange={(event) => setSearch(event.target.value)}
        sx={{ mb: 3 }}
      />

      <Paper>
        {loading ? (
          <Box sx={{ display: 'flex', justifyContent: 'center', p: 4 }}>
            <CircularProgress />
          </Box>
        ) : (
          <TableContainer>
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell><strong>User ID</strong></TableCell>
                  <TableCell><strong>Full Name</strong></TableCell>
                  <TableCell><strong>Email</strong></TableCell>
                  <TableCell><strong>Status</strong></TableCell>
                  <TableCell><strong>Created At</strong></TableCell>
                </TableRow>
              </TableHead>

              <TableBody>
                {filteredUsers.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={5} align="center">
                      No users found.
                    </TableCell>
                  </TableRow>
                ) : (
                  filteredUsers.map((user) => (
                    <TableRow key={user.userId}>
                      <TableCell>#{user.userId}</TableCell>
                      <TableCell>{user.fullName}</TableCell>
                      <TableCell>{user.email}</TableCell>

                      <TableCell>
                        <Chip
                          label={user.isActive ? 'Active' : 'Inactive'}
                          color={user.isActive ? 'success' : 'default'}
                          size="small"
                        />
                      </TableCell>

                      <TableCell>
                        {new Date(user.createdAt).toLocaleDateString()}
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </TableContainer>
        )}
      </Paper>

      <Dialog
        open={openDialog}
        onClose={() => {
          if (!saving) setOpenDialog(false)
        }}
        fullWidth
        maxWidth="sm"
      >
        <DialogTitle>Create New User</DialogTitle>

        <DialogContent>
          <TextField
            fullWidth
            label="Full Name"
            value={fullName}
            onChange={(event) => setFullName(event.target.value)}
            margin="normal"
          />

          <TextField
            fullWidth
            label="Email"
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            margin="normal"
          />

          <TextField
            fullWidth
            label="Password"
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            margin="normal"
          />

          <TextField
            fullWidth
            select
            label="Role"
            value={roleId}
            onChange={(event) => setRoleId(Number(event.target.value))}
            margin="normal"
          >
            {roles.map((role) => (
              <MenuItem key={role.roleId} value={role.roleId}>
                {role.roleName}
              </MenuItem>
            ))}
          </TextField>
        </DialogContent>

        <DialogActions sx={{ px: 3, pb: 2 }}>
          <Button
            onClick={() => setOpenDialog(false)}
            disabled={saving}
          >
            Cancel
          </Button>

          <Button
            variant="contained"
            onClick={handleCreateUser}
            disabled={saving}
          >
            {saving ? 'Creating...' : 'Create User'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}

export default UsersPage

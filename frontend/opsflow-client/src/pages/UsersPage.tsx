
import { useEffect, useState } from 'react'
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
  updateUser,
  deactivateUser,
} from '../services/userService'

import type { User, Role } from '../types/user'

const UsersPage = () => {
  const [users, setUsers] = useState<User[]>([])
  const [roles, setRoles] = useState<Role[]>([])

  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')

  // Create user state
  const [openDialog, setOpenDialog] = useState(false)
  const [saving, setSaving] = useState(false)

  const [fullName, setFullName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [roleId, setRoleId] = useState<number | ''>('')

  // Edit user state
  const [openEditDialog, setOpenEditDialog] = useState(false)
  const [editingUser, setEditingUser] = useState<User | null>(null)
  const [editFullName, setEditFullName] = useState('')
  const [editEmail, setEditEmail] = useState('')
  const [editIsActive, setEditIsActive] = useState(true)

  // Refresh users and roles
  const loadData = async () => {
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
  }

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

  // Create user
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
      setError('Unable to complete user creation. Please check the details.')
    } finally {
      setSaving(false)
    }
  }

  // Open edit dialog with existing user details
  const handleEditClick = (user: User) => {
    setEditingUser(user)
    setEditFullName(user.fullName)
    setEditEmail(user.email)
    setEditIsActive(user.isActive)
    setError('')
    setOpenEditDialog(true)
  }

  // Update user
  const handleUpdateUser = async () => {
    if (!editingUser) return

    if (!editFullName.trim() || !editEmail.trim()) {
      setError('Full name and email are required.')
      return
    }

    try {
      setSaving(true)
      setError('')

      await updateUser(editingUser.userId, {
        fullName: editFullName,
        email: editEmail,
        isActive: editIsActive,
      })

      setOpenEditDialog(false)
      setEditingUser(null)

      await loadData()
    } catch {
      setError('Unable to update user. Please check the details.')
    } finally {
      setSaving(false)
    }
  }

  // Deactivate user
  const handleDeactivateUser = async (user: User) => {
    const confirmed = window.confirm(
      `Are you sure you want to deactivate ${user.fullName}?`
    )

    if (!confirmed) return

    try {
      setError('')

      await deactivateUser(user.userId)

      await loadData()
    } catch {
      setError('Unable to deactivate user. Please try again.')
    }
  }

  const filteredUsers = users.filter(
    (user) =>
      user.fullName.toLowerCase().includes(search.toLowerCase()) ||
      user.email.toLowerCase().includes(search.toLowerCase())
  )

  return (
    <Box>
      {/* Page heading */}
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          mb: 3,
        }}
      >
        <Box>
          <Typography variant="h4" sx={{ fontWeight: 'bold', mb: 1 }}>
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

      {/* Search */}
      <TextField
        fullWidth
        label="Search users"
        value={search}
        onChange={(event) => setSearch(event.target.value)}
        sx={{ mb: 3 }}
      />

      {/* Users table */}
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
                  <TableCell><strong>Actions</strong></TableCell>
                </TableRow>
              </TableHead>

              <TableBody>
                {filteredUsers.length === 0 ? (
                  <TableRow>
                    <TableCell colSpan={6} align="center">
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

                      <TableCell>
                        <Box sx={{ display: 'flex', gap: 1 }}>
                          <Button
                            size="small"
                            onClick={() => handleEditClick(user)}
                          >
                            Edit
                          </Button>

                          <Button
                            size="small"
                            color="error"
                            disabled={!user.isActive}
                            onClick={() => handleDeactivateUser(user)}
                          >
                            Deactivate
                          </Button>
                        </Box>
                      </TableCell>
                    </TableRow>
                  ))
                )}
              </TableBody>
            </Table>
          </TableContainer>
        )}
      </Paper>

      {/* Create User Dialog */}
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

      {/* Edit User Dialog */}
      <Dialog
        open={openEditDialog}
        onClose={() => {
          if (!saving) setOpenEditDialog(false)
        }}
        fullWidth
        maxWidth="sm"
      >
        <DialogTitle>Edit User</DialogTitle>

        <DialogContent>
          <TextField
            fullWidth
            label="Full Name"
            value={editFullName}
            onChange={(event) => setEditFullName(event.target.value)}
            margin="normal"
          />

          <TextField
            fullWidth
            label="Email"
            type="email"
            value={editEmail}
            onChange={(event) => setEditEmail(event.target.value)}
            margin="normal"
          />

          <TextField
            fullWidth
            select
            label="Status"
            value={editIsActive ? 'true' : 'false'}
            onChange={(event) =>
              setEditIsActive(event.target.value === 'true')
            }
            margin="normal"
          >
            <MenuItem value="true">Active</MenuItem>
            <MenuItem value="false">Inactive</MenuItem>
          </TextField>
        </DialogContent>

        <DialogActions sx={{ px: 3, pb: 2 }}>
          <Button
            onClick={() => setOpenEditDialog(false)}
            disabled={saving}
          >
            Cancel
          </Button>

          <Button
            variant="contained"
            onClick={handleUpdateUser}
            disabled={saving}
          >
            {saving ? 'Saving...' : 'Save Changes'}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}

export default UsersPage

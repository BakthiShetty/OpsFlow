import {
  Box,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Typography,
} from '@mui/material'

import DashboardIcon from '@mui/icons-material/Dashboard'
import ConfirmationNumberIcon from '@mui/icons-material/ConfirmationNumber'
import WorkIcon from '@mui/icons-material/Work'
import PeopleIcon from '@mui/icons-material/People'

import { NavLink } from 'react-router-dom'
import { useAuth } from '../hooks/useAuth'

const Sidebar = () => {
  const { user } = useAuth()

  const menuItems = [
    {
      label: 'Dashboard',
      path: '/dashboard',
      icon: <DashboardIcon />,
      roles: ['Admin', 'Employee', 'SupportManager', 'SupportEngineer'],
    },
    {
      label: 'Tickets',
      path: '/tickets',
      icon: <ConfirmationNumberIcon />,
      roles: ['Employee', 'SupportManager', 'SupportEngineer'],
    },
    {
      label: 'My Work',
      path: '/my-work',
      icon: <WorkIcon />,
      roles: ['SupportEngineer'],
    },
    {
      label: 'User Management',
      path: '/users',
      icon: <PeopleIcon />,
      roles: ['Admin'],
    },
  ]

  const visibleItems = menuItems.filter((item) =>
    item.roles.some((role) => user?.roles.includes(role))
  )

  return (
    <Box
      sx={{
        width: 250,
        minHeight: '100vh',
        backgroundColor: '#172554',
        color: 'white',
        flexShrink: 0,
      }}
    >
      <Box sx={{ p: 3 }}>
        <Typography
  variant="h5"
  sx={{ fontWeight: 'bold' }}
>
  OpsFlow
</Typography>

        <Typography variant="caption" sx={{ color: '#cbd5e1' }}>
          Service Management
        </Typography>
      </Box>

      <List sx={{ px: 1 }}>
        {visibleItems.map((item) => (
          <ListItemButton
            key={item.path}
            component={NavLink}
            to={item.path}
            sx={{
              borderRadius: 2,
              mb: 1,
              color: '#e2e8f0',
              '&.active': {
                backgroundColor: '#2563eb',
                color: 'white',
              },
              '&:hover': {
                backgroundColor: '#1e40af',
              },
            }}
          >
            <ListItemIcon sx={{ color: 'inherit', minWidth: 40 }}>
              {item.icon}
            </ListItemIcon>

            <ListItemText primary={item.label} />
          </ListItemButton>
        ))}
      </List>
    </Box>
  )
}

export default Sidebar
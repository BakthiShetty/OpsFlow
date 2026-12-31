
import api from './api'
import type {
  User,
  Role,
  CreateUserRequest,
  UpdateUserRequest,
} from '../types/user'

// Get all users
export const getAllUsers = async (): Promise<User[]> => {
  const response = await api.get('/Users')
  return response.data
}

// Get user by ID
export const getUserById = async (id: number): Promise<User> => {
  const response = await api.get(`/Users/${id}`)
  return response.data
}

// Create user
export const createUser = async (
  user: CreateUserRequest
): Promise<User> => {
  const response = await api.post('/Users', user)
  return response.data
}

// Update user
export const updateUser = async (
  id: number,
  user: UpdateUserRequest
): Promise<User> => {
  const response = await api.put(`/Users/${id}`, user)
  return response.data
}

// Deactivate user
export const deactivateUser = async (id: number) => {
  const response = await api.delete(`/Users/${id}`)
  return response.data
}

// Get all roles
export const getAllRoles = async (): Promise<Role[]> => {
  const response = await api.get('/Roles')
  return response.data
}

// Get user's roles
export const getUserRoles = async (userId: number): Promise<Role[]> => {
  const response = await api.get(`/Users/${userId}/roles`)
  return response.data
}

// Assign role
export const assignRole = async (
  userId: number,
  roleId: number
) => {
  const response = await api.post(
    `/Users/${userId}/roles/${roleId}`
  )
  return response.data
}

// Remove role
export const removeRole = async (
  userId: number,
  roleId: number
) => {
  const response = await api.delete(
    `/Users/${userId}/roles/${roleId}`
  )
  return response.data
}

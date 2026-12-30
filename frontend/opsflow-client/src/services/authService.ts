import api from './api'

interface LoginRequest {
  email: string
  password: string
}

export interface LoginResponse {
  userId: number
  fullName: string
  email: string
  roles: string[]
  accessToken: string
  expiresAt: string
  refreshToken: string
  refreshTokenExpiresAt: string
}

export const login = async (
  loginData: LoginRequest
): Promise<LoginResponse> => {
  const response = await api.post<LoginResponse>(
    '/Auth/login',
    loginData
  )

  return response.data
}

export const refreshSession = async (
  refreshToken: string
): Promise<LoginResponse> => {
  const response = await api.post<LoginResponse>(
    '/Auth/refresh',
    { refreshToken }
  )

  return response.data
}

export const logoutSession = async (
  refreshToken: string
): Promise<void> => {
  await api.post('/Auth/logout', { refreshToken })
}
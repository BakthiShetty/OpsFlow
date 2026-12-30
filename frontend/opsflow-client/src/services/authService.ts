import api from './api'

interface LoginRequest {
  email: string
  password: string
}

interface LoginResponse {
  userId: number
  fullName: string
  email: string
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
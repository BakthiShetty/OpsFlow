import { useState, useEffect, useRef, type ReactNode } from 'react'
import {
  AuthContext,
  type User,
} from './AuthContextDefinition'

import {
  getRefreshToken,
  saveRefreshToken,
  removeRefreshToken,
} from '../services/tokenService'

import {
  refreshSession,
  logoutSession,
} from '../services/authService'

import { setApiAccessToken } from '../services/api'

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [user, setUser] = useState<User | null>(null)
  const [accessToken, setAccessTokenState] = useState<string | null>(null)
  const [loading, setLoading] = useState(true)

  const restoreStarted = useRef(false)

  const setAccessToken = (token: string | null) => {
    setAccessTokenState(token)
    setApiAccessToken(token)
  }

  useEffect(() => {
    if (restoreStarted.current) return

    restoreStarted.current = true

    const restoreSession = async () => {
      const refreshToken = getRefreshToken()

      if (!refreshToken) {
        setLoading(false)
        return
      }

      try {
        const response = await refreshSession(refreshToken)

        saveRefreshToken(response.refreshToken)
        setAccessToken(response.accessToken)

        setUser({
          userId: response.userId,
          fullName: response.fullName,
          email: response.email,
          roles: response.roles,
        })
      } catch {
        removeRefreshToken()
        setAccessToken(null)
        setUser(null)
      } finally {
        setLoading(false)
      }
    }

    restoreSession()
  }, [])

  const logout = async () => {
    const refreshToken = getRefreshToken()

    try {
      if (refreshToken) {
        await logoutSession(refreshToken)
      }
    } finally {
      removeRefreshToken()
      setAccessToken(null)
      setUser(null)
    }
  }

  return (
    <AuthContext.Provider
      value={{
        user,
        accessToken,
        setUser,
        setAccessToken,
        loading,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}
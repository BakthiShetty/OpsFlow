import { createContext } from 'react'

export interface User {
  userId: number
  fullName: string
  email: string
  roles: string[]
}

interface AuthContextType {
  user: User | null
  accessToken: string | null
  setUser: (user: User | null) => void
  setAccessToken: (token: string | null) => void
  loading: boolean
  logout: () => Promise<void>
}

export const AuthContext = createContext<AuthContextType | undefined>(
  undefined
)
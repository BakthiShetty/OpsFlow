import { createContext } from 'react'

export interface User {
  userId: number
  fullName: string
  email: string
}

interface AuthContextType {
  user: User | null
  setUser: (user: User | null) => void
}

export const AuthContext = createContext<AuthContextType | undefined>(
  undefined
)
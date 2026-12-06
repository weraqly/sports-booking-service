import { createContext } from 'react'
import type { LoginRequest, RegisterRequest, User } from '../api/types'

export interface AuthContextValue {
  user: User | null
  initializing: boolean
  isAdmin: boolean
  login: (request: LoginRequest) => Promise<User>
  register: (request: RegisterRequest) => Promise<User>
  logout: () => void
  refresh: () => Promise<void>
  setUser: (user: User) => void
}

export const AuthContext = createContext<AuthContextValue | null>(null)

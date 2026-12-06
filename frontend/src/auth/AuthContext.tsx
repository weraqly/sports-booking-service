import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { authApi } from '../api/auth'
import { onUnauthorized, tokenStorage } from '../api/client'
import type { LoginRequest, RegisterRequest, User } from '../api/types'
import { AuthContext, type AuthContextValue } from './context'

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)
  const [initializing, setInitializing] = useState(() => tokenStorage.get() !== null)

  const logout = useCallback(() => {
    tokenStorage.clear()
    setUser(null)
  }, [])

  const refresh = useCallback(async () => {
    try {
      setUser(await authApi.me())
    } catch {
      logout()
    }
  }, [logout])

  useEffect(() => {
    const unsubscribe = onUnauthorized(() => setUser(null))

    if (tokenStorage.get()) {
      authApi
        .me()
        .then(setUser, () => tokenStorage.clear())
        .finally(() => setInitializing(false))
    }

    return unsubscribe
  }, [])

  const login = useCallback(async (request: LoginRequest) => {
    const response = await authApi.login(request)
    tokenStorage.set(response.accessToken)
    setUser(response.user)
    return response.user
  }, [])

  const register = useCallback(async (request: RegisterRequest) => {
    const response = await authApi.register(request)
    tokenStorage.set(response.accessToken)
    setUser(response.user)
    return response.user
  }, [])

  const value = useMemo<AuthContextValue>(
    () => ({ user, initializing, isAdmin: user?.role === 'Admin', login, register, logout, refresh, setUser }),
    [user, initializing, login, register, logout, refresh],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

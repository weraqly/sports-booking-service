import { useCallback, useEffect, useMemo, useState, type ReactNode } from 'react'
import { useLocation } from 'react-router'
import { notificationsApi } from '../api/account'
import { useAuth } from '../auth/useAuth'
import { UnreadContext } from './unreadContext'


const POLL_INTERVAL = 60_000

export function UnreadProvider({ children }: { children: ReactNode }) {
  const { user, isAdmin } = useAuth()
  const { pathname } = useLocation()
  const [count, setCount] = useState(0)
  const [version, setVersion] = useState(0)
  const enabled = user !== null && !isAdmin

  useEffect(() => {
    if (!enabled) return
    let active = true
    const load = () =>
      notificationsApi.unreadCount().then(
        (value) => active && setCount(value),
        () => undefined,
      )
    load()
    const timer = setInterval(load, POLL_INTERVAL)
    return () => {
      active = false
      clearInterval(timer)
    }
  }, [enabled, pathname, version])

  const refresh = useCallback(() => setVersion((v) => v + 1), [])
  const value = useMemo(() => ({ count: enabled ? count : 0, refresh }), [enabled, count, refresh])

  return <UnreadContext.Provider value={value}>{children}</UnreadContext.Provider>
}

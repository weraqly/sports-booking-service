import { Navigate, Outlet, useLocation, useSearchParams } from 'react-router'
import { Loader } from '../components/Loader'
import { safeRedirect } from '../lib/text'
import { useAuth } from './useAuth'

export function RequireAuth() {
  const { user, initializing } = useAuth()
  const location = useLocation()

  if (initializing) return <Loader />
  if (!user) return <Navigate to={`/login?redirect=${encodeURIComponent(location.pathname + location.search)}`} replace />
  return <Outlet />
}

export function RequireAdmin() {
  const { user, initializing, isAdmin } = useAuth()

  if (initializing) return <Loader />
  if (!user) return <Navigate to="/login" replace />
  if (!isAdmin) return <Navigate to="/" replace />
  return <Outlet />
}

export function GuestOnly() {
  const { user, initializing } = useAuth()
  const [params] = useSearchParams()

  if (initializing) return <Loader />
  if (user) return <Navigate to={safeRedirect(params.get('redirect'))} replace />
  return <Outlet />
}

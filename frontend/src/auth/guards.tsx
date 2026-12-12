import { Navigate, Outlet, useLocation, useSearchParams } from 'react-router'
import { Loader } from '../components/Loader'
import { safeRedirect } from '../lib/text'
import { useAuth } from './useAuth'

export function RequireAuth() {
  const { user, initializing, isAdmin } = useAuth()
  const location = useLocation()

  if (initializing) return <Loader />
  if (!user) return <Navigate to={`/login?redirect=${encodeURIComponent(location.pathname + location.search)}`} replace />
  if (isAdmin && location.pathname.startsWith('/account')) return <Navigate to="/admin" replace />
  return <Outlet />
}

export function RequireAdmin() {
  const { user, initializing, isAdmin } = useAuth()
  const location = useLocation()

  if (initializing) return <Loader />
  if (!user) return <Navigate to={`/login?redirect=${encodeURIComponent(location.pathname + location.search)}`} replace />
  if (!isAdmin) return <Navigate to="/" replace />
  return <Outlet />
}

export function GuestOnly() {
  const { user, initializing, isAdmin } = useAuth()
  const [params] = useSearchParams()

  if (initializing) return <Loader />
  if (user) return <Navigate to={params.get('redirect') ? safeRedirect(params.get('redirect')) : isAdmin ? '/admin' : '/'} replace />
  return <Outlet />
}

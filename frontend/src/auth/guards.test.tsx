import { render, screen } from '@testing-library/react'
import { createMemoryRouter, RouterProvider, useLocation } from 'react-router'
import { describe, expect, it, vi } from 'vitest'
import type { User } from '../api/types'
import { AuthContext, type AuthContextValue } from './context'
import { GuestOnly, RequireAdmin, RequireAuth } from './guards'

function user(role: User['role']): User {
  return {
    id: role,
    email: `${role.toLowerCase()}@test.com`,
    fullName: 'Тест',
    phone: null,
    photoUrl: null,
    preferences: null,
    dateOfBirth: null,
    role,
    createdAt: '2026-12-01T00:00:00Z',
  }
}

function auth(current: User | null, initializing = false): AuthContextValue {
  return {
    user: current,
    initializing,
    isAdmin: current?.role === 'Admin',
    login: vi.fn(),
    register: vi.fn(),
    logout: vi.fn(),
    refresh: vi.fn(),
    setUser: vi.fn(),
  }
}

function Where() {
  const location = useLocation()
  return <p data-testid="where">{location.pathname + location.search}</p>
}

function renderAt(path: string, value: AuthContextValue) {
  const router = createMemoryRouter(
    [
      { path: '/', element: <Where /> },
      { path: '/login', element: <GuestOnly />, children: [{ index: true, element: <Where /> }] },
      { element: <RequireAuth />, children: [{ path: '/account/*', element: <Where /> }] },
      { element: <RequireAdmin />, children: [{ path: '/admin/*', element: <Where /> }] },
    ],
    { initialEntries: [path] },
  )
  render(
    <AuthContext.Provider value={value}>
      <RouterProvider router={router} />
    </AuthContext.Provider>,
  )
  return () => screen.getByTestId('where').textContent
}

describe('route guards', () => {
  it('sends guests to login and remembers where they were going', () => {
    expect(renderAt('/account/bookings?view=all', auth(null))()).toBe('/login?redirect=%2Faccount%2Fbookings%3Fview%3Dall')
  })

  it('waits while the session is being restored', () => {
    renderAt('/account', auth(null, true))
    expect(screen.queryByTestId('where')).toBeNull()
  })

  it('lets clients into the cabinet', () => {
    expect(renderAt('/account/loyalty', auth(user('User')))()).toBe('/account/loyalty')
  })

  it('keeps clients out of the admin panel', () => {
    expect(renderAt('/admin/users', auth(user('User')))()).toBe('/')
  })

  it('sends admins from the cabinet to the admin panel', () => {
    expect(renderAt('/account', auth(user('Admin')))()).toBe('/admin')
  })

  it('lets admins into the admin panel', () => {
    expect(renderAt('/admin/schedule', auth(user('Admin')))()).toBe('/admin/schedule')
  })

  it('redirects signed-in users away from login', () => {
    expect(renderAt('/login?redirect=%2Faccount%2Fprofile', auth(user('User')))()).toBe('/account/profile')
  })

  it('ignores an unsafe redirect after login', () => {
    expect(renderAt('/login?redirect=%2F%2Fevil.example', auth(user('User')))()).toBe('/')
  })

  it('sends admins to the admin panel after login by default', () => {
    expect(renderAt('/login', auth(user('Admin')))()).toBe('/admin')
  })
})

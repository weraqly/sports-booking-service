import { NavLink, Outlet } from 'react-router'
import { useAuth } from '../../auth/useAuth'
import { initials } from '../../lib/text'

const tabs = [
  { to: '/account', label: 'Огляд', end: true },
  { to: '/account/bookings', label: 'Бронювання' },
  { to: '/account/memberships', label: 'Абонементи' },
  { to: '/account/loyalty', label: 'Картка й бонуси' },
  { to: '/account/payments', label: 'Платежі' },
  { to: '/account/notifications', label: 'Сповіщення' },
  { to: '/account/profile', label: 'Профіль' },
]

export function AccountLayout() {
  const { user } = useAuth()

  if (!user) return null

  return (
    <div className="account">
      <aside className="account-nav">
        <div className="account-user">
          {user.photoUrl ? (
            <img className="avatar" src={user.photoUrl} alt="" />
          ) : (
            <span className="avatar avatar-placeholder">{initials(user.fullName)}</span>
          )}
          <div>
            <strong>{user.fullName}</strong>
            <span className="muted">{user.email}</span>
          </div>
        </div>
        <nav className="account-tabs">
          {tabs.map((tab) => (
            <NavLink key={tab.to} to={tab.to} end={tab.end} className="account-tab">
              {tab.label}
            </NavLink>
          ))}
        </nav>
      </aside>
      <section className="account-content">
        <Outlet />
      </section>
    </div>
  )
}

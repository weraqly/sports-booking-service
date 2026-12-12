import { Link, NavLink, Outlet, useNavigate } from 'react-router'
import { useAuth } from '../auth/useAuth'
import { UnreadProvider } from '../lib/unread'
import { useUnreadCount } from '../lib/unreadContext'

const navigation = [
  { to: '/sections', label: 'Секції' },
  { to: '/halls', label: 'Оренда залів' },
  { to: '/centers', label: 'Центри' },
  { to: '/trainers', label: 'Тренери' },
]

export function Layout() {
  return (
    <UnreadProvider>
      <Shell />
    </UnreadProvider>
  )
}

function Shell() {
  const { user, isAdmin, logout } = useAuth()
  const { count } = useUnreadCount()
  const navigate = useNavigate()

  const handleLogout = () => {
    logout()
    navigate('/')
  }

  return (
    <div className="shell">
      <header className="topbar">
        <div className="topbar-inner">
          <Link to="/" className="brand">
            <span className="brand-mark" aria-hidden="true">SB</span>
            <span>SportsBooking</span>
          </Link>
          <nav className="nav">
            {navigation.map((item) => (
              <NavLink key={item.to} to={item.to} className="nav-link">
                {item.label}
              </NavLink>
            ))}
          </nav>
          <div className="topbar-user">
            {user && isAdmin ? (
              <>
                <NavLink to="/admin" className="nav-link nav-user">
                  Адмін-панель
                </NavLink>
                <button type="button" className="button button-small button-ghost" onClick={handleLogout}>
                  Вийти
                </button>
              </>
            ) : user ? (
              <>
                <NavLink to="/account/notifications" className="bell" aria-label={`Сповіщення: ${count} нових`}>
                  <svg viewBox="0 0 24 24" width="20" height="20" aria-hidden="true">
                    <path
                      fill="currentColor"
                      d="M12 22a2.5 2.5 0 0 0 2.45-2h-4.9A2.5 2.5 0 0 0 12 22Zm7-6V11a7 7 0 0 0-5.5-6.84V3.5a1.5 1.5 0 0 0-3 0v.66A7 7 0 0 0 5 11v5l-2 2v1h18v-1l-2-2Z"
                    />
                  </svg>
                  {count > 0 && <span className="bell-count">{count > 99 ? '99+' : count}</span>}
                </NavLink>
                <NavLink to="/account" className="nav-link nav-user">
                  {user.fullName}
                </NavLink>
                <button type="button" className="button button-small button-ghost" onClick={handleLogout}>
                  Вийти
                </button>
              </>
            ) : (
              <>
                <Link to="/login" className="button button-small button-ghost">
                  Увійти
                </Link>
                <Link to="/register" className="button button-small">
                  Реєстрація
                </Link>
              </>
            )}
          </div>
        </div>
      </header>
      <main className="content">
        <Outlet />
      </main>
      <footer className="footer">
        <div className="footer-inner">
          <span>SportsBooking — онлайн-бронювання спортивних залів і секцій</span>
          <span className="muted">Курсова робота, 2026</span>
        </div>
      </footer>
    </div>
  )
}

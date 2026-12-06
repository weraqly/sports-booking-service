import { Link, NavLink, Outlet, useNavigate } from 'react-router'
import { useAuth } from '../auth/useAuth'

const navigation = [
  { to: '/sections', label: 'Секції' },
  { to: '/halls', label: 'Оренда залів' },
  { to: '/centers', label: 'Центри' },
  { to: '/trainers', label: 'Тренери' },
]

export function Layout() {
  const { user, logout } = useAuth()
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
            {user ? (
              <>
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

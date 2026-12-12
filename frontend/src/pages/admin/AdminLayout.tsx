import { NavLink, Outlet } from 'react-router'

const groups = [
  {
    title: 'Робота',
    tabs: [
      { to: '/admin', label: 'Огляд', end: true },
      { to: '/admin/schedule', label: 'Розклад' },
      { to: '/admin/bookings', label: 'Бронювання' },
      { to: '/admin/payments', label: 'Платежі' },
    ],
  },
  {
    title: 'Каталог',
    tabs: [
      { to: '/admin/centers', label: 'Центри' },
      { to: '/admin/halls', label: 'Зали' },
      { to: '/admin/sections', label: 'Секції' },
      { to: '/admin/trainers', label: 'Тренери' },
      { to: '/admin/sport-types', label: 'Види спорту' },
    ],
  },
  {
    title: 'Клієнти',
    tabs: [
      { to: '/admin/users', label: 'Користувачі' },
      { to: '/admin/loyalty', label: 'Картки лояльності' },
      { to: '/admin/promotions', label: 'Акції' },
      { to: '/admin/announcements', label: 'Розсилка' },
    ],
  },
]

export function AdminLayout() {
  return (
    <div className="account">
      <aside className="account-nav">
        <div className="admin-title">
          <strong>Адмін-панель</strong>
        </div>
        {groups.map((group) => (
          <nav key={group.title} className="account-tabs" aria-label={group.title}>
            <span className="account-tabs-title">{group.title}</span>
            {group.tabs.map((tab) => (
              <NavLink key={tab.to} to={tab.to} end={tab.end} className="account-tab">
                {tab.label}
              </NavLink>
            ))}
          </nav>
        ))}
      </aside>
      <section className="account-content">
        <Outlet />
      </section>
    </div>
  )
}

import { useState } from 'react'
import { Link } from 'react-router'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import { ErrorMessage, PageHeader } from '../../components/Feedback'
import { Loader } from '../../components/Loader'
import { dayKey, formatMoney, formatTime } from '../../lib/format'
import { addDays, kyivToUtcIso } from '../../lib/kyivTime'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

export function AdminDashboardPage() {
  const [today] = useState(() => dayKey(new Date().toISOString()))
  const data = useAsync(async () => {
    const [todayBookings, upcoming, payments, slots, promotions, users] = await Promise.all([
      adminApi.bookings.list({ from: kyivToUtcIso(today, '00:00'), to: kyivToUtcIso(addDays(today, 1), '00:00') }),
      adminApi.bookings.list({ upcoming: true }),
      adminApi.payments.list('Succeeded'),
      catalogApi.slots({ from: kyivToUtcIso(today, '00:00'), to: kyivToUtcIso(addDays(today, 7), '00:00') }),
      catalogApi.promotions(),
      adminApi.users.list(),
    ])
    const monthStart = `${today.slice(0, 8)}01`
    const monthRevenue = payments.filter((p) => p.createdAt >= kyivToUtcIso(monthStart, '00:00')).reduce((sum, p) => sum + p.amount, 0)
    const capacity = slots.reduce((sum, s) => sum + s.capacity, 0)
    const booked = slots.reduce((sum, s) => sum + s.bookedCount, 0)
    return {
      today: todayBookings.filter((b) => b.status !== 'Cancelled').sort((a, b) => a.slot.startsAt.localeCompare(b.slot.startsAt)),
      pending: upcoming.filter((b) => b.status === 'Pending').length,
      upcomingConfirmed: upcoming.filter((b) => b.status === 'Confirmed').length,
      monthRevenue,
      occupancy: capacity > 0 ? Math.round((booked / capacity) * 100) : 0,
      slotsCount: slots.length,
      promotions: promotions.filter((p) => p.isRunning).length,
      clients: users.filter((u) => u.role === 'User').length,
    }
  }, [today])
  const lifecycle = useAction()
  const [lifecycleResult, setLifecycleResult] = useState<string | null>(null)

  const runLifecycle = async () => {
    let text = ''
    const ok = await lifecycle.run(async () => {
      const result = await adminApi.bookings.processLifecycle()
      text = `Скасовано неоплачених: ${result.expired}, завершено минулих: ${result.completed}.`
    })
    if (ok) {
      setLifecycleResult(text)
      data.reload()
    }
  }

  const stats = data.data

  return (
    <div className="stack-lg">
      <PageHeader title="Огляд" subtitle="Поточний стан сервісу" />
      {data.error && <ErrorMessage message={data.error} onRetry={data.reload} />}
      {!stats && data.loading && <Loader />}
      {stats && (
        <>
          <div className="stats">
            <Link to={`/admin/bookings?period=day&date=${today}`} className="card card-link stat">
              <span className="muted">Заняття сьогодні</span>
              <strong className="stat-value">{stats.today.length}</strong>
              <span className="muted">активних бронювань</span>
            </Link>
            <Link to="/admin/bookings" className="card card-link stat">
              <span className="muted">Майбутні бронювання</span>
              <strong className="stat-value">{stats.upcomingConfirmed}</strong>
              <span className="muted">ще {stats.pending} очікують оплати</span>
            </Link>
            <Link to="/admin/payments?status=Succeeded" className="card card-link stat">
              <span className="muted">Надходження за місяць</span>
              <strong className="stat-value">{formatMoney(stats.monthRevenue)}</strong>
              <span className="muted">успішні платежі</span>
            </Link>
            <Link to="/admin/schedule" className="card card-link stat">
              <span className="muted">Заповненість на 7 днів</span>
              <strong className="stat-value">{stats.occupancy}%</strong>
              <span className="muted">{stats.slotsCount} слотів у розкладі</span>
            </Link>
            <Link to="/admin/users" className="card card-link stat">
              <span className="muted">Клієнти</span>
              <strong className="stat-value">{stats.clients}</strong>
              <span className="muted">зареєстровано</span>
            </Link>
            <Link to="/admin/promotions" className="card card-link stat">
              <span className="muted">Акції</span>
              <strong className="stat-value">{stats.promotions}</strong>
              <span className="muted">діють зараз</span>
            </Link>
          </div>

          <section className="stack">
            <h2>Сьогодні</h2>
            {stats.today.length === 0 ? (
              <p className="muted">На сьогодні бронювань немає.</p>
            ) : (
              <div className="table-wrap">
                <table className="table">
                  <tbody>
                    {stats.today.map((booking) => (
                      <tr key={booking.id}>
                        <td className="slot-time-cell">{formatTime(booking.slot.startsAt)}</td>
                        <td>
                          <strong>{booking.slot.sectionName ?? `Оренда: ${booking.slot.hallName}`}</strong>
                          <span className="table-sub">
                            {booking.slot.hallName} · {booking.slot.sportCenterName}
                          </span>
                        </td>
                        <td>
                          {booking.userFullName}
                          <span className="table-sub">{booking.userEmail}</span>
                        </td>
                        <td>{booking.status === 'Pending' ? 'Очікує оплати' : booking.status === 'Completed' ? 'Відвідано' : 'Підтверджено'}</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </section>
        </>
      )}

      <section className="card stack">
        <h2>Обслуговування</h2>
        <p className="muted">
          Сервер автоматично скасовує неоплачені бронювання через 30 хвилин і завершує минулі заняття з нарахуванням бонусів. Кнопка запускає цю обробку негайно.
        </p>
        {lifecycle.error && <ErrorMessage message={lifecycle.error} />}
        {lifecycleResult && <p className="alert alert-success">{lifecycleResult}</p>}
        <div className="form-actions form-actions-start">
          <button type="button" className="button button-ghost" disabled={lifecycle.busy} onClick={runLifecycle}>
            Обробити бронювання зараз
          </button>
          <Link to="/admin/announcements" className="button button-ghost">
            Розсилка й нагадування
          </Link>
        </div>
      </section>
    </div>
  )
}

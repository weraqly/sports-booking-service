import { Link } from 'react-router'
import { bookingsApi, loyaltyApi, membershipsApi, notificationsApi } from '../../api/account'
import { useAuth } from '../../auth/useAuth'
import { BookingCard } from '../../components/BookingCard'
import { EmptyState, ErrorMessage } from '../../components/Feedback'
import { Loader } from '../../components/Loader'
import { cardTypeLabels, formatDate, formatDateTime, formatPoints, pluralize } from '../../lib/format'
import { useAsync } from '../../lib/useAsync'

export function OverviewPage() {
  const { user } = useAuth()
  const upcoming = useAsync(() => bookingsApi.list({ upcoming: true }), [])
  const card = useAsync(() => loyaltyApi.card(), [])
  const memberships = useAsync(() => membershipsApi.mine(), [])
  const notifications = useAsync(() => notificationsApi.list(true), [])

  const active = (upcoming.data ?? []).filter((b) => b.status === 'Pending' || b.status === 'Confirmed')
  const sorted = [...active].sort((a, b) => a.slot.startsAt.localeCompare(b.slot.startsAt))
  const activeMemberships = (memberships.data ?? []).filter((m) => m.isActive)

  return (
    <div className="stack-lg">
      <h1>Вітаємо, {user?.fullName.split(' ')[0]}!</h1>

      <div className="stats">
        <Link to="/account/loyalty" className="card card-link stat">
          <span className="muted">Картка {card.data ? cardTypeLabels[card.data.type] : ''}</span>
          <strong className="stat-value">{card.data ? formatPoints(card.data.bonusBalance) : '…'}</strong>
          <span className="muted">
            {card.data?.pointsToPremium != null ? `До Premium: ${formatPoints(card.data.pointsToPremium)}` : 'Бонусний баланс'}
          </span>
        </Link>
        <Link to="/account/bookings" className="card card-link stat">
          <span className="muted">Майбутні заняття</span>
          <strong className="stat-value">{upcoming.data ? active.length : '…'}</strong>
          <span className="muted">{sorted[0] ? `Найближче ${formatDateTime(sorted[0].slot.startsAt)}` : 'Немає записів'}</span>
        </Link>
        <Link to="/account/memberships" className="card card-link stat">
          <span className="muted">Активні абонементи</span>
          <strong className="stat-value">{memberships.data ? activeMemberships.length : '…'}</strong>
          <span className="muted">{activeMemberships[0] ? `${activeMemberships[0].title} до ${formatDate(activeMemberships[0].expiresAt)}` : 'Оформіть абонемент'}</span>
        </Link>
        <Link to="/account/notifications" className="card card-link stat">
          <span className="muted">Нові сповіщення</span>
          <strong className="stat-value">{notifications.data ? notifications.data.length : '…'}</strong>
          <span className="muted">{notifications.data?.[0]?.title ?? 'Усе прочитано'}</span>
        </Link>
      </div>

      <section className="stack">
        <div className="section-heading">
          <h2>Найближчі заняття</h2>
          <Link to="/account/bookings">Усі бронювання →</Link>
        </div>
        {upcoming.loading && !upcoming.data && <Loader />}
        {upcoming.error && <ErrorMessage message={upcoming.error} onRetry={upcoming.reload} />}
        {upcoming.data && sorted.length === 0 && (
          <EmptyState title="Поки немає бронювань">
            <Link to="/sections">Обрати секцію</Link> або <Link to="/halls">орендувати зал</Link>.
          </EmptyState>
        )}
        {sorted.slice(0, 3).map((booking) => (
          <BookingCard key={booking.id} booking={booking} />
        ))}
        {sorted.length > 3 && (
          <p className="muted">
            І ще {sorted.length - 3} {pluralize(sorted.length - 3, 'заняття', 'заняття', 'занять')}.
          </p>
        )}
      </section>
    </div>
  )
}

import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { adminApi, type AdminBookingQuery } from '../../api/admin'
import type { Booking, BookingStatus } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { SelectFilter } from '../../components/Filters'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { bookingStatusLabels, bookingStatusTones, formatDateTime, formatMoney, formatTimeRange, formatDayHeading } from '../../lib/format'
import { kyivToUtcIso } from '../../lib/kyivTime'
import { useAsync } from '../../lib/useAsync'

const statuses = Object.keys(bookingStatusLabels) as BookingStatus[]

export function AdminBookingsPage() {
  const [params, setParams] = useSearchParams()
  const status = (params.get('status') ?? '') as BookingStatus | ''
  const period = params.get('period') ?? 'upcoming'
  const date = params.get('date') ?? ''
  const userId = params.get('user') ?? ''

  const query: AdminBookingQuery = {
    status: status || undefined,
    upcoming: period === 'upcoming' ? true : undefined,
    from: period === 'day' && date ? kyivToUtcIso(date, '00:00') : undefined,
    to: period === 'day' && date ? kyivToUtcIso(date, '23:59') : undefined,
    userId: userId || undefined,
  }
  const bookings = useAsync(() => adminApi.bookings.list(query), [status, period, date, userId])
  const [cancelling, setCancelling] = useState<Booking | null>(null)
  const [completing, setCompleting] = useState<Booking | null>(null)
  const [reason, setReason] = useState('')

  const update = (next: Record<string, string>) => {
    const merged = { status, period, date, user: userId, ...next }
    setParams(Object.fromEntries(Object.entries(merged).filter(([, v]) => v)))
  }

  const list = [...(bookings.data ?? [])].sort((a, b) => a.slot.startsAt.localeCompare(b.slot.startsAt) * (period === 'upcoming' ? 1 : -1))
  const revenue = list.filter((b) => b.status === 'Confirmed' || b.status === 'Completed').reduce((sum, b) => sum + b.finalPrice, 0)

  return (
    <div className="stack">
      <PageHeader title="Бронювання" subtitle={bookings.data && `${list.length} шт. · підтверджено на ${formatMoney(revenue)}`} />
      <div className="filter-bar">
        <SelectFilter
          label="Статус"
          value={status}
          onChange={(value) => update({ status: value })}
          options={statuses.map((s) => ({ value: s, label: bookingStatusLabels[s] }))}
        />
        <label className="filter">
          <span className="filter-label">Період</span>
          <select value={period} onChange={(e) => update({ period: e.target.value })}>
            <option value="upcoming">Майбутні</option>
            <option value="all">Усі</option>
            <option value="day">За день</option>
          </select>
        </label>
        {userId && (
          <button type="button" className="button button-small button-ghost filter-reset" onClick={() => update({ user: '' })}>
            Усі клієнти
          </button>
        )}
        {period === 'day' && (
          <label className="filter">
            <span className="filter-label">День</span>
            <input type="date" value={date} onChange={(e) => update({ date: e.target.value })} />
          </label>
        )}
      </div>
      {bookings.loading && !bookings.data && <Loader />}
      {bookings.error && <ErrorMessage message={bookings.error} onRetry={bookings.reload} />}
      {bookings.data && list.length === 0 && <EmptyState title="Бронювань не знайдено" />}
      {list.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Заняття</th>
                <th>Клієнт</th>
                <th>Статус</th>
                <th className="num">Сума</th>
                <th>Створено</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {list.map((booking) => (
                <tr key={booking.id}>
                  <td>
                    <strong>{booking.slot.sectionName ?? `Оренда: ${booking.slot.hallName}`}</strong>
                    <span className="table-sub first-upper">
                      {formatDayHeading(booking.slot.startsAt)}, {formatTimeRange(booking.slot.startsAt, booking.slot.endsAt)} · {booking.slot.sportCenterName}
                    </span>
                  </td>
                  <td>
                    {booking.userFullName}
                    <span className="table-sub">{booking.userEmail}</span>
                  </td>
                  <td>
                    <Badge tone={bookingStatusTones[booking.status]}>{bookingStatusLabels[booking.status]}</Badge>
                    {booking.cancellationReason && <span className="table-sub">{booking.cancellationReason}</span>}
                  </td>
                  <td className="num">
                    {formatMoney(booking.finalPrice)}
                    {booking.membershipId && <span className="table-sub">абонемент</span>}
                    {booking.bonusPointsUsed > 0 && <span className="table-sub">−{booking.bonusPointsUsed} балів</span>}
                  </td>
                  <td>{formatDateTime(booking.createdAt)}</td>
                  <td className="row-actions">
                    {booking.status === 'Confirmed' && (
                      <button type="button" className="link-button" onClick={() => setCompleting(booking)}>
                        Відвідано
                      </button>
                    )}
                    {(booking.status === 'Pending' || booking.status === 'Confirmed') && (
                      <button
                        type="button"
                        className="link-button link-danger"
                        onClick={() => {
                          setReason('')
                          setCancelling(booking)
                        }}
                      >
                        Скасувати
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {completing && (
        <ConfirmDialog
          title="Позначити як відвідане?"
          confirmLabel="Відвідано"
          onConfirm={() => adminApi.bookings.complete(completing.id)}
          onClose={() => setCompleting(null)}
          onDone={bookings.reload}
        >
          {completing.userFullName} — {completing.slot.sectionName ?? completing.slot.hallName}, {formatDateTime(completing.slot.startsAt)}. Клієнт отримає бонусні бали.
        </ConfirmDialog>
      )}
      {cancelling && (
        <ConfirmDialog
          title="Скасувати бронювання?"
          confirmLabel="Скасувати бронювання"
          danger
          onConfirm={() => adminApi.bookings.cancel(cancelling.id, reason.trim() || null)}
          onClose={() => setCancelling(null)}
          onDone={bookings.reload}
        >
          <div className="stack">
            <p>
              {cancelling.userFullName} — {cancelling.slot.sectionName ?? cancelling.slot.hallName}, {formatDateTime(cancelling.slot.startsAt)}.
              {cancelling.status === 'Confirmed' && cancelling.finalPrice > 0 && ' Оплату буде повернено.'} Клієнт отримає сповіщення.
            </p>
            <FormField label="Причина">
              <textarea rows={2} maxLength={500} value={reason} onChange={(e) => setReason(e.target.value)} placeholder="Наприклад: технічні роботи в залі" />
            </FormField>
          </div>
        </ConfirmDialog>
      )}
    </div>
  )
}

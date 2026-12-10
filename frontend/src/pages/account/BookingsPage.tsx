import { useState } from 'react'
import { Link } from 'react-router'
import { bookingsApi, type BookingListQuery } from '../../api/account'
import { errorMessage } from '../../api/client'
import type { Booking, BookingStatus } from '../../api/types'
import { BookingCard } from '../../components/BookingCard'
import { EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { PaymentForm } from '../../components/PaymentForm'
import { bookingStatusLabels, formatDateTime } from '../../lib/format'
import { useAsync } from '../../lib/useAsync'

type View = 'upcoming' | 'all' | BookingStatus

const views: { value: View; label: string }[] = [
  { value: 'upcoming', label: 'Майбутні' },
  { value: 'all', label: 'Усі' },
  { value: 'Pending', label: bookingStatusLabels.Pending },
  { value: 'Completed', label: bookingStatusLabels.Completed },
  { value: 'Cancelled', label: bookingStatusLabels.Cancelled },
]

function toQuery(view: View): BookingListQuery {
  if (view === 'upcoming') return { upcoming: true }
  if (view === 'all') return {}
  return { status: view }
}

export function BookingsPage() {
  const [view, setView] = useState<View>('upcoming')
  const bookings = useAsync(() => bookingsApi.list(toQuery(view)), [view])
  const [paying, setPaying] = useState<Booking | null>(null)
  const [cancelling, setCancelling] = useState<Booking | null>(null)
  const [reason, setReason] = useState('')
  const [busyId, setBusyId] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [message, setMessage] = useState<string | null>(null)

  const run = async (booking: Booking, action: () => Promise<unknown>, success: string) => {
    setBusyId(booking.id)
    setError(null)
    setMessage(null)
    try {
      await action()
      setMessage(success)
      bookings.reload()
      return true
    } catch (reason) {
      setError(errorMessage(reason))
      return false
    } finally {
      setBusyId(null)
    }
  }

  const list = view === 'upcoming' ? [...(bookings.data ?? [])].sort((a, b) => a.slot.startsAt.localeCompare(b.slot.startsAt)) : bookings.data ?? []

  return (
    <div className="stack">
      <PageHeader title="Мої бронювання" subtitle="Неоплачені бронювання автоматично скасовуються через 30 хвилин" />
      <div className="segmented" role="tablist">
        {views.map((item) => (
          <button
            key={item.value}
            type="button"
            role="tab"
            aria-selected={view === item.value}
            className={`segment${view === item.value ? ' segment-active' : ''}`}
            onClick={() => setView(item.value)}
          >
            {item.label}
          </button>
        ))}
      </div>
      {message && <p className="alert alert-success">{message}</p>}
      {error && <ErrorMessage message={error} />}
      {bookings.loading && !bookings.data && <Loader />}
      {bookings.error && <ErrorMessage message={bookings.error} onRetry={bookings.reload} />}
      {bookings.data && list.length === 0 && (
        <EmptyState title="Бронювань немає">
          <Link to="/sections">Обрати секцію</Link> або <Link to="/halls">орендувати зал</Link>.
        </EmptyState>
      )}
      {list.map((booking) => (
        <BookingCard
          key={booking.id}
          booking={booking}
          busy={busyId === booking.id}
          onPay={() => setPaying(booking)}
          onConfirm={() => run(booking, () => bookingsApi.confirm(booking.id), 'Бронювання підтверджено.')}
          onCancel={() => {
            setReason('')
            setCancelling(booking)
          }}
        />
      ))}

      {paying && (
        <Modal title="Оплата бронювання" onClose={() => setPaying(null)}>
          <PaymentForm
            amount={paying.finalPrice}
            onPay={async (token) => {
              await bookingsApi.pay(paying.id, token)
              setPaying(null)
              setMessage('Оплату прийнято, бронювання підтверджено.')
              bookings.reload()
            }}
          />
        </Modal>
      )}

      {cancelling && (
        <Modal title="Скасувати бронювання?" onClose={() => setCancelling(null)}>
          <div className="stack">
            <p>
              {cancelling.slot.sectionName ?? cancelling.slot.hallName}, {formatDateTime(cancelling.slot.startsAt)}.
              {cancelling.status === 'Confirmed' && cancelling.finalPrice > 0 && ' Кошти буде повернено на картку.'}
              {cancelling.bonusPointsUsed > 0 && ' Використані бонуси повернуться на баланс.'}
              {cancelling.membershipId && ' Відвідування повернеться на абонемент.'}
            </p>
            <label className="field">
              <span className="field-label">Причина</span>
              <textarea rows={2} maxLength={500} value={reason} onChange={(e) => setReason(e.target.value)} placeholder="Необовʼязково" />
            </label>
            <div className="form-actions">
              <button type="button" className="button button-ghost" onClick={() => setCancelling(null)}>
                Не скасовувати
              </button>
              <button
                type="button"
                className="button button-danger"
                disabled={busyId === cancelling.id}
                onClick={async () => {
                  const target = cancelling
                  if (await run(target, () => bookingsApi.cancel(target.id, reason.trim() || null), 'Бронювання скасовано.')) setCancelling(null)
                }}
              >
                Скасувати бронювання
              </button>
            </div>
          </div>
        </Modal>
      )}
    </div>
  )
}

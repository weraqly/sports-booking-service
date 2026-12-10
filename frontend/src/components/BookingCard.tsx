import type { Booking } from '../api/types'
import { bookingStatusLabels, bookingStatusTones, formatDateTime, formatDayHeading, formatMoney, formatPoints, formatTimeRange } from '../lib/format'
import { Badge } from './Feedback'

interface BookingCardProps {
  booking: Booking
  onPay?: () => void
  onConfirm?: () => void
  onCancel?: () => void
  busy?: boolean
}

export function BookingCard({ booking, onPay, onConfirm, onCancel, busy }: BookingCardProps) {
  const { slot } = booking
  const isFreePending = booking.status === 'Pending' && booking.finalPrice === 0

  return (
    <article className="card booking-card">
      <div className="booking-card-main">
        <div className="card-tags">
          <Badge tone={bookingStatusTones[booking.status]}>{bookingStatusLabels[booking.status]}</Badge>
          <Badge>{slot.sportTypeName}</Badge>
          {booking.membershipId && <Badge tone="accent">За абонементом</Badge>}
        </div>
        <h3 className="card-title">{slot.sectionName ?? `Оренда: ${slot.hallName}`}</h3>
        <p className="booking-when">
          {formatDayHeading(slot.startsAt)}, {formatTimeRange(slot.startsAt, slot.endsAt)}
        </p>
        <p className="muted card-meta">
          {slot.sportCenterName} · {slot.hallName}
          {slot.trainerName && ` · тренер ${slot.trainerName}`}
        </p>
        {booking.notes && <p className="card-text">«{booking.notes}»</p>}
        {booking.status === 'Cancelled' && (
          <p className="muted card-meta">
            Скасовано {booking.cancelledAt && formatDateTime(booking.cancelledAt)}
            {booking.cancellationReason && `: ${booking.cancellationReason}`}
          </p>
        )}
      </div>
      <div className="booking-card-side">
        <div className="booking-price">
          {booking.discountAmount > 0 && <span className="price-old">{formatMoney(booking.basePrice)}</span>}
          <strong>{booking.finalPrice === 0 ? 'Безкоштовно' : formatMoney(booking.finalPrice)}</strong>
          {booking.bonusPointsUsed > 0 && <span className="muted">−{formatPoints(booking.bonusPointsUsed)}</span>}
          {booking.bonusPointsEarned > 0 && <span className="points-earned">+{formatPoints(booking.bonusPointsEarned)}</span>}
        </div>
        <div className="booking-actions">
          {booking.requiresPayment && onPay && (
            <button type="button" className="button button-small" onClick={onPay} disabled={busy}>
              Оплатити
            </button>
          )}
          {isFreePending && onConfirm && (
            <button type="button" className="button button-small" onClick={onConfirm} disabled={busy}>
              Підтвердити
            </button>
          )}
          {booking.canCancel && onCancel && (
            <button type="button" className="button button-small button-ghost" onClick={onCancel} disabled={busy}>
              Скасувати
            </button>
          )}
        </div>
      </div>
    </article>
  )
}

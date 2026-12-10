import { useEffect, useState } from 'react'
import { Link } from 'react-router'
import { bookingsApi, loyaltyApi } from '../api/account'
import { errorMessage } from '../api/client'
import type { Booking, TimeSlot } from '../api/types'
import { formatDayHeading, formatMoney, formatPoints, formatTimeRange } from '../lib/format'
import { useAsync } from '../lib/useAsync'
import { ErrorMessage } from './Feedback'
import { Loader } from './Loader'
import { Modal } from './Modal'
import { PaymentForm } from './PaymentForm'
import { PriceBreakdown } from './PriceBreakdown'

type Step = 'review' | 'payment' | 'done'

export function BookingDialog({ slot, onClose, onBooked }: { slot: TimeSlot; onClose: () => void; onBooked?: () => void }) {
  const [step, setStep] = useState<Step>('review')
  const [booking, setBooking] = useState<Booking | null>(null)
  const [notes, setNotes] = useState('')
  const [points, setPoints] = useState(0)
  const [pointsInput, setPointsInput] = useState('0')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  const card = useAsync(() => loyaltyApi.card(), [])
  const maxQuote = useAsync(() => bookingsApi.quote(slot.id, 1_000_000), [slot.id])
  const quote = useAsync(() => bookingsApi.quote(slot.id, points), [slot.id, points])
  const maxPoints = maxQuote.data?.bonusPointsUsed ?? 0

  useEffect(() => {
    const timer = setTimeout(() => {
      const parsed = Math.max(0, Math.min(maxPoints, Number.parseInt(pointsInput, 10) || 0))
      setPoints(parsed)
    }, 300)
    return () => clearTimeout(timer)
  }, [pointsInput, maxPoints])

  const finish = (result: Booking) => {
    setBooking(result)
    setStep('done')
    onBooked?.()
  }

  const handleBook = async () => {
    setSubmitting(true)
    setError(null)
    try {
      const created = await bookingsApi.create(slot.id, notes.trim() || null, points)
      setBooking(created)
      onBooked?.()
      if (created.requiresPayment) {
        setStep('payment')
      } else {
        finish(await bookingsApi.confirm(created.id))
      }
    } catch (reason) {
      setError(errorMessage(reason))
    } finally {
      setSubmitting(false)
    }
  }

  const title = slot.sectionName ?? `Оренда: ${slot.hallName}`

  return (
    <Modal title={step === 'done' ? 'Бронювання підтверджено' : step === 'payment' ? 'Оплата' : 'Бронювання'} onClose={onClose}>
      <div className="booking-summary">
        <strong>{title}</strong>
        <span className="muted">
          {formatDayHeading(slot.startsAt)}, {formatTimeRange(slot.startsAt, slot.endsAt)} · {slot.sportCenterName}
          {slot.trainerName && ` · тренер ${slot.trainerName}`}
        </span>
      </div>

      {step === 'review' && (
        <div className="stack">
          {error && <ErrorMessage message={error} />}
          {maxPoints > 0 && card.data && (
            <label className="field">
              <span className="field-label">Оплатити бонусами</span>
              <div className="points-input">
                <input
                  type="range"
                  min={0}
                  max={maxPoints}
                  value={Math.min(Number(pointsInput) || 0, maxPoints)}
                  onChange={(e) => setPointsInput(e.target.value)}
                />
                <input type="number" min={0} max={maxPoints} value={pointsInput} onChange={(e) => setPointsInput(e.target.value)} />
              </div>
              <span className="field-hint">
                Баланс: {formatPoints(card.data.bonusBalance)}. Можна використати до {formatPoints(maxPoints)} ({card.data.maxBonusSharePercent}% ціни), 1 бал = 1 грн.
              </span>
            </label>
          )}
          {quote.data ? <PriceBreakdown quote={quote.data} /> : quote.error ? <ErrorMessage message={quote.error} /> : <Loader />}
          <label className="field">
            <span className="field-label">Коментар</span>
            <textarea rows={2} maxLength={1000} value={notes} onChange={(e) => setNotes(e.target.value)} placeholder="Необовʼязково" />
          </label>
          <div className="form-actions">
            <button type="button" className="button button-ghost" onClick={onClose}>
              Скасувати
            </button>
            <button type="button" className="button" onClick={handleBook} disabled={submitting || quote.loading || !quote.data}>
              {submitting ? 'Бронювання…' : quote.data && quote.data.finalPrice > 0 ? 'Забронювати й оплатити' : 'Забронювати'}
            </button>
          </div>
        </div>
      )}

      {step === 'payment' && booking && (
        <PaymentForm
          amount={booking.finalPrice}
          onPay={async (token) => finish((await bookingsApi.pay(booking.id, token)).booking)}
          onLater={onClose}
        />
      )}

      {step === 'done' && booking && (
        <div className="stack">
          <p className="alert alert-success">
            Місце заброньовано{booking.finalPrice > 0 ? `, сплачено ${formatMoney(booking.finalPrice)}` : ''}. Нагадування надійде за добу до заняття.
          </p>
          {booking.bonusPointsUsed > 0 && <p className="muted">Використано {formatPoints(booking.bonusPointsUsed)}.</p>}
          <div className="form-actions">
            <button type="button" className="button button-ghost" onClick={onClose}>
              Закрити
            </button>
            <Link to="/account/bookings" className="button">
              Мої бронювання
            </Link>
          </div>
        </div>
      )}
    </Modal>
  )
}

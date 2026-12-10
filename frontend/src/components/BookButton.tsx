import { useState } from 'react'
import { useLocation, useNavigate } from 'react-router'
import type { TimeSlot } from '../api/types'
import { useAuth } from '../auth/useAuth'
import { BookingDialog } from './BookingDialog'

export function BookButton({ slot, onBooked }: { slot: TimeSlot; onBooked?: () => void }) {
  const { user, isAdmin } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [open, setOpen] = useState(false)

  if (isAdmin) return null

  const handleClick = () => {
    if (!user) {
      navigate(`/login?redirect=${encodeURIComponent(location.pathname)}`)
      return
    }
    setOpen(true)
  }

  return (
    <>
      <button type="button" className="button button-small" disabled={slot.freePlaces === 0} onClick={handleClick}>
        {slot.freePlaces === 0 ? 'Немає місць' : 'Забронювати'}
      </button>
      {open && <BookingDialog slot={slot} onClose={() => setOpen(false)} onBooked={onBooked} />}
    </>
  )
}

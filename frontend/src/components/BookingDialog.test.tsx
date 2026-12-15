import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { createMemoryRouter, RouterProvider } from 'react-router'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { bookingsApi, loyaltyApi } from '../api/account'
import type { Booking, LoyaltyCard, PriceQuote, TimeSlot } from '../api/types'
import { BookingDialog } from './BookingDialog'

vi.mock('../api/account', () => ({
  bookingsApi: { quote: vi.fn(), create: vi.fn(), confirm: vi.fn(), pay: vi.fn() },
  loyaltyApi: { card: vi.fn() },
}))

const slot: TimeSlot = {
  id: 'slot-1',
  startsAt: '2026-12-19T10:00:00Z',
  endsAt: '2026-12-19T11:00:00Z',
  type: 'Section',
  price: 400,
  capacity: 4,
  bookedCount: 1,
  freePlaces: 3,
  hallId: 'hall',
  hallName: 'Тенісний корт',
  hallType: 'Court',
  sportCenterId: 'center',
  sportCenterName: 'SportLife Центр',
  sportTypeId: 'tennis',
  sportTypeName: 'Теніс',
  sectionId: 'section',
  sectionName: 'Теніс з тренером',
  trainerName: 'Марія Гнатюк',
}

const card = { bonusBalance: 150, maxBonusSharePercent: 50 } as LoyaltyCard

function quote(points: number): PriceQuote {
  const used = Math.min(points, 150, 200)
  return {
    timeSlotId: slot.id,
    basePrice: 400,
    discountAmount: used,
    finalPrice: 400 - used,
    adjustments: used > 0 ? [{ code: 'bonus', description: `Оплата бонусами: ${used} балів`, amount: used }] : [],
    membershipId: null,
    promotionId: null,
    bonusPointsUsed: used,
  }
}

function booking(overrides: Partial<Booking>): Booking {
  return {
    id: 'booking-1',
    status: 'Pending',
    finalPrice: 400,
    bonusPointsUsed: 0,
    requiresPayment: true,
    slot,
    ...overrides,
  } as Booking
}

function renderDialog(onBooked = vi.fn()) {
  const router = createMemoryRouter([{ path: '/', element: <BookingDialog slot={slot} onClose={vi.fn()} onBooked={onBooked} /> }])
  render(<RouterProvider router={router} />)
  return onBooked
}

describe('BookingDialog', () => {
  beforeEach(() => {
    vi.mocked(loyaltyApi.card).mockResolvedValue(card)
    vi.mocked(bookingsApi.quote).mockImplementation(async (_id, points = 0) => quote(points))
  })

  it('books with bonus points and pays with a test card', async () => {
    vi.mocked(bookingsApi.create).mockResolvedValue(booking({ finalPrice: 300, bonusPointsUsed: 100 }))
    vi.mocked(bookingsApi.pay).mockResolvedValue({
      payment: {} as never,
      booking: booking({ status: 'Confirmed', finalPrice: 300, bonusPointsUsed: 100, requiresPayment: false }),
    })
    const onBooked = renderDialog()

    const points = await screen.findByRole('spinbutton')
    await userEvent.clear(points)
    await userEvent.type(points, '100')
    expect(await screen.findByText('Оплата бонусами: 100 балів')).toBeTruthy()

    await userEvent.click(screen.getByRole('button', { name: 'Забронювати й оплатити' }))
    expect(bookingsApi.create).toHaveBeenCalledWith('slot-1', null, 100)

    await userEvent.click(await screen.findByRole('button', { name: /Сплатити/ }))
    expect(bookingsApi.pay).toHaveBeenCalledWith('booking-1', 'tok_visa')
    expect(await screen.findByText(/Місце заброньовано, сплачено 300/)).toBeTruthy()
    expect(onBooked).toHaveBeenCalled()
  })

  it('does not let the user spend more points than allowed', async () => {
    renderDialog()

    const points = await screen.findByRole('spinbutton')
    await userEvent.clear(points)
    await userEvent.type(points, '9999')

    await waitFor(() => expect(bookingsApi.quote).toHaveBeenLastCalledWith('slot-1', 150))
  })

  it('confirms a free booking without the payment step', async () => {
    vi.mocked(bookingsApi.quote).mockResolvedValue({ ...quote(0), finalPrice: 0, membershipId: 'membership' })
    vi.mocked(bookingsApi.create).mockResolvedValue(booking({ finalPrice: 0, requiresPayment: false }))
    vi.mocked(bookingsApi.confirm).mockResolvedValue(booking({ status: 'Confirmed', finalPrice: 0, requiresPayment: false }))
    renderDialog()

    await userEvent.click(await screen.findByRole('button', { name: 'Забронювати' }))

    expect(await screen.findByText(/Місце заброньовано\./)).toBeTruthy()
    expect(bookingsApi.confirm).toHaveBeenCalledWith('booking-1')
    expect(bookingsApi.pay).not.toHaveBeenCalled()
  })
})

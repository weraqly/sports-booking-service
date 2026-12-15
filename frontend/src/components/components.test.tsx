import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { AxiosError, AxiosHeaders, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios'
import { describe, expect, it, vi } from 'vitest'
import type { PriceQuote } from '../api/types'
import { ConfirmDialog } from './ConfirmDialog'
import { PaymentForm } from './PaymentForm'
import { PriceBreakdown } from './PriceBreakdown'

const normalize = (text: string | null) => text?.replace(/\s/g, ' ')

function declined() {
  const config = { headers: new AxiosHeaders() } as InternalAxiosRequestConfig
  const response = { status: 402, data: { code: 'card_declined' }, statusText: '', headers: {}, config } as AxiosResponse
  return new AxiosError('Payment declined', 'ERR_BAD_REQUEST', config, null, response)
}

describe('PriceBreakdown', () => {
  const quote: PriceQuote = {
    timeSlotId: 'slot',
    basePrice: 450,
    discountAmount: 167.5,
    finalPrice: 282.5,
    adjustments: [
      { code: 'promotion', description: 'Акція «Зимовий старт» −15%', amount: 67.5 },
      { code: 'bonus', description: 'Оплата бонусами: 100 балів', amount: 100 },
    ],
    membershipId: null,
    promotionId: 'promo',
    bonusPointsUsed: 100,
  }

  it('lists every discount and the final price', () => {
    const { container } = render(<PriceBreakdown quote={quote} />)

    expect(screen.getByText('Акція «Зимовий старт» −15%')).toBeTruthy()
    expect(screen.getByText('Оплата бонусами: 100 балів')).toBeTruthy()
    expect(normalize(container.textContent)).toContain('До сплати282,5 грн')
  })

  it('shows a free booking', () => {
    render(<PriceBreakdown quote={{ ...quote, finalPrice: 0 }} />)

    expect(screen.getByText('Безкоштовно')).toBeTruthy()
  })
})

describe('PaymentForm', () => {
  it('pays with the selected test card', async () => {
    const onPay = vi.fn().mockResolvedValue(undefined)
    render(<PaymentForm amount={282.5} onPay={onPay} />)

    await userEvent.click(screen.getByLabelText(/без коштів/))
    await userEvent.click(screen.getByRole('button', { name: /Сплатити/ }))

    expect(onPay).toHaveBeenCalledWith('tok_insufficient_funds')
  })

  it('shows a declined payment and lets the user retry', async () => {
    const onPay = vi.fn().mockRejectedValueOnce(declined()).mockResolvedValueOnce(undefined)
    render(<PaymentForm amount={100} onPay={onPay} />)

    await userEvent.click(screen.getByRole('button', { name: /Сплатити/ }))
    expect(await screen.findByRole('alert')).toBeTruthy()
    expect(screen.getByRole('alert').textContent).toBe('Картку відхилено.')

    await userEvent.click(screen.getByRole('button', { name: /Сплатити/ }))
    expect(onPay).toHaveBeenNthCalledWith(2, 'tok_visa')
  })

  it('offers to pay later only when allowed', async () => {
    const onLater = vi.fn()
    const { rerender } = render(<PaymentForm amount={100} onPay={vi.fn()} />)
    expect(screen.queryByText('Оплатити пізніше')).toBeNull()

    rerender(<PaymentForm amount={100} onPay={vi.fn()} onLater={onLater} />)
    await userEvent.click(screen.getByText('Оплатити пізніше'))
    expect(onLater).toHaveBeenCalledOnce()
  })
})

describe('ConfirmDialog', () => {
  it('runs the action, then reports completion and closes', async () => {
    const onConfirm = vi.fn().mockResolvedValue(undefined)
    const onDone = vi.fn()
    const onClose = vi.fn()
    render(
      <ConfirmDialog title="Видалити?" confirmLabel="Видалити" onConfirm={onConfirm} onDone={onDone} onClose={onClose}>
        Текст
      </ConfirmDialog>,
    )

    await userEvent.click(screen.getByRole('button', { name: 'Видалити' }))

    await waitFor(() => expect(onClose).toHaveBeenCalledOnce())
    expect(onConfirm).toHaveBeenCalledOnce()
    expect(onDone).toHaveBeenCalledOnce()
  })

  it('stays open and shows the error when the action fails', async () => {
    const config = { headers: new AxiosHeaders() } as InternalAxiosRequestConfig
    const response = { status: 409, data: { detail: 'Delete or move the halls of this center first.' }, statusText: '', headers: {}, config } as AxiosResponse
    const onConfirm = vi.fn().mockRejectedValue(new AxiosError('Conflict', 'ERR_BAD_REQUEST', config, null, response))
    const onClose = vi.fn()
    render(
      <ConfirmDialog title="Видалити центр?" confirmLabel="Видалити" onConfirm={onConfirm} onClose={onClose}>
        Текст
      </ConfirmDialog>,
    )

    await userEvent.click(screen.getByRole('button', { name: 'Видалити' }))

    expect((await screen.findByRole('alert')).textContent).toBe('Спочатку видаліть зали цього центру.')
    expect(onClose).not.toHaveBeenCalled()
  })

  it('closes on Escape and on Cancel', async () => {
    const onClose = vi.fn()
    render(
      <ConfirmDialog title="Підтвердити?" confirmLabel="Так" onConfirm={vi.fn()} onClose={onClose}>
        Текст
      </ConfirmDialog>,
    )

    await userEvent.keyboard('{Escape}')
    await userEvent.click(screen.getByRole('button', { name: 'Скасувати' }))

    expect(onClose).toHaveBeenCalledTimes(2)
  })
})

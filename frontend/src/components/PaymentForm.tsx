import { useState, type FormEvent } from 'react'
import { errorMessage } from '../api/client'
import { formatMoney } from '../lib/format'
import { ErrorMessage } from './Feedback'

const testCards = [
  { token: 'tok_visa', label: 'Тестова картка Visa', hint: 'Оплата пройде успішно' },
  { token: 'tok_declined', label: 'Тестова картка, яку відхилить банк', hint: 'Перевірка обробки відмови' },
  { token: 'tok_insufficient_funds', label: 'Тестова картка без коштів', hint: 'Недостатньо коштів' },
]

interface PaymentFormProps {
  amount: number
  onPay: (cardToken: string) => Promise<void>
  onLater?: () => void
}

export function PaymentForm({ amount, onPay, onLater }: PaymentFormProps) {
  const [token, setToken] = useState(testCards[0].token)
  const [error, setError] = useState<string | null>(null)
  const [paying, setPaying] = useState(false)

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setPaying(true)
    setError(null)
    try {
      await onPay(token)
    } catch (reason) {
      setError(errorMessage(reason))
    } finally {
      setPaying(false)
    }
  }

  return (
    <form className="stack" onSubmit={handleSubmit}>
      <p className="note">Навчальний платіжний шлюз FakePay: справжні дані картки не потрібні, гроші не списуються.</p>
      {error && <ErrorMessage message={error} />}
      <fieldset className="choice-list">
        <legend className="field-label">Спосіб оплати</legend>
        {testCards.map((card) => (
          <label key={card.token} className={`choice${token === card.token ? ' choice-selected' : ''}`}>
            <input type="radio" name="card" value={card.token} checked={token === card.token} onChange={() => setToken(card.token)} />
            <span>
              <strong>{card.label}</strong>
              <span className="muted">{card.hint}</span>
            </span>
          </label>
        ))}
      </fieldset>
      <div className="form-actions">
        {onLater && (
          <button type="button" className="button button-ghost" onClick={onLater} disabled={paying}>
            Оплатити пізніше
          </button>
        )}
        <button type="submit" className="button" disabled={paying}>
          {paying ? 'Оплата…' : `Сплатити ${formatMoney(amount)}`}
        </button>
      </div>
    </form>
  )
}

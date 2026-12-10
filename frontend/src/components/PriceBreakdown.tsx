import type { PriceQuote } from '../api/types'
import { formatMoney } from '../lib/format'

export function PriceBreakdown({ quote }: { quote: PriceQuote }) {
  return (
    <dl className="price-breakdown">
      <dt>Ціна</dt>
      <dd>{formatMoney(quote.basePrice)}</dd>
      {quote.adjustments.map((adjustment) => (
        <div key={adjustment.code} className="price-row-discount">
          <dt>{adjustment.description}</dt>
          <dd>−{formatMoney(adjustment.amount)}</dd>
        </div>
      ))}
      <dt className="price-total">До сплати</dt>
      <dd className="price-total">{quote.finalPrice === 0 ? 'Безкоштовно' : formatMoney(quote.finalPrice)}</dd>
    </dl>
  )
}

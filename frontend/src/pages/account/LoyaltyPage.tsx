import { loyaltyApi } from '../../api/account'
import type { LoyaltyCardType } from '../../api/types'
import { EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { Loader } from '../../components/Loader'
import { bonusTransactionLabels, cardTypeLabels, formatDate, formatDateTime, formatPoints } from '../../lib/format'
import { useAsync } from '../../lib/useAsync'

const cardTypes: LoyaltyCardType[] = ['Standard', 'Premium', 'Corporate']

export function LoyaltyPage() {
  const card = useAsync(() => loyaltyApi.card(), [])
  const transactions = useAsync(() => loyaltyApi.transactions(), [])
  const benefits = useAsync(() => loyaltyApi.benefits(), [])

  if (!card.data && card.loading) return <Loader />
  if (!card.data) return <ErrorMessage message={card.error ?? 'Не вдалося завантажити картку.'} onRetry={card.reload} />

  const data = card.data
  const threshold = data.pointsToPremium != null ? data.totalEarned + data.pointsToPremium : null
  const progress = threshold ? Math.min(100, Math.round((data.totalEarned / threshold) * 100)) : 100

  return (
    <div className="stack-lg">
      <PageHeader title="Картка лояльності" />
      <div className="loyalty-top">
        <div className={`loyalty-card loyalty-card-${data.type.toLowerCase()}`}>
          <span className="loyalty-card-brand">SportsBooking</span>
          <span className="loyalty-card-type">{cardTypeLabels[data.type]}</span>
          <span className="loyalty-card-balance">{formatPoints(data.bonusBalance)}</span>
          <span className="loyalty-card-number">{data.number}</span>
          <span className="loyalty-card-since">з {formatDate(data.issuedAt)}</span>
        </div>
        <div className="card stack">
          <h3>Ваші переваги</h3>
          <ul className="benefits">
            <li>Знижка на заняття: {data.benefits.discountPercent}%</li>
            <li>
              Бонуси за заняття: {formatPoints(data.benefits.pointsPerBooking)} + {data.benefits.bonusPercent}% від сплаченої суми
            </li>
            <li>Оплата бонусами до {data.maxBonusSharePercent}% ціни, 1 бал = 1 грн</li>
            {data.benefits.freePoolAccess && <li>Безкоштовне відвідування басейну</li>}
          </ul>
          {threshold && (
            <div className="stack-sm">
              <div className="progress" aria-label="Прогрес до Premium">
                <span style={{ width: `${progress}%` }} />
              </div>
              <span className="muted">
                Зароблено {formatPoints(data.totalEarned)} з {threshold}. Ще {formatPoints(data.pointsToPremium!)} — і картка стане Premium.
              </span>
            </div>
          )}
        </div>
      </div>

      {benefits.data && (
        <section className="stack">
          <h2>Порівняння карток</h2>
          <div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th>Картка</th>
                  <th>Знижка</th>
                  <th>Бали за заняття</th>
                  <th>Басейн</th>
                  <th>Як отримати</th>
                </tr>
              </thead>
              <tbody>
                {cardTypes.map((type) => (
                  <tr key={type} className={type === data.type ? 'row-current' : undefined}>
                    <td>{cardTypeLabels[type]}</td>
                    <td>{benefits.data![type].discountPercent}%</td>
                    <td>
                      {benefits.data![type].pointsPerBooking} + {benefits.data![type].bonusPercent}%
                    </td>
                    <td>{benefits.data![type].freePoolAccess ? 'Безкоштовно' : 'За тарифом'}</td>
                    <td>{type === 'Standard' ? 'Під час реєстрації' : type === 'Premium' ? 'Автоматично після 500 балів' : 'З корпоративним абонементом'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </section>
      )}

      <section className="stack">
        <h2>Історія балів</h2>
        {transactions.data?.length === 0 && <EmptyState title="Операцій ще немає" />}
        {transactions.data && transactions.data.length > 0 && (
          <div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th>Дата</th>
                  <th>Операція</th>
                  <th>Опис</th>
                  <th className="num">Бали</th>
                </tr>
              </thead>
              <tbody>
                {transactions.data.map((transaction) => (
                  <tr key={transaction.id}>
                    <td>{formatDateTime(transaction.createdAt)}</td>
                    <td>{bonusTransactionLabels[transaction.type]}</td>
                    <td>{transaction.description}</td>
                    <td className={`num ${transaction.points > 0 ? 'positive' : 'negative'}`}>
                      {transaction.points > 0 ? '+' : ''}
                      {transaction.points}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  )
}

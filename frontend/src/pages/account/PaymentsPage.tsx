import { paymentsApi } from '../../api/account'
import type { PaymentStatus } from '../../api/types'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { Loader } from '../../components/Loader'
import { formatDateTime, formatMoney, paymentStatusLabels } from '../../lib/format'
import { useAsync } from '../../lib/useAsync'

const tones: Record<PaymentStatus, 'success' | 'danger' | 'warning' | 'neutral'> = {
  Succeeded: 'success',
  Failed: 'danger',
  Pending: 'warning',
  Refunded: 'neutral',
}

export function PaymentsPage() {
  const payments = useAsync(() => paymentsApi.mine(), [])

  return (
    <div className="stack">
      <PageHeader title="Платежі" />
      {payments.loading && !payments.data && <Loader />}
      {payments.error && <ErrorMessage message={payments.error} onRetry={payments.reload} />}
      {payments.data?.length === 0 && <EmptyState title="Платежів ще не було" />}
      {payments.data && payments.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Дата</th>
                <th>Призначення</th>
                <th>Статус</th>
                <th>Транзакція</th>
                <th className="num">Сума</th>
              </tr>
            </thead>
            <tbody>
              {payments.data.map((payment) => (
                <tr key={payment.id}>
                  <td>{formatDateTime(payment.createdAt)}</td>
                  <td>{payment.purpose === 'Booking' ? 'Бронювання' : 'Абонемент'}</td>
                  <td>
                    <span title={payment.failureReason ?? undefined}>
                      <Badge tone={tones[payment.status]}>{paymentStatusLabels[payment.status]}</Badge>
                    </span>
                  </td>
                  <td className="mono" title={payment.externalTransactionId ?? undefined}>
                    {payment.externalTransactionId ?? '—'}
                  </td>
                  <td className="num">{formatMoney(payment.amount)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  )
}

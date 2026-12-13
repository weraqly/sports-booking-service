import { useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import type { PaymentStatus } from '../../api/types'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { SelectFilter } from '../../components/Filters'
import { Loader } from '../../components/Loader'
import { formatDateTime, formatMoney, paymentStatusLabels } from '../../lib/format'
import { useAsync } from '../../lib/useAsync'

const tones: Record<PaymentStatus, 'success' | 'danger' | 'warning' | 'neutral'> = {
  Succeeded: 'success',
  Failed: 'danger',
  Pending: 'warning',
  Refunded: 'neutral',
}

const statuses = Object.keys(paymentStatusLabels) as PaymentStatus[]

export function AdminPaymentsPage() {
  const [params, setParams] = useSearchParams()
  const status = (params.get('status') ?? '') as PaymentStatus | ''
  const payments = useAsync(() => adminApi.payments.list(status || undefined), [status])
  const list = payments.data ?? []
  const received = list.filter((p) => p.status === 'Succeeded').reduce((sum, p) => sum + p.amount, 0)
  const refunded = list.filter((p) => p.status === 'Refunded').reduce((sum, p) => sum + p.amount, 0)

  return (
    <div className="stack">
      <PageHeader title="Платежі" subtitle={payments.data && `Отримано ${formatMoney(received)} · повернено ${formatMoney(refunded)}`} />
      <div className="filter-bar">
        <SelectFilter
          label="Статус"
          value={status}
          onChange={(value) => setParams(value ? { status: value } : {})}
          options={statuses.map((s) => ({ value: s, label: paymentStatusLabels[s] }))}
        />
      </div>
      {payments.loading && !payments.data && <Loader />}
      {payments.error && <ErrorMessage message={payments.error} onRetry={payments.reload} />}
      {payments.data && list.length === 0 && <EmptyState title="Платежів немає" />}
      {list.length > 0 && (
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
              {list.map((payment) => (
                <tr key={payment.id}>
                  <td>{formatDateTime(payment.createdAt)}</td>
                  <td>{payment.purpose === 'Booking' ? 'Бронювання' : 'Абонемент'}</td>
                  <td>
                    <span title={payment.failureReason ?? undefined}>
                      <Badge tone={tones[payment.status]}>{paymentStatusLabels[payment.status]}</Badge>
                    </span>
                  </td>
                  <td className="mono" title={payment.externalTransactionId ?? undefined}>
                    {payment.provider && `${payment.provider} · `}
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

import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import type { AdminLoyaltyCard, LoyaltyCardType } from '../../api/types'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { SelectFilter } from '../../components/Filters'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { bonusTransactionLabels, cardTypeLabels, formatDate, formatDateTime, formatPoints } from '../../lib/format'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

const cardTypes = Object.keys(cardTypeLabels) as LoyaltyCardType[]

function CardDialog({ card, onClose, onChanged }: { card: AdminLoyaltyCard; onClose: () => void; onChanged: () => void }) {
  const details = useAsync(() => adminApi.loyalty.get(card.id), [card.id])
  const [type, setType] = useState<LoyaltyCardType>(card.type)
  const [points, setPoints] = useState('')
  const [description, setDescription] = useState('')
  const action = useAction()

  const changeType = async () => {
    if (await action.run(() => adminApi.loyalty.changeType(card.id, type), 'Тип картки змінено.')) {
      details.reload()
      onChanged()
    }
  }

  const adjust = async () => {
    const value = Number(points)
    if (!Number.isInteger(value) || value === 0) return action.setError('Вкажіть ціле число балів, наприклад 100 або −50.')
    if (description.trim().length < 3) return action.setError('Вкажіть причину коригування.')
    if (await action.run(() => adminApi.loyalty.adjust(card.id, value, description.trim()), value > 0 ? 'Бали нараховано.' : 'Бали списано.')) {
      setPoints('')
      setDescription('')
      details.reload()
      onChanged()
    }
  }

  const data = details.data

  return (
    <Modal title={`Картка ${card.number}`} onClose={onClose}>
      <p className="muted">
        {card.userFullName} · {card.userEmail}
      </p>
      {action.error && <ErrorMessage message={action.error} />}
      {action.message && <p className="alert alert-success">{action.message}</p>}
      {!data ? (
        <Loader />
      ) : (
        <>
          <div className="stats stats-compact">
            <div className="card stat">
              <span className="muted">Баланс</span>
              <strong className="stat-value">{formatPoints(data.bonusBalance)}</strong>
            </div>
            <div className="card stat">
              <span className="muted">Зароблено всього</span>
              <strong className="stat-value">{formatPoints(data.totalEarned)}</strong>
            </div>
          </div>
          <div className="inline-form">
            <FormField label="Тип картки">
              <select value={type} onChange={(e) => setType(e.target.value as LoyaltyCardType)}>
                {cardTypes.map((t) => (
                  <option key={t} value={t}>
                    {cardTypeLabels[t]}
                  </option>
                ))}
              </select>
            </FormField>
            <button type="button" className="button button-ghost" disabled={type === data.type || action.busy} onClick={changeType}>
              Змінити тип
            </button>
          </div>
          <div className="inline-form">
            <FormField label="Бали (+ або −)">
              <input type="number" value={points} onChange={(e) => setPoints(e.target.value)} placeholder="100" />
            </FormField>
            <FormField label="Причина">
              <input value={description} maxLength={200} onChange={(e) => setDescription(e.target.value)} placeholder="Компенсація за перенесене заняття" />
            </FormField>
            <button type="button" className="button" disabled={action.busy} onClick={adjust}>
              Застосувати
            </button>
          </div>
          {data.recentTransactions.length > 0 && (
            <div className="table-wrap">
              <table className="table">
                <tbody>
                  {data.recentTransactions.map((t) => (
                    <tr key={t.id}>
                      <td>{formatDateTime(t.createdAt)}</td>
                      <td>
                        {bonusTransactionLabels[t.type]}
                        <span className="table-sub">{t.description}</span>
                      </td>
                      <td className={`num ${t.points > 0 ? 'positive' : 'negative'}`}>
                        {t.points > 0 ? '+' : ''}
                        {t.points}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </>
      )}
    </Modal>
  )
}

export function LoyaltyAdminPage() {
  const [params, setParams] = useSearchParams()
  const type = (params.get('type') ?? '') as LoyaltyCardType | ''
  const search = params.get('q') ?? ''
  const [input, setInput] = useState(search)
  const cards = useAsync(() => adminApi.loyalty.list(type || undefined, search || undefined), [type, search])
  const [open, setOpen] = useState<AdminLoyaltyCard | null>(null)

  const update = (next: Record<string, string>) => {
    const merged = { type, q: search, ...next }
    setParams(Object.fromEntries(Object.entries(merged).filter(([, v]) => v)))
  }

  useEffect(() => {
    const timer = setTimeout(() => {
      if (input.trim() !== search) {
        const merged = { type, q: input.trim() }
        setParams(Object.fromEntries(Object.entries(merged).filter(([, v]) => v)))
      }
    }, 350)
    return () => clearTimeout(timer)
  }, [input, search, type, setParams])

  return (
    <div className="stack">
      <PageHeader title="Картки лояльності" subtitle="Тип картки, ручне нарахування або списання бонусів" />
      <div className="filter-bar">
        <label className="filter filter-wide">
          <span className="filter-label">Пошук</span>
          <input type="search" placeholder="Номер картки, імʼя або email" value={input} onChange={(e) => setInput(e.target.value)} />
        </label>
        <SelectFilter label="Тип" value={type} onChange={(value) => update({ type: value })} options={cardTypes.map((t) => ({ value: t, label: cardTypeLabels[t] }))} />
      </div>
      {cards.loading && !cards.data && <Loader />}
      {cards.error && <ErrorMessage message={cards.error} onRetry={cards.reload} />}
      {cards.data?.length === 0 && <EmptyState title="Карток не знайдено" />}
      {cards.data && cards.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Картка</th>
                <th>Власник</th>
                <th>Тип</th>
                <th className="num">Баланс</th>
                <th className="num">Зароблено</th>
                <th>Видана</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {cards.data.map((card) => (
                <tr key={card.id}>
                  <td className="mono">{card.number}</td>
                  <td>
                    {card.userFullName}
                    <span className="table-sub">{card.userEmail}</span>
                  </td>
                  <td>
                    <Badge tone={card.type === 'Standard' ? 'neutral' : 'accent'}>{cardTypeLabels[card.type]}</Badge>
                  </td>
                  <td className="num">{card.bonusBalance}</td>
                  <td className="num">{card.totalEarned}</td>
                  <td>{formatDate(card.issuedAt)}</td>
                  <td className="row-actions">
                    <button type="button" className="link-button" onClick={() => setOpen(card)}>
                      Керувати
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {open && <CardDialog card={open} onClose={() => setOpen(null)} onChanged={cards.reload} />}
    </div>
  )
}

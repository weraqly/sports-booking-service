import { useState } from 'react'
import { membershipsApi } from '../../api/account'
import { errorMessage } from '../../api/client'
import type { Membership, MembershipPlan } from '../../api/types'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { PaymentForm } from '../../components/PaymentForm'
import { dayKey, formatDate, formatMoney, membershipTypeLabels, pluralize } from '../../lib/format'
import { useAsync } from '../../lib/useAsync'

function membershipStatus(membership: Membership, now: number): { label: string; tone: 'success' | 'warning' | 'danger' | 'neutral' } {
  if (membership.isCancelled) return { label: 'Скасовано', tone: 'danger' }
  if (!membership.isPaid) return { label: 'Очікує оплати', tone: 'warning' }
  if (membership.isActive) return new Date(membership.startsAt).getTime() > now ? { label: 'Оплачено, ще не почався', tone: 'neutral' } : { label: 'Активний', tone: 'success' }
  return { label: 'Завершився', tone: 'neutral' }
}

function PurchaseDialog({ plan, onClose, onDone }: { plan: MembershipPlan; onClose: () => void; onDone: () => void }) {
  const [today] = useState(() => dayKey(new Date().toISOString()))
  const [startsOn, setStartsOn] = useState(today)
  const [company, setCompany] = useState('')
  const [membership, setMembership] = useState<Membership | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const [paid, setPaid] = useState(false)

  const handleCreate = async () => {
    if (plan.requiresCompany && company.trim().length < 2) {
      setError('Вкажіть назву компанії.')
      return
    }
    setSubmitting(true)
    setError(null)
    try {
      setMembership(await membershipsApi.purchase(plan.type, startsOn, plan.requiresCompany ? company.trim() : null))
      onDone()
    } catch (reason) {
      setError(errorMessage(reason))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <Modal title={paid ? 'Абонемент оплачено' : membership ? 'Оплата абонемента' : plan.title} onClose={onClose}>
      {!membership && (
        <div className="stack">
          {error && <ErrorMessage message={error} />}
          <p>
            {plan.description} Діє {plan.validDays} днів від дати початку.
          </p>
          <FormField label="Дата початку">
            <input type="date" min={today} value={startsOn} onChange={(e) => setStartsOn(e.target.value)} />
          </FormField>
          {plan.requiresCompany && (
            <FormField label="Компанія" hint="Корпоративний абонемент також змінює вашу картку на Corporate">
              <input value={company} maxLength={200} onChange={(e) => setCompany(e.target.value)} />
            </FormField>
          )}
          <div className="form-actions">
            <button type="button" className="button button-ghost" onClick={onClose}>
              Скасувати
            </button>
            <button type="button" className="button" onClick={handleCreate} disabled={submitting}>
              Перейти до оплати · {formatMoney(plan.price)}
            </button>
          </div>
        </div>
      )}
      {membership && !paid && (
        <PaymentForm
          amount={membership.price}
          onLater={onClose}
          onPay={async (token) => {
            await membershipsApi.pay(membership.id, token)
            setPaid(true)
            onDone()
          }}
        />
      )}
      {paid && membership && (
        <div className="stack">
          <p className="alert alert-success">
            «{membership.title}» діє з {formatDate(membership.startsAt)} до {formatDate(membership.expiresAt)}. Заняття в секціях за абонементом безкоштовні.
          </p>
          <div className="form-actions">
            <button type="button" className="button" onClick={onClose}>
              Готово
            </button>
          </div>
        </div>
      )}
    </Modal>
  )
}

export function MembershipsPage() {
  const plans = useAsync(() => membershipsApi.plans(), [])
  const mine = useAsync(() => membershipsApi.mine(), [])
  const [now] = useState(() => Date.now())
  const [purchasing, setPurchasing] = useState<MembershipPlan | null>(null)
  const [paying, setPaying] = useState<Membership | null>(null)
  const [error, setError] = useState<string | null>(null)

  const cancel = async (membership: Membership) => {
    setError(null)
    try {
      await membershipsApi.cancel(membership.id)
      mine.reload()
    } catch (reason) {
      setError(errorMessage(reason))
    }
  }

  return (
    <div className="stack-lg">
      <PageHeader title="Абонементи" subtitle="Абонемент покриває заняття в секціях; оренда залів оплачується окремо" />
      <section className="grid grid-3">
        {plans.data?.map((plan) => (
          <article key={plan.type} className="card plan">
            <Badge tone="accent">{membershipTypeLabels[plan.type]}</Badge>
            <h3 className="card-title">{plan.title}</h3>
            <p className="plan-price">{formatMoney(plan.price)}</p>
            <p className="card-text">{plan.description}</p>
            <p className="muted card-meta">
              {plan.visits ? `${plan.visits} ${pluralize(plan.visits, 'відвідування', 'відвідування', 'відвідувань')}` : 'Без обмежень'} · {plan.validDays} днів
            </p>
            <button type="button" className="button" onClick={() => setPurchasing(plan)}>
              Оформити
            </button>
          </article>
        ))}
      </section>

      <section className="stack">
        <h2>Мої абонементи</h2>
        {error && <ErrorMessage message={error} />}
        {mine.loading && !mine.data && <Loader />}
        {mine.error && <ErrorMessage message={mine.error} onRetry={mine.reload} />}
        {mine.data?.length === 0 && <EmptyState title="Абонементів ще немає" />}
        {mine.data?.map((membership) => {
          const status = membershipStatus(membership, now)
          return (
            <article key={membership.id} className="card row-card">
              <div className="stack-sm">
                <div className="card-tags">
                  <Badge tone={status.tone}>{status.label}</Badge>
                  <Badge>{membershipTypeLabels[membership.type]}</Badge>
                </div>
                <strong>{membership.title}</strong>
                <span className="muted">
                  {formatDate(membership.startsAt)} — {formatDate(membership.expiresAt)}
                  {membership.visitsLeft !== null && ` · залишилось ${membership.visitsLeft} ${pluralize(membership.visitsLeft, 'відвідування', 'відвідування', 'відвідувань')}`}
                </span>
              </div>
              <div className="row-card-actions">
                <strong>{formatMoney(membership.price)}</strong>
                {!membership.isPaid && !membership.isCancelled && (
                  <>
                    <button type="button" className="button button-small" onClick={() => setPaying(membership)}>
                      Оплатити
                    </button>
                    <button type="button" className="button button-small button-ghost" onClick={() => cancel(membership)}>
                      Скасувати
                    </button>
                  </>
                )}
              </div>
            </article>
          )
        })}
      </section>

      {purchasing && <PurchaseDialog plan={purchasing} onClose={() => setPurchasing(null)} onDone={mine.reload} />}
      {paying && (
        <Modal title="Оплата абонемента" onClose={() => setPaying(null)}>
          <PaymentForm
            amount={paying.price}
            onPay={async (token) => {
              await membershipsApi.pay(paying.id, token)
              setPaying(null)
              mine.reload()
            }}
          />
        </Modal>
      )}
    </div>
  )
}

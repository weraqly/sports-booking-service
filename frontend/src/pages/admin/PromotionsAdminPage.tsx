import { useState } from 'react'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { Promotion, SportType } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { dayKey, formatDate } from '../../lib/format'
import { addDays, kyivToUtcIso, utcToKyivParts } from '../../lib/kyivTime'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

function PromotionForm({ promotion, sportTypes, onClose, onSaved }: { promotion: Promotion | null; sportTypes: SportType[]; onClose: () => void; onSaved: () => void }) {
  const [today] = useState(() => dayKey(new Date().toISOString()))
  const [form, setForm] = useState({
    title: promotion?.title ?? '',
    description: promotion?.description ?? '',
    discountPercent: String(promotion?.discountPercent ?? 10),
    startsOn: promotion ? utcToKyivParts(promotion.startsAt).date : today,
    endsOn: promotion ? utcToKyivParts(promotion.endsAt).date : addDays(today, 30),
    sportTypeId: promotion?.sportTypeId ?? '',
  })
  const action = useAction()

  const save = async () => {
    const percent = Number(form.discountPercent)
    if (form.title.trim().length < 3) return action.setError('Назва — щонайменше 3 символи.')
    if (form.description.trim().length < 3) return action.setError('Додайте опис акції.')
    if (!Number.isInteger(percent) || percent < 1 || percent > 100) return action.setError('Знижка — ціле число від 1 до 100 %.')
    if (!form.startsOn || !form.endsOn || form.endsOn < form.startsOn) return action.setError('Дата завершення не може бути раніше за початок.')
    const request = {
      title: form.title.trim(),
      description: form.description.trim(),
      discountPercent: percent,
      startsAt: kyivToUtcIso(form.startsOn, '00:00'),
      endsAt: kyivToUtcIso(addDays(form.endsOn, 1), '00:00'),
      sportTypeId: form.sportTypeId || null,
    }
    if (await action.run(() => (promotion ? adminApi.promotions.update(promotion.id, request) : adminApi.promotions.create(request)))) {
      onSaved()
      onClose()
    }
  }

  return (
    <Modal title={promotion ? 'Редагувати акцію' : 'Нова акція'} onClose={onClose}>
      {!promotion && <p className="muted">Нова акція одразу активна; усі клієнти отримають сповіщення про неї.</p>}
      {action.error && <ErrorMessage message={action.error} />}
      <FormField label="Назва">
        <input value={form.title} maxLength={200} onChange={(e) => setForm({ ...form, title: e.target.value })} />
      </FormField>
      <FormField label="Опис">
        <textarea rows={3} maxLength={2000} value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
      </FormField>
      <div className="form-grid">
        <FormField label="Знижка, %">
          <input type="number" min={1} max={100} value={form.discountPercent} onChange={(e) => setForm({ ...form, discountPercent: e.target.value })} />
        </FormField>
        <FormField label="Вид спорту">
          <select value={form.sportTypeId} onChange={(e) => setForm({ ...form, sportTypeId: e.target.value })}>
            <option value="">Усі види спорту</option>
            {sportTypes.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Діє з">
          <input type="date" value={form.startsOn} onChange={(e) => setForm({ ...form, startsOn: e.target.value })} />
        </FormField>
        <FormField label="Діє по (включно)">
          <input type="date" value={form.endsOn} onChange={(e) => setForm({ ...form, endsOn: e.target.value })} />
        </FormField>
      </div>
      <div className="form-actions">
        <button type="button" className="button button-ghost" onClick={onClose}>
          Скасувати
        </button>
        <button type="button" className="button" onClick={save} disabled={action.busy}>
          Зберегти
        </button>
      </div>
    </Modal>
  )
}

function promotionState(promotion: Promotion): { label: string; tone: 'success' | 'neutral' | 'warning' } {
  if (!promotion.isActive) return { label: 'Вимкнена', tone: 'neutral' }
  if (promotion.isRunning) return { label: 'Діє зараз', tone: 'success' }
  return { label: 'Запланована або завершена', tone: 'warning' }
}

export function PromotionsAdminPage() {
  const promotions = useAsync(() => adminApi.promotions.list(), [])
  const sportTypes = useAsync(() => catalogApi.sportTypes(), [])
  const [editing, setEditing] = useState<Promotion | null | undefined>(undefined)
  const [deleting, setDeleting] = useState<Promotion | null>(null)
  const toggle = useAction()

  return (
    <div className="stack">
      <PageHeader
        title="Акції"
        subtitle="Знижка акції застосовується до ціни автоматично; з кількох акцій обирається найбільша"
        actions={
          <button type="button" className="button" disabled={!sportTypes.data} onClick={() => setEditing(null)}>
            Додати акцію
          </button>
        }
      />
      {toggle.error && <ErrorMessage message={toggle.error} />}
      {promotions.loading && !promotions.data && <Loader />}
      {promotions.error && <ErrorMessage message={promotions.error} onRetry={promotions.reload} />}
      {promotions.data?.length === 0 && <EmptyState title="Акцій ще немає" />}
      {promotions.data && promotions.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Акція</th>
                <th>Умови</th>
                <th>Стан</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {promotions.data.map((promotion) => {
                const state = promotionState(promotion)
                return (
                  <tr key={promotion.id} className={promotion.isActive ? undefined : 'row-muted'}>
                    <td>
                      <strong>{promotion.title}</strong>
                      <span className="table-sub clamp-2">{promotion.description}</span>
                    </td>
                    <td className="nowrap">
                      −{promotion.discountPercent}% · {promotion.sportTypeName ?? 'усі види'}
                      <span className="table-sub">
                        {formatDate(promotion.startsAt)} — {formatDate(new Date(new Date(promotion.endsAt).getTime() - 1).toISOString())}
                      </span>
                    </td>
                    <td>
                      <Badge tone={state.tone}>{state.label}</Badge>
                    </td>
                    <td className="row-actions">
                      <button
                        type="button"
                        className="link-button"
                        disabled={toggle.busy}
                        onClick={async () => {
                          if (await toggle.run(() => adminApi.promotions.setActive(promotion.id, !promotion.isActive))) promotions.reload()
                        }}
                      >
                        {promotion.isActive ? 'Вимкнути' : 'Увімкнути'}
                      </button>
                      <button type="button" className="link-button" disabled={!sportTypes.data} onClick={() => setEditing(promotion)}>
                        Змінити
                      </button>
                      <button type="button" className="link-button link-danger" onClick={() => setDeleting(promotion)}>
                        Видалити
                      </button>
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </table>
        </div>
      )}
      {editing !== undefined && sportTypes.data && (
        <PromotionForm promotion={editing} sportTypes={sportTypes.data} onClose={() => setEditing(undefined)} onSaved={promotions.reload} />
      )}
      {deleting && (
        <ConfirmDialog
          title="Видалити акцію?"
          confirmLabel="Видалити"
          danger
          onConfirm={() => adminApi.promotions.remove(deleting.id)}
          onClose={() => setDeleting(null)}
          onDone={promotions.reload}
        >
          «{deleting.title}». Уже створені бронювання зі знижкою не зміняться.
        </ConfirmDialog>
      )}
    </div>
  )
}

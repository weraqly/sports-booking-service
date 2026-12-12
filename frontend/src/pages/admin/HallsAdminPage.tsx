import { useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { Hall, HallType, SportCenter, SportType } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { SelectFilter } from '../../components/Filters'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { formatMoney, hallTypeLabels } from '../../lib/format'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

const hallTypes = Object.keys(hallTypeLabels) as HallType[]

interface HallFormProps {
  hall: Hall | null
  centers: SportCenter[]
  sportTypes: SportType[]
  defaultCenterId: string
  onClose: () => void
  onSaved: () => void
}

function HallForm({ hall, centers, sportTypes, defaultCenterId, onClose, onSaved }: HallFormProps) {
  const [form, setForm] = useState({
    sportCenterId: hall?.sportCenterId ?? defaultCenterId ?? centers[0]?.id ?? '',
    sportTypeId: hall?.sportTypeId ?? sportTypes[0]?.id ?? '',
    name: hall?.name ?? '',
    type: hall?.type ?? ('Gym' as HallType),
    capacity: String(hall?.capacity ?? 20),
    pricePerHour: String(hall?.pricePerHour ?? 500),
    description: hall?.description ?? '',
    photoUrl: hall?.photoUrl ?? '',
    isActive: hall?.isActive ?? true,
  })
  const action = useAction()

  const save = async () => {
    const capacity = Number(form.capacity)
    const price = Number(form.pricePerHour)
    if (form.name.trim().length < 2) return action.setError('Вкажіть назву залу.')
    if (!form.sportCenterId || !form.sportTypeId) return action.setError('Оберіть центр і вид спорту.')
    if (!Number.isInteger(capacity) || capacity < 1 || capacity > 1000) return action.setError('Місткість — ціле число від 1 до 1000.')
    if (!(price >= 0)) return action.setError('Ціна не може бути відʼємною.')

    const request = {
      sportTypeId: form.sportTypeId,
      name: form.name.trim(),
      type: form.type,
      capacity,
      pricePerHour: price,
      description: form.description.trim() || null,
      photoUrl: form.photoUrl.trim() || null,
    }
    const ok = await action.run(() =>
      hall ? adminApi.halls.update(hall.id, { ...request, isActive: form.isActive }) : adminApi.halls.create({ ...request, sportCenterId: form.sportCenterId }),
    )
    if (ok) {
      onSaved()
      onClose()
    }
  }

  return (
    <Modal title={hall ? 'Редагувати зал' : 'Новий зал'} onClose={onClose}>
      {action.error && <ErrorMessage message={action.error} />}
      <div className="form-grid">
        <FormField label="Центр" hint={hall ? 'Центр залу не змінюється' : undefined}>
          <select value={form.sportCenterId} disabled={!!hall} onChange={(e) => setForm({ ...form, sportCenterId: e.target.value })}>
            {centers.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Вид спорту">
          <select value={form.sportTypeId} onChange={(e) => setForm({ ...form, sportTypeId: e.target.value })}>
            {sportTypes.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Назва">
          <input value={form.name} maxLength={150} onChange={(e) => setForm({ ...form, name: e.target.value })} />
        </FormField>
        <FormField label="Тип">
          <select value={form.type} onChange={(e) => setForm({ ...form, type: e.target.value as HallType })}>
            {hallTypes.map((t) => (
              <option key={t} value={t}>
                {hallTypeLabels[t]}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Місткість, осіб">
          <input type="number" min={1} max={1000} value={form.capacity} onChange={(e) => setForm({ ...form, capacity: e.target.value })} />
        </FormField>
        <FormField label="Ціна оренди за годину, грн">
          <input type="number" min={0} step="10" value={form.pricePerHour} onChange={(e) => setForm({ ...form, pricePerHour: e.target.value })} />
        </FormField>
      </div>
      <FormField label="Посилання на фото" hint="Необовʼязково, повна адреса https://…">
        <input type="url" value={form.photoUrl} maxLength={500} onChange={(e) => setForm({ ...form, photoUrl: e.target.value })} />
      </FormField>
      <FormField label="Опис">
        <textarea rows={3} maxLength={2000} value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
      </FormField>
      {hall && (
        <label className="checkbox">
          <input type="checkbox" checked={form.isActive} onChange={(e) => setForm({ ...form, isActive: e.target.checked })} />
          Зал активний (доступний для бронювання)
        </label>
      )}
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

export function HallsAdminPage() {
  const [params, setParams] = useSearchParams()
  const centerId = params.get('center') ?? ''
  const halls = useAsync(() => adminApi.halls.list(centerId || undefined), [centerId])
  const centers = useAsync(() => catalogApi.centers(), [])
  const sportTypes = useAsync(() => catalogApi.sportTypes(), [])
  const [editing, setEditing] = useState<Hall | null | undefined>(undefined)
  const [deleting, setDeleting] = useState<Hall | null>(null)
  const ready = centers.data && sportTypes.data

  return (
    <div className="stack">
      <PageHeader
        title="Зали"
        actions={
          <button type="button" className="button" disabled={!ready} onClick={() => setEditing(null)}>
            Додати зал
          </button>
        }
      />
      <div className="filter-bar">
        <SelectFilter
          label="Центр"
          value={centerId}
          onChange={(value) => setParams(value ? { center: value } : {})}
          options={(centers.data ?? []).map((c) => ({ value: c.id, label: c.name }))}
        />
      </div>
      {halls.loading && !halls.data && <Loader />}
      {halls.error && <ErrorMessage message={halls.error} onRetry={halls.reload} />}
      {halls.data?.length === 0 && <EmptyState title="Залів немає" />}
      {halls.data && halls.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Зал</th>
                <th>Центр</th>
                <th>Тип</th>
                <th className="num">Ціна/год</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {halls.data.map((hall) => (
                <tr key={hall.id} className={hall.isActive ? undefined : 'row-muted'}>
                  <td>
                    <Link to={`/halls/${hall.id}`}>
                      <strong>{hall.name}</strong>
                    </Link>
                    <span className="table-sub">
                      {hall.sportTypeName}
                      {!hall.isActive && ' · '}
                      {!hall.isActive && <Badge>Неактивний</Badge>}
                    </span>
                  </td>
                  <td>{hall.sportCenterName}</td>
                  <td>
                    {hallTypeLabels[hall.type]}
                    <span className="table-sub">до {hall.capacity} осіб</span>
                  </td>
                  <td className="num">{formatMoney(hall.pricePerHour)}</td>
                  <td className="row-actions">
                    <Link className="link-button" to={`/admin/schedule?hall=${hall.id}`}>
                      Розклад
                    </Link>
                    <button type="button" className="link-button" disabled={!ready} onClick={() => setEditing(hall)}>
                      Змінити
                    </button>
                    <button type="button" className="link-button link-danger" onClick={() => setDeleting(hall)}>
                      Видалити
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {editing !== undefined && ready && (
        <HallForm
          hall={editing}
          centers={centers.data!}
          sportTypes={sportTypes.data!}
          defaultCenterId={centerId}
          onClose={() => setEditing(undefined)}
          onSaved={halls.reload}
        />
      )}
      {deleting && (
        <ConfirmDialog
          title="Видалити зал?"
          confirmLabel="Видалити"
          danger
          onConfirm={() => adminApi.halls.remove(deleting.id)}
          onClose={() => setDeleting(null)}
          onDone={halls.reload}
        >
          «{deleting.name}». Якщо в залі є секції або розклад, його можна лише деактивувати.
        </ConfirmDialog>
      )}
    </div>
  )
}

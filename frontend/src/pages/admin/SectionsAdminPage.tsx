import { useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { AgeCategory, Hall, Section, SkillLevel, SportCenter, SportType, Trainer } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { SelectFilter } from '../../components/Filters'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { ageCategoryLabels, formatMoney, skillLevelLabels } from '../../lib/format'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

const levels = Object.keys(skillLevelLabels) as SkillLevel[]
const ages = Object.keys(ageCategoryLabels) as AgeCategory[]

interface Lookups {
  sportTypes: SportType[]
  halls: Hall[]
  trainers: Trainer[]
  centers: SportCenter[]
}

function SectionForm({ section, lookups, onClose, onSaved }: { section: Section | null; lookups: Lookups; onClose: () => void; onSaved: () => void }) {
  const firstHall = lookups.halls.find((h) => h.isActive) ?? lookups.halls[0]
  const [form, setForm] = useState({
    sportTypeId: section?.sportTypeId ?? firstHall?.sportTypeId ?? lookups.sportTypes[0]?.id ?? '',
    hallId: section?.hallId ?? firstHall?.id ?? '',
    trainerId: section?.trainerId ?? '',
    name: section?.name ?? '',
    level: section?.level ?? ('Beginner' as SkillLevel),
    ageCategory: section?.ageCategory ?? ('Adults' as AgeCategory),
    maxParticipants: String(section?.maxParticipants ?? 12),
    pricePerVisit: String(section?.pricePerVisit ?? 250),
    description: section?.description ?? '',
    isActive: section?.isActive ?? true,
  })
  const action = useAction()
  const hall = lookups.halls.find((h) => h.id === form.hallId)
  const trainers = lookups.trainers.filter((t) => t.sportTypeId === form.sportTypeId || t.id === form.trainerId)

  const save = async () => {
    const max = Number(form.maxParticipants)
    const price = Number(form.pricePerVisit)
    if (form.name.trim().length < 2) return action.setError('Вкажіть назву секції.')
    if (!form.hallId) return action.setError('Оберіть зал.')
    if (!Number.isInteger(max) || max < 1 || max > 500) return action.setError('Кількість учасників — ціле число від 1 до 500.')
    if (hall && max > hall.capacity) return action.setError(`У залі «${hall.name}» лише ${hall.capacity} місць.`)
    if (!(price >= 0)) return action.setError('Ціна не може бути відʼємною.')
    const request = {
      sportTypeId: form.sportTypeId,
      hallId: form.hallId,
      trainerId: form.trainerId || null,
      name: form.name.trim(),
      level: form.level,
      ageCategory: form.ageCategory,
      maxParticipants: max,
      pricePerVisit: price,
      description: form.description.trim() || null,
      isActive: form.isActive,
    }
    if (await action.run(() => (section ? adminApi.sections.update(section.id, request) : adminApi.sections.create(request)))) {
      onSaved()
      onClose()
    }
  }

  return (
    <Modal title={section ? 'Редагувати секцію' : 'Нова секція'} onClose={onClose}>
      {action.error && <ErrorMessage message={action.error} />}
      <FormField label="Назва">
        <input value={form.name} maxLength={150} onChange={(e) => setForm({ ...form, name: e.target.value })} />
      </FormField>
      <div className="form-grid">
        <FormField label="Зал" hint={hall ? `${hall.sportCenterName}, до ${hall.capacity} осіб` : undefined}>
          <select
            value={form.hallId}
            onChange={(e) => {
              const next = lookups.halls.find((h) => h.id === e.target.value)
              setForm({ ...form, hallId: e.target.value, sportTypeId: next?.sportTypeId ?? form.sportTypeId })
            }}
          >
            {lookups.centers.map((center) => (
              <optgroup key={center.id} label={center.name}>
                {lookups.halls
                  .filter((h) => h.sportCenterId === center.id)
                  .map((h) => (
                    <option key={h.id} value={h.id}>
                      {h.name}
                      {h.isActive ? '' : ' (неактивний)'}
                    </option>
                  ))}
              </optgroup>
            ))}
          </select>
        </FormField>
        <FormField label="Вид спорту">
          <select value={form.sportTypeId} onChange={(e) => setForm({ ...form, sportTypeId: e.target.value })}>
            {lookups.sportTypes.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Тренер">
          <select value={form.trainerId} onChange={(e) => setForm({ ...form, trainerId: e.target.value })}>
            <option value="">Без тренера</option>
            {trainers.map((t) => (
              <option key={t.id} value={t.id}>
                {t.fullName}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Рівень">
          <select value={form.level} onChange={(e) => setForm({ ...form, level: e.target.value as SkillLevel })}>
            {levels.map((l) => (
              <option key={l} value={l}>
                {skillLevelLabels[l]}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Вікова категорія">
          <select value={form.ageCategory} onChange={(e) => setForm({ ...form, ageCategory: e.target.value as AgeCategory })}>
            {ages.map((a) => (
              <option key={a} value={a}>
                {ageCategoryLabels[a]}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Макс. учасників">
          <input type="number" min={1} max={500} value={form.maxParticipants} onChange={(e) => setForm({ ...form, maxParticipants: e.target.value })} />
        </FormField>
        <FormField label="Ціна відвідування, грн">
          <input type="number" min={0} step="10" value={form.pricePerVisit} onChange={(e) => setForm({ ...form, pricePerVisit: e.target.value })} />
        </FormField>
      </div>
      <FormField label="Опис">
        <textarea rows={3} maxLength={2000} value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
      </FormField>
      <label className="checkbox">
        <input type="checkbox" checked={form.isActive} onChange={(e) => setForm({ ...form, isActive: e.target.checked })} />
        Секція активна (показується в каталозі)
      </label>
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

export function SectionsAdminPage() {
  const [params, setParams] = useSearchParams()
  const centerId = params.get('center') ?? ''
  const sections = useAsync(() => adminApi.sections.list(centerId || undefined), [centerId])
  const lookups = useAsync(
    async (): Promise<Lookups> => {
      const [sportTypes, halls, trainers, centers] = await Promise.all([catalogApi.sportTypes(), adminApi.halls.list(), catalogApi.trainers(), catalogApi.centers()])
      return { sportTypes, halls, trainers, centers }
    },
    [],
  )
  const [editing, setEditing] = useState<Section | null | undefined>(undefined)
  const [deleting, setDeleting] = useState<Section | null>(null)

  return (
    <div className="stack">
      <PageHeader
        title="Секції"
        actions={
          <button type="button" className="button" disabled={!lookups.data} onClick={() => setEditing(null)}>
            Додати секцію
          </button>
        }
      />
      <div className="filter-bar">
        <SelectFilter
          label="Центр"
          value={centerId}
          onChange={(value) => setParams(value ? { center: value } : {})}
          options={(lookups.data?.centers ?? []).map((c) => ({ value: c.id, label: c.name }))}
        />
      </div>
      {sections.loading && !sections.data && <Loader />}
      {sections.error && <ErrorMessage message={sections.error} onRetry={sections.reload} />}
      {sections.data?.length === 0 && <EmptyState title="Секцій немає" />}
      {sections.data && sections.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Секція</th>
                <th>Зал</th>
                <th>Тренер</th>
                <th>Умови</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {sections.data.map((section) => (
                <tr key={section.id} className={section.isActive ? undefined : 'row-muted'}>
                  <td>
                    <Link to={`/sections/${section.id}`}>
                      <strong>{section.name}</strong>
                    </Link>
                    <span className="table-sub">
                      {section.sportTypeName}
                      {!section.isActive && ' · '}
                      {!section.isActive && <Badge>Неактивна</Badge>}
                    </span>
                  </td>
                  <td>
                    {section.hallName}
                    <span className="table-sub">{section.sportCenterName}</span>
                  </td>
                  <td>{section.trainerName ?? '—'}</td>
                  <td>
                    {formatMoney(section.pricePerVisit)} · {section.maxParticipants} місць
                    <span className="table-sub">
                      {skillLevelLabels[section.level]}, {ageCategoryLabels[section.ageCategory].toLowerCase()}
                    </span>
                  </td>
                  <td className="row-actions">
                    <Link className="link-button" to={`/admin/schedule?section=${section.id}`}>
                      Розклад
                    </Link>
                    <button type="button" className="link-button" disabled={!lookups.data} onClick={() => setEditing(section)}>
                      Змінити
                    </button>
                    <button type="button" className="link-button link-danger" onClick={() => setDeleting(section)}>
                      Видалити
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {editing !== undefined && lookups.data && (
        <SectionForm section={editing} lookups={lookups.data} onClose={() => setEditing(undefined)} onSaved={sections.reload} />
      )}
      {deleting && (
        <ConfirmDialog
          title="Видалити секцію?"
          confirmLabel="Видалити"
          danger
          onConfirm={() => adminApi.sections.remove(deleting.id)}
          onClose={() => setDeleting(null)}
          onDone={sections.reload}
        >
          «{deleting.name}». Якщо в секції є розклад, її можна лише деактивувати.
        </ConfirmDialog>
      )}
    </div>
  )
}

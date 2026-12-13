import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import type { DayOfWeek, Hall, Section, TimeSlot } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { dayKey, formatDate, formatDayHeading, formatMoney, formatTimeRange, pluralize } from '../../lib/format'
import { addDays, kyivToUtcIso, minutesBetween, utcToKyivParts } from '../../lib/kyivTime'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

const weekDays: { value: DayOfWeek; label: string }[] = [
  { value: 'Monday', label: 'Пн' },
  { value: 'Tuesday', label: 'Вт' },
  { value: 'Wednesday', label: 'Ср' },
  { value: 'Thursday', label: 'Чт' },
  { value: 'Friday', label: 'Пт' },
  { value: 'Saturday', label: 'Сб' },
  { value: 'Sunday', label: 'Нд' },
]

function weekStart(date: string) {
  const [y, m, d] = date.split('-').map(Number)
  const weekday = new Date(Date.UTC(y, m - 1, d)).getUTCDay()
  return addDays(date, -((weekday + 6) % 7))
}

interface Target {
  kind: 'hall' | 'section'
  id: string
  title: string
}

function TimeFields({ date, start, end, onChange }: { date: string; start: string; end: string; onChange: (value: { date: string; start: string; end: string }) => void }) {
  return (
    <div className="form-grid form-grid-3">
      <FormField label="Дата">
        <input type="date" value={date} onChange={(e) => onChange({ date: e.target.value, start, end })} />
      </FormField>
      <FormField label="Початок">
        <input type="time" step={900} value={start} onChange={(e) => onChange({ date, start: e.target.value, end })} />
      </FormField>
      <FormField label="Кінець">
        <input type="time" step={900} value={end} onChange={(e) => onChange({ date, start, end: e.target.value })} />
      </FormField>
    </div>
  )
}

function validateTimes(start: string, end: string) {
  if (!start || !end) return 'Вкажіть час початку й кінця.'
  if (minutesBetween(start, end) <= 0) return 'Кінець має бути пізніше за початок (у межах одного дня).'
  return null
}

function SlotForm({ target, slot, defaultDate, onClose, onSaved }: { target: Target | null; slot: TimeSlot | null; defaultDate: string; onClose: () => void; onSaved: () => void }) {
  const initial = slot
    ? { date: utcToKyivParts(slot.startsAt).date, start: utcToKyivParts(slot.startsAt).time, end: utcToKyivParts(slot.endsAt).time }
    : { date: defaultDate, start: '18:00', end: '19:00' }
  const [value, setValue] = useState(initial)
  const action = useAction()

  const save = async () => {
    const problem = validateTimes(value.start, value.end) ?? (value.date ? null : 'Вкажіть дату.')
    if (problem) return action.setError(problem)
    const startsAt = kyivToUtcIso(value.date, value.start)
    const endsAt = kyivToUtcIso(value.date, value.end)
    const ok = await action.run(() =>
      slot
        ? adminApi.slots.reschedule(slot.id, startsAt, endsAt)
        : adminApi.slots.create(target!.kind === 'hall' ? target!.id : null, target!.kind === 'section' ? target!.id : null, startsAt, endsAt),
    )
    if (ok) {
      onSaved()
      onClose()
    }
  }

  return (
    <Modal title={slot ? 'Перенести слот' : 'Новий слот'} onClose={onClose}>
      <p className="muted">{slot ? (slot.sectionName ?? `Оренда: ${slot.hallName}`) : target?.title}. Час — київський.</p>
      {action.error && <ErrorMessage message={action.error} />}
      <TimeFields date={value.date} start={value.start} end={value.end} onChange={setValue} />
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

function GenerateForm({ target, defaultDate, onClose, onSaved }: { target: Target; defaultDate: string; onClose: () => void; onSaved: (from: string) => void }) {
  const [form, setForm] = useState({
    fromDate: defaultDate,
    toDate: addDays(defaultDate, 27),
    days: ['Monday', 'Wednesday', 'Friday'] as DayOfWeek[],
    start: '18:00',
    end: '19:30',
  })
  const action = useAction()
  const [result, setResult] = useState<{ created: number; skipped: number } | null>(null)

  const toggle = (day: DayOfWeek) =>
    setForm({ ...form, days: form.days.includes(day) ? form.days.filter((d) => d !== day) : [...form.days, day] })

  const save = async () => {
    const problem = validateTimes(form.start, form.end)
    if (problem) return action.setError(problem)
    if (form.days.length === 0) return action.setError('Оберіть хоча б один день тижня.')
    if (!form.fromDate || !form.toDate) return action.setError('Вкажіть період.')
    await action.run(async () => {
      const generated = await adminApi.slots.generate({
        hallId: target.kind === 'hall' ? target.id : null,
        sectionId: target.kind === 'section' ? target.id : null,
        fromDate: form.fromDate,
        toDate: form.toDate,
        daysOfWeek: form.days,
        startTime: `${form.start}:00`,
        durationMinutes: minutesBetween(form.start, form.end),
      })
      setResult({ created: generated.created, skipped: generated.skipped })
      onSaved(form.fromDate)
    })
  }

  return (
    <Modal title="Згенерувати розклад" onClose={onClose}>
      <p className="muted">{target.title}. Слоти створюються в обрані дні тижня; зайнятий час і минулі дати пропускаються.</p>
      {action.error && <ErrorMessage message={action.error} />}
      {result ? (
        <>
          <p className="alert alert-success">
            Створено {result.created} {pluralize(result.created, 'слот', 'слоти', 'слотів')}
            {result.skipped > 0 && `, пропущено ${result.skipped} (час зайнятий або вже минув)`}.
          </p>
          <div className="form-actions">
            <button type="button" className="button" onClick={onClose}>
              Готово
            </button>
          </div>
        </>
      ) : (
        <>
          <div className="form-grid">
            <FormField label="З дати">
              <input type="date" value={form.fromDate} onChange={(e) => setForm({ ...form, fromDate: e.target.value })} />
            </FormField>
            <FormField label="По дату" hint="Не більше 92 днів">
              <input type="date" value={form.toDate} onChange={(e) => setForm({ ...form, toDate: e.target.value })} />
            </FormField>
            <FormField label="Початок">
              <input type="time" step={900} value={form.start} onChange={(e) => setForm({ ...form, start: e.target.value })} />
            </FormField>
            <FormField label="Кінець">
              <input type="time" step={900} value={form.end} onChange={(e) => setForm({ ...form, end: e.target.value })} />
            </FormField>
          </div>
          <div className="field">
            <span className="field-label">Дні тижня</span>
            <div className="day-picker">
              {weekDays.map((day) => (
                <label key={day.value} className={`day-chip${form.days.includes(day.value) ? ' day-chip-active' : ''}`}>
                  <input type="checkbox" checked={form.days.includes(day.value)} onChange={() => toggle(day.value)} />
                  {day.label}
                </label>
              ))}
            </div>
          </div>
          <div className="form-actions">
            <button type="button" className="button button-ghost" onClick={onClose}>
              Скасувати
            </button>
            <button type="button" className="button" onClick={save} disabled={action.busy}>
              Згенерувати
            </button>
          </div>
        </>
      )}
    </Modal>
  )
}

export function ScheduleAdminPage() {
  const [params, setParams] = useSearchParams()
  const [today] = useState(() => dayKey(new Date().toISOString()))
  const hallId = params.get('hall') ?? ''
  const sectionId = params.get('section') ?? ''
  const week = params.get('week') ?? weekStart(today)
  const weekEnd = addDays(week, 7)

  const lookups = useAsync(async () => {
    const [halls, sections] = await Promise.all([adminApi.halls.list(), adminApi.sections.list()])
    return { halls, sections }
  }, [])
  const slots = useAsync(
    () =>
      adminApi.slots.list({
        hallId: hallId || undefined,
        sectionId: sectionId || undefined,
        from: kyivToUtcIso(week, '00:00'),
        to: kyivToUtcIso(weekEnd, '00:00'),
      }),
    [hallId, sectionId, week],
  )

  const [creating, setCreating] = useState(false)
  const [generating, setGenerating] = useState(false)
  const [editing, setEditing] = useState<TimeSlot | null>(null)
  const [deleting, setDeleting] = useState<TimeSlot | null>(null)

  const hall: Hall | undefined = lookups.data?.halls.find((h) => h.id === hallId)
  const section: Section | undefined = lookups.data?.sections.find((s) => s.id === sectionId)
  const target: Target | null = section
    ? { kind: 'section', id: section.id, title: `Секція «${section.name}» (${section.hallName}, ${section.sportCenterName})` }
    : hall
      ? { kind: 'hall', id: hall.id, title: `Оренда залу «${hall.name}» (${hall.sportCenterName})` }
      : null

  const update = (next: Record<string, string>) => {
    const merged = { hall: hallId, section: sectionId, week, ...next }
    setParams(Object.fromEntries(Object.entries(merged).filter(([, v]) => v)))
  }

  const selectTarget = (value: string) => {
    const [kind, id] = value.split(':')
    update({ hall: kind === 'hall' ? id : '', section: kind === 'section' ? id : '' })
  }

  const todayStartUtc = kyivToUtcIso(today, '00:00')
  const sorted = [...(slots.data ?? [])].sort((a, b) => a.startsAt.localeCompare(b.startsAt))
  const groups = new Map<string, TimeSlot[]>()
  for (const slot of sorted) groups.set(dayKey(slot.startsAt), [...(groups.get(dayKey(slot.startsAt)) ?? []), slot])

  return (
    <div className="stack">
      <PageHeader
        title="Розклад"
        actions={
          <>
            <button type="button" className="button button-ghost" disabled={!target} onClick={() => setGenerating(true)}>
              Згенерувати
            </button>
            <button type="button" className="button" disabled={!target} onClick={() => setCreating(true)}>
              Додати слот
            </button>
          </>
        }
      />
      <div className="filter-bar">
        <label className="filter filter-wide">
          <span className="filter-label">Секція або зал</span>
          <select value={section ? `section:${sectionId}` : hallId ? `hall:${hallId}` : ''} onChange={(e) => selectTarget(e.target.value)}>
            <option value="">Увесь розклад</option>
            <optgroup label="Секції">
              {lookups.data?.sections.map((s) => (
                <option key={s.id} value={`section:${s.id}`}>
                  {s.name} — {s.sportCenterName}
                </option>
              ))}
            </optgroup>
            <optgroup label="Зали (оренда й усі заняття в залі)">
              {lookups.data?.halls.map((h) => (
                <option key={h.id} value={`hall:${h.id}`}>
                  {h.name} — {h.sportCenterName}
                </option>
              ))}
            </optgroup>
          </select>
        </label>
        <div className="week-nav">
          <button type="button" className="button button-small button-ghost" onClick={() => update({ week: addDays(week, -7) })} aria-label="Попередній тиждень">
            ←
          </button>
          <span className="week-label">
            {formatDate(kyivToUtcIso(week, '12:00'))} — {formatDate(kyivToUtcIso(addDays(week, 6), '12:00'))}
          </span>
          <button type="button" className="button button-small button-ghost" onClick={() => update({ week: addDays(week, 7) })} aria-label="Наступний тиждень">
            →
          </button>
          {week !== weekStart(today) && (
            <button type="button" className="button button-small button-ghost" onClick={() => update({ week: '' })}>
              Поточний
            </button>
          )}
        </div>
      </div>
      {!target && <p className="muted">Щоб додати слоти, оберіть секцію або зал.</p>}
      {slots.loading && !slots.data && <Loader />}
      {slots.error && <ErrorMessage message={slots.error} onRetry={slots.reload} />}
      {slots.data && sorted.length === 0 && <EmptyState title="На цьому тижні слотів немає" />}
      {[...groups.entries()].map(([key, daySlots]) => (
        <section key={key} className="stack-sm">
          <h3 className="slot-day-title">{formatDayHeading(daySlots[0].startsAt)}</h3>
          <div className="table-wrap">
            <table className="table">
              <tbody>
                {daySlots.map((slot) => {
                  const past = slot.startsAt < todayStartUtc
                  return (
                    <tr key={slot.id}>
                      <td className="slot-time-cell">{formatTimeRange(slot.startsAt, slot.endsAt)}</td>
                      <td>
                        <strong>{slot.sectionName ?? `Оренда: ${slot.hallName}`}</strong>
                        <span className="table-sub">
                          {slot.sectionName ? `${slot.hallName} · ` : ''}
                          {slot.sportCenterName}
                          {slot.trainerName && ` · ${slot.trainerName}`}
                        </span>
                      </td>
                      <td className="num">
                        {slot.bookedCount}/{slot.capacity}
                        <span className="table-sub">заброньовано</span>
                      </td>
                      <td className="num">{formatMoney(slot.price)}</td>
                      <td className="row-actions">
                        <button type="button" className="link-button" disabled={slot.bookedCount > 0 || past} title={slot.bookedCount > 0 ? 'Є бронювання' : undefined} onClick={() => setEditing(slot)}>
                          Перенести
                        </button>
                        <button type="button" className="link-button link-danger" disabled={slot.bookedCount > 0} title={slot.bookedCount > 0 ? 'Є бронювання' : undefined} onClick={() => setDeleting(slot)}>
                          Видалити
                        </button>
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        </section>
      ))}

      {creating && target && (
        <SlotForm target={target} slot={null} defaultDate={week > today ? week : today} onClose={() => setCreating(false)} onSaved={slots.reload} />
      )}
      {editing && <SlotForm target={null} slot={editing} defaultDate={today} onClose={() => setEditing(null)} onSaved={slots.reload} />}
      {generating && target && (
        <GenerateForm target={target} defaultDate={week > today ? week : today} onClose={() => setGenerating(false)} onSaved={slots.reload} />
      )}
      {deleting && (
        <ConfirmDialog
          title="Видалити слот?"
          confirmLabel="Видалити"
          danger
          onConfirm={() => adminApi.slots.remove(deleting.id)}
          onClose={() => setDeleting(null)}
          onDone={slots.reload}
        >
          {deleting.sectionName ?? `Оренда: ${deleting.hallName}`}, {formatDayHeading(deleting.startsAt)}, {formatTimeRange(deleting.startsAt, deleting.endsAt)}.
        </ConfirmDialog>
      )}
    </div>
  )
}

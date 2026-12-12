import { useState } from 'react'
import { Link } from 'react-router'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { SportType, Trainer } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

function TrainerForm({ trainer, sportTypes, onClose, onSaved }: { trainer: Trainer | null; sportTypes: SportType[]; onClose: () => void; onSaved: () => void }) {
  const [form, setForm] = useState({
    sportTypeId: trainer?.sportTypeId ?? sportTypes[0]?.id ?? '',
    fullName: trainer?.fullName ?? '',
    experienceYears: String(trainer?.experienceYears ?? 1),
    bio: trainer?.bio ?? '',
    photoUrl: trainer?.photoUrl ?? '',
  })
  const action = useAction()

  const save = async () => {
    const years = Number(form.experienceYears)
    if (form.fullName.trim().length < 2) return action.setError('Вкажіть імʼя тренера.')
    if (!Number.isInteger(years) || years < 0 || years > 70) return action.setError('Досвід — ціле число від 0 до 70 років.')
    const request = {
      sportTypeId: form.sportTypeId,
      fullName: form.fullName.trim(),
      experienceYears: years,
      bio: form.bio.trim() || null,
      photoUrl: form.photoUrl.trim() || null,
    }
    if (await action.run(() => (trainer ? adminApi.trainers.update(trainer.id, request) : adminApi.trainers.create(request)))) {
      onSaved()
      onClose()
    }
  }

  return (
    <Modal title={trainer ? 'Редагувати тренера' : 'Новий тренер'} onClose={onClose}>
      {action.error && <ErrorMessage message={action.error} />}
      <FormField label="Імʼя та прізвище">
        <input value={form.fullName} maxLength={200} onChange={(e) => setForm({ ...form, fullName: e.target.value })} />
      </FormField>
      <div className="form-grid">
        <FormField label="Вид спорту">
          <select value={form.sportTypeId} onChange={(e) => setForm({ ...form, sportTypeId: e.target.value })}>
            {sportTypes.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>
        </FormField>
        <FormField label="Досвід, років">
          <input type="number" min={0} max={70} value={form.experienceYears} onChange={(e) => setForm({ ...form, experienceYears: e.target.value })} />
        </FormField>
      </div>
      <FormField label="Посилання на фото" hint="Необовʼязково, повна адреса https://…">
        <input type="url" value={form.photoUrl} maxLength={500} onChange={(e) => setForm({ ...form, photoUrl: e.target.value })} />
      </FormField>
      <FormField label="Про тренера">
        <textarea rows={4} maxLength={2000} value={form.bio} onChange={(e) => setForm({ ...form, bio: e.target.value })} />
      </FormField>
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

export function TrainersAdminPage() {
  const trainers = useAsync(() => catalogApi.trainers(), [])
  const sportTypes = useAsync(() => catalogApi.sportTypes(), [])
  const [editing, setEditing] = useState<Trainer | null | undefined>(undefined)
  const [deleting, setDeleting] = useState<Trainer | null>(null)

  return (
    <div className="stack">
      <PageHeader
        title="Тренери"
        actions={
          <button type="button" className="button" disabled={!sportTypes.data} onClick={() => setEditing(null)}>
            Додати тренера
          </button>
        }
      />
      {trainers.loading && !trainers.data && <Loader />}
      {trainers.error && <ErrorMessage message={trainers.error} onRetry={trainers.reload} />}
      {trainers.data?.length === 0 && <EmptyState title="Тренерів ще немає" />}
      {trainers.data && trainers.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Тренер</th>
                <th>Вид спорту</th>
                <th className="num">Досвід</th>
                <th className="num">Секцій</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {trainers.data.map((trainer) => (
                <tr key={trainer.id}>
                  <td>
                    <Link to={`/trainers/${trainer.id}`}>
                      <strong>{trainer.fullName}</strong>
                    </Link>
                  </td>
                  <td>{trainer.sportTypeName}</td>
                  <td className="num">{trainer.experienceYears} р.</td>
                  <td className="num">{trainer.sectionCount}</td>
                  <td className="row-actions">
                    <button type="button" className="link-button" disabled={!sportTypes.data} onClick={() => setEditing(trainer)}>
                      Змінити
                    </button>
                    <button type="button" className="link-button link-danger" onClick={() => setDeleting(trainer)}>
                      Видалити
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {editing !== undefined && sportTypes.data && (
        <TrainerForm trainer={editing} sportTypes={sportTypes.data} onClose={() => setEditing(undefined)} onSaved={trainers.reload} />
      )}
      {deleting && (
        <ConfirmDialog
          title="Видалити тренера?"
          confirmLabel="Видалити"
          danger
          onConfirm={() => adminApi.trainers.remove(deleting.id)}
          onClose={() => setDeleting(null)}
          onDone={trainers.reload}
        >
          «{deleting.fullName}». Секції цього тренера залишаться без тренера.
        </ConfirmDialog>
      )}
    </div>
  )
}

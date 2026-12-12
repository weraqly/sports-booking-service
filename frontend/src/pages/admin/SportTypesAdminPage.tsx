import { useState } from 'react'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { SportType } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

function SportTypeForm({ sportType, onClose, onSaved }: { sportType: SportType | null; onClose: () => void; onSaved: () => void }) {
  const [name, setName] = useState(sportType?.name ?? '')
  const [description, setDescription] = useState(sportType?.description ?? '')
  const action = useAction()

  const save = async () => {
    if (name.trim().length < 2) {
      action.setError('Вкажіть назву.')
      return
    }
    const desc = description.trim() || null
    const ok = await action.run(() => (sportType ? adminApi.sportTypes.update(sportType.id, name.trim(), desc) : adminApi.sportTypes.create(name.trim(), desc)))
    if (ok) {
      onSaved()
      onClose()
    }
  }

  return (
    <Modal title={sportType ? 'Редагувати вид спорту' : 'Новий вид спорту'} onClose={onClose}>
      {action.error && <ErrorMessage message={action.error} />}
      <FormField label="Назва">
        <input value={name} maxLength={100} onChange={(e) => setName(e.target.value)} autoFocus />
      </FormField>
      <FormField label="Опис">
        <textarea rows={3} maxLength={1000} value={description} onChange={(e) => setDescription(e.target.value)} />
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

export function SportTypesAdminPage() {
  const sportTypes = useAsync(() => catalogApi.sportTypes(), [])
  const [editing, setEditing] = useState<SportType | null | undefined>(undefined)
  const [deleting, setDeleting] = useState<SportType | null>(null)

  return (
    <div className="stack">
      <PageHeader
        title="Види спорту"
        actions={
          <button type="button" className="button" onClick={() => setEditing(null)}>
            Додати
          </button>
        }
      />
      {sportTypes.loading && !sportTypes.data && <Loader />}
      {sportTypes.error && <ErrorMessage message={sportTypes.error} onRetry={sportTypes.reload} />}
      {sportTypes.data?.length === 0 && <EmptyState title="Видів спорту ще немає" />}
      {sportTypes.data && sportTypes.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Назва</th>
                <th>Опис</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {sportTypes.data.map((sportType) => (
                <tr key={sportType.id}>
                  <td>
                    <strong>{sportType.name}</strong>
                  </td>
                  <td className="muted">{sportType.description}</td>
                  <td className="row-actions">
                    <button type="button" className="link-button" onClick={() => setEditing(sportType)}>
                      Змінити
                    </button>
                    <button type="button" className="link-button link-danger" onClick={() => setDeleting(sportType)}>
                      Видалити
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {editing !== undefined && <SportTypeForm sportType={editing} onClose={() => setEditing(undefined)} onSaved={sportTypes.reload} />}
      {deleting && (
        <ConfirmDialog
          title="Видалити вид спорту?"
          confirmLabel="Видалити"
          danger
          onConfirm={() => adminApi.sportTypes.remove(deleting.id)}
          onClose={() => setDeleting(null)}
          onDone={sportTypes.reload}
        >
          «{deleting.name}» можна видалити, лише якщо він не використовується в залах, секціях і в тренерів.
        </ConfirmDialog>
      )}
    </div>
  )
}

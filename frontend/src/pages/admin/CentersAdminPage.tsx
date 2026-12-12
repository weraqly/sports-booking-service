import { useState } from 'react'
import { Link } from 'react-router'
import { adminApi } from '../../api/admin'
import { catalogApi } from '../../api/catalog'
import type { SportCenter } from '../../api/types'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { Loader } from '../../components/Loader'
import { Modal } from '../../components/Modal'
import { useAction } from '../../lib/useAction'
import { useAsync } from '../../lib/useAsync'

function CenterForm({ center, onClose, onSaved }: { center: SportCenter | null; onClose: () => void; onSaved: () => void }) {
  const [form, setForm] = useState({
    name: center?.name ?? '',
    city: center?.city ?? '',
    address: center?.address ?? '',
    phone: center?.phone ?? '',
    description: center?.description ?? '',
  })
  const action = useAction()

  const save = async () => {
    if (form.name.trim().length < 2 || form.city.trim().length < 2 || form.address.trim().length < 3) {
      action.setError('Заповніть назву, місто й адресу.')
      return
    }
    const request = {
      name: form.name.trim(),
      city: form.city.trim(),
      address: form.address.trim(),
      phone: form.phone.trim() || null,
      description: form.description.trim() || null,
    }
    if (await action.run(() => (center ? adminApi.centers.update(center.id, request) : adminApi.centers.create(request)))) {
      onSaved()
      onClose()
    }
  }

  return (
    <Modal title={center ? 'Редагувати центр' : 'Новий спортивний центр'} onClose={onClose}>
      {action.error && <ErrorMessage message={action.error} />}
      <FormField label="Назва">
        <input value={form.name} maxLength={150} onChange={(e) => setForm({ ...form, name: e.target.value })} />
      </FormField>
      <div className="form-grid">
        <FormField label="Місто">
          <input value={form.city} maxLength={100} onChange={(e) => setForm({ ...form, city: e.target.value })} />
        </FormField>
        <FormField label="Телефон">
          <input type="tel" value={form.phone} maxLength={30} onChange={(e) => setForm({ ...form, phone: e.target.value })} />
        </FormField>
      </div>
      <FormField label="Адреса">
        <input value={form.address} maxLength={250} onChange={(e) => setForm({ ...form, address: e.target.value })} />
      </FormField>
      <FormField label="Опис">
        <textarea rows={3} maxLength={2000} value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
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

export function CentersAdminPage() {
  const centers = useAsync(() => catalogApi.centers(), [])
  const [editing, setEditing] = useState<SportCenter | null | undefined>(undefined)
  const [deleting, setDeleting] = useState<SportCenter | null>(null)

  return (
    <div className="stack">
      <PageHeader
        title="Спортивні центри"
        actions={
          <button type="button" className="button" onClick={() => setEditing(null)}>
            Додати центр
          </button>
        }
      />
      {centers.loading && !centers.data && <Loader />}
      {centers.error && <ErrorMessage message={centers.error} onRetry={centers.reload} />}
      {centers.data?.length === 0 && <EmptyState title="Центрів ще немає" />}
      {centers.data && centers.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Назва</th>
                <th>Адреса</th>
                <th>Телефон</th>
                <th className="num">Залів</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {centers.data.map((center) => (
                <tr key={center.id}>
                  <td>
                    <Link to={`/centers/${center.id}`}>
                      <strong>{center.name}</strong>
                    </Link>
                  </td>
                  <td>
                    {center.city}, {center.address}
                  </td>
                  <td>{center.phone ?? '—'}</td>
                  <td className="num">
                    <Link to={`/admin/halls?center=${center.id}`}>{center.hallCount}</Link>
                  </td>
                  <td className="row-actions">
                    <button type="button" className="link-button" onClick={() => setEditing(center)}>
                      Змінити
                    </button>
                    <button type="button" className="link-button link-danger" onClick={() => setDeleting(center)}>
                      Видалити
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {editing !== undefined && <CenterForm center={editing} onClose={() => setEditing(undefined)} onSaved={centers.reload} />}
      {deleting && (
        <ConfirmDialog
          title="Видалити центр?"
          confirmLabel="Видалити"
          danger
          onConfirm={() => adminApi.centers.remove(deleting.id)}
          onClose={() => setDeleting(null)}
          onDone={centers.reload}
        >
          «{deleting.name}» можна видалити, лише коли в ньому немає залів.
        </ConfirmDialog>
      )}
    </div>
  )
}

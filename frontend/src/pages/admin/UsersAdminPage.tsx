import { useEffect, useState } from 'react'
import { Link, useSearchParams } from 'react-router'
import { adminApi } from '../../api/admin'
import type { User, UserRole } from '../../api/types'
import { useAuth } from '../../auth/useAuth'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { Loader } from '../../components/Loader'
import { formatDate } from '../../lib/format'
import { initials } from '../../lib/text'
import { useAsync } from '../../lib/useAsync'

export function UsersAdminPage() {
  const { user: me } = useAuth()
  const [params, setParams] = useSearchParams()
  const search = params.get('q') ?? ''
  const [input, setInput] = useState(search)
  const users = useAsync(() => adminApi.users.list(search || undefined), [search])
  const [changing, setChanging] = useState<{ user: User; role: UserRole } | null>(null)

  useEffect(() => {
    const timer = setTimeout(() => {
      if (input.trim() !== search) setParams(input.trim() ? { q: input.trim() } : {})
    }, 350)
    return () => clearTimeout(timer)
  }, [input, search, setParams])

  return (
    <div className="stack">
      <PageHeader title="Користувачі" subtitle={users.data && `Знайдено: ${users.data.length}`} />
      <div className="filter-bar">
        <label className="filter filter-wide">
          <span className="filter-label">Пошук</span>
          <input type="search" placeholder="Імʼя або email" value={input} onChange={(e) => setInput(e.target.value)} />
        </label>
      </div>
      {users.loading && !users.data && <Loader />}
      {users.error && <ErrorMessage message={users.error} onRetry={users.reload} />}
      {users.data?.length === 0 && <EmptyState title="Нікого не знайдено" />}
      {users.data && users.data.length > 0 && (
        <div className="table-wrap">
          <table className="table">
            <thead>
              <tr>
                <th>Користувач</th>
                <th>Контакти</th>
                <th>Роль</th>
                <th className="actions-col" />
              </tr>
            </thead>
            <tbody>
              {users.data.map((user) => (
                <tr key={user.id}>
                  <td>
                    <div className="user-cell">
                      {user.photoUrl ? <img className="avatar avatar-small" src={user.photoUrl} alt="" /> : <span className="avatar avatar-small avatar-placeholder">{initials(user.fullName)}</span>}
                      <span>
                        <strong>{user.fullName}</strong>
                        <span className="table-sub">{user.email}</span>
                      </span>
                    </div>
                  </td>
                  <td>
                    {user.phone ?? '—'}
                    {user.dateOfBirth && <span className="table-sub">нар. {formatDate(user.dateOfBirth)}</span>}
                    <span className="table-sub">з {formatDate(user.createdAt)}</span>
                  </td>
                  <td>{user.role === 'Admin' ? <Badge tone="accent">Адміністратор</Badge> : <Badge>Клієнт</Badge>}</td>
                  <td className="row-actions">
                    {user.role === 'User' && (
                      <Link className="link-button" to={`/admin/bookings?period=all&user=${user.id}`}>
                        Бронювання
                      </Link>
                    )}
                    {user.id !== me?.id && (
                      <button type="button" className="link-button" onClick={() => setChanging({ user, role: user.role === 'Admin' ? 'User' : 'Admin' })}>
                        {user.role === 'Admin' ? 'Зробити клієнтом' : 'Зробити адміном'}
                      </button>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {changing && (
        <ConfirmDialog
          title="Змінити роль?"
          confirmLabel="Змінити"
          danger={changing.role === 'Admin'}
          onConfirm={() => adminApi.users.changeRole(changing.user.id, changing.role)}
          onClose={() => setChanging(null)}
          onDone={users.reload}
        >
          {changing.user.fullName} ({changing.user.email}) стане {changing.role === 'Admin' ? 'адміністратором і отримає повний доступ до адмін-панелі' : 'звичайним клієнтом'}.
        </ConfirmDialog>
      )}
    </div>
  )
}

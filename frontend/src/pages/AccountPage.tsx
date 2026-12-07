import { useAuth } from '../auth/useAuth'
import { PageHeader } from '../components/Feedback'
import { formatDate } from '../lib/format'

export function AccountPage() {
  const { user } = useAuth()

  if (!user) return null

  return (
    <div className="stack">
      <PageHeader title="Особистий кабінет" subtitle={`Ви зареєстровані з ${formatDate(user.createdAt)}`} />
      <div className="card">
        <dl className="facts">
          <dt>Імʼя</dt>
          <dd>{user.fullName}</dd>
          <dt>Email</dt>
          <dd>{user.email}</dd>
          <dt>Телефон</dt>
          <dd>{user.phone ?? '—'}</dd>
        </dl>
      </div>
    </div>
  )
}

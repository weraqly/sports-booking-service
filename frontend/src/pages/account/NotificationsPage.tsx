import { useState } from 'react'
import { notificationsApi } from '../../api/account'
import { errorMessage } from '../../api/client'
import type { Notification } from '../../api/types'
import { Badge, EmptyState, ErrorMessage, PageHeader } from '../../components/Feedback'
import { Loader } from '../../components/Loader'
import { formatDateTime, notificationTypeLabels } from '../../lib/format'
import { useAsync } from '../../lib/useAsync'
import { useUnreadCount } from '../../lib/unreadContext'

export function NotificationsPage() {
  const [unreadOnly, setUnreadOnly] = useState(false)
  const notifications = useAsync(() => notificationsApi.list(unreadOnly), [unreadOnly])
  const unread = useUnreadCount()
  const [error, setError] = useState<string | null>(null)

  const act = async (action: () => Promise<unknown>) => {
    setError(null)
    try {
      await action()
      notifications.reload()
      unread.refresh()
    } catch (reason) {
      setError(errorMessage(reason))
    }
  }

  const open = (notification: Notification) => {
    if (!notification.isRead) act(() => notificationsApi.read(notification.id))
  }

  return (
    <div className="stack">
      <PageHeader
        title="Сповіщення"
        actions={
          <button type="button" className="button button-small button-ghost" disabled={unread.count === 0} onClick={() => act(notificationsApi.readAll)}>
            Прочитати всі
          </button>
        }
      />
      <label className="checkbox">
        <input type="checkbox" checked={unreadOnly} onChange={(e) => setUnreadOnly(e.target.checked)} />
        Лише непрочитані
      </label>
      {error && <ErrorMessage message={error} />}
      {notifications.loading && !notifications.data && <Loader />}
      {notifications.error && <ErrorMessage message={notifications.error} onRetry={notifications.reload} />}
      {notifications.data?.length === 0 && <EmptyState title={unreadOnly ? 'Усе прочитано' : 'Сповіщень немає'} />}
      <ul className="notifications">
        {notifications.data?.map((notification) => (
          <li key={notification.id} className={`notification${notification.isRead ? '' : ' notification-unread'}`}>
            <button type="button" className="notification-body" onClick={() => open(notification)}>
              <span className="notification-meta">
                <Badge tone={notification.isRead ? 'neutral' : 'accent'}>{notificationTypeLabels[notification.type]}</Badge>
                <span className="muted">{formatDateTime(notification.createdAt)}</span>
              </span>
              <strong>{notification.title}</strong>
              <span>{notification.message}</span>
            </button>
            <button type="button" className="notification-delete" aria-label="Видалити" onClick={() => act(() => notificationsApi.remove(notification.id))}>
              ×
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}

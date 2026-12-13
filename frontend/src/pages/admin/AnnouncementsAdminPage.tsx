import { useState, type FormEvent } from 'react'
import { adminApi } from '../../api/admin'
import { ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { pluralize } from '../../lib/format'
import { useAction } from '../../lib/useAction'

export function AnnouncementsAdminPage() {
  const [title, setTitle] = useState('')
  const [message, setMessage] = useState('')
  const announce = useAction()
  const reminders = useAction()
  const [confirming, setConfirming] = useState(false)
  const [result, setResult] = useState<string | null>(null)
  const [reminderResult, setReminderResult] = useState<string | null>(null)

  const submit = async (event: FormEvent) => {
    event.preventDefault()
    if (title.trim().length < 3 || message.trim().length < 3) return announce.setError('Заповніть заголовок і текст (щонайменше 3 символи).')
    if (!confirming) {
      setConfirming(true)
      return
    }
    setConfirming(false)
    let sent = 0
    const ok = await announce.run(async () => {
      sent = (await adminApi.notifications.announce(title.trim(), message.trim())).sent
    })
    if (ok) {
      announce.reset()
      setTitle('')
      setMessage('')
      setResult(`Оголошення надіслано ${sent} ${pluralize(sent, 'клієнту', 'клієнтам', 'клієнтам')}.`)
    }
  }

  const sendReminders = async () => {
    let sent = 0
    if (await reminders.run(async () => {
      sent = (await adminApi.notifications.sendReminders()).sent
    })) {
      setReminderResult(sent > 0 ? `Надіслано ${sent} ${pluralize(sent, 'нагадування', 'нагадування', 'нагадувань')}.` : 'Нових нагадувань немає — усі клієнти вже отримали їх.')
    }
  }

  return (
    <div className="stack-lg">
      <PageHeader title="Розсилка" />
      <form className="card stack" onSubmit={submit}>
        <h2>Оголошення для всіх клієнтів</h2>
        <p className="muted">З’явиться в сповіщеннях кабінету кожного клієнта й буде надіслане на email.</p>
        {announce.error && <ErrorMessage message={announce.error} />}
        {result && <p className="alert alert-success">{result}</p>}
        <FormField label="Заголовок">
          <input
            value={title}
            maxLength={200}
            onChange={(e) => {
              setTitle(e.target.value)
              setConfirming(false)
              setResult(null)
            }}
          />
        </FormField>
        <FormField label="Текст">
          <textarea
            rows={4}
            maxLength={2000}
            value={message}
            onChange={(e) => {
              setMessage(e.target.value)
              setConfirming(false)
              setResult(null)
            }}
          />
        </FormField>
        <div className="form-actions form-actions-start">
          <button type="submit" className={`button${confirming ? ' button-danger' : ''}`} disabled={announce.busy}>
            {confirming ? 'Підтвердити: надіслати всім' : 'Надіслати'}
          </button>
          {confirming && (
            <button type="button" className="button button-ghost" onClick={() => setConfirming(false)}>
              Скасувати
            </button>
          )}
        </div>
      </form>

      <section className="card stack">
        <h2>Нагадування про тренування</h2>
        <p className="muted">
          Сервер сам надсилає нагадування за добу до заняття кожні кілька хвилин. Кнопка запускає цю перевірку негайно; повторно нагадування не надсилаються.
        </p>
        {reminders.error && <ErrorMessage message={reminders.error} />}
        {reminderResult && <p className="alert alert-success">{reminderResult}</p>}
        <div className="form-actions form-actions-start">
          <button type="button" className="button button-ghost" disabled={reminders.busy} onClick={sendReminders}>
            Надіслати нагадування зараз
          </button>
        </div>
      </section>
    </div>
  )
}

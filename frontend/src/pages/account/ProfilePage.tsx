import { useRef, useState, type FormEvent } from 'react'
import { profileApi } from '../../api/account'
import { errorMessage, toApiError } from '../../api/client'
import { useAuth } from '../../auth/useAuth'
import { ErrorMessage, PageHeader } from '../../components/Feedback'
import { FormField } from '../../components/FormField'
import { dayKey } from '../../lib/format'
import { initials } from '../../lib/text'

const MAX_PHOTO_BYTES = 2 * 1024 * 1024

export function ProfilePage() {
  const { user, setUser } = useAuth()
  const fileInput = useRef<HTMLInputElement>(null)
  const [today] = useState(() => dayKey(new Date().toISOString()))
  const [form, setForm] = useState({
    fullName: user?.fullName ?? '',
    phone: user?.phone ?? '',
    dateOfBirth: user?.dateOfBirth ?? '',
    preferences: user?.preferences ?? '',
  })
  const [profileState, setProfileState] = useState<{ error?: string; saved?: boolean; saving?: boolean }>({})
  const [photoState, setPhotoState] = useState<{ error?: string; busy?: boolean }>({})
  const [passwords, setPasswords] = useState({ current: '', next: '', confirm: '' })
  const [passwordState, setPasswordState] = useState<{ error?: string; saved?: boolean; saving?: boolean }>({})

  if (!user) return null

  const saveProfile = async (event: FormEvent) => {
    event.preventDefault()
    if (form.fullName.trim().length < 2) {
      setProfileState({ error: 'Вкажіть імʼя та прізвище.' })
      return
    }
    setProfileState({ saving: true })
    try {
      setUser(
        await profileApi.update({
          fullName: form.fullName.trim(),
          phone: form.phone.trim() || null,
          dateOfBirth: form.dateOfBirth || null,
          preferences: form.preferences.trim() || null,
        }),
      )
      setProfileState({ saved: true })
    } catch (reason) {
      setProfileState({ error: errorMessage(reason) })
    }
  }

  const uploadPhoto = async (file: File | undefined) => {
    if (!file) return
    if (!['image/jpeg', 'image/png', 'image/webp'].includes(file.type)) {
      setPhotoState({ error: 'Підтримуються JPEG, PNG і WebP.' })
      return
    }
    if (file.size > MAX_PHOTO_BYTES) {
      setPhotoState({ error: 'Фото має бути не більше 2 МБ.' })
      return
    }
    setPhotoState({ busy: true })
    try {
      setUser(await profileApi.uploadPhoto(file))
      setPhotoState({})
    } catch (reason) {
      const error = toApiError(reason)
      setPhotoState({ error: error.fieldErrors.file?.[0] ?? error.message })
    } finally {
      if (fileInput.current) fileInput.current.value = ''
    }
  }

  const deletePhoto = async () => {
    setPhotoState({ busy: true })
    try {
      setUser(await profileApi.deletePhoto())
      setPhotoState({})
    } catch (reason) {
      setPhotoState({ error: errorMessage(reason) })
    }
  }

  const changePassword = async (event: FormEvent) => {
    event.preventDefault()
    if (passwords.next.length < 8 || !/\d/.test(passwords.next) || !/[^\d\s]/.test(passwords.next)) {
      setPasswordState({ error: 'Новий пароль: щонайменше 8 символів, літери та цифри.' })
      return
    }
    if (passwords.next !== passwords.confirm) {
      setPasswordState({ error: 'Паролі не збігаються.' })
      return
    }
    setPasswordState({ saving: true })
    try {
      await profileApi.changePassword(passwords.current, passwords.next)
      setPasswords({ current: '', next: '', confirm: '' })
      setPasswordState({ saved: true })
    } catch (reason) {
      const error = toApiError(reason)
      setPasswordState({ error: error.fieldErrors.CurrentPassword ? 'Поточний пароль неправильний.' : error.message })
    }
  }

  return (
    <div className="stack-lg">
      <PageHeader title="Профіль" />

      <section className="card profile-photo">
        {user.photoUrl ? (
          <img className="avatar avatar-large" src={user.photoUrl} alt="Фото профілю" />
        ) : (
          <span className="avatar avatar-large avatar-placeholder">{initials(user.fullName)}</span>
        )}
        <div className="stack-sm">
          <strong>Фото профілю</strong>
          <span className="muted">JPEG, PNG або WebP до 2 МБ</span>
          {photoState.error && <ErrorMessage message={photoState.error} />}
          <div className="form-actions form-actions-start">
            <input
              ref={fileInput}
              type="file"
              accept="image/jpeg,image/png,image/webp"
              hidden
              onChange={(e) => uploadPhoto(e.target.files?.[0])}
            />
            <button type="button" className="button button-small" disabled={photoState.busy} onClick={() => fileInput.current?.click()}>
              {user.photoUrl ? 'Змінити фото' : 'Завантажити фото'}
            </button>
            {user.photoUrl && (
              <button type="button" className="button button-small button-ghost" disabled={photoState.busy} onClick={deletePhoto}>
                Видалити
              </button>
            )}
          </div>
        </div>
      </section>

      <form className="card stack" onSubmit={saveProfile}>
        <h2>Особисті дані</h2>
        {profileState.error && <ErrorMessage message={profileState.error} />}
        {profileState.saved && <p className="alert alert-success">Зміни збережено.</p>}
        <div className="form-grid">
          <FormField label="Імʼя та прізвище">
            <input value={form.fullName} maxLength={200} onChange={(e) => setForm({ ...form, fullName: e.target.value })} />
          </FormField>
          <FormField label="Email" hint="Email змінити не можна">
            <input value={user.email} disabled />
          </FormField>
          <FormField label="Телефон">
            <input type="tel" value={form.phone} maxLength={30} onChange={(e) => setForm({ ...form, phone: e.target.value })} />
          </FormField>
          <FormField label="Дата народження" hint="Потрібна, щоб перевіряти вікові обмеження секцій">
            <input type="date" max={today} value={form.dateOfBirth} onChange={(e) => setForm({ ...form, dateOfBirth: e.target.value })} />
          </FormField>
        </div>
        <FormField label="Вподобання" hint="Улюблені види спорту, зручний час, побажання до тренувань">
          <textarea rows={3} maxLength={1000} value={form.preferences} onChange={(e) => setForm({ ...form, preferences: e.target.value })} />
        </FormField>
        <div className="form-actions form-actions-start">
          <button type="submit" className="button" disabled={profileState.saving}>
            Зберегти
          </button>
        </div>
      </form>

      <form className="card stack" onSubmit={changePassword}>
        <h2>Зміна пароля</h2>
        {passwordState.error && <ErrorMessage message={passwordState.error} />}
        {passwordState.saved && <p className="alert alert-success">Пароль змінено.</p>}
        <div className="form-grid">
          <FormField label="Поточний пароль">
            <input type="password" autoComplete="current-password" required value={passwords.current} onChange={(e) => setPasswords({ ...passwords, current: e.target.value })} />
          </FormField>
          <span />
          <FormField label="Новий пароль">
            <input type="password" autoComplete="new-password" required value={passwords.next} onChange={(e) => setPasswords({ ...passwords, next: e.target.value })} />
          </FormField>
          <FormField label="Повторіть новий пароль">
            <input type="password" autoComplete="new-password" required value={passwords.confirm} onChange={(e) => setPasswords({ ...passwords, confirm: e.target.value })} />
          </FormField>
        </div>
        <div className="form-actions form-actions-start">
          <button type="submit" className="button" disabled={passwordState.saving}>
            Змінити пароль
          </button>
        </div>
      </form>
    </div>
  )
}

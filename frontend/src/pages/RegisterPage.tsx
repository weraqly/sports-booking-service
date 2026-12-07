import { useState, type ChangeEvent, type FormEvent } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router'
import { toApiError } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { ErrorMessage } from '../components/Feedback'
import { FormField } from '../components/FormField'
import { safeRedirect } from '../lib/text'

interface FormState {
  fullName: string
  email: string
  phone: string
  password: string
  confirm: string
}

type Errors = Partial<Record<keyof FormState, string>>

function validate(form: FormState): Errors {
  const errors: Errors = {}
  if (form.fullName.trim().length < 2) errors.fullName = 'Вкажіть імʼя та прізвище.'
  if (!/^\S+@\S+\.\S+$/.test(form.email.trim())) errors.email = 'Вкажіть коректний email.'
  if (form.phone && !/^\+?[\d\s()-]{7,20}$/.test(form.phone)) errors.phone = 'Некоректний номер телефону.'
  if (form.password.length < 8 || !/[A-Za-zА-Яа-яІіЇїЄєҐґ]/.test(form.password) || !/\d/.test(form.password)) {
    errors.password = 'Щонайменше 8 символів, літери та цифри.'
  }
  if (form.confirm !== form.password) errors.confirm = 'Паролі не збігаються.'
  return errors
}

const serverFields: Record<string, keyof FormState> = { Email: 'email', Password: 'password', FullName: 'fullName', Phone: 'phone' }

export function RegisterPage() {
  const { register } = useAuth()
  const navigate = useNavigate()
  const [params] = useSearchParams()
  const [form, setForm] = useState<FormState>({ fullName: '', email: '', phone: '', password: '', confirm: '' })
  const [errors, setErrors] = useState<Errors>({})
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  const update = (key: keyof FormState) => (event: ChangeEvent<HTMLInputElement>) =>
    setForm((current) => ({ ...current, [key]: event.target.value }))

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    const found = validate(form)
    setErrors(found)
    setError(null)
    if (Object.keys(found).length > 0) return

    setSubmitting(true)
    try {
      await register({ fullName: form.fullName.trim(), email: form.email.trim(), phone: form.phone.trim() || null, password: form.password })
      navigate(safeRedirect(params.get('redirect')), { replace: true })
    } catch (reason) {
      const apiError = toApiError(reason)
      const fieldErrors: Errors = {}
      for (const [field, messages] of Object.entries(apiError.fieldErrors)) {
        const key = serverFields[field]
        if (key) fieldErrors[key] = messages[0]
      }
      setErrors(fieldErrors)
      setError(apiError.status === 409 ? 'Користувач із таким email уже зареєстрований.' : apiError.message)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="auth-page">
      <form className="card auth-card stack" onSubmit={handleSubmit} noValidate>
        <h1>Реєстрація</h1>
        <p className="muted">Після реєстрації ви отримаєте картку лояльності з вітальними бонусами.</p>
        {error && <ErrorMessage message={error} />}
        <FormField label="Імʼя та прізвище" error={errors.fullName}>
          <input autoComplete="name" value={form.fullName} onChange={update('fullName')} />
        </FormField>
        <FormField label="Email" error={errors.email}>
          <input type="email" autoComplete="email" value={form.email} onChange={update('email')} />
        </FormField>
        <FormField label="Телефон" error={errors.phone} hint="Необовʼязково">
          <input type="tel" autoComplete="tel" value={form.phone} onChange={update('phone')} />
        </FormField>
        <FormField label="Пароль" error={errors.password} hint="Щонайменше 8 символів, літери та цифри">
          <input type="password" autoComplete="new-password" value={form.password} onChange={update('password')} />
        </FormField>
        <FormField label="Повторіть пароль" error={errors.confirm}>
          <input type="password" autoComplete="new-password" value={form.confirm} onChange={update('confirm')} />
        </FormField>
        <button type="submit" className="button button-block" disabled={submitting}>
          {submitting ? 'Реєстрація…' : 'Зареєструватися'}
        </button>
        <p className="muted center">
          Вже маєте обліковий запис? <Link to={`/login${params.toString() ? `?${params}` : ''}`}>Увійти</Link>
        </p>
      </form>
    </div>
  )
}

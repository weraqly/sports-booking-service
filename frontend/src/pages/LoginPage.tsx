import { useState, type FormEvent } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router'
import { errorMessage } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { ErrorMessage } from '../components/Feedback'
import { FormField } from '../components/FormField'
import { safeRedirect } from '../lib/text'

export function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [params] = useSearchParams()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  const handleSubmit = async (event: FormEvent) => {
    event.preventDefault()
    setSubmitting(true)
    setError(null)

    try {
      const user = await login({ email: email.trim(), password })
      const redirect = params.get('redirect')
      navigate(redirect ? safeRedirect(redirect) : user.role === 'Admin' ? '/admin' : '/', { replace: true })
    } catch (reason) {
      setError(errorMessage(reason))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="auth-page">
      <form className="card auth-card stack" onSubmit={handleSubmit}>
        <h1>Вхід</h1>
        {error && <ErrorMessage message={error} />}
        <FormField label="Email">
          <input type="email" autoComplete="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
        </FormField>
        <FormField label="Пароль">
          <input type="password" autoComplete="current-password" required value={password} onChange={(e) => setPassword(e.target.value)} />
        </FormField>
        <button type="submit" className="button button-block" disabled={submitting}>
          {submitting ? 'Вхід…' : 'Увійти'}
        </button>
        <p className="muted center">
          Немає облікового запису? <Link to={`/register${params.toString() ? `?${params}` : ''}`}>Зареєструватися</Link>
        </p>
      </form>
    </div>
  )
}

import { Link } from 'react-router'

export function NotFoundPage() {
  return (
    <div className="empty-state not-found">
      <h1>404</h1>
      <p className="muted">Такої сторінки не існує.</p>
      <Link to="/" className="button">
        На головну
      </Link>
    </div>
  )
}

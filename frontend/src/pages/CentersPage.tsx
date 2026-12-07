import { Link } from 'react-router'
import { catalogApi } from '../api/catalog'
import { ErrorMessage, PageHeader } from '../components/Feedback'
import { Loader } from '../components/Loader'
import { pluralize } from '../lib/format'
import { useAsync } from '../lib/useAsync'

export function CentersPage() {
  const centers = useAsync(() => catalogApi.centers(), [])

  return (
    <div className="stack">
      <PageHeader title="Спортивні центри" />
      {centers.loading && <Loader />}
      {centers.error && <ErrorMessage message={centers.error} onRetry={centers.reload} />}
      <div className="grid grid-2">
        {centers.data?.map((center) => (
          <Link key={center.id} to={`/centers/${center.id}`} className="card card-link">
            <h3 className="card-title">{center.name}</h3>
            <p className="muted card-meta">
              {center.city}, {center.address}
            </p>
            {center.description && <p className="card-text">{center.description}</p>}
            <div className="card-footer">
              <span>
                {center.hallCount} {pluralize(center.hallCount, 'зал', 'зали', 'залів')}
              </span>
              {center.phone && <span className="muted">{center.phone}</span>}
            </div>
          </Link>
        ))}
      </div>
    </div>
  )
}

import { Link, useParams } from 'react-router'
import { catalogApi } from '../api/catalog'
import { ErrorMessage } from '../components/Feedback'
import { HallCard } from '../components/HallCard'
import { Loader } from '../components/Loader'
import { SectionCard } from '../components/SectionCard'
import { useAsync } from '../lib/useAsync'

export function CenterDetailsPage() {
  const { id = '' } = useParams()
  const center = useAsync(() => catalogApi.center(id), [id])
  const sections = useAsync(() => catalogApi.sections({ sportCenterId: id }), [id])

  if (center.loading) return <Loader />
  if (center.error || !center.data) return <ErrorMessage message={center.error ?? 'Центр не знайдено.'} onRetry={center.reload} />

  const { center: info, halls } = center.data

  return (
    <div className="stack-lg">
      <Link to="/centers" className="back-link">
        ← Усі центри
      </Link>
      <section className="stack">
        <h1>{info.name}</h1>
        <p className="muted">
          {info.city}, {info.address}
          {info.phone && ` · ${info.phone}`}
        </p>
        {info.description && <p className="lead">{info.description}</p>}
      </section>
      <section className="stack">
        <h2>Зали</h2>
        <div className="grid grid-3">
          {halls.map((hall) => (
            <HallCard key={hall.id} hall={hall} />
          ))}
        </div>
      </section>
      {sections.data && sections.data.length > 0 && (
        <section className="stack">
          <h2>Секції</h2>
          <div className="grid grid-3">
            {sections.data.map((section) => (
              <SectionCard key={section.id} section={section} />
            ))}
          </div>
        </section>
      )}
    </div>
  )
}

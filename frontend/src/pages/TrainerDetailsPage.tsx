import { Link, useParams } from 'react-router'
import { catalogApi } from '../api/catalog'
import { ErrorMessage } from '../components/Feedback'
import { Loader } from '../components/Loader'
import { SectionCard } from '../components/SectionCard'
import { pluralize } from '../lib/format'
import { initials } from '../lib/text'
import { useAsync } from '../lib/useAsync'

export function TrainerDetailsPage() {
  const { id = '' } = useParams()
  const details = useAsync(() => catalogApi.trainer(id), [id])

  if (details.loading) return <Loader />
  if (details.error || !details.data) return <ErrorMessage message={details.error ?? 'Тренера не знайдено.'} onRetry={details.reload} />

  const { trainer, sections } = details.data

  return (
    <div className="stack-lg">
      <Link to="/trainers" className="back-link">
        ← Усі тренери
      </Link>
      <section className="trainer-hero">
        {trainer.photoUrl ? (
          <img className="avatar avatar-large" src={trainer.photoUrl} alt="" />
        ) : (
          <span className="avatar avatar-large avatar-placeholder">{initials(trainer.fullName)}</span>
        )}
        <div className="stack-sm">
          <h1>{trainer.fullName}</h1>
          <p className="muted">
            {trainer.sportTypeName} · досвід {trainer.experienceYears} {pluralize(trainer.experienceYears, 'рік', 'роки', 'років')}
          </p>
          {trainer.bio && <p className="lead">{trainer.bio}</p>}
        </div>
      </section>
      <section className="stack">
        <h2>Секції тренера</h2>
        <div className="grid grid-3">
          {sections.map((section) => (
            <SectionCard key={section.id} section={section} />
          ))}
        </div>
      </section>
    </div>
  )
}

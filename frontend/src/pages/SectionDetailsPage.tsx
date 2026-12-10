import { Link, useParams } from 'react-router'
import { catalogApi } from '../api/catalog'
import { BookButton } from '../components/BookButton'
import { Badge, ErrorMessage } from '../components/Feedback'
import { Loader } from '../components/Loader'
import { SlotList } from '../components/SlotList'
import { ageCategoryLabels, formatMoney, skillLevelLabels } from '../lib/format'
import { useAsync } from '../lib/useAsync'

export function SectionDetailsPage() {
  const { id = '' } = useParams()
  const details = useAsync(() => catalogApi.section(id), [id])

  if (!details.data && details.loading) return <Loader />
  if (!details.data) return <ErrorMessage message={details.error ?? 'Секцію не знайдено.'} onRetry={details.reload} />

  const { section, upcomingSlots } = details.data

  return (
    <div className="stack-lg">
      <Link to="/sections" className="back-link">
        ← Усі секції
      </Link>
      <section className="details">
        <div className="details-main stack">
          <div className="card-tags">
            <Badge tone="accent">{section.sportTypeName}</Badge>
            <Badge>{skillLevelLabels[section.level]}</Badge>
            <Badge>{ageCategoryLabels[section.ageCategory]}</Badge>
          </div>
          <h1>{section.name}</h1>
          {section.description && <p className="lead">{section.description}</p>}
        </div>
        <aside className="card details-aside">
          <dl className="facts">
            <dt>Ціна відвідування</dt>
            <dd className="facts-price">{formatMoney(section.pricePerVisit)}</dd>
            <dt>Центр</dt>
            <dd>
              <Link to={`/centers/${section.sportCenterId}`}>{section.sportCenterName}</Link>
            </dd>
            <dt>Зал</dt>
            <dd>
              <Link to={`/halls/${section.hallId}`}>{section.hallName}</Link>
            </dd>
            <dt>Тренер</dt>
            <dd>{section.trainerId ? <Link to={`/trainers/${section.trainerId}`}>{section.trainerName}</Link> : '—'}</dd>
            <dt>Група</dt>
            <dd>до {section.maxParticipants} учасників</dd>
          </dl>
        </aside>
      </section>
      <section className="stack">
        <h2>Розклад</h2>
        <SlotList slots={upcomingSlots} renderAction={(slot) => <BookButton slot={slot} onBooked={details.reload} />} />
      </section>
    </div>
  )
}

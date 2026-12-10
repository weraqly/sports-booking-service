import { Link, useParams } from 'react-router'
import { catalogApi } from '../api/catalog'
import { BookButton } from '../components/BookButton'
import { Badge, ErrorMessage } from '../components/Feedback'
import { Loader } from '../components/Loader'
import { SlotList } from '../components/SlotList'
import { formatMoney, hallTypeLabels } from '../lib/format'
import { useAsync } from '../lib/useAsync'

export function HallDetailsPage() {
  const { id = '' } = useParams()
  const hall = useAsync(() => catalogApi.hall(id), [id])
  const slots = useAsync(() => catalogApi.slots({ hallId: id, type: 'Hall' }), [id])
  const sections = useAsync(() => catalogApi.sections(), [])

  if (hall.loading) return <Loader />
  if (hall.error || !hall.data) return <ErrorMessage message={hall.error ?? 'Зал не знайдено.'} onRetry={hall.reload} />

  const data = hall.data
  const hallSections = (sections.data ?? []).filter((s) => s.hallId === data.id)

  return (
    <div className="stack-lg">
      <Link to="/halls" className="back-link">
        ← Усі зали
      </Link>
      <section className="details">
        <div className="details-main stack">
          <div className="card-tags">
            <Badge tone="accent">{hallTypeLabels[data.type]}</Badge>
            <Badge>{data.sportTypeName}</Badge>
          </div>
          <h1>{data.name}</h1>
          {data.description && <p className="lead">{data.description}</p>}
          {data.type === 'Pool' && <p className="note">Власники картки Premium відвідують басейн безкоштовно.</p>}
        </div>
        <aside className="card details-aside">
          <dl className="facts">
            <dt>Оренда</dt>
            <dd className="facts-price">{formatMoney(data.pricePerHour)}/год</dd>
            <dt>Центр</dt>
            <dd>
              <Link to={`/centers/${data.sportCenterId}`}>{data.sportCenterName}</Link>
            </dd>
            <dt>Адреса</dt>
            <dd>
              {data.city}, {data.address}
            </dd>
            <dt>Місткість</dt>
            <dd>до {data.capacity} осіб</dd>
          </dl>
        </aside>
      </section>
      <section className="stack">
        <h2>Вільний час для оренди</h2>
        {!slots.data && slots.loading ? <Loader /> : slots.error ? <ErrorMessage message={slots.error} onRetry={slots.reload} /> : <SlotList slots={slots.data ?? []} renderAction={(slot) => <BookButton slot={slot} onBooked={slots.reload} />} />}
      </section>
      {hallSections.length > 0 && (
        <section className="stack">
          <h2>Секції в цьому залі</h2>
          <ul className="link-list">
            {hallSections.map((section) => (
              <li key={section.id}>
                <Link to={`/sections/${section.id}`}>{section.name}</Link>
              </li>
            ))}
          </ul>
        </section>
      )}
    </div>
  )
}

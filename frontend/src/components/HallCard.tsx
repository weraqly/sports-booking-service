import { Link } from 'react-router'
import type { Hall } from '../api/types'
import { formatMoney, hallTypeLabels } from '../lib/format'
import { Badge } from './Feedback'

export function HallCard({ hall }: { hall: Hall }) {
  return (
    <Link to={`/halls/${hall.id}`} className="card card-link">
      <div className="card-top">
        <Badge tone="accent">{hallTypeLabels[hall.type]}</Badge>
        <span className="card-price">{formatMoney(hall.pricePerHour)}/год</span>
      </div>
      <h3 className="card-title">{hall.name}</h3>
      <p className="muted card-meta">
        {hall.sportCenterName} · {hall.city}, {hall.address}
      </p>
      <div className="card-tags">
        <Badge>{hall.sportTypeName}</Badge>
        <Badge>до {hall.capacity} осіб</Badge>
      </div>
      {hall.description && <p className="card-text">{hall.description}</p>}
    </Link>
  )
}

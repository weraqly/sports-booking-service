import { Link } from 'react-router'
import type { Section } from '../api/types'
import { ageCategoryLabels, formatDateTime, formatMoney, skillLevelLabels } from '../lib/format'
import { Badge } from './Feedback'

export function SectionCard({ section }: { section: Section }) {
  return (
    <Link to={`/sections/${section.id}`} className="card card-link">
      <div className="card-top">
        <Badge tone="accent">{section.sportTypeName}</Badge>
        <span className="card-price">{formatMoney(section.pricePerVisit)}</span>
      </div>
      <h3 className="card-title">{section.name}</h3>
      <p className="muted card-meta">
        {section.sportCenterName} · {section.hallName}
      </p>
      <div className="card-tags">
        <Badge>{skillLevelLabels[section.level]}</Badge>
        <Badge>{ageCategoryLabels[section.ageCategory]}</Badge>
      </div>
      <div className="card-footer">
        <span>{section.trainerName ? `Тренер: ${section.trainerName}` : 'Без тренера'}</span>
        <span className="muted">{section.nextSlotAt ? `Найближче: ${formatDateTime(section.nextSlotAt)}` : 'Розклад уточнюється'}</span>
      </div>
    </Link>
  )
}

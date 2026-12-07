import type { ReactNode } from 'react'
import type { TimeSlot } from '../api/types'
import { dayKey, formatDayHeading, formatMoney, formatTimeRange, pluralize } from '../lib/format'
import { EmptyState } from './Feedback'

interface SlotListProps {
  slots: TimeSlot[]
  showActivity?: boolean
  renderAction?: (slot: TimeSlot) => ReactNode
}

export function SlotList({ slots, showActivity = false, renderAction }: SlotListProps) {
  if (slots.length === 0) {
    return <EmptyState title="Немає доступного розкладу">Спробуйте пізніше — розклад оновлюється щотижня.</EmptyState>
  }

  const groups = new Map<string, TimeSlot[]>()
  for (const slot of slots) {
    const key = dayKey(slot.startsAt)
    groups.set(key, [...(groups.get(key) ?? []), slot])
  }

  return (
    <div className="slot-days">
      {[...groups.values()].map((daySlots) => (
        <section key={dayKey(daySlots[0].startsAt)} className="slot-day">
          <h3 className="slot-day-title">{formatDayHeading(daySlots[0].startsAt)}</h3>
          <ul className="slot-list">
            {daySlots.map((slot) => (
              <li key={slot.id} className={`slot${slot.freePlaces === 0 ? ' slot-full' : ''}`}>
                <span className="slot-time">{formatTimeRange(slot.startsAt, slot.endsAt)}</span>
                <span className="slot-info">
                  {showActivity && <strong>{slot.sectionName ?? slot.hallName}</strong>}
                  <span className="muted">
                    {slot.type === 'Hall'
                      ? slot.freePlaces > 0
                        ? 'Вільно'
                        : 'Зайнято'
                      : slot.freePlaces > 0
                        ? `${slot.freePlaces} ${pluralize(slot.freePlaces, 'місце', 'місця', 'місць')}`
                        : 'Місць немає'}
                  </span>
                </span>
                <span className="slot-price">{formatMoney(slot.price)}</span>
                {renderAction && <span className="slot-action">{renderAction(slot)}</span>}
              </li>
            ))}
          </ul>
        </section>
      ))}
    </div>
  )
}

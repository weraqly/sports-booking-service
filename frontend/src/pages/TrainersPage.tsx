import { useState } from 'react'
import { Link } from 'react-router'
import { catalogApi } from '../api/catalog'
import { EmptyState, ErrorMessage, PageHeader } from '../components/Feedback'
import { Loader } from '../components/Loader'
import { pluralize } from '../lib/format'
import { initials } from '../lib/text'
import { useAsync } from '../lib/useAsync'

export function TrainersPage() {
  const [search, setSearch] = useState('')
  const trainers = useAsync(() => catalogApi.trainers(), [])
  const query = search.trim().toLocaleLowerCase('uk')
  const visible = (trainers.data ?? []).filter(
    (t) => !query || t.fullName.toLocaleLowerCase('uk').includes(query) || t.sportTypeName.toLocaleLowerCase('uk').includes(query),
  )

  return (
    <div className="stack">
      <PageHeader title="Тренери" />
      <div className="filter-bar">
        <label className="filter filter-grow">
          <span className="filter-label">Пошук</span>
          <input type="search" placeholder="Імʼя або вид спорту" value={search} onChange={(e) => setSearch(e.target.value)} />
        </label>
      </div>
      {trainers.loading && <Loader />}
      {trainers.error && <ErrorMessage message={trainers.error} onRetry={trainers.reload} />}
      {trainers.data && visible.length === 0 && <EmptyState title="Тренерів не знайдено" />}
      <div className="grid grid-3">
        {visible.map((trainer) => (
          <Link key={trainer.id} to={`/trainers/${trainer.id}`} className="card card-link trainer-card">
            {trainer.photoUrl ? (
              <img className="avatar" src={trainer.photoUrl} alt="" />
            ) : (
              <span className="avatar avatar-placeholder">{initials(trainer.fullName)}</span>
            )}
            <div>
              <h3 className="card-title">{trainer.fullName}</h3>
              <p className="muted card-meta">
                {trainer.sportTypeName} · досвід {trainer.experienceYears} {pluralize(trainer.experienceYears, 'рік', 'роки', 'років')}
              </p>
              <p className="card-meta">
                {trainer.sectionCount} {pluralize(trainer.sectionCount, 'секція', 'секції', 'секцій')}
              </p>
            </div>
          </Link>
        ))}
      </div>
    </div>
  )
}

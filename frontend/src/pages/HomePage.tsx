import { Link } from 'react-router'
import { catalogApi } from '../api/catalog'
import { SectionCard } from '../components/SectionCard'
import { Loader } from '../components/Loader'
import { ErrorMessage } from '../components/Feedback'
import { formatDate } from '../lib/format'
import { useAsync } from '../lib/useAsync'

export function HomePage() {
  const promotions = useAsync(() => catalogApi.promotions(), [])
  const sportTypes = useAsync(() => catalogApi.sportTypes(), [])
  const sections = useAsync(() => catalogApi.sections(), [])

  const upcoming = (sections.data ?? [])
    .filter((s) => s.nextSlotAt)
    .sort((a, b) => a.nextSlotAt!.localeCompare(b.nextSlotAt!))
    .slice(0, 6)

  return (
    <div className="stack-lg">
      <section className="hero">
        <div className="hero-text">
          <h1>Тренуйся, коли зручно</h1>
          <p>Секції для дітей і дорослих, оренда залів, басейнів і кортів у спортивних центрах міста. Бронюйте онлайн за хвилину.</p>
          <div className="hero-actions">
            <Link to="/sections" className="button">
              Обрати секцію
            </Link>
            <Link to="/halls" className="button button-ghost button-light">
              Орендувати зал
            </Link>
          </div>
        </div>
        <ul className="hero-points">
          <li>
            <strong>Підтвердження одразу</strong>
            <span>Оплата карткою, абонементом або бонусами</span>
          </li>
          <li>
            <strong>Картка лояльності</strong>
            <span>Бали за кожне заняття, Premium — басейн безкоштовно</span>
          </li>
          <li>
            <strong>Нагадування</strong>
            <span>Повідомимо за добу до тренування</span>
          </li>
        </ul>
      </section>

      {promotions.data && promotions.data.length > 0 && (
        <section className="stack">
          <h2>Акції</h2>
          <div className="grid grid-3">
            {promotions.data.map((promotion) => (
              <article key={promotion.id} className="card promo">
                <span className="promo-discount">−{promotion.discountPercent}%</span>
                <h3 className="card-title">{promotion.title}</h3>
                <p className="card-text">{promotion.description}</p>
                <p className="muted card-meta">
                  {promotion.sportTypeName ?? 'Усі види спорту'} · до {formatDate(promotion.endsAt)}
                  {!promotion.isRunning && ` · стартує ${formatDate(promotion.startsAt)}`}
                </p>
              </article>
            ))}
          </div>
        </section>
      )}

      {sportTypes.data && (
        <section className="stack">
          <h2>Види спорту</h2>
          <div className="chips">
            {sportTypes.data.map((sport) => (
              <Link key={sport.id} to={`/sections?sportTypeId=${sport.id}`} className="chip">
                {sport.name}
              </Link>
            ))}
          </div>
        </section>
      )}

      <section className="stack">
        <div className="section-heading">
          <h2>Найближчі заняття</h2>
          <Link to="/sections">Усі секції →</Link>
        </div>
        {sections.loading && <Loader />}
        {sections.error && <ErrorMessage message={sections.error} onRetry={sections.reload} />}
        <div className="grid grid-3">
          {upcoming.map((section) => (
            <SectionCard key={section.id} section={section} />
          ))}
        </div>
      </section>
    </div>
  )
}

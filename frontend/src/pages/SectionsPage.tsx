import { useEffect, useState } from 'react'
import { catalogApi } from '../api/catalog'
import type { AgeCategory, SkillLevel } from '../api/types'
import { EmptyState, ErrorMessage, PageHeader } from '../components/Feedback'
import { FilterBar, SelectFilter } from '../components/Filters'
import { Loader } from '../components/Loader'
import { SectionCard } from '../components/SectionCard'
import { ageCategoryLabels, pluralize, skillLevelLabels } from '../lib/format'
import { useAsync } from '../lib/useAsync'
import { useQueryFilters } from '../lib/useQueryFilters'

const keys = ['sportTypeId', 'level', 'ageCategory', 'city', 'sportCenterId', 'search'] as const

export function SectionsPage() {
  const filters = useQueryFilters(keys)
  const { values } = filters
  const [search, setSearch] = useState(values.search)
  const options = useAsync(() => Promise.all([catalogApi.filters(), catalogApi.centers()]), [])

  useEffect(() => {
    const timer = setTimeout(() => {
      if (search !== values.search) filters.set('search', search.trim())
    }, 350)
    return () => clearTimeout(timer)
  })

  const sections = useAsync(
    () =>
      catalogApi.sections({
        sportTypeId: values.sportTypeId || undefined,
        level: (values.level || undefined) as SkillLevel | undefined,
        ageCategory: (values.ageCategory || undefined) as AgeCategory | undefined,
        city: values.city || undefined,
        sportCenterId: values.sportCenterId || undefined,
        search: values.search || undefined,
      }),
    [values.sportTypeId, values.level, values.ageCategory, values.city, values.sportCenterId, values.search],
  )

  const [catalogFilters, centers] = options.data ?? [undefined, []]
  const count = sections.data?.length ?? 0

  return (
    <div className="stack">
      <PageHeader title="Спортивні секції" subtitle="Групові заняття з тренером для дітей і дорослих" />
      <FilterBar
        active={filters.active}
        onReset={() => {
          setSearch('')
          filters.reset()
        }}
      >
        <label className="filter filter-grow">
          <span className="filter-label">Пошук</span>
          <input type="search" placeholder="Назва секції" value={search} onChange={(e) => setSearch(e.target.value)} />
        </label>
        <SelectFilter
          label="Вид спорту"
          value={values.sportTypeId}
          onChange={(v) => filters.set('sportTypeId', v)}
          options={(catalogFilters?.sportTypes ?? []).map((s) => ({ value: s.id, label: s.name }))}
        />
        <SelectFilter
          label="Рівень"
          value={values.level}
          onChange={(v) => filters.set('level', v)}
          options={(catalogFilters?.levels ?? []).map((l) => ({ value: l, label: skillLevelLabels[l] }))}
        />
        <SelectFilter
          label="Вік"
          value={values.ageCategory}
          onChange={(v) => filters.set('ageCategory', v)}
          options={(catalogFilters?.ageCategories ?? []).map((a) => ({ value: a, label: ageCategoryLabels[a] }))}
        />
        <SelectFilter
          label="Місто"
          value={values.city}
          onChange={(v) => filters.set('city', v)}
          options={(catalogFilters?.cities ?? []).map((c) => ({ value: c, label: c }))}
        />
        <SelectFilter
          label="Центр"
          value={values.sportCenterId}
          onChange={(v) => filters.set('sportCenterId', v)}
          options={centers.filter((c) => !values.city || c.city === values.city).map((c) => ({ value: c.id, label: c.name }))}
        />
      </FilterBar>

      {sections.loading && <Loader />}
      {sections.error && <ErrorMessage message={sections.error} onRetry={sections.reload} />}
      {!sections.loading && !sections.error && (
        <>
          <p className="muted">
            Знайдено {count} {pluralize(count, 'секцію', 'секції', 'секцій')}
          </p>
          {count === 0 ? (
            <EmptyState title="Нічого не знайдено">Змініть або скиньте фільтри.</EmptyState>
          ) : (
            <div className="grid grid-3">
              {sections.data!.map((section) => (
                <SectionCard key={section.id} section={section} />
              ))}
            </div>
          )}
        </>
      )}
    </div>
  )
}

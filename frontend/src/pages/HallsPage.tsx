import { catalogApi } from '../api/catalog'
import type { HallType } from '../api/types'
import { EmptyState, ErrorMessage, PageHeader } from '../components/Feedback'
import { FilterBar, SelectFilter } from '../components/Filters'
import { HallCard } from '../components/HallCard'
import { Loader } from '../components/Loader'
import { hallTypeLabels } from '../lib/format'
import { useAsync } from '../lib/useAsync'
import { useQueryFilters } from '../lib/useQueryFilters'

const keys = ['type', 'sportTypeId', 'city'] as const

export function HallsPage() {
  const filters = useQueryFilters(keys)
  const { values } = filters
  const options = useAsync(() => catalogApi.filters(), [])
  const halls = useAsync(
    () =>
      catalogApi.halls({
        type: (values.type || undefined) as HallType | undefined,
        sportTypeId: values.sportTypeId || undefined,
        city: values.city || undefined,
      }),
    [values.type, values.sportTypeId, values.city],
  )

  return (
    <div className="stack">
      <PageHeader title="Оренда залів" subtitle="Тренажерні зали, майданчики, корти й басейни для самостійних тренувань і команд" />
      <FilterBar active={filters.active} onReset={filters.reset}>
        <SelectFilter
          label="Тип"
          value={values.type}
          onChange={(v) => filters.set('type', v)}
          options={(options.data?.hallTypes ?? []).map((t) => ({ value: t, label: hallTypeLabels[t] }))}
        />
        <SelectFilter
          label="Вид спорту"
          value={values.sportTypeId}
          onChange={(v) => filters.set('sportTypeId', v)}
          options={(options.data?.sportTypes ?? []).map((s) => ({ value: s.id, label: s.name }))}
        />
        <SelectFilter
          label="Місто"
          value={values.city}
          onChange={(v) => filters.set('city', v)}
          options={(options.data?.cities ?? []).map((c) => ({ value: c, label: c }))}
        />
      </FilterBar>
      {halls.loading && <Loader />}
      {halls.error && <ErrorMessage message={halls.error} onRetry={halls.reload} />}
      {halls.data && halls.data.length === 0 && <EmptyState title="Залів не знайдено">Змініть фільтри.</EmptyState>}
      <div className="grid grid-3">
        {halls.data?.map((hall) => (
          <HallCard key={hall.id} hall={hall} />
        ))}
      </div>
    </div>
  )
}

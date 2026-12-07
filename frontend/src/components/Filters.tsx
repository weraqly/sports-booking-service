import type { ReactNode } from 'react'

interface SelectFilterProps {
  label: string
  value: string
  onChange: (value: string) => void
  options: { value: string; label: string }[]
  allLabel?: string
}

export function SelectFilter({ label, value, onChange, options, allLabel = 'Усі' }: SelectFilterProps) {
  return (
    <label className="filter">
      <span className="filter-label">{label}</span>
      <select value={value} onChange={(event) => onChange(event.target.value)}>
        <option value="">{allLabel}</option>
        {options.map((option) => (
          <option key={option.value} value={option.value}>
            {option.label}
          </option>
        ))}
      </select>
    </label>
  )
}

export function FilterBar({ children, onReset, active }: { children: ReactNode; onReset: () => void; active: boolean }) {
  return (
    <div className="filter-bar">
      {children}
      <button type="button" className="button button-small button-ghost filter-reset" onClick={onReset} disabled={!active}>
        Скинути
      </button>
    </div>
  )
}

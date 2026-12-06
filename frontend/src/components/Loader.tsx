export function Loader({ label = 'Завантаження…' }: { label?: string }) {
  return (
    <div className="loader" role="status">
      <span className="loader-spinner" aria-hidden="true" />
      <span>{label}</span>
    </div>
  )
}

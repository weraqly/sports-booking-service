import { useEffect, useState } from 'react'

type HealthStatus = 'loading' | 'ok' | 'error'

function App() {
  const [status, setStatus] = useState<HealthStatus>('loading')

  useEffect(() => {
    fetch('/api/health')
      .then((response) => setStatus(response.ok ? 'ok' : 'error'))
      .catch(() => setStatus('error'))
  }, [])

  return (
    <main className="app">
      <h1>SportsBooking</h1>
      <p>Онлайн-сервіс бронювання спортивних залів та секцій</p>
      <p className={`status status-${status}`}>API: {status}</p>
    </main>
  )
}

export default App

import { useCallback, useState } from 'react'
import { errorMessage } from '../api/client'

export function useAction() {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [message, setMessage] = useState<string | null>(null)

  const run = useCallback(async (action: () => Promise<unknown>, success?: string) => {
    setBusy(true)
    setError(null)
    setMessage(null)
    try {
      await action()
      if (success) setMessage(success)
      return true
    } catch (reason) {
      setError(errorMessage(reason))
      return false
    } finally {
      setBusy(false)
    }
  }, [])

  const reset = useCallback(() => {
    setError(null)
    setMessage(null)
  }, [])

  return { busy, error, message, run, reset, setError }
}

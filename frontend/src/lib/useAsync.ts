import { useCallback, useEffect, useRef, useState, type DependencyList } from 'react'
import { errorMessage } from '../api/client'

export interface AsyncState<T> {
  data: T | undefined
  error: string | null
  loading: boolean
  reload: () => void
}

interface Settled<T> {
  key: string | null
  data: T | undefined
  error: string | null
}

export function useAsync<T>(load: () => Promise<T>, deps: DependencyList): AsyncState<T> {
  const [version, setVersion] = useState(0)
  const key = JSON.stringify([deps, version])
  const [settled, setSettled] = useState<Settled<T>>({ key: null, data: undefined, error: null })
  const loadRef = useRef(load)

  useEffect(() => {
    loadRef.current = load
  })

  useEffect(() => {
    let active = true

    loadRef.current().then(
      (data) => active && setSettled({ key, data, error: null }),
      (reason: unknown) => active && setSettled({ key, data: undefined, error: errorMessage(reason) }),
    )

    return () => {
      active = false
    }
  }, [key])

  const reload = useCallback(() => setVersion((v) => v + 1), [])
  const loading = settled.key !== key

  return { data: settled.data, error: loading ? null : settled.error, loading, reload }
}

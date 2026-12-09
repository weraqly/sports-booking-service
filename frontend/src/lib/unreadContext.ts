import { createContext, useContext } from 'react'

export interface UnreadContextValue {
  count: number
  refresh: () => void
}

export const UnreadContext = createContext<UnreadContextValue>({ count: 0, refresh: () => {} })

export function useUnreadCount() {
  return useContext(UnreadContext)
}

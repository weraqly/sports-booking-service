import { describe, expect, it } from 'vitest'
import { dayKey, formatDateTime, formatMoney, formatPoints, formatTimeRange, pluralize } from './format'

describe('pluralize', () => {
  it.each([
    [1, 'місце'],
    [2, 'місця'],
    [4, 'місця'],
    [5, 'місць'],
    [11, 'місць'],
    [12, 'місць'],
    [21, 'місце'],
    [22, 'місця'],
    [111, 'місць'],
    [0, 'місць'],
  ])('%i → %s', (count, expected) => {
    expect(pluralize(count, 'місце', 'місця', 'місць')).toBe(expected)
  })
})

describe('formatting', () => {
  it('formats money in hryvnias', () => {
    expect(formatMoney(382.5).replace(/\s/g, ' ')).toBe('382,5 грн')
    expect(formatMoney(1500).replace(/\s/g, ' ')).toBe('1 500 грн')
  })

  it('formats points with the right word form', () => {
    expect(formatPoints(1)).toBe('1 бал')
    expect(formatPoints(3)).toBe('3 бали')
    expect(formatPoints(150)).toBe('150 балів')
    expect(formatPoints(-2)).toBe('-2 бали')
  })

  it('shows dates and times in Kyiv time', () => {
    expect(formatDateTime('2026-12-19T10:00:00Z')).toBe('19.12.2026, 12:00')
    expect(formatTimeRange('2026-12-19T10:00:00Z', '2026-12-19T11:30:00Z')).toBe('12:00–13:30')
    expect(dayKey('2026-12-19T22:30:00Z')).toBe('2026-12-20')
  })
})

import { describe, expect, it } from 'vitest'
import { initials, safeRedirect } from './text'

describe('safeRedirect', () => {
  it('keeps local paths', () => {
    expect(safeRedirect('/account/bookings?view=all')).toBe('/account/bookings?view=all')
  })

  it.each([null, '', 'https://evil.example', '//evil.example', 'account'])('replaces %s with home', (value) => {
    expect(safeRedirect(value)).toBe('/')
  })
})

describe('initials', () => {
  it('takes the first letters of up to two words', () => {
    expect(initials('Демо Користувач')).toBe('ДК')
    expect(initials('  Марія   Гнатюк Іванівна ')).toBe('МГ')
    expect(initials('Адміністратор')).toBe('А')
  })
})

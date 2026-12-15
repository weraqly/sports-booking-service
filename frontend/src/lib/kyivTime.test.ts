import { describe, expect, it } from 'vitest'
import { addDays, kyivToUtcIso, minutesBetween, utcToKyivParts } from './kyivTime'

describe('kyivToUtcIso', () => {
  it('subtracts two hours in winter', () => {
    expect(kyivToUtcIso('2026-12-21', '18:00')).toBe('2026-12-21T16:00:00.000Z')
  })

  it('subtracts three hours in summer', () => {
    expect(kyivToUtcIso('2026-07-15', '09:30')).toBe('2026-07-15T06:30:00.000Z')
  })

  it('handles midnight that falls on the previous UTC day', () => {
    expect(kyivToUtcIso('2027-01-01', '00:00')).toBe('2026-12-31T22:00:00.000Z')
  })

  it('handles the days when clocks change', () => {
    expect(kyivToUtcIso('2026-03-29', '12:00')).toBe('2026-03-29T09:00:00.000Z')
    expect(kyivToUtcIso('2026-10-25', '12:00')).toBe('2026-10-25T10:00:00.000Z')
  })
})

describe('utcToKyivParts', () => {
  it('is the inverse of kyivToUtcIso', () => {
    for (const [date, time] of [
      ['2026-12-21', '18:00'],
      ['2026-07-15', '09:30'],
      ['2027-01-01', '00:00'],
    ]) {
      expect(utcToKyivParts(kyivToUtcIso(date, time))).toEqual({ date, time })
    }
  })
})

describe('date helpers', () => {
  it('adds days across month and year boundaries', () => {
    expect(addDays('2026-12-30', 3)).toBe('2027-01-02')
    expect(addDays('2026-03-01', -1)).toBe('2026-02-28')
  })

  it('counts minutes between two times', () => {
    expect(minutesBetween('18:00', '19:30')).toBe(90)
    expect(minutesBetween('19:30', '18:00')).toBe(-90)
  })
})

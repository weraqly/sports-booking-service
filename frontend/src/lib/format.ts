import type { AgeCategory, HallType, SkillLevel } from '../api/types'

const TIME_ZONE = 'Europe/Kyiv'

const dateTimeFormat = new Intl.DateTimeFormat('uk-UA', {
  timeZone: TIME_ZONE,
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

const dateFormat = new Intl.DateTimeFormat('uk-UA', { timeZone: TIME_ZONE, day: '2-digit', month: '2-digit', year: 'numeric' })
const dayHeadingFormat = new Intl.DateTimeFormat('uk-UA', { timeZone: TIME_ZONE, weekday: 'long', day: 'numeric', month: 'long' })
const timeFormat = new Intl.DateTimeFormat('uk-UA', { timeZone: TIME_ZONE, hour: '2-digit', minute: '2-digit' })
const dayKeyFormat = new Intl.DateTimeFormat('en-CA', { timeZone: TIME_ZONE, year: 'numeric', month: '2-digit', day: '2-digit' })
const moneyFormat = new Intl.NumberFormat('uk-UA', { maximumFractionDigits: 2 })

export const formatDateTime = (value: string) => dateTimeFormat.format(new Date(value))
export const formatDate = (value: string) => dateFormat.format(new Date(value))
export const formatTime = (value: string) => timeFormat.format(new Date(value))
export const formatDayHeading = (value: string) => dayHeadingFormat.format(new Date(value))
export const dayKey = (value: string) => dayKeyFormat.format(new Date(value))
export const formatMoney = (value: number) => `${moneyFormat.format(value)} грн`
export const formatTimeRange = (startsAt: string, endsAt: string) => `${formatTime(startsAt)}–${formatTime(endsAt)}`

export const skillLevelLabels: Record<SkillLevel, string> = {
  Beginner: 'Початківці',
  Intermediate: 'Середній рівень',
  Advanced: 'Досвідчені',
}

export const ageCategoryLabels: Record<AgeCategory, string> = {
  Kids: 'Діти до 12 років',
  Teens: 'Підлітки 12–17',
  Adults: 'Дорослі 18+',
  Seniors: 'Старше 60',
}

export const hallTypeLabels: Record<HallType, string> = {
  Gym: 'Тренажерний зал',
  Court: 'Майданчик',
  Pool: 'Басейн',
  Studio: 'Студія',
}

export function pluralize(count: number, one: string, few: string, many: string) {
  const mod10 = count % 10
  const mod100 = count % 100
  if (mod10 === 1 && mod100 !== 11) return one
  if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14)) return few
  return many
}

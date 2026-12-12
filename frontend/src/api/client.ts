import axios, { AxiosError } from 'axios'

const TOKEN_KEY = 'sportsbooking.token'

export const tokenStorage = {
  get: () => localStorage.getItem(TOKEN_KEY),
  set: (token: string) => localStorage.setItem(TOKEN_KEY, token),
  clear: () => localStorage.removeItem(TOKEN_KEY),
}

export const api = axios.create({ baseURL: '/api' })

api.interceptors.request.use((config) => {
  const token = tokenStorage.get()
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

const unauthorizedListeners = new Set<() => void>()

export function onUnauthorized(listener: () => void) {
  unauthorizedListeners.add(listener)
  return () => {
    unauthorizedListeners.delete(listener)
  }
}

api.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    if (error.response?.status === 401 && tokenStorage.get()) {
      tokenStorage.clear()
      unauthorizedListeners.forEach((listener) => listener())
    }
    return Promise.reject(error)
  },
)

interface ProblemDetails {
  title?: string
  detail?: string
  code?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly status: number | null
  readonly code: string | null
  readonly fieldErrors: Record<string, string[]>

  constructor(message: string, status: number | null, code: string | null, fieldErrors: Record<string, string[]>) {
    super(message)
    this.status = status
    this.code = code
    this.fieldErrors = fieldErrors
  }
}

const codeMessages: Record<string, string> = {
  slot_inactive: 'Цей слот недоступний для бронювання.',
  slot_started: 'Заняття вже почалося.',
  slot_full: 'На жаль, вільних місць не залишилося.',
  already_booked: 'Ви вже забронювали цей слот.',
  age_mismatch: 'Секція не відповідає вашій віковій категорії.',
  daily_limit: 'Досягнуто ліміту бронювань на цей день.',
  cancellation_deadline: 'Скасувати бронювання вже неможливо — до початку залишилося надто мало часу.',
  payment_required: 'Це бронювання потрібно оплатити.',
  card_declined: 'Картку відхилено.',
  insufficient_funds: 'Недостатньо коштів на картці.',
  expired_card: 'Термін дії картки минув.',
  invalid_token: 'Некоректні дані картки.',
}

const detailMessages: Record<string, string> = {
  'A paid membership cannot be cancelled online. Please contact the administrator.': 'Оплачений абонемент не можна скасувати онлайн. Зверніться до адміністратора.',
  'A time slot with bookings cannot be deleted.': 'Слот, на який є бронювання, не можна видалити.',
  'A time slot with bookings cannot be rescheduled.': 'Слот, на який є бронювання, не можна перенести.',
  'A user with this email already exists.': 'Користувач із таким email уже існує.',
  'Delete or move the halls of this center first.': 'Спочатку видаліть зали цього центру.',
  'Only a pending booking can be paid.': 'Оплатити можна лише бронювання, що очікує оплати.',
  'The hall cannot be changed while the section has a schedule.': 'Зал не можна змінити, поки в секції є розклад.',
  'The hall has sections or a schedule. Deactivate it instead.': 'У залі є секції або розклад. Деактивуйте його замість видалення.',
  'The hall is already scheduled for this time.': 'На цей час зал уже зайнятий.',
  'The section has a schedule. Deactivate it instead.': 'У секції є розклад. Деактивуйте її замість видалення.',
  'The sport type is used by halls, trainers or sections.': 'Вид спорту використовується в залах, секціях або в тренерів.',
  'This booking is free. Confirm it without payment.': 'Це бронювання безкоштовне — підтвердьте його без оплати.',
  'This membership cannot be paid.': 'Цей абонемент не можна оплатити.',
  'You cannot remove the administrator role from yourself.': 'Не можна зняти роль адміністратора із себе.',
  'Only JPEG, PNG or WebP images are allowed.': 'Підтримуються лише JPEG, PNG і WebP.',
  'The file is empty.': 'Файл порожній.',
  'The photo must not exceed 2 MB.': 'Фото має бути не більше 2 МБ.',
  'The end must be later than the start.': 'Кінець має бути пізніше за початок.',
  'Specify either a hall or a section.': 'Оберіть зал або секцію.',
  'The time slot must start in the future.': 'Слот має починатися в майбутньому.',
  'Current password is incorrect.': 'Поточний пароль неправильний.',
  'The promotion must end after it starts.': 'Акція має закінчуватися після початку.',
  'The end date must not be earlier than the start date.': 'Кінцева дата не може бути раніше за початкову.',
}

export function translateMessage(message: string): string | null {
  if (detailMessages[message]) return detailMessages[message]
  if (/does not exist\.$/.test(message)) return 'Обраний запис не знайдено. Оновіть сторінку.'
  if (/^The period cannot be longer than (\d+) days\.$/.test(message)) return `Період не може бути довшим за ${message.match(/\d+/)![0]} днів.`
  if (/^Password must be at least/.test(message)) return 'Пароль: щонайменше 8 символів, літери та цифри.'
  return null
}

const statusMessages: Record<number, string> = {
  400: 'Перевірте введені дані.',
  401: 'Неправильний email або пароль.',
  403: 'Недостатньо прав для цієї дії.',
  404: 'Не знайдено.',
  409: 'Дію неможливо виконати.',
  500: 'Помилка сервера. Спробуйте пізніше.',
}

export function toApiError(error: unknown): ApiError {
  if (error instanceof ApiError) {
    return error
  }

  if (axios.isAxiosError<ProblemDetails>(error)) {
    if (!error.response) {
      return new ApiError('Немає зʼєднання з сервером.', null, null, {})
    }

    const { status, data } = error.response
    const code = data?.code ?? null
    const fieldErrors = data?.errors ?? {}
    const firstFieldError = Object.values(fieldErrors)[0]?.[0]
    const message =
      (code && codeMessages[code]) ||
      (status === 401 ? statusMessages[401] : null) ||
      (data?.detail && translateMessage(data.detail)) ||
      (firstFieldError && translateMessage(firstFieldError)) ||
      statusMessages[status] ||
      'Сталася помилка.'

    return new ApiError(message, status, code, fieldErrors)
  }

  return new ApiError('Сталася помилка.', null, null, {})
}

export function errorMessage(error: unknown): string {
  return toApiError(error).message
}

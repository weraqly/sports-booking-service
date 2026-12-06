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
    const message =
      (code && codeMessages[code]) ||
      (status === 401 ? statusMessages[401] : null) ||
      data?.detail ||
      statusMessages[status] ||
      'Сталася помилка.'

    return new ApiError(message, status, code, fieldErrors)
  }

  return new ApiError('Сталася помилка.', null, null, {})
}

export function errorMessage(error: unknown): string {
  return toApiError(error).message
}

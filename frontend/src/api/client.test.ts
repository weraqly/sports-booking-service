import { AxiosError, AxiosHeaders, type AxiosResponse, type InternalAxiosRequestConfig } from 'axios'
import { describe, expect, it, vi } from 'vitest'
import { api, errorMessage, onUnauthorized, toApiError, tokenStorage, translateMessage } from './client'

function axiosError(status: number, data: unknown) {
  const config = { headers: new AxiosHeaders() } as InternalAxiosRequestConfig
  const response = { status, data, statusText: '', headers: {}, config } as AxiosResponse
  return new AxiosError('Request failed', 'ERR_BAD_RESPONSE', config, null, response)
}

describe('toApiError', () => {
  it('uses the Ukrainian message for a known error code', () => {
    const error = toApiError(axiosError(409, { code: 'slot_full', detail: 'The time slot is full.' }))

    expect(error.status).toBe(409)
    expect(error.code).toBe('slot_full')
    expect(error.message).toBe('На жаль, вільних місць не залишилося.')
  })

  it('translates known server details and field errors', () => {
    expect(errorMessage(axiosError(409, { detail: 'The hall is already scheduled for this time.' }))).toBe('На цей час зал уже зайнятий.')
    expect(errorMessage(axiosError(400, { errors: { StartsAt: ['The time slot must start in the future.'] } }))).toBe(
      'Слот має починатися в майбутньому.',
    )
  })

  it('falls back to a generic message instead of untranslated English', () => {
    const error = toApiError(axiosError(400, { errors: { Name: ['The Name field is required.'] } }))

    expect(error.message).toBe('Перевірте введені дані.')
    expect(error.fieldErrors.Name).toEqual(['The Name field is required.'])
    expect(errorMessage(axiosError(409, { detail: 'Something new happened.' }))).toBe('Дію неможливо виконати.')
  })

  it('reports wrong credentials and missing connection', () => {
    expect(errorMessage(axiosError(401, {}))).toBe('Неправильний email або пароль.')
    expect(errorMessage(new AxiosError('Network Error', 'ERR_NETWORK'))).toBe('Немає зʼєднання з сервером.')
    expect(errorMessage(new Error('boom'))).toBe('Сталася помилка.')
  })
})

describe('translateMessage', () => {
  it('handles messages with variable parts', () => {
    expect(translateMessage("Hall '3f2a' does not exist.")).toBe('Обраний запис не знайдено. Оновіть сторінку.')
    expect(translateMessage('The period cannot be longer than 92 days.')).toBe('Період не може бути довшим за 92 днів.')
    expect(translateMessage('Unknown text')).toBeNull()
  })
})

describe('api client', () => {
  it('sends the stored token and forgets it after 401', async () => {
    const listener = vi.fn()
    const unsubscribe = onUnauthorized(listener)
    tokenStorage.set('token-123')

    let sentAuthorization: unknown
    const adapter = vi.fn(async (config: InternalAxiosRequestConfig) => {
      sentAuthorization = config.headers.Authorization
      throw axiosError(401, {})
    })

    await expect(api.get('/profile', { adapter })).rejects.toBeInstanceOf(AxiosError)

    expect(sentAuthorization).toBe('Bearer token-123')
    expect(tokenStorage.get()).toBeNull()
    expect(listener).toHaveBeenCalledOnce()
    unsubscribe()
  })

  it('does not notify listeners for anonymous 401 responses', async () => {
    const listener = vi.fn()
    const unsubscribe = onUnauthorized(listener)
    const adapter = async () => {
      throw axiosError(401, {})
    }

    await expect(api.post('/auth/login', {}, { adapter })).rejects.toBeInstanceOf(AxiosError)

    expect(listener).not.toHaveBeenCalled()
    unsubscribe()
  })
})

import { api } from './client'
import type { AuthResponse, LoginRequest, RegisterRequest, User } from './types'

export const authApi = {
  login: (request: LoginRequest) => api.post<AuthResponse>('/auth/login', request).then((r) => r.data),
  register: (request: RegisterRequest) => api.post<AuthResponse>('/auth/register', request).then((r) => r.data),
  me: () => api.get<User>('/auth/me').then((r) => r.data),
}

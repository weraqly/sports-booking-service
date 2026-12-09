import { api } from './client'
import type {
  BonusTransaction,
  Booking,
  BookingPaymentResult,
  BookingStatus,
  LoyaltyBenefits,
  LoyaltyCard,
  LoyaltyCardType,
  Membership,
  MembershipPaymentResult,
  MembershipPlan,
  MembershipType,
  Notification,
  Payment,
  PriceQuote,
  UpdateProfileRequest,
  User,
} from './types'

export interface BookingListQuery {
  status?: BookingStatus
  upcoming?: boolean
}

export const bookingsApi = {
  list: (query: BookingListQuery = {}) =>
    api.get<Booking[]>('/bookings', { params: Object.fromEntries(Object.entries(query).filter(([, v]) => v !== undefined)) }).then((r) => r.data),
  get: (id: string) => api.get<Booking>(`/bookings/${id}`).then((r) => r.data),
  quote: (timeSlotId: string, bonusPoints = 0) =>
    api.get<PriceQuote>('/bookings/quote', { params: { timeSlotId, bonusPoints } }).then((r) => r.data),
  create: (timeSlotId: string, notes: string | null, bonusPoints: number) =>
    api.post<Booking>('/bookings', { timeSlotId, notes, bonusPoints }).then((r) => r.data),
  confirm: (id: string) => api.post<Booking>(`/bookings/${id}/confirm`).then((r) => r.data),
  pay: (id: string, cardToken: string) => api.post<BookingPaymentResult>(`/bookings/${id}/pay`, { cardToken }).then((r) => r.data),
  cancel: (id: string, reason: string | null) => api.post<Booking>(`/bookings/${id}/cancel`, { reason }).then((r) => r.data),
}

export const membershipsApi = {
  plans: () => api.get<MembershipPlan[]>('/memberships/plans').then((r) => r.data),
  mine: () => api.get<Membership[]>('/memberships').then((r) => r.data),
  purchase: (type: MembershipType, startsOn: string | null, companyName: string | null) =>
    api.post<Membership>('/memberships', { type, startsOn, companyName }).then((r) => r.data),
  pay: (id: string, cardToken: string) => api.post<MembershipPaymentResult>(`/memberships/${id}/pay`, { cardToken }).then((r) => r.data),
  cancel: (id: string) => api.post<Membership>(`/memberships/${id}/cancel`).then((r) => r.data),
}

export const paymentsApi = {
  mine: () => api.get<Payment[]>('/payments').then((r) => r.data),
}

export const loyaltyApi = {
  card: () => api.get<LoyaltyCard>('/loyalty/card').then((r) => r.data),
  transactions: () => api.get<BonusTransaction[]>('/loyalty/transactions').then((r) => r.data),
  benefits: () => api.get<Record<LoyaltyCardType, LoyaltyBenefits>>('/loyalty/benefits').then((r) => r.data),
}

export const notificationsApi = {
  list: (unreadOnly = false) => api.get<Notification[]>('/notifications', { params: unreadOnly ? { unreadOnly } : {} }).then((r) => r.data),
  unreadCount: () => api.get<{ count: number }>('/notifications/unread-count').then((r) => r.data.count),
  read: (id: string) => api.post<Notification>(`/notifications/${id}/read`).then((r) => r.data),
  readAll: () => api.post('/notifications/read-all'),
  remove: (id: string) => api.delete(`/notifications/${id}`),
}

export const profileApi = {
  update: (request: UpdateProfileRequest) => api.put<User>('/profile', request).then((r) => r.data),
  changePassword: (currentPassword: string, newPassword: string) => api.put('/profile/password', { currentPassword, newPassword }),
  uploadPhoto: (file: File) => {
    const form = new FormData()
    form.append('file', file)
    return api.post<User>('/profile/photo', form).then((r) => r.data)
  },
  deletePhoto: () => api.delete<User>('/profile/photo').then((r) => r.data),
}

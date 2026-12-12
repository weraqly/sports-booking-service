import { api } from './client'
import type {
  AdminLoyaltyCard,
  Booking,
  BookingLifecycleResult,
  BookingStatus,
  GeneratedSlots,
  GenerateSlotsRequest,
  Hall,
  HallRequest,
  LoyaltyCard,
  LoyaltyCardType,
  Payment,
  PaymentStatus,
  Promotion,
  PromotionRequest,
  Section,
  SectionDetails,
  SectionRequest,
  SportCenterDetails,
  SportCenterRequest,
  SportType,
  TimeSlot,
  TrainerDetails,
  TrainerRequest,
  User,
  UserRole,
} from './types'

const clean = (params: object) => Object.fromEntries(Object.entries(params).filter(([, v]) => v !== undefined && v !== '' && v !== null))

export interface AdminBookingQuery {
  status?: BookingStatus
  upcoming?: boolean
  from?: string
  to?: string
  userId?: string
}

export interface AdminSlotQuery {
  hallId?: string
  sectionId?: string
  sportCenterId?: string
  from?: string
  to?: string
}

export const adminApi = {
  sportTypes: {
    create: (name: string, description: string | null) => api.post<SportType>('/admin/sport-types', { name, description }).then((r) => r.data),
    update: (id: string, name: string, description: string | null) => api.put<SportType>(`/admin/sport-types/${id}`, { name, description }).then((r) => r.data),
    remove: (id: string) => api.delete(`/admin/sport-types/${id}`),
  },
  centers: {
    create: (request: SportCenterRequest) => api.post<SportCenterDetails>('/admin/centers', request).then((r) => r.data),
    update: (id: string, request: SportCenterRequest) => api.put<SportCenterDetails>(`/admin/centers/${id}`, request).then((r) => r.data),
    remove: (id: string) => api.delete(`/admin/centers/${id}`),
  },
  halls: {
    list: (sportCenterId?: string) => api.get<Hall[]>('/admin/halls', { params: clean({ sportCenterId, includeInactive: true }) }).then((r) => r.data),
    create: (request: HallRequest) => api.post<Hall>('/admin/halls', request).then((r) => r.data),
    update: (id: string, request: HallRequest) => api.put<Hall>(`/admin/halls/${id}`, request).then((r) => r.data),
    remove: (id: string) => api.delete(`/admin/halls/${id}`),
  },
  trainers: {
    get: (id: string) => api.get<TrainerDetails>(`/admin/trainers/${id}`).then((r) => r.data),
    create: (request: TrainerRequest) => api.post<TrainerDetails>('/admin/trainers', request).then((r) => r.data),
    update: (id: string, request: TrainerRequest) => api.put<TrainerDetails>(`/admin/trainers/${id}`, request).then((r) => r.data),
    remove: (id: string) => api.delete(`/admin/trainers/${id}`),
  },
  sections: {
    list: (sportCenterId?: string) => api.get<Section[]>('/admin/sections', { params: clean({ sportCenterId, includeInactive: true }) }).then((r) => r.data),
    get: (id: string) => api.get<SectionDetails>(`/admin/sections/${id}`).then((r) => r.data),
    create: (request: SectionRequest) => api.post<SectionDetails>('/admin/sections', request).then((r) => r.data),
    update: (id: string, request: SectionRequest) => api.put<SectionDetails>(`/admin/sections/${id}`, request).then((r) => r.data),
    remove: (id: string) => api.delete(`/admin/sections/${id}`),
  },
  slots: {
    list: (query: AdminSlotQuery) => api.get<TimeSlot[]>('/admin/slots', { params: clean(query) }).then((r) => r.data),
    create: (hallId: string | null, sectionId: string | null, startsAt: string, endsAt: string) =>
      api.post<TimeSlot>('/admin/slots', { hallId, sectionId, startsAt, endsAt }).then((r) => r.data),
    generate: (request: GenerateSlotsRequest) => api.post<GeneratedSlots>('/admin/slots/generate', request).then((r) => r.data),
    reschedule: (id: string, startsAt: string, endsAt: string) => api.put<TimeSlot>(`/admin/slots/${id}`, { startsAt, endsAt }).then((r) => r.data),
    remove: (id: string) => api.delete(`/admin/slots/${id}`),
  },
  bookings: {
    list: (query: AdminBookingQuery) => api.get<Booking[]>('/admin/bookings', { params: clean(query) }).then((r) => r.data),
    cancel: (id: string, reason: string | null) => api.post<Booking>(`/admin/bookings/${id}/cancel`, { reason }).then((r) => r.data),
    complete: (id: string) => api.post<Booking>(`/admin/bookings/${id}/complete`).then((r) => r.data),
    processLifecycle: () => api.post<BookingLifecycleResult>('/admin/bookings/process-lifecycle').then((r) => r.data),
  },
  payments: {
    list: (status?: PaymentStatus) => api.get<Payment[]>('/admin/payments', { params: clean({ status }) }).then((r) => r.data),
  },
  promotions: {
    list: () => api.get<Promotion[]>('/admin/promotions').then((r) => r.data),
    create: (request: PromotionRequest) => api.post<Promotion>('/admin/promotions', request).then((r) => r.data),
    update: (id: string, request: PromotionRequest) => api.put<Promotion>(`/admin/promotions/${id}`, request).then((r) => r.data),
    setActive: (id: string, active: boolean) => api.post<Promotion>(`/admin/promotions/${id}/${active ? 'activate' : 'deactivate'}`).then((r) => r.data),
    remove: (id: string) => api.delete(`/admin/promotions/${id}`),
  },
  users: {
    list: (search?: string) => api.get<User[]>('/admin/users', { params: clean({ search }) }).then((r) => r.data),
    changeRole: (id: string, role: UserRole) => api.put<User>(`/admin/users/${id}/role`, { role }).then((r) => r.data),
  },
  loyalty: {
    list: (type?: LoyaltyCardType, search?: string) => api.get<AdminLoyaltyCard[]>('/admin/loyalty-cards', { params: clean({ type, search }) }).then((r) => r.data),
    get: (id: string) => api.get<LoyaltyCard>(`/admin/loyalty-cards/${id}`).then((r) => r.data),
    changeType: (id: string, type: LoyaltyCardType) => api.put<LoyaltyCard>(`/admin/loyalty-cards/${id}/type`, { type }).then((r) => r.data),
    adjust: (id: string, points: number, description: string) => api.post<LoyaltyCard>(`/admin/loyalty-cards/${id}/bonus`, { points, description }).then((r) => r.data),
  },
  notifications: {
    announce: (title: string, message: string) => api.post<{ sent: number }>('/admin/notifications/announcements', { title, message }).then((r) => r.data),
    sendReminders: () => api.post<{ sent: number }>('/admin/notifications/send-reminders').then((r) => r.data),
  },
}

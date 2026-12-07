import { api } from './client'
import type {
  AgeCategory,
  BookingType,
  CatalogFilters,
  Hall,
  HallType,
  Promotion,
  Section,
  SectionDetails,
  SkillLevel,
  SportCenter,
  SportCenterDetails,
  SportType,
  TimeSlot,
  Trainer,
  TrainerDetails,
} from './types'

export interface SectionQuery {
  sportTypeId?: string
  level?: SkillLevel
  ageCategory?: AgeCategory
  sportCenterId?: string
  trainerId?: string
  city?: string
  search?: string
}

export interface HallQuery {
  sportTypeId?: string
  sportCenterId?: string
  type?: HallType
  city?: string
}

export interface SlotQuery {
  hallId?: string
  sectionId?: string
  sportTypeId?: string
  sportCenterId?: string
  type?: BookingType
  from?: string
  to?: string
  onlyAvailable?: boolean
}

const clean = <T extends object>(query: T) =>
  Object.fromEntries(Object.entries(query).filter(([, value]) => value !== undefined && value !== ''))

export const catalogApi = {
  filters: () => api.get<CatalogFilters>('/catalog/filters').then((r) => r.data),
  sportTypes: () => api.get<SportType[]>('/sport-types').then((r) => r.data),
  centers: (city?: string) => api.get<SportCenter[]>('/centers', { params: clean({ city }) }).then((r) => r.data),
  center: (id: string) => api.get<SportCenterDetails>(`/centers/${id}`).then((r) => r.data),
  halls: (query: HallQuery = {}) => api.get<Hall[]>('/halls', { params: clean(query) }).then((r) => r.data),
  hall: (id: string) => api.get<Hall>(`/halls/${id}`).then((r) => r.data),
  trainers: (search?: string, sportTypeId?: string) =>
    api.get<Trainer[]>('/trainers', { params: clean({ search, sportTypeId }) }).then((r) => r.data),
  trainer: (id: string) => api.get<TrainerDetails>(`/trainers/${id}`).then((r) => r.data),
  sections: (query: SectionQuery = {}) => api.get<Section[]>('/sections', { params: clean(query) }).then((r) => r.data),
  section: (id: string) => api.get<SectionDetails>(`/sections/${id}`).then((r) => r.data),
  slots: (query: SlotQuery = {}) => api.get<TimeSlot[]>('/slots', { params: clean(query) }).then((r) => r.data),
  promotions: () => api.get<Promotion[]>('/promotions').then((r) => r.data),
}

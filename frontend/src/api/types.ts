export type SkillLevel = 'Beginner' | 'Intermediate' | 'Advanced'
export type AgeCategory = 'Kids' | 'Teens' | 'Adults' | 'Seniors'
export type HallType = 'Gym' | 'Court' | 'Pool' | 'Studio'
export type BookingType = 'Hall' | 'Section'
export type UserRole = 'User' | 'Admin'

export interface SportType {
  id: string
  name: string
  description: string | null
}

export interface SportCenter {
  id: string
  name: string
  city: string
  address: string
  phone: string | null
  description: string | null
  hallCount: number
}

export interface Hall {
  id: string
  name: string
  type: HallType
  capacity: number
  pricePerHour: number
  description: string | null
  photoUrl: string | null
  isActive: boolean
  sportTypeId: string
  sportTypeName: string
  sportCenterId: string
  sportCenterName: string
  city: string
  address: string
}

export interface SportCenterDetails {
  center: SportCenter
  halls: Hall[]
}

export interface Trainer {
  id: string
  fullName: string
  experienceYears: number
  bio: string | null
  photoUrl: string | null
  sportTypeId: string
  sportTypeName: string
  sectionCount: number
}

export interface Section {
  id: string
  name: string
  description: string | null
  level: SkillLevel
  ageCategory: AgeCategory
  maxParticipants: number
  pricePerVisit: number
  isActive: boolean
  sportTypeId: string
  sportTypeName: string
  hallId: string
  hallName: string
  sportCenterId: string
  sportCenterName: string
  trainerId: string | null
  trainerName: string | null
  nextSlotAt: string | null
}

export interface TrainerDetails {
  trainer: Trainer
  sections: Section[]
}

export interface TimeSlot {
  id: string
  startsAt: string
  endsAt: string
  type: BookingType
  price: number
  capacity: number
  bookedCount: number
  freePlaces: number
  hallId: string
  hallName: string
  hallType: HallType
  sportCenterId: string
  sportCenterName: string
  sportTypeId: string
  sportTypeName: string
  sectionId: string | null
  sectionName: string | null
  trainerName: string | null
}

export interface SectionDetails {
  section: Section
  upcomingSlots: TimeSlot[]
}

export interface CatalogFilters {
  sportTypes: SportType[]
  cities: string[]
  levels: SkillLevel[]
  ageCategories: AgeCategory[]
  hallTypes: HallType[]
}

export interface Promotion {
  id: string
  title: string
  description: string
  discountPercent: number
  startsAt: string
  endsAt: string
  sportTypeId: string | null
  sportTypeName: string | null
  isActive: boolean
  isRunning: boolean
}

export interface User {
  id: string
  email: string
  fullName: string
  phone: string | null
  photoUrl: string | null
  preferences: string | null
  dateOfBirth: string | null
  role: UserRole
  createdAt: string
}

export interface AuthResponse {
  accessToken: string
  expiresAt: string
  user: User
}

export interface RegisterRequest {
  email: string
  password: string
  fullName: string
  phone: string | null
}

export interface LoginRequest {
  email: string
  password: string
}

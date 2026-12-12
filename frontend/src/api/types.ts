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

export type BookingStatus = 'Pending' | 'Confirmed' | 'Completed' | 'Cancelled'
export type PaymentStatus = 'Pending' | 'Succeeded' | 'Failed' | 'Refunded'
export type PaymentPurpose = 'Booking' | 'Membership'
export type MembershipType = 'Single' | 'Monthly' | 'Corporate'
export type LoyaltyCardType = 'Standard' | 'Premium' | 'Corporate'
export type BonusTransactionType = 'Accrual' | 'Redemption' | 'Refund' | 'Adjustment'
export type NotificationType =
  | 'BookingConfirmed'
  | 'BookingCancelled'
  | 'TrainingReminder'
  | 'NewSection'
  | 'Promotion'
  | 'BonusAccrued'
  | 'CardUpgraded'
  | 'Announcement'

export interface Booking {
  id: string
  userId: string
  userFullName: string
  userEmail: string
  status: BookingStatus
  type: BookingType
  basePrice: number
  discountAmount: number
  finalPrice: number
  membershipId: string | null
  promotionId: string | null
  bonusPointsEarned: number
  bonusPointsUsed: number
  notes: string | null
  cancellationReason: string | null
  createdAt: string
  confirmedAt: string | null
  cancelledAt: string | null
  completedAt: string | null
  canCancel: boolean
  requiresPayment: boolean
  slot: TimeSlot
}

export interface PriceAdjustment {
  code: string
  description: string
  amount: number
}

export interface PriceQuote {
  timeSlotId: string
  basePrice: number
  discountAmount: number
  finalPrice: number
  adjustments: PriceAdjustment[]
  membershipId: string | null
  promotionId: string | null
  bonusPointsUsed: number
}

export interface Payment {
  id: string
  userId: string
  purpose: PaymentPurpose
  bookingId: string | null
  membershipId: string | null
  amount: number
  status: PaymentStatus
  provider: string | null
  externalTransactionId: string | null
  failureReason: string | null
  createdAt: string
  completedAt: string | null
}

export interface BookingPaymentResult {
  payment: Payment
  booking: Booking
}

export interface MembershipPlan {
  type: MembershipType
  title: string
  description: string | null
  price: number
  validDays: number
  visits: number | null
  requiresCompany: boolean
}

export interface Membership {
  id: string
  type: MembershipType
  title: string
  startsAt: string
  expiresAt: string
  visitsLeft: number | null
  price: number
  companyName: string | null
  isPaid: boolean
  isCancelled: boolean
  isActive: boolean
}

export interface MembershipPaymentResult {
  payment: Payment
  membership: Membership
}

export interface LoyaltyBenefits {
  discountPercent: number
  bonusPercent: number
  pointsPerBooking: number
  freePoolAccess: boolean
}

export interface BonusTransaction {
  id: string
  points: number
  type: BonusTransactionType
  description: string
  bookingId: string | null
  createdAt: string
}

export interface LoyaltyCard {
  id: string
  userId: string
  number: string
  type: LoyaltyCardType
  bonusBalance: number
  totalEarned: number
  issuedAt: string
  benefits: LoyaltyBenefits
  pointsToPremium: number | null
  maxBonusSharePercent: number
  recentTransactions: BonusTransaction[]
}

export interface Notification {
  id: string
  type: NotificationType
  title: string
  message: string
  relatedEntityId: string | null
  createdAt: string
  isRead: boolean
  readAt: string | null
}

export interface UpdateProfileRequest {
  fullName: string
  phone: string | null
  dateOfBirth: string | null
  preferences: string | null
}

export type DayOfWeek = 'Monday' | 'Tuesday' | 'Wednesday' | 'Thursday' | 'Friday' | 'Saturday' | 'Sunday'

export interface AdminLoyaltyCard {
  id: string
  userId: string
  userFullName: string
  userEmail: string
  number: string
  type: LoyaltyCardType
  bonusBalance: number
  totalEarned: number
  issuedAt: string
}

export interface GeneratedSlots {
  created: number
  skipped: number
  slots: TimeSlot[]
}

export interface BookingLifecycleResult {
  expired: number
  completed: number
}

export interface SportCenterRequest {
  name: string
  city: string
  address: string
  phone: string | null
  description: string | null
}

export interface HallRequest {
  sportCenterId?: string
  sportTypeId: string
  name: string
  type: HallType
  capacity: number
  pricePerHour: number
  description: string | null
  photoUrl: string | null
  isActive?: boolean
}

export interface TrainerRequest {
  sportTypeId: string
  fullName: string
  experienceYears: number
  bio: string | null
  photoUrl: string | null
}

export interface SectionRequest {
  sportTypeId: string
  hallId: string
  trainerId: string | null
  name: string
  level: SkillLevel
  ageCategory: AgeCategory
  maxParticipants: number
  pricePerVisit: number
  description: string | null
  isActive: boolean
}

export interface PromotionRequest {
  title: string
  description: string
  discountPercent: number
  startsAt: string
  endsAt: string
  sportTypeId: string | null
}

export interface GenerateSlotsRequest {
  hallId: string | null
  sectionId: string | null
  fromDate: string
  toDate: string
  daysOfWeek: DayOfWeek[]
  startTime: string
  durationMinutes: number
}

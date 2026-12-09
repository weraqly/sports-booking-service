import { createBrowserRouter } from 'react-router'
import { GuestOnly, RequireAuth } from './auth/guards'
import { Layout } from './components/Layout'
import { CenterDetailsPage } from './pages/CenterDetailsPage'
import { CentersPage } from './pages/CentersPage'
import { HallDetailsPage } from './pages/HallDetailsPage'
import { HallsPage } from './pages/HallsPage'
import { HomePage } from './pages/HomePage'
import { LoginPage } from './pages/LoginPage'
import { NotFoundPage } from './pages/NotFoundPage'
import { RegisterPage } from './pages/RegisterPage'
import { SectionDetailsPage } from './pages/SectionDetailsPage'
import { SectionsPage } from './pages/SectionsPage'
import { TrainerDetailsPage } from './pages/TrainerDetailsPage'
import { TrainersPage } from './pages/TrainersPage'
import { AccountLayout } from './pages/account/AccountLayout'
import { BookingsPage } from './pages/account/BookingsPage'
import { LoyaltyPage } from './pages/account/LoyaltyPage'
import { MembershipsPage } from './pages/account/MembershipsPage'
import { NotificationsPage } from './pages/account/NotificationsPage'
import { OverviewPage } from './pages/account/OverviewPage'
import { PaymentsPage } from './pages/account/PaymentsPage'
import { ProfilePage } from './pages/account/ProfilePage'

export const router = createBrowserRouter([
  {
    element: <Layout />,
    children: [
      { index: true, element: <HomePage /> },
      { path: 'sections', element: <SectionsPage /> },
      { path: 'sections/:id', element: <SectionDetailsPage /> },
      { path: 'halls', element: <HallsPage /> },
      { path: 'halls/:id', element: <HallDetailsPage /> },
      { path: 'centers', element: <CentersPage /> },
      { path: 'centers/:id', element: <CenterDetailsPage /> },
      { path: 'trainers', element: <TrainersPage /> },
      { path: 'trainers/:id', element: <TrainerDetailsPage /> },
      {
        element: <GuestOnly />,
        children: [
          { path: 'login', element: <LoginPage /> },
          { path: 'register', element: <RegisterPage /> },
        ],
      },
      {
        element: <RequireAuth />,
        children: [
          {
            path: 'account',
            element: <AccountLayout />,
            children: [
              { index: true, element: <OverviewPage /> },
              { path: 'bookings', element: <BookingsPage /> },
              { path: 'memberships', element: <MembershipsPage /> },
              { path: 'loyalty', element: <LoyaltyPage /> },
              { path: 'payments', element: <PaymentsPage /> },
              { path: 'notifications', element: <NotificationsPage /> },
              { path: 'profile', element: <ProfilePage /> },
            ],
          },
        ],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])

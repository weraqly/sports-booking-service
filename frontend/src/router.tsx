import { createBrowserRouter } from 'react-router'
import { GuestOnly, RequireAuth } from './auth/guards'
import { Layout } from './components/Layout'
import { AccountPage } from './pages/AccountPage'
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
        children: [{ path: 'account', element: <AccountPage /> }],
      },
      { path: '*', element: <NotFoundPage /> },
    ],
  },
])

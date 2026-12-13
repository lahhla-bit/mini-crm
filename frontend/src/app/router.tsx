import { createBrowserRouter, Navigate } from 'react-router'
import { AppLayout } from '@/components/layout/AppLayout'
import { Spinner } from '@/components/ui/feedback'
import { RequireAdmin, RequireAuth } from '@/features/auth/guards'
import { LoginPage } from '@/features/auth/LoginPage'

export const router = createBrowserRouter([
  { path: '/login', element: <LoginPage /> },
  {
    element: <RequireAuth />,
    hydrateFallbackElement: <Spinner />,
    children: [
      {
        element: <AppLayout />,
        children: [
          {
            path: '/',
            lazy: async () => ({ Component: (await import('@/features/dashboard/DashboardPage')).DashboardPage }),
          },
          {
            path: '/clients',
            lazy: async () => ({ Component: (await import('@/features/clients/ClientsPage')).ClientsPage }),
          },
          {
            element: <RequireAdmin />,
            children: [
              {
                path: '/audit',
                lazy: async () => ({ Component: (await import('@/features/audit/AuditPage')).AuditPage }),
              },
            ],
          },
        ],
      },
    ],
  },
  { path: '*', element: <Navigate to="/" replace /> },
])

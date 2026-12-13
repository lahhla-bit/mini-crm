import { Navigate, Outlet, useLocation } from 'react-router'
import { Spinner } from '@/components/ui/feedback'
import { ErrorAlert } from '@/components/ui/field'
import { errorMessage } from '@/lib/errorMessages'
import { useSession, useUser } from './useAuth'

export function RequireAuth() {
  const { data, isPending, error } = useSession()
  const location = useLocation()

  if (isPending) return <Spinner />
  if (error) return <ErrorAlert message={errorMessage(error)} />
  if (!data) return <Navigate to="/login" replace state={{ from: location.pathname }} />

  return <Outlet />
}

export function RequireAdmin() {
  return useUser().isAdmin ? <Outlet /> : <Navigate to="/" replace />
}

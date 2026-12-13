import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { authService } from '@/services/authService'
import { ApiError } from '@/services/httpClient'

export const sessionKey = ['session']

export function useSession() {
  return useQuery({
    queryKey: sessionKey,
    staleTime: Infinity,
    retry: false,
    queryFn: async () => {
      try {
        return await authService.getCurrentUser()
      } catch (error) {
        if (error instanceof ApiError && error.status === 401) return null
        throw error
      }
    },
  })
}

export function useUser() {
  const { data } = useSession()

  if (!data) throw new Error('useUser requires an authenticated route.')

  return { ...data, isAdmin: data.role === 'Admin' }
}

export function useLogin() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: authService.login.bind(authService),
    onSuccess: (user) => queryClient.setQueryData(sessionKey, user),
  })
}

export function useLogout() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => authService.logout(),
    onSettled: () => {
      queryClient.setQueryData(sessionKey, null)
      queryClient.removeQueries({ predicate: (query) => query.queryKey[0] !== sessionKey[0] })
    },
  })
}

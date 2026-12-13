import { QueryClient } from '@tanstack/react-query'
import { sessionKey } from '@/features/auth/useAuth'
import { httpClient } from '@/services/httpClient'

export const queryClient = new QueryClient({
  defaultOptions: { queries: { retry: 1, staleTime: 30_000, refetchOnWindowFocus: false } },
})

httpClient.onUnauthorized(() => queryClient.setQueryData(sessionKey, null))

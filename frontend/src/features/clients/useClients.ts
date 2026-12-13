import { keepPreviousData, useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { ClientQuery, ClientRequest } from '@/models/client'
import { clientService } from '@/services/clientService'

export function useClientSearch(query: ClientQuery) {
  return useQuery({
    queryKey: ['clients', query],
    queryFn: () => clientService.search(query),
    placeholderData: keepPreviousData,
  })
}

function useRefreshClients() {
  const queryClient = useQueryClient()

  return () =>
    Promise.all(['clients', 'dashboard', 'audit'].map((key) => queryClient.invalidateQueries({ queryKey: [key] })))
}

export function useSaveClient(id?: string) {
  const refresh = useRefreshClients()

  return useMutation({
    mutationFn: (request: ClientRequest) => (id ? clientService.update(id, request) : clientService.create(request)),
    onSettled: refresh,
  })
}

export function useDeleteClient() {
  const refresh = useRefreshClients()

  return useMutation({
    mutationFn: (id: string) => clientService.delete(id),
    onSuccess: refresh,
  })
}

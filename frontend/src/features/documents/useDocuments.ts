import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { documentService } from '@/services/documentService'

export function useDocuments(clientId: string) {
  const queryClient = useQueryClient()
  const list = useQuery({
    queryKey: ['documents', clientId],
    queryFn: () => documentService.list(clientId),
  })

  const refresh = () =>
    Promise.all(['documents', 'dashboard', 'audit'].map((key) => queryClient.invalidateQueries({ queryKey: [key] })))

  const upload = useMutation({
    mutationFn: (file: File) => documentService.upload(clientId, file),
    onSuccess: refresh,
  })

  const remove = useMutation({
    mutationFn: (documentId: string) => documentService.delete(clientId, documentId),
    onSuccess: refresh,
  })

  const download = useMutation({
    mutationFn: (documentId: string) => documentService.createDownloadLink(clientId, documentId),
    onSuccess: (link) => window.location.assign(link.url),
  })

  return { list, upload, remove, download }
}

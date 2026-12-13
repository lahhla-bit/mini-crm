import type { ClientDocument, DownloadLink } from '@/models/document'
import { httpClient } from './httpClient'

class DocumentService {
  list(clientId: string): Promise<ClientDocument[]> {
    return httpClient.get<ClientDocument[]>(this.route(clientId))
  }

  upload(clientId: string, file: File): Promise<ClientDocument> {
    const form = new FormData()
    form.append('file', file)

    return httpClient.post<ClientDocument>(this.route(clientId), form)
  }

  createDownloadLink(clientId: string, documentId: string): Promise<DownloadLink> {
    return httpClient.post<DownloadLink>(`${this.route(clientId)}/${documentId}/download-link`)
  }

  delete(clientId: string, documentId: string): Promise<void> {
    return httpClient.delete(`${this.route(clientId)}/${documentId}`)
  }

  private route(clientId: string): string {
    return `/clients/${clientId}/documents`
  }
}

export const documentService = new DocumentService()

import type { Client, ClientQuery, ClientRequest } from '@/models/client'
import type { PagedResult } from '@/models/paged'
import { httpClient } from './httpClient'

class ClientService {
  search(query: ClientQuery): Promise<PagedResult<Client>> {
    return httpClient.post<PagedResult<Client>>('/clients/search', query)
  }

  getById(id: string): Promise<Client> {
    return httpClient.get<Client>(`/clients/${id}`)
  }

  create(request: ClientRequest): Promise<Client> {
    return httpClient.post<Client>('/clients', request)
  }

  update(id: string, request: ClientRequest): Promise<Client> {
    return httpClient.put<Client>(`/clients/${id}`, request)
  }

  delete(id: string): Promise<void> {
    return httpClient.delete(`/clients/${id}`)
  }
}

export const clientService = new ClientService()

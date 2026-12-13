import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { cleanup, fireEvent, render, screen } from '@testing-library/react'
import { afterEach, expect, it, vi } from 'vitest'
import { sessionKey } from '@/features/auth/useAuth'
import type { Client } from '@/models/client'
import { clientService } from '@/services/clientService'
import { ClientsPage } from './ClientsPage'

function buildClient(index: number): Client {
  return {
    id: String(index),
    name: `Client ${index}`,
    email: `client${index}@example.com`,
    phone: null,
    phoneCountry: null,
    taxId: null,
    status: 'Active',
    notes: null,
    createdAt: '2026-01-10T12:00:00Z',
    updatedAt: null,
    version: 1,
  }
}

afterEach(() => {
  cleanup()
  vi.restoreAllMocks()
})

it('returns to the previous page after deleting the only client of the last page', async () => {
  let clients = Array.from({ length: 13 }, (_, index) => buildClient(index + 1))

  vi.spyOn(clientService, 'search').mockImplementation(async ({ page, pageSize }) => ({
    items: clients.slice((page - 1) * pageSize, page * pageSize),
    page,
    pageSize,
    totalCount: clients.length,
  }))
  vi.spyOn(clientService, 'delete').mockImplementation(async (id) => {
    clients = clients.filter((client) => client.id !== id)
  })

  const queryClient = new QueryClient()
  queryClient.setQueryData(sessionKey, { id: '1', email: 'admin@example.com', fullName: 'Admin', role: 'Admin' })

  render(
    <QueryClientProvider client={queryClient}>
      <ClientsPage />
    </QueryClientProvider>,
  )

  fireEvent.click(await screen.findByRole('button', { name: 'Next' }))
  fireEvent.click(await screen.findByRole('button', { name: 'Delete Client 13' }))
  fireEvent.click(await screen.findByRole('button', { name: 'Delete' }))

  expect(await screen.findByText(/12 records .* page 1 of 1/)).toBeTruthy()
  expect(screen.getByText('Client 1')).toBeTruthy()
})

import { afterEach, describe, expect, it, vi } from 'vitest'
import { clientService } from './clientService'
import { ApiError, httpClient } from './httpClient'

function mockFetch(status: number, body: unknown) {
  const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

afterEach(() => vi.unstubAllGlobals())

describe('ClientService', () => {
  it('keeps the search text out of the URL', async () => {
    const fetchMock = mockFetch(200, { items: [], page: 1, pageSize: 12, totalCount: 0 })

    await clientService.search({ search: 'ana@example.com', page: 1, pageSize: 12 })

    const [url, options] = fetchMock.mock.calls[0] ?? []
    expect(url).toBe('/api/clients/search')
    expect(options.method).toBe('POST')
    expect(JSON.parse(options.body)).toEqual({ search: 'ana@example.com', page: 1, pageSize: 12 })
  })

  it('exposes the API error code', async () => {
    mockFetch(409, { code: 'client.email.duplicate', title: 'Duplicate' })

    await expect(clientService.getById('1')).rejects.toMatchObject({ status: 409, code: 'client.email.duplicate' })
  })

  it('notifies when the session is no longer valid', async () => {
    const handler = vi.fn()
    httpClient.onUnauthorized(handler)
    mockFetch(401, {})

    await expect(clientService.getById('1')).rejects.toBeInstanceOf(ApiError)
    expect(handler).toHaveBeenCalledOnce()
  })
})

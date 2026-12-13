import { afterEach, expect, it, vi } from 'vitest'
import { auditService } from './auditService'

afterEach(() => vi.unstubAllGlobals())

it('sends only the filled filters as query string', async () => {
  const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify({ items: [] })))
  vi.stubGlobal('fetch', fetchMock)

  await auditService.search({ action: undefined, page: 1, pageSize: 20 })

  expect(fetchMock.mock.calls[0]?.[0]).toBe('/api/audit-entries?page=1&pageSize=20')
})

import type { AuditEntry, AuditQuery } from '@/models/audit'
import type { PagedResult } from '@/models/paged'
import { httpClient } from './httpClient'

class AuditService {
  search(query: AuditQuery): Promise<PagedResult<AuditEntry>> {
    return httpClient.get<PagedResult<AuditEntry>>('/audit-entries', query)
  }
}

export const auditService = new AuditService()

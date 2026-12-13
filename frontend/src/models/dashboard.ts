import type { AuditEntry } from './audit'
import type { ClientStatus } from './client'

export interface DashboardSummary {
  totalClients: number
  clientsByStatus: Partial<Record<ClientStatus, number>>
  totalDocuments: number
  recentActivity: AuditEntry[]
}

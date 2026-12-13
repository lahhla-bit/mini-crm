export const auditActions = [
  'LoginSucceeded',
  'LoginFailed',
  'Logout',
  'ClientCreated',
  'ClientUpdated',
  'ClientDeleted',
  'DocumentUploaded',
  'DocumentDownloadRequested',
  'DocumentDeleted',
] as const

export type AuditAction = (typeof auditActions)[number]

export interface AuditEntry {
  id: string
  occurredAt: string
  action: AuditAction
  userEmail: string
  entityId: string | null
}

export interface AuditQuery {
  action?: AuditAction
  page: number
  pageSize: number
}

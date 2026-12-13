import type { AuditAction } from '@/models/audit'

export const auditActionLabels: Record<AuditAction, string> = {
  LoginSucceeded: 'Signed in',
  LoginFailed: 'Sign-in failed',
  Logout: 'Signed out',
  ClientCreated: 'Client created',
  ClientUpdated: 'Client updated',
  ClientDeleted: 'Client deleted',
  DocumentUploaded: 'Document uploaded',
  DocumentDownloadRequested: 'Download requested',
  DocumentDeleted: 'Document deleted',
}

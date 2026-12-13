import type { ClientStatus } from '@/models/client'

export const statusLabels: Record<ClientStatus, string> = {
  Lead: 'Lead',
  Active: 'Active',
  Inactive: 'Inactive',
}

export const statusVariants = {
  Lead: 'default',
  Active: 'success',
  Inactive: 'muted',
} as const

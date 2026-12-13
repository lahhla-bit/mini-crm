import { Badge } from '@/components/ui/badge'
import { Card } from '@/components/ui/card'
import { formatDate, formatTaxId } from '@/lib/format'
import { maskPhone } from '@/lib/masks'
import type { Client } from '@/models/client'
import { ClientActions, type ClientActionHandlers } from './ClientActions'
import { statusLabels, statusVariants } from './status'

type ClientListProps = ClientActionHandlers & { clients: Client[] }

function StatusBadge({ client }: { client: Client }) {
  return (
    <Badge variant={statusVariants[client.status]} className="shrink-0">
      {statusLabels[client.status]}
    </Badge>
  )
}

export function ClientCards({ clients, ...actions }: ClientListProps) {
  return (
    <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
      {clients.map((client) => (
        <Card key={client.id} className="flex flex-col gap-3 p-4 transition-colors hover:border-primary/50">
          <div className="flex items-start justify-between gap-2">
            <div className="min-w-0 space-y-0.5 text-sm text-muted-foreground">
              <p className="truncate text-base font-medium text-foreground">{client.name}</p>
              {client.email && <p className="truncate">{client.email}</p>}
              {client.phone && <p className="truncate">{maskPhone(client.phone, client.phoneCountry ?? 'Brazil')}</p>}
              {client.taxId && <p className="truncate">{formatTaxId(client.taxId)}</p>}
            </div>
            <StatusBadge client={client} />
          </div>
          <div className="mt-auto flex items-center justify-between gap-2 border-t pt-3">
            <p className="truncate text-xs text-muted-foreground">Created on {formatDate(client.createdAt)}</p>
            <ClientActions client={client} {...actions} />
          </div>
        </Card>
      ))}
    </div>
  )
}

export function ClientTable({ clients, ...actions }: ClientListProps) {
  return (
    <Card className="overflow-x-auto">
      <table className="w-full text-sm">
        <thead className="border-b text-left text-muted-foreground">
          <tr>
            <th className="p-3 font-medium">Name</th>
            <th className="p-3 font-medium">E-mail</th>
            <th className="p-3 font-medium">Phone</th>
            <th className="p-3 font-medium">Status</th>
            <th className="p-3" />
          </tr>
        </thead>
        <tbody className="divide-y">
          {clients.map((client) => (
            <tr key={client.id}>
              <td className="p-3 font-medium">{client.name}</td>
              <td className="p-3 text-muted-foreground">{client.email}</td>
              <td className="whitespace-nowrap p-3 text-muted-foreground">{client.phone && maskPhone(client.phone, client.phoneCountry ?? 'Brazil')}</td>
              <td className="p-3">
                <StatusBadge client={client} />
              </td>
              <td className="p-1">
                <ClientActions client={client} {...actions} />
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </Card>
  )
}

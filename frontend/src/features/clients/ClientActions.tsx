import { FileText, Pencil, Trash2 } from 'lucide-react'
import { Button } from '@/components/ui/button'
import type { Client } from '@/models/client'

export interface ClientActionHandlers {
  onEdit: (client: Client) => void
  onDocuments: (client: Client) => void
  onDelete?: (client: Client) => void
}

export function ClientActions({ client, onEdit, onDocuments, onDelete }: ClientActionHandlers & { client: Client }) {
  return (
    <div className="flex shrink-0 justify-end gap-1">
      <Button variant="ghost" size="icon" aria-label={`Documents of ${client.name}`} title="Documents" onClick={() => onDocuments(client)}>
        <FileText className="h-4 w-4" />
      </Button>
      <Button variant="ghost" size="icon" aria-label={`Edit ${client.name}`} title="Edit" onClick={() => onEdit(client)}>
        <Pencil className="h-4 w-4" />
      </Button>
      {onDelete && (
        <Button variant="ghost" size="icon" aria-label={`Delete ${client.name}`} title="Delete" onClick={() => onDelete(client)}>
          <Trash2 className="h-4 w-4 text-destructive" />
        </Button>
      )}
    </div>
  )
}

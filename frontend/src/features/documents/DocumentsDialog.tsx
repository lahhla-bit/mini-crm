import { Download, FileText, Trash2, Upload } from 'lucide-react'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Dialog } from '@/components/ui/dialog'
import { EmptyState, Spinner } from '@/components/ui/feedback'
import { ErrorAlert } from '@/components/ui/field'
import { errorMessage } from '@/lib/errorMessages'
import { formatBytes, formatDateTime } from '@/lib/format'
import type { Client } from '@/models/client'
import { useDocuments } from './useDocuments'

const maxSizeBytes = 10 * 1024 * 1024
const accept = '.pdf,.png,.jpg,.jpeg,.docx,.xlsx'

export function DocumentsDialog({ client, onClose }: { client: Client; onClose: () => void }) {
  const { list, upload, remove, download } = useDocuments(client.id)
  const [tooLarge, setTooLarge] = useState(false)
  const [confirmingId, setConfirmingId] = useState<string>()
  const failure = list.error ?? upload.error ?? remove.error ?? download.error

  function send(file: File) {
    const large = file.size > maxSizeBytes
    setTooLarge(large)

    if (!large) upload.mutate(file)
  }

  return (
    <Dialog open onClose={onClose} title="Documents" description={client.name}>
      {failure && <ErrorAlert message={errorMessage(failure)} />}
      {tooLarge && <ErrorAlert message="The file must be 10 MB or smaller." />}

      <label className="flex cursor-pointer flex-col items-center gap-1 rounded-lg border border-dashed p-4 text-sm focus-within:ring-2 focus-within:ring-ring hover:border-primary/50">
        <Upload className="h-5 w-5 text-primary" />
        {upload.isPending ? 'Uploading…' : 'Choose a file'}
        <span className="text-xs text-muted-foreground">PDF, PNG, JPG, DOCX or XLSX, up to 10 MB</span>
        <input
          type="file"
          className="sr-only"
          accept={accept}
          disabled={upload.isPending}
          onChange={(event) => {
            const file = event.target.files?.[0]
            event.target.value = ''

            if (file) send(file)
          }}
        />
      </label>

      {list.isPending && <Spinner />}
      {list.data?.length === 0 && <EmptyState message="No documents yet." />}
      <ul className="divide-y">
        {list.data?.map((item) => (
          <li key={item.id} className="flex items-center gap-3 py-2">
            <FileText className="h-4 w-4 shrink-0 text-muted-foreground" />
            <div className="min-w-0 flex-1">
              <p className="truncate text-sm font-medium">{item.fileName}</p>
              <p className="text-xs text-muted-foreground">
                {formatBytes(item.sizeBytes)} · {formatDateTime(item.uploadedAt)}
              </p>
            </div>
            {confirmingId === item.id ? (
              <>
                <Button
                  variant="destructive"
                  size="sm"
                  loading={remove.isPending}
                  onClick={() => remove.mutate(item.id, { onSettled: () => setConfirmingId(undefined) })}
                >
                  Delete
                </Button>
                <Button variant="outline" size="sm" onClick={() => setConfirmingId(undefined)}>
                  Cancel
                </Button>
              </>
            ) : (
              <>
                <Button variant="ghost" size="icon" aria-label={`Download ${item.fileName}`} onClick={() => download.mutate(item.id)}>
                  <Download className="h-4 w-4" />
                </Button>
                {item.canDelete && (
                  <Button variant="ghost" size="icon" aria-label={`Delete ${item.fileName}`} onClick={() => setConfirmingId(item.id)}>
                    <Trash2 className="h-4 w-4 text-destructive" />
                  </Button>
                )}
              </>
            )}
          </li>
        ))}
      </ul>
    </Dialog>
  )
}

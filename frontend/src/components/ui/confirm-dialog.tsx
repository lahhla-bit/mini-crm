import { Button } from './button'
import { Dialog } from './dialog'
import { ErrorAlert } from './field'

interface ConfirmDialogProps {
  open: boolean
  title: string
  description: string
  error?: string
  loading?: boolean
  onConfirm: () => void
  onClose: () => void
}

export function ConfirmDialog({ open, title, description, error, loading, onConfirm, onClose }: ConfirmDialogProps) {
  return (
    <Dialog open={open} onClose={onClose} title={title} description={description}>
      {error && <ErrorAlert message={error} />}
      <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
        <Button variant="outline" onClick={onClose}>
          Cancel
        </Button>
        <Button variant="destructive" loading={loading} onClick={onConfirm}>
          Delete
        </Button>
      </div>
    </Dialog>
  )
}

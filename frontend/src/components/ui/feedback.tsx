import { Loader2 } from 'lucide-react'

export function Spinner() {
  return (
    <div role="status" aria-label="Loading" className="flex justify-center p-8">
      <Loader2 className="h-6 w-6 animate-spin text-primary" />
    </div>
  )
}

export function EmptyState({ message }: { message: string }) {
  return <p className="rounded-lg border border-dashed p-8 text-center text-sm text-muted-foreground">{message}</p>
}

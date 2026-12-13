import { use, type ReactNode } from 'react'
import { createPortal } from 'react-dom'
import { PageHeaderSlot } from './pageHeaderSlot'

interface PageHeaderProps {
  title: string
  description?: string
  actions?: ReactNode
}

export function PageHeader({ title, description, actions }: PageHeaderProps) {
  const slot = use(PageHeaderSlot)

  if (!slot) return null

  return createPortal(
    <>
      <div className="flex min-w-0 items-center gap-3">
        <div aria-hidden className="h-9 w-1 shrink-0 rounded-full bg-linear-to-b from-primary to-primary/30" />
        <div className="min-w-0">
          <h1 className="truncate font-display text-sm leading-tight text-foreground">{title}</h1>
          {description && <p className="hidden truncate text-xs text-muted-foreground sm:block">{description}</p>}
        </div>
      </div>
      {actions && <div className="flex shrink-0 items-center gap-2">{actions}</div>}
    </>,
    slot,
  )
}

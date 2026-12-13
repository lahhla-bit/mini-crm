import * as Menu from '@radix-ui/react-dropdown-menu'
import { LogOut } from 'lucide-react'
import { ThemeToggle } from '@/features/theme/ThemeToggle'
import { useLogout, useUser } from '@/features/auth/useAuth'
import { initialsOf } from '@/lib/format'

export function UserMenu() {
  const user = useUser()
  const logout = useLogout()
  const role = user.isAdmin ? 'Administrator' : 'User'

  return (
    <Menu.Root>
      <Menu.Trigger className="flex items-center gap-2.5 rounded-full py-1.5 pl-1.5 pr-2.5 transition-colors hover:bg-accent focus-visible:ring-2 focus-visible:ring-ring data-[state=open]:bg-accent sm:pr-3.5">
        <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-full bg-linear-to-br from-primary to-primary/70 text-sm font-semibold text-primary-foreground shadow-(--shadow-glow-primary)">
          {initialsOf(user.fullName)}
        </span>
        <span className="hidden min-w-0 text-left sm:block">
          <span className="block truncate text-sm font-medium leading-none">{user.fullName}</span>
          <span className="mt-1 block truncate text-xs text-muted-foreground">{role}</span>
        </span>
      </Menu.Trigger>
      <Menu.Portal>
        <Menu.Content align="end" sideOffset={8} className="z-50 w-64 rounded-md border bg-popover p-1 text-popover-foreground shadow-md animate-in fade-in-0">
          <div className="px-2 py-1.5">
            <p className="truncate text-sm font-semibold">{user.fullName}</p>
            <p className="truncate text-xs text-muted-foreground">{user.email}</p>
          </div>
          <Menu.Separator className="my-1 h-px bg-border" />
          <div className="flex items-center justify-between px-2 py-1.5 text-sm">
            Theme
            <ThemeToggle />
          </div>
          <Menu.Separator className="my-1 h-px bg-border" />
          <Menu.Item
            onSelect={() => logout.mutate()}
            className="flex items-center gap-2 rounded-sm px-2 py-1.5 text-sm text-destructive outline-hidden data-highlighted:bg-destructive/10"
          >
            <LogOut className="h-4 w-4" />
            Sign out
          </Menu.Item>
        </Menu.Content>
      </Menu.Portal>
    </Menu.Root>
  )
}

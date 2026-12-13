import { History, LayoutDashboard, Menu, Users } from 'lucide-react'
import { useState } from 'react'
import { Link, NavLink, Outlet } from 'react-router'
import { Button } from '@/components/ui/button'
import { Dialog } from '@/components/ui/dialog'
import { useUser } from '@/features/auth/useAuth'
import { cn } from '@/lib/utils'
import { Logo } from './Logo'
import { PageHeaderSlot } from './pageHeaderSlot'
import { UserMenu } from './UserMenu'

const navigation = [
  { to: '/', label: 'Home', icon: LayoutDashboard, adminOnly: false },
  { to: '/clients', label: 'Clients', icon: Users, adminOnly: false },
  { to: '/audit', label: 'Audit', icon: History, adminOnly: true },
]

function Sidebar({ onNavigate }: { onNavigate?: () => void }) {
  const { isAdmin } = useUser()

  return (
    <>
      <div className="flex h-16 shrink-0 items-center px-6">
        <Link to="/" aria-label="Home" onClick={onNavigate}>
          <Logo />
        </Link>
      </div>
      <div className="h-px shrink-0 bg-linear-to-r from-transparent via-border to-transparent" />
      <nav className="flex-1 space-y-1 overflow-y-auto p-3">
        {navigation
          .filter((item) => isAdmin || !item.adminOnly)
          .map(({ to, label, icon: Icon }) => (
            <NavLink
              key={to}
              to={to}
              end={to === '/'}
              onClick={onNavigate}
              className={({ isActive }) =>
                cn(
                  'flex items-center gap-3 rounded-lg px-3 py-2 text-sm font-medium transition-all duration-200',
                  isActive
                    ? 'bg-primary text-primary-foreground shadow-(--shadow-glow-primary)'
                    : 'text-muted-foreground hover:bg-accent hover:text-accent-foreground',
                )
              }
            >
              <Icon className="h-4 w-4" />
              {label}
            </NavLink>
          ))}
      </nav>
    </>
  )
}

export function AppLayout() {
  const [mobileNavOpen, setMobileNavOpen] = useState(false)
  const [headerSlot, setHeaderSlot] = useState<HTMLElement | null>(null)

  return (
    <div className="flex h-dvh overflow-hidden bg-background md:gap-3 md:p-3">
      <aside className="hidden w-56 shrink-0 flex-col overflow-hidden rounded-2xl bg-card shadow-(--shadow-panel) md:flex lg:w-64">
        <Sidebar />
      </aside>

      <Dialog side open={mobileNavOpen} onClose={() => setMobileNavOpen(false)} title="Navigation menu">
        <Sidebar onNavigate={() => setMobileNavOpen(false)} />
      </Dialog>

      <div className="flex min-w-0 flex-1 flex-col gap-3 overflow-hidden">
        <header className="z-10 flex h-16 shrink-0 items-center gap-3 bg-card px-3 shadow-(--shadow-panel) sm:px-5 md:rounded-2xl">
          <Button variant="ghost" size="icon" className="md:hidden" aria-label="Open menu" onClick={() => setMobileNavOpen(true)}>
            <Menu className="h-5 w-5" />
          </Button>
          <div ref={setHeaderSlot} className="flex h-full min-w-0 flex-1 items-center justify-between gap-3" />
          <div aria-hidden className="hidden h-8 w-px shrink-0 bg-border/70 sm:block" />
          <UserMenu />
        </header>
        <main className="flex-1 overflow-y-auto overflow-x-hidden p-4 sm:p-6">
          <PageHeaderSlot value={headerSlot}>
            <Outlet />
          </PageHeaderSlot>
        </main>
      </div>
    </div>
  )
}

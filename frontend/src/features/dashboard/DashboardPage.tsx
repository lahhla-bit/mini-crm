import { useQuery } from '@tanstack/react-query'
import { FileText, UserCheck, UserPlus, Users } from 'lucide-react'
import { PageHeader } from '@/components/layout/PageHeader'
import { Card } from '@/components/ui/card'
import { Spinner } from '@/components/ui/feedback'
import { ErrorAlert } from '@/components/ui/field'
import { auditActionLabels } from '@/features/audit/labels'
import { useUser } from '@/features/auth/useAuth'
import { errorMessage } from '@/lib/errorMessages'
import { formatDateTime } from '@/lib/format'
import { dashboardService } from '@/services/dashboardService'

export function DashboardPage() {
  const user = useUser()
  const { data, isPending, error } = useQuery({
    queryKey: ['dashboard'],
    queryFn: () => dashboardService.getSummary(),
  })

  const header = <PageHeader title="Home" description={`Hello, ${user.fullName}`} />

  if (isPending) return <>{header}<Spinner /></>
  if (error) return <>{header}<ErrorAlert message={errorMessage(error)} /></>

  const indicators = [
    { label: 'Clients', value: data.totalClients, icon: Users },
    { label: 'Active', value: data.clientsByStatus.Active ?? 0, icon: UserCheck },
    { label: 'Leads', value: data.clientsByStatus.Lead ?? 0, icon: UserPlus },
    { label: 'Documents', value: data.totalDocuments, icon: FileText },
  ]

  return (
    <div className="space-y-6">
      {header}
      <div className="grid grid-cols-2 gap-4 lg:grid-cols-4">
        {indicators.map(({ label, value, icon: Icon }) => (
          <Card key={label} className="flex items-center gap-4 p-4">
            <span className="flex h-11 w-11 shrink-0 items-center justify-center rounded-lg bg-primary/10 text-primary">
              <Icon className="h-5 w-5" />
            </span>
            <div>
              <p className="text-2xl font-semibold">{value}</p>
              <p className="text-sm text-muted-foreground">{label}</p>
            </div>
          </Card>
        ))}
      </div>
      {user.isAdmin && (
        <Card className="p-4">
          <h2 className="mb-3 text-base font-semibold">Recent activity</h2>
          <ul className="divide-y">
            {data.recentActivity.map((entry) => (
              <li key={entry.id} className="flex flex-wrap items-center justify-between gap-2 py-2 text-sm">
                <span>
                  <span className="font-medium">{auditActionLabels[entry.action]}</span>
                  <span className="text-muted-foreground"> · {entry.userEmail}</span>
                </span>
                <span className="text-muted-foreground">{formatDateTime(entry.occurredAt)}</span>
              </li>
            ))}
          </ul>
        </Card>
      )}
    </div>
  )
}

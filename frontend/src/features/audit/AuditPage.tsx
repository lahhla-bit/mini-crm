import { keepPreviousData, useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { PageHeader } from '@/components/layout/PageHeader'
import { Card } from '@/components/ui/card'
import { EmptyState, Spinner } from '@/components/ui/feedback'
import { ErrorAlert, Select } from '@/components/ui/field'
import { Pagination } from '@/components/ui/pagination'
import { errorMessage } from '@/lib/errorMessages'
import { formatDateTime } from '@/lib/format'
import { auditActions, type AuditAction } from '@/models/audit'
import { auditService } from '@/services/auditService'
import { auditActionLabels } from './labels'

const pageSize = 20

export function AuditPage() {
  const [action, setAction] = useState<AuditAction>()
  const [page, setPage] = useState(1)
  const { data, isPending, error } = useQuery({
    queryKey: ['audit', action, page],
    queryFn: () => auditService.search({ action, page, pageSize }),
    placeholderData: keepPreviousData,
  })

  return (
    <div className="space-y-4">
      <PageHeader title="Audit" description="Who did what, and when" />
      <Select
        aria-label="Filter by action"
        className="max-w-xs"
        value={action ?? ''}
        onChange={(event) => {
          setAction(auditActions.find((option) => option === event.target.value))
          setPage(1)
        }}
      >
        <option value="">All actions</option>
        {auditActions.map((option) => (
          <option key={option} value={option}>
            {auditActionLabels[option]}
          </option>
        ))}
      </Select>

      {isPending && <Spinner />}
      {error && <ErrorAlert message={errorMessage(error)} />}
      {data && data.items.length === 0 && <EmptyState message="No records found." />}
      {data && data.items.length > 0 && (
        <>
          <Card className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead className="border-b text-left text-muted-foreground">
                <tr>
                  <th className="p-3 font-medium">Date</th>
                  <th className="p-3 font-medium">Action</th>
                  <th className="p-3 font-medium">User</th>
                </tr>
              </thead>
              <tbody className="divide-y">
                {data.items.map((entry) => (
                  <tr key={entry.id}>
                    <td className="whitespace-nowrap p-3">{formatDateTime(entry.occurredAt)}</td>
                    <td className="p-3">{auditActionLabels[entry.action]}</td>
                    <td className="p-3">{entry.userEmail}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </Card>
          <Pagination page={page} pageSize={pageSize} totalCount={data.totalCount} onPageChange={setPage} />
        </>
      )}
    </div>
  )
}

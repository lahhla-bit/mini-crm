import { LayoutGrid, List, Plus } from 'lucide-react'
import { useDeferredValue, useState } from 'react'
import { PageHeader } from '@/components/layout/PageHeader'
import { Button } from '@/components/ui/button'
import { ConfirmDialog } from '@/components/ui/confirm-dialog'
import { EmptyState, Spinner } from '@/components/ui/feedback'
import { ErrorAlert, Input, Select } from '@/components/ui/field'
import { Pagination } from '@/components/ui/pagination'
import { useUser } from '@/features/auth/useAuth'
import { DocumentsDialog } from '@/features/documents/DocumentsDialog'
import { errorMessage } from '@/lib/errorMessages'
import { clientStatuses, type Client, type ClientStatus } from '@/models/client'
import { ClientForm } from './ClientForm'
import { ClientCards, ClientTable } from './ClientList'
import { statusLabels } from './status'
import { useClientSearch, useDeleteClient } from './useClients'

const pageSize = 12
const viewStorageKey = 'minicrm.clients.view'

export function ClientsPage() {
  const { isAdmin } = useUser()
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState<ClientStatus>()
  const [page, setPage] = useState(1)
  const [view, setView] = useState(() => localStorage.getItem(viewStorageKey) ?? 'cards')
  const [editing, setEditing] = useState<Client | 'new'>()
  const [documentsOf, setDocumentsOf] = useState<Client>()
  const [deleting, setDeleting] = useState<Client>()
  const deferredSearch = useDeferredValue(search.trim())
  const { data, isPending, error, isPlaceholderData } = useClientSearch({ search: deferredSearch, status, page, pageSize })
  const deleteClient = useDeleteClient()
  const lastPage = Math.max(1, Math.ceil((data?.totalCount ?? 0) / pageSize))

  if (data && !isPlaceholderData && page > lastPage) setPage(lastPage)

  const ClientView = view === 'cards' ? ClientCards : ClientTable

  function changeView(next: string) {
    localStorage.setItem(viewStorageKey, next)
    setView(next)
  }

  function closeDelete() {
    deleteClient.reset()
    setDeleting(undefined)
  }

  return (
    <div className="space-y-4">
      <PageHeader
        title="Clients"
        actions={
          !editing && (
            <Button aria-label="New client" onClick={() => setEditing('new')}>
              <Plus className="h-4 w-4" />
              <span className="hidden sm:inline">New client</span>
            </Button>
          )
        }
      />

      {editing && (
        <ClientForm
          key={editing === 'new' ? 'new' : editing.id}
          client={editing === 'new' ? undefined : editing}
          onClose={() => setEditing(undefined)}
        />
      )}

      <div className="flex flex-wrap gap-2">
        <Input
          type="search"
          aria-label="Search clients"
          placeholder="Search by name, e-mail or CPF/CNPJ"
          className="min-w-56 flex-1"
          value={search}
          onChange={(event) => {
            setSearch(event.target.value)
            setPage(1)
          }}
        />
        <Select
          aria-label="Filter by status"
          className="w-52"
          value={status ?? ''}
          onChange={(event) => {
            setStatus(clientStatuses.find((option) => option === event.target.value))
            setPage(1)
          }}
        >
          <option value="">All statuses</option>
          {clientStatuses.map((option) => (
            <option key={option} value={option}>
              {statusLabels[option]}
            </option>
          ))}
        </Select>
        <Button variant={view === 'cards' ? 'default' : 'outline'} size="icon" aria-label="Card view" aria-pressed={view === 'cards'} onClick={() => changeView('cards')}>
          <LayoutGrid className="h-4 w-4" />
        </Button>
        <Button variant={view === 'table' ? 'default' : 'outline'} size="icon" aria-label="List view" aria-pressed={view === 'table'} onClick={() => changeView('table')}>
          <List className="h-4 w-4" />
        </Button>
      </div>

      {isPending && <Spinner />}
      {error && <ErrorAlert message={errorMessage(error)} />}
      {data && data.items.length === 0 && <EmptyState message="No clients found." />}
      {data && data.items.length > 0 && (
        <>
          <ClientView
            clients={data.items}
            onEdit={setEditing}
            onDocuments={setDocumentsOf}
            onDelete={isAdmin ? setDeleting : undefined}
          />
          <Pagination page={page} pageSize={pageSize} totalCount={data.totalCount} onPageChange={setPage} />
        </>
      )}

      {documentsOf && <DocumentsDialog client={documentsOf} onClose={() => setDocumentsOf(undefined)} />}

      <ConfirmDialog
        open={!!deleting}
        title="Delete client"
        description={`Delete ${deleting?.name ?? ''} and all related documents?`}
        error={deleteClient.error ? errorMessage(deleteClient.error) : undefined}
        loading={deleteClient.isPending}
        onClose={closeDelete}
        onConfirm={() => deleting && deleteClient.mutate(deleting.id, { onSuccess: closeDelete })}
      />
    </div>
  )
}

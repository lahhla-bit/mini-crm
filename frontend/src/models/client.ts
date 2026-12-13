export const clientStatuses = ['Lead', 'Active', 'Inactive'] as const

export type ClientStatus = (typeof clientStatuses)[number]

export const phoneCountries = ['Brazil', 'UnitedStates'] as const

export type PhoneCountry = (typeof phoneCountries)[number]

export interface Client {
  id: string
  name: string
  email: string | null
  phone: string | null
  phoneCountry: PhoneCountry | null
  taxId: string | null
  status: ClientStatus
  notes: string | null
  createdAt: string
  updatedAt: string | null
  version: number
}

export interface ClientRequest {
  name: string
  email: string | null
  phone: string | null
  phoneCountry: PhoneCountry | null
  taxId: string | null
  status: ClientStatus
  notes: string | null
  version?: number
}

export interface ClientQuery {
  search?: string
  status?: ClientStatus
  page: number
  pageSize: number
}

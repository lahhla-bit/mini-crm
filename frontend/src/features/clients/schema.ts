import { z } from 'zod'
import { maskPhone, onlyDigits, phoneFormats } from '@/lib/masks'
import { clientStatuses, phoneCountries, type Client, type ClientRequest } from '@/models/client'

export const clientSchema = z
  .object({
    name: z.string().trim().min(1, 'Enter the name.').max(150, 'Use up to 150 characters.'),
    email: z.union([z.literal(''), z.email('Invalid e-mail.')]),
    phone: z.string(),
    phoneCountry: z.enum(phoneCountries),
    taxId: z.string().max(18, 'Invalid CPF or CNPJ.'),
    status: z.enum(clientStatuses),
    notes: z.string().max(2000, 'Use up to 2000 characters.'),
  })
  .refine((values) => values.email !== '' || values.phone !== '', {
    path: ['email'],
    message: 'Enter an e-mail or a phone number.',
  })
  .refine(
    (values) => values.phone === '' || phoneFormats[values.phoneCountry].digits.includes(onlyDigits(values.phone).length),
    { path: ['phone'], message: 'Incomplete phone number.' },
  )

export type ClientFormValues = z.infer<typeof clientSchema>

export function toFormValues(client?: Client): ClientFormValues {
  return {
    name: client?.name ?? '',
    email: client?.email ?? '',
    phone: maskPhone(client?.phone ?? '', client?.phoneCountry ?? 'Brazil'),
    phoneCountry: client?.phoneCountry ?? 'Brazil',
    taxId: client?.taxId ?? '',
    status: client?.status ?? 'Lead',
    notes: client?.notes ?? '',
  }
}

export function toRequest(values: ClientFormValues): ClientRequest {
  return {
    name: values.name,
    email: values.email || null,
    phone: onlyDigits(values.phone) || null,
    phoneCountry: values.phone ? values.phoneCountry : null,
    taxId: values.taxId || null,
    status: values.status,
    notes: values.notes || null,
  }
}

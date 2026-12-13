import { ApiError } from '@/services/httpClient'

const messages: Record<string, string> = {
  'auth.invalidCredentials': 'Invalid e-mail or password.',
  'client.contact.required': 'Enter an e-mail or a phone number.',
  'client.email.duplicate': 'A client with this e-mail already exists.',
  'client.email.invalid': 'Invalid e-mail.',
  'client.name.invalid': 'Enter the client name.',
  'client.notFound': 'Client not found.',
  'client.phone.invalid': 'Invalid phone number.',
  'client.taxId.duplicate': 'A client with this CPF or CNPJ already exists.',
  'client.taxId.invalid': 'Invalid CPF or CNPJ.',
  'document.delete.forbidden': 'Only the uploader or an administrator can delete it.',
  'document.name.invalid': 'Invalid file name.',
  'document.notFound': 'Document not found.',
  'document.size.invalid': 'The file must be 10 MB or smaller.',
  'document.type.invalid': 'This file type is not allowed.',
  'record.changed': 'Another user changed this client. Close the form and open it again.',
  'record.duplicate': 'A record with the same data already exists.',
  'request.tooMany': 'Too many attempts. Wait a minute.',
  'validation.failed': 'Check the highlighted fields.',
}

export function errorMessage(error: unknown): string {
  const known = error instanceof ApiError ? messages[error.code] : undefined

  return known ?? 'Something went wrong. Please try again.'
}

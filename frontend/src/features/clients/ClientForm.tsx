import { zodResolver } from '@hookform/resolvers/zod'
import { useForm, useWatch } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { Card } from '@/components/ui/card'
import { ErrorAlert, Field, Input, Select, Textarea } from '@/components/ui/field'
import { errorMessage } from '@/lib/errorMessages'
import { applyMask, maskEmail, maskPhone, phoneFormats } from '@/lib/masks'
import { clientStatuses, phoneCountries, type Client } from '@/models/client'
import { ApiError } from '@/services/httpClient'
import { clientSchema, toFormValues, toRequest, type ClientFormValues } from './schema'
import { statusLabels } from './status'
import { useSaveClient } from './useClients'

const conflictFields: Record<string, keyof ClientFormValues> = {
  'client.email.duplicate': 'email',
  'client.taxId.duplicate': 'taxId',
  'client.taxId.invalid': 'taxId',
  'client.phone.invalid': 'phone',
}

export function ClientForm({ client, onClose }: { client?: Client; onClose: () => void }) {
  const save = useSaveClient(client?.id)
  const {
    register,
    handleSubmit,
    setError,
    setValue,
    getValues,
    control,
    formState: { errors },
  } = useForm({ resolver: zodResolver(clientSchema), defaultValues: toFormValues(client) })

  const phoneCountry = useWatch({ control, name: 'phoneCountry' })

  function showServerError(error: unknown) {
    if (!(error instanceof ApiError)) return

    const field = conflictFields[error.code]

    if (field) setError(field, { message: errorMessage(error) })
    if (error.fieldErrors.TaxId) setError('taxId', { message: 'Invalid CPF or CNPJ.' })
    if (error.fieldErrors.Phone) setError('phone', { message: 'Invalid phone number.' })
    if (error.fieldErrors.Email) setError('email', { message: 'Invalid e-mail.' })
  }

  const onSubmit = handleSubmit((values) =>
    save.mutate({ ...toRequest(values), version: client?.version }, { onSuccess: onClose, onError: showServerError }),
  )

  return (
    <Card className="p-4 sm:p-6">
      <h2 className="mb-4 text-lg font-semibold">{client ? 'Edit client' : 'New client'}</h2>
      <form className="grid gap-4 sm:grid-cols-2" noValidate onSubmit={onSubmit}>
        {save.error && (
          <div className="sm:col-span-2">
            <ErrorAlert message={errorMessage(save.error)} />
          </div>
        )}
        <Field id="name" label="Name" error={errors.name?.message} className="sm:col-span-2">
          <Input id="name" autoFocus aria-invalid={!!errors.name} {...register('name')} />
        </Field>
        <Field id="email" label="E-mail" error={errors.email?.message}>
          <Input
            id="email"
            type="text"
            inputMode="email"
            autoComplete="off"
            placeholder="name@example.com"
            aria-invalid={!!errors.email}
            {...register('email', { onChange: (event) => applyMask(event.target, maskEmail, /\S/) })}
          />
        </Field>
        <Field id="phone" label="Phone" error={errors.phone?.message}>
          <div className="flex gap-2">
            <Select
              aria-label="Phone country"
              className="w-44 shrink-0"
              {...register('phoneCountry', {
                onChange: (event) => setValue('phone', maskPhone(getValues('phone'), event.target.value)),
              })}
            >
              {phoneCountries.map((country) => (
                <option key={country} value={country}>
                  {phoneFormats[country].label}
                </option>
              ))}
            </Select>
            <Input
              id="phone"
              type="tel"
              inputMode="numeric"
              placeholder={phoneFormats[phoneCountry].placeholder}
              aria-invalid={!!errors.phone}
              {...register('phone', {
                onChange: (event) => applyMask(event.target, (value) => maskPhone(value, phoneCountry), /\d/),
              })}
            />
          </div>
        </Field>
        <Field id="taxId" label="Tax ID (CPF or CNPJ)" error={errors.taxId?.message}>
          <Input id="taxId" aria-invalid={!!errors.taxId} {...register('taxId')} />
        </Field>
        <Field id="status" label="Status">
          <Select id="status" {...register('status')}>
            {clientStatuses.map((status) => (
              <option key={status} value={status}>
                {statusLabels[status]}
              </option>
            ))}
          </Select>
        </Field>
        <Field id="notes" label="Notes" error={errors.notes?.message} className="sm:col-span-2">
          <Textarea id="notes" {...register('notes')} />
        </Field>
        <div className="flex justify-end gap-2 sm:col-span-2">
          <Button variant="outline" onClick={onClose}>
            Cancel
          </Button>
          <Button type="submit" loading={save.isPending}>
            Save
          </Button>
        </div>
      </form>
    </Card>
  )
}

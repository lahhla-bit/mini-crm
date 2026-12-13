import { describe, expect, it } from 'vitest'
import { clientSchema, toFormValues, toRequest } from './schema'

const values = { ...toFormValues(), name: 'Ana', email: 'ana@example.com' }

describe('clientSchema', () => {
  it('accepts a client with one contact', () => {
    expect(clientSchema.safeParse(values).success).toBe(true)
  })

  it('requires an e-mail or a phone', () => {
    const result = clientSchema.safeParse({ ...values, email: '' })

    expect(result.error?.issues[0]?.path).toEqual(['email'])
  })

  it('rejects an incomplete phone', () => {
    expect(clientSchema.safeParse({ ...values, phone: '(11) 9888' }).success).toBe(false)
  })

  it('sends only the phone digits', () => {
    expect(toRequest({ ...values, phone: '(415) 555-0132', phoneCountry: 'UnitedStates' })).toMatchObject({
      phone: '4155550132',
      phoneCountry: 'UnitedStates',
    })
  })

  it('sends empty fields as null', () => {
    expect(toRequest(values)).toMatchObject({ phone: null, taxId: null, notes: null })
  })
})

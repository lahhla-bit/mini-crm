import type { PhoneCountry } from '@/models/client'

export const phoneFormats: Record<PhoneCountry, { label: string; placeholder: string; digits: number[] }> = {
  Brazil: { label: 'Brazil (+55)', placeholder: '(00) 00000-0000', digits: [10, 11] },
  UnitedStates: { label: 'United States (+1)', placeholder: '(000) 000-0000', digits: [10] },
}

export function onlyDigits(value: string): string {
  return value.replace(/\D/g, '')
}

export function maskPhone(value: string, country: PhoneCountry): string {
  const digits = onlyDigits(value).slice(0, Math.max(...phoneFormats[country].digits))
  const areaLength = country === 'Brazil' ? 2 : 3
  const prefixLength = country === 'Brazil' && digits.length > 10 ? 5 : country === 'Brazil' ? 4 : 3

  if (digits.length === 0) return ''
  if (digits.length <= areaLength) return `(${digits}`

  const area = digits.slice(0, areaLength)
  const rest = digits.slice(areaLength)

  if (rest.length <= prefixLength) return `(${area}) ${rest}`

  return `(${area}) ${rest.slice(0, prefixLength)}-${rest.slice(prefixLength)}`
}

export function maskEmail(value: string): string {
  return value.replace(/\s/g, '').toLowerCase()
}

export function applyMask(input: HTMLInputElement, mask: (value: string) => string, significant: RegExp): void {
  const masked = mask(input.value)

  if (masked === input.value) return

  const caret = input.selectionStart ?? input.value.length
  let remaining = [...input.value.slice(0, caret)].filter((char) => significant.test(char)).length
  let position = 0

  while (position < masked.length && remaining > 0) {
    if (significant.test(masked.charAt(position))) remaining -= 1
    position += 1
  }

  input.value = masked
  input.setSelectionRange(position, position)
}

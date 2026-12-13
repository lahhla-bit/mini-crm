import { describe, expect, it } from 'vitest'
import { maskEmail, maskPhone } from './masks'

describe('maskPhone', () => {
  it.each([
    ['11', '(11'],
    ['119888', '(11) 9888'],
    ['1138887777', '(11) 3888-7777'],
    ['11988887777', '(11) 98888-7777'],
    ['119888877779999', '(11) 98888-7777'],
  ])('formats Brazilian numbers: %s', (input, expected) => {
    expect(maskPhone(input, 'Brazil')).toBe(expected)
  })

  it('formats American numbers', () => {
    expect(maskPhone('4155550132', 'UnitedStates')).toBe('(415) 555-0132')
  })

  it('ignores letters', () => {
    expect(maskPhone('abc', 'Brazil')).toBe('')
  })
})

describe('maskEmail', () => {
  it('removes spaces and uses lowercase', () => {
    expect(maskEmail(' Ana @Example.com ')).toBe('ana@example.com')
  })
})

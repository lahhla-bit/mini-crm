const dateTime = new Intl.DateTimeFormat('en-US', { dateStyle: 'short', timeStyle: 'short' })
const date = new Intl.DateTimeFormat('en-US', { dateStyle: 'short' })

export function formatDateTime(value: string): string {
  return dateTime.format(new Date(value))
}

export function formatDate(value: string): string {
  return date.format(new Date(value))
}

export function formatBytes(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`
}

export function formatTaxId(value: string): string {
  return value.length === 11
    ? value.replace(/^(.{3})(.{3})(.{3})(.{2})$/, '$1.$2.$3-$4')
    : value.replace(/^(.{2})(.{3})(.{3})(.{4})(.{2})$/, '$1.$2.$3/$4-$5')
}

export function initialsOf(name: string): string {
  const parts = name.trim().split(/\s+/).filter(Boolean)
  const first = parts[0]

  if (!first) return '?'

  const last = parts.length > 1 ? parts[parts.length - 1] : undefined

  return (last ? first.charAt(0) + last.charAt(0) : first.slice(0, 2)).toUpperCase()
}

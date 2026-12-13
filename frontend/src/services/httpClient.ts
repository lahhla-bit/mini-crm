export class ApiError extends Error {
  readonly status: number
  readonly code: string
  readonly fieldErrors: Record<string, string[]>

  constructor(status: number, code: string, message: string, fieldErrors: Record<string, string[]> = {}) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.code = code
    this.fieldErrors = fieldErrors
  }
}

type QueryParams = object

class HttpClient {
  private unauthorizedHandler: () => void = () => {}

  onUnauthorized(handler: () => void): void {
    this.unauthorizedHandler = handler
  }

  get<T>(path: string, query?: QueryParams): Promise<T> {
    return this.send<T>('GET', this.withQuery(path, query))
  }

  post<T>(path: string, body?: unknown): Promise<T> {
    return this.send<T>('POST', path, body)
  }

  put<T>(path: string, body: unknown): Promise<T> {
    return this.send<T>('PUT', path, body)
  }

  delete(path: string): Promise<void> {
    return this.send<void>('DELETE', path)
  }

  private withQuery(path: string, query?: QueryParams): string {
    const params = new URLSearchParams()

    for (const [key, value] of Object.entries(query ?? {})) {
      if (value !== undefined && value !== '') params.set(key, String(value))
    }

    return params.size > 0 ? `${path}?${params}` : path
  }

  private async send<T>(method: string, path: string, body?: unknown): Promise<T> {
    const isForm = body instanceof FormData
    const hasJson = body !== undefined && !isForm

    const response = await fetch(`/api${path}`, {
      method,
      credentials: 'same-origin',
      headers: hasJson ? { 'Content-Type': 'application/json' } : undefined,
      body: isForm ? body : hasJson ? JSON.stringify(body) : undefined,
    })

    if (!response.ok) throw await this.toError(response)

    return (response.status === 204 ? undefined : await response.json()) as T
  }

  private async toError(response: Response): Promise<ApiError> {
    if (response.status === 401) this.unauthorizedHandler()

    const problem = await response.json().catch(() => ({}))
    const code = problem.code ?? (response.status === 429 ? 'request.tooMany' : 'server.error')

    return new ApiError(response.status, code, problem.title ?? response.statusText, problem.errors)
  }
}

export const httpClient = new HttpClient()

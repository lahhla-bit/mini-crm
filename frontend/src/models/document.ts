export interface ClientDocument {
  id: string
  fileName: string
  contentType: string
  sizeBytes: number
  uploadedAt: string
  canDelete: boolean
}

export interface DownloadLink {
  url: string
  expiresAt: string
}

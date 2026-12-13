export type Role = 'Admin' | 'User'

export interface User {
  id: string
  email: string
  fullName: string
  role: Role
}

export interface LoginRequest {
  email: string
  password: string
}

import type { LoginRequest, User } from '@/models/auth'
import { httpClient } from './httpClient'

class AuthService {
  login(request: LoginRequest): Promise<User> {
    return httpClient.post<User>('/auth/login', request)
  }

  logout(): Promise<void> {
    return httpClient.post<void>('/auth/logout')
  }

  getCurrentUser(): Promise<User> {
    return httpClient.get<User>('/auth/me')
  }
}

export const authService = new AuthService()

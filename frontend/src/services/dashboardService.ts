import type { DashboardSummary } from '@/models/dashboard'
import { httpClient } from './httpClient'

class DashboardService {
  getSummary(): Promise<DashboardSummary> {
    return httpClient.get<DashboardSummary>('/dashboard')
  }
}

export const dashboardService = new DashboardService()

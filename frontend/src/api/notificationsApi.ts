import { apiRequest } from './httpClient'
import type { NotificationItem } from '../types/api'

export const notificationsApi = {
  list(token: string) {
    return apiRequest<NotificationItem[]>('/notifications', {}, token)
  },

  my(token: string) {
    return apiRequest<NotificationItem[]>('/notifications/my', {}, token)
  },

  markRead(id: string, token: string) {
    return apiRequest<NotificationItem>(
      `/notifications/mark-read/${id}`,
      {
        method: 'POST',
      },
      token,
    )
  },
}

import { apiRequest } from './httpClient'
import type { UserLookup, UsersResponse } from '../types/api'

export const usersApi = {
  list(token: string) {
    return apiRequest<UsersResponse>('/users', {}, token)
  },

  lookup(token: string) {
    return apiRequest<UserLookup[]>('/users/lookup', {}, token)
  },
}

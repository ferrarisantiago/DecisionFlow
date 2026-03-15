import { apiRequest } from './httpClient'
import type {
  CreateUserRequest,
  UpdateUserRoleRequest,
  UserLookup,
  UsersResponse,
} from '../types/api'

export const usersApi = {
  list(token: string) {
    return apiRequest<UsersResponse>('/users', {}, token)
  },

  lookup(token: string) {
    return apiRequest<UserLookup[]>('/users/lookup', {}, token)
  },

  create(payload: CreateUserRequest, token: string) {
    return apiRequest<UsersResponse[number]>(
      '/users',
      {
        method: 'POST',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  updateRole(id: string, payload: UpdateUserRoleRequest, token: string) {
    return apiRequest<UsersResponse[number]>(
      `/users/${id}/role`,
      {
        method: 'PUT',
        body: JSON.stringify(payload),
      },
      token,
    )
  },

  deactivate(id: string, token: string) {
    return apiRequest<UsersResponse[number]>(
      `/users/${id}/deactivate`,
      {
        method: 'POST',
      },
      token,
    )
  },

  activate(id: string, token: string) {
    return apiRequest<UsersResponse[number]>(
      `/users/${id}/activate`,
      {
        method: 'POST',
      },
      token,
    )
  },
}

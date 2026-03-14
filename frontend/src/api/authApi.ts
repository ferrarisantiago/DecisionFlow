import { apiRequest } from './httpClient'
import type { AuthUser, LoginResponse } from '../types/auth'

export const authApi = {
  login(email: string, password: string) {
    return apiRequest<LoginResponse>('/auth/login', {
      method: 'POST',
      body: JSON.stringify({ email, password }),
    })
  },

  me(token: string) {
    return apiRequest<AuthUser>('/auth/me', {}, token)
  },
}

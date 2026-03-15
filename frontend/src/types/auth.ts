export type UserRole = 'Admin' | 'Manager' | 'Contributor' | 'Viewer'

export interface AuthUser {
  id: string
  email: string
  fullName: string
  role: UserRole
  isActive: boolean
  createdAt: string
}

export interface LoginResponse {
  accessToken: string
  expiresAtUtc: string
  user: AuthUser
}

export interface StoredSession {
  accessToken: string
  expiresAtUtc: string
  user: AuthUser
}

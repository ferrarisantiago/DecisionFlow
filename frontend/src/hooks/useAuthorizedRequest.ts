import { useCallback } from 'react'
import { ApiError, apiRequest } from '../api/httpClient'
import { useAuth } from '../context/AuthContext'

export function useAuthorizedRequest() {
  const { token, logout } = useAuth()

  const handleRequest = useCallback(async <T,>(action: () => Promise<T>) => {
    try {
      return await action()
    } catch (error) {
      if (error instanceof ApiError && error.status === 401) {
        logout()
      }

      throw error
    }
  }, [logout])

  const request = useCallback(
    async <T,>(path: string, options: RequestInit = {}) => {
      if (!token) {
        throw new Error('Your session has expired. Please sign in again.')
      }

      return handleRequest(() => apiRequest<T>(path, options, token))
    },
    [handleRequest, token],
  )

  const run = useCallback(
    async <T,>(action: (token: string) => Promise<T>) => {
      if (!token) {
        throw new Error('Your session has expired. Please sign in again.')
      }

      return handleRequest(() => action(token))
    },
    [handleRequest, token],
  )

  return { request, run, token }
}

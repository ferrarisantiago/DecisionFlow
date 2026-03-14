import { useEffect, useState } from 'react'
import { apiRequest, ApiError } from '../api/httpClient'
import { useAuth } from '../context/AuthContext'

export function useApiResource<T>(path: string, initialValue: T) {
  const { token, logout } = useAuth()
  const [data, setData] = useState<T>(initialValue)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [refreshKey, setRefreshKey] = useState(0)

  useEffect(() => {
    if (!token) {
      setIsLoading(false)
      return
    }

    let isActive = true

    setIsLoading(true)
    setError(null)

    apiRequest<T>(path, {}, token)
      .then((result) => {
        if (isActive) {
          setData(result)
        }
      })
      .catch((err: unknown) => {
        if (!isActive) {
          return
        }

        if (err instanceof ApiError && err.status === 401) {
          logout()
          return
        }

        setError(err instanceof Error ? err.message : 'Unable to load data right now.')
      })
      .finally(() => {
        if (isActive) {
          setIsLoading(false)
        }
      })

    return () => {
      isActive = false
    }
  }, [logout, path, refreshKey, token])

  function refresh() {
    setRefreshKey((current) => current + 1)
  }

  return { data, setData, isLoading, error, refresh }
}

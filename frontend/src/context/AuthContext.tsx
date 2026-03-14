import {
  createContext,
  useContext,
  useEffect,
  useRef,
  useState,
  type ReactNode,
} from 'react'
import { authApi } from '../api/authApi'
import type { AuthUser, StoredSession } from '../types/auth'

interface AuthContextValue {
  user: AuthUser | null
  token: string | null
  isAuthenticated: boolean
  isBootstrapping: boolean
  login: (email: string, password: string) => Promise<void>
  logout: () => void
}

const storageKey = 'decisionflow.session'
const AuthContext = createContext<AuthContextValue | undefined>(undefined)

function readStoredSession(): StoredSession | null {
  const rawValue = localStorage.getItem(storageKey)
  if (!rawValue) {
    return null
  }

  try {
    const session = JSON.parse(rawValue) as StoredSession
    const expiresAt = Date.parse(session.expiresAtUtc)

    if (Number.isNaN(expiresAt) || expiresAt <= Date.now()) {
      localStorage.removeItem(storageKey)
      return null
    }

    return session
  } catch {
    localStorage.removeItem(storageKey)
    return null
  }
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const initialSession = useRef<StoredSession | null>(readStoredSession())
  const [session, setSession] = useState<StoredSession | null>(initialSession.current)
  const [isBootstrapping, setIsBootstrapping] = useState(
    Boolean(initialSession.current?.accessToken),
  )

  useEffect(() => {
    const storedSession = initialSession.current

    if (!storedSession?.accessToken) {
      setIsBootstrapping(false)
      return
    }

    let isActive = true

    authApi
      .me(storedSession.accessToken)
      .then((user) => {
        if (!isActive) {
          return
        }

        const nextSession = {
          ...storedSession,
          user,
        }

        setSession(nextSession)
        localStorage.setItem(storageKey, JSON.stringify(nextSession))
      })
      .catch(() => {
        if (!isActive) {
          return
        }

        setSession(null)
        localStorage.removeItem(storageKey)
      })
      .finally(() => {
        if (isActive) {
          setIsBootstrapping(false)
        }
      })

    return () => {
      isActive = false
    }
  }, [])

  async function login(email: string, password: string) {
    const response = await authApi.login(email, password)
    const nextSession: StoredSession = {
      accessToken: response.accessToken,
      expiresAtUtc: response.expiresAtUtc,
      user: response.user,
    }

    initialSession.current = nextSession
    setSession(nextSession)
    setIsBootstrapping(false)
    localStorage.setItem(storageKey, JSON.stringify(nextSession))
  }

  function logout() {
    initialSession.current = null
    setSession(null)
    setIsBootstrapping(false)
    localStorage.removeItem(storageKey)
  }

  return (
    <AuthContext.Provider
      value={{
        user: session?.user ?? null,
        token: session?.accessToken ?? null,
        isAuthenticated: Boolean(session?.accessToken),
        isBootstrapping,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const context = useContext(AuthContext)

  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider.')
  }

  return context
}

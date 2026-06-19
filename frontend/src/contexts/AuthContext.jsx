import { createContext, useCallback, useContext, useEffect, useState } from 'react'

const AuthContext = createContext(null)

async function apiFetch(path, options = {}) {
  const res = await fetch(path, { credentials: 'include', ...options })
  return res
}

export function AuthProvider({ children }) {
  const [user, setUser]       = useState(undefined) // undefined = loading, null = anonymous
  const [loading, setLoading] = useState(true)

  // Fetch current user on mount
  useEffect(() => {
    apiFetch('/api/auth/me')
      .then(res => res.ok ? res.json() : null)
      .then(data => setUser(data))
      .catch(() => setUser(null))
      .finally(() => setLoading(false))
  }, [])

  const register = useCallback(async ({ email, password, displayName }) => {
    const res = await apiFetch('/api/auth/register', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password, displayName }),
    })
    const data = await res.json()
    if (!res.ok) throw new AuthError(res.status, data)
    setUser(data)
    return data
  }, [])

  const login = useCallback(async ({ email, password, rememberMe = false }) => {
    const res = await apiFetch('/api/auth/login', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email, password, rememberMe }),
    })
    const data = await res.json()
    if (!res.ok) throw new AuthError(res.status, data)
    setUser(data)
    return data
  }, [])

  const logout = useCallback(async () => {
    await apiFetch('/api/auth/logout', { method: 'POST' })
    setUser(null)
  }, [])

  const refreshUser = useCallback(async () => {
    const res = await apiFetch('/api/auth/me')
    const data = res.ok ? await res.json() : null
    setUser(data)
    return data
  }, [])

  return (
    <AuthContext.Provider value={{ user, loading, login, logout, register, refreshUser }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used inside <AuthProvider>')
  return ctx
}

/** Helpers for role checks */
export function hasRole(user, role) {
  return user?.roles?.includes(role) ?? false
}
export function hasAnyRole(user, ...roles) {
  return roles.some(r => hasRole(user, r))
}

class AuthError extends Error {
  constructor(status, data) {
    super(data?.title ?? data?.detail ?? 'Erreur d\'authentification')
    this.status = status
    this.data   = data
  }
}

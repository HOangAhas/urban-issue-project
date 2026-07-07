import { createContext, useContext, useState, ReactNode } from 'react'

interface AuthUser {
  fullName: string
  role: 'Citizen' | 'DepartmentStaff' | 'Admin'
}

interface AuthContextValue {
  user: AuthUser | null
  login: (user: AuthUser, accessToken: string) => void
  logout: () => void
}

const AuthContext = createContext<AuthContextValue | undefined>(undefined)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(() => {
    const raw = localStorage.getItem('authUser')
    if (!raw || !localStorage.getItem('accessToken')) return null

    try {
      return JSON.parse(raw) as AuthUser
    } catch {
      localStorage.removeItem('authUser')
      localStorage.removeItem('accessToken')
      return null
    }
  })

  const login = (u: AuthUser, accessToken: string) => {
    localStorage.setItem('accessToken', accessToken)
    localStorage.setItem('authUser', JSON.stringify(u))
    setUser(u)
  }

  const logout = () => {
    localStorage.removeItem('accessToken')
    localStorage.removeItem('authUser')
    setUser(null)
  }

  return <AuthContext.Provider value={{ user, login, logout }}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}

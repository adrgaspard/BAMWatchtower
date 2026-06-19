import { ShieldOff } from 'lucide-react'
import { useAuth, hasAnyRole } from '../../contexts/AuthContext'
import RequireAuth from './RequireAuth'

/**
 * Renders children only if the authenticated user has one of the required roles.
 * Falls back to RequireAuth first (unauthenticated users are redirected to /login).
 */
export default function RequireRole({ roles, children }) {
  const { user } = useAuth()

  return (
    <RequireAuth>
      {user && !hasAnyRole(user, ...roles)
        ? <ForbiddenPage />
        : children}
    </RequireAuth>
  )
}

function ForbiddenPage() {
  return (
    <div className="page-content flex items-center justify-center min-h-[60vh]">
      <div className="text-center space-y-4 max-w-sm">
        <div className="mx-auto w-16 h-16 rounded-full bg-red-500/10 border border-red-500/20 flex items-center justify-center">
          <ShieldOff size={28} className="text-red-400" />
        </div>
        <h1 className="text-xl font-bold text-cyber-text">Accès refusé</h1>
        <p className="text-cyber-muted text-sm">
          Vous n'avez pas les droits nécessaires pour accéder à cette page.
        </p>
      </div>
    </div>
  )
}

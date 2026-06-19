import { Navigate, useLocation } from 'react-router-dom'
import { useAuth } from '../../contexts/AuthContext'

/**
 * Redirects to /login if the user is not authenticated.
 * Shows a loading state while the auth check is in progress.
 */
export default function RequireAuth({ children }) {
  const { user, loading } = useAuth()
  const location = useLocation()

  if (loading) return <AuthLoadingScreen />

  if (!user) return <Navigate to="/login" state={{ from: location }} replace />

  return children
}

function AuthLoadingScreen() {
  return (
    <div className="flex items-center justify-center h-full min-h-[200px]">
      <div className="flex flex-col items-center gap-3">
        <div className="w-8 h-8 rounded-full border-2 border-cyber-cyan border-t-transparent animate-spin" />
        <span className="text-cyber-muted text-sm">Vérification...</span>
      </div>
    </div>
  )
}

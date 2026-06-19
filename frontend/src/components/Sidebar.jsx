import { useEffect, useState } from 'react'
import { NavLink, useNavigate } from 'react-router-dom'
import { LayoutDashboard, Map, Play, TrendingUp, Users, UserCircle, ShieldCheck, Eye, X, LogIn, LogOut } from 'lucide-react'
import { useAuth } from '../contexts/AuthContext'
import ThemeToggle from './ThemeToggle'

const ROLE_COLORS = { VIEWER: 'badge-cyan', EDITOR: 'badge-amber', ADMIN: 'badge-purple' }
const topRole = roles => ['ADMIN','EDITOR','VIEWER'].find(r => roles?.includes(r))

const activeClass = ({ isActive }) =>
  `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm transition-all duration-200 group ${
    isActive
      ? 'text-cyber-cyan border shadow-glow-cyan'
      : 'text-cyber-muted hover:text-cyber-text hover:bg-cyber-border/50'
  }`

const activeStyle = (isActive) => ({
  background: isActive ? 'var(--cyan-soft)' : undefined,
  borderColor: isActive ? 'var(--cyan-border)' : undefined,
})

export default function Sidebar({ isOpen = false, onClose }) {
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const [hasActiveTown, setHasActiveTown] = useState(false)

  useEffect(() => {
    async function check() {
      try {
        const res = await fetch('/api/towns/active', { credentials: 'include' })
        if (res.ok) {
          const json = await res.json()
          setHasActiveTown(json.data != null)
        }
      } catch { setHasActiveTown(false) }
    }
    check()
  }, [])

  const handleLogout = async () => {
    await logout()
    navigate('/login')
  }

  const nav = [
    { to: '/',               icon: LayoutDashboard, label: 'Dashboard', end: true },
    { to: '/towns',          icon: Map,             label: 'Villes' },
    ...(hasActiveTown ? [{ to: '/town/active', icon: Play, label: 'Ville en cours' }] : []),
    { to: '/performance',    icon: TrendingUp,      label: 'Performance' },
    { to: '/players',        icon: Users,           label: 'Joueurs' },
  ]

  return (
    <aside className={[
      'flex-shrink-0 w-56 flex flex-col',
      'bg-cyber-surface border-r border-cyber-border',
      'fixed inset-y-0 left-0 z-30 transition-transform duration-300',
      isOpen ? 'translate-x-0' : '-translate-x-full',
      'md:relative md:translate-x-0 md:z-auto',
    ].join(' ')}>
      {/* Logo */}
      <div className="p-5 border-b border-cyber-border flex items-center justify-between">
        <div className="flex items-center gap-2.5">
          <div className="w-8 h-8 rounded-lg flex items-center justify-center shadow-glow-cyan"
            style={{ background: 'var(--cyan-soft)', border: '1px solid var(--cyan-border)' }}>
            <Eye size={16} className="text-cyber-cyan" />
          </div>
          <div>
            <div className="text-sm font-bold text-cyber-text tracking-wide">BAM</div>
            <div className="text-[10px] text-cyber-muted tracking-widest uppercase">Watchtower</div>
          </div>
        </div>
        <button
          onClick={onClose}
          className="md:hidden p-1.5 rounded-lg text-cyber-muted hover:text-cyber-text hover:bg-cyber-border/50 transition-colors"
          aria-label="Fermer le menu"
        >
          <X size={16} />
        </button>
      </div>

      {/* Nav */}
      <nav className="flex-1 p-3 space-y-1 overflow-y-auto">
        {nav.map(({ to, icon: Icon, label, end }) => (
          <NavLink key={to} to={to} end={end} className={activeClass} style={({ isActive }) => activeStyle(isActive)}>
            {({ isActive }) => (
              <>
                <Icon size={16} className={isActive ? 'text-cyber-cyan' : 'group-hover:text-cyber-text'} />
                <span className="font-medium">{label}</span>
                {isActive && <div className="ml-auto w-1.5 h-1.5 rounded-full bg-cyber-cyan animate-pulse" />}
              </>
            )}
          </NavLink>
        ))}

        {/* Admin link */}
        {user?.roles?.includes('ADMIN') && (
          <NavLink
            to="/admin/users"
            className={({ isActive }) =>
              `flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm transition-all duration-200 group ${
                isActive
                  ? 'text-purple-400 border'
                  : 'text-cyber-muted hover:text-cyber-text hover:bg-cyber-border/50'
              }`
            }
            style={({ isActive }) => ({
              background: isActive ? 'var(--purple-soft)' : undefined,
              borderColor: isActive ? 'var(--purple-border)' : undefined,
            })}
          >
            {({ isActive }) => (
              <>
                <ShieldCheck size={16} className={isActive ? 'text-purple-400' : 'group-hover:text-cyber-text'} />
                <span className="font-medium">Utilisateurs</span>
                {isActive && <div className="ml-auto w-1.5 h-1.5 rounded-full bg-purple-400 animate-pulse" />}
              </>
            )}
          </NavLink>
        )}
      </nav>

      {/* Footer */}
      <div className="p-4 border-t border-cyber-border flex-shrink-0 space-y-3">
        <ThemeToggle />

        {user ? (
          <div className="space-y-2">
            <NavLink
              to="/account"
              className="flex items-center gap-2.5 group rounded-lg px-1 py-1 hover:bg-cyber-border/30 transition-colors"
            >
              <div className="w-7 h-7 rounded-full flex items-center justify-center flex-shrink-0"
                style={{ background: 'var(--purple-soft)', border: '1px solid var(--purple-border)' }}>
                <span className="text-xs font-bold" style={{ color: 'var(--purple)' }}>
                  {(user.displayName ?? user.email ?? '?')[0].toUpperCase()}
                </span>
              </div>
              <div className="min-w-0 flex-1">
                <div className="text-xs font-medium text-cyber-text truncate group-hover:text-cyber-cyan transition-colors">
                  {user.displayName ?? user.email}
                </div>
                {topRole(user.roles) && (
                  <span className={`badge text-[10px] px-1.5 py-0 ${ROLE_COLORS[topRole(user.roles)] ?? 'badge-cyan'}`}>
                    {topRole(user.roles)}
                  </span>
                )}
              </div>
              <UserCircle size={14} className="text-cyber-muted group-hover:text-cyber-text flex-shrink-0" />
            </NavLink>

            <button
              onClick={handleLogout}
              className="w-full flex items-center gap-2 px-2 py-1.5 rounded-lg text-xs text-cyber-muted hover:text-red-400 hover:bg-red-500/10 transition-colors"
            >
              <LogOut size={13} />
              Déconnexion
            </button>
          </div>
        ) : (
          <NavLink
            to="/login"
            className="flex items-center gap-2 px-3 py-2 rounded-lg text-sm text-cyber-muted hover:text-cyber-cyan hover:bg-cyan-500/10 border border-cyber-border hover:border-cyan-500/30 transition-all duration-200"
          >
            <LogIn size={15} />
            <span className="font-medium">Se connecter</span>
          </NavLink>
        )}
      </div>
    </aside>
  )
}

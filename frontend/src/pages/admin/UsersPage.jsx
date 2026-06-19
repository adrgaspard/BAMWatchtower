import { useEffect, useState } from 'react'
import { Users, ChevronDown, Check, AlertCircle } from 'lucide-react'

const ROLES    = ['VIEWER', 'EDITOR', 'ADMIN']
const ROLE_COLORS = { VIEWER: 'badge-cyan', EDITOR: 'badge-amber', ADMIN: 'badge-purple' }

export default function AdminUsersPage() {
  const [users, setUsers]   = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError]   = useState(null)

  const fetchUsers = async () => {
    setLoading(true)
    try {
      const res = await fetch('/api/admin/users', { credentials: 'include' })
      if (!res.ok) throw new Error(`HTTP ${res.status}`)
      setUsers(await res.json())
    } catch (e) {
      setError(e.message)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { fetchUsers() }, [])

  if (loading) return (
    <div className="page-content flex items-center justify-center min-h-[40vh]">
      <div className="w-8 h-8 rounded-full border-2 border-cyber-cyan border-t-transparent animate-spin" />
    </div>
  )

  if (error) return (
    <div className="page-content">
      <div className="flex items-center gap-2 text-red-400">
        <AlertCircle size={16} />
        <span className="text-sm">Erreur : {error}</span>
      </div>
    </div>
  )

  return (
    <div className="page-content">
      <div className="page-header">
        <div>
          <h1 className="page-title">Gestion des utilisateurs</h1>
          <p className="page-subtitle">{users.length} compte{users.length !== 1 ? 's' : ''}</p>
        </div>
        <div className="flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-purple-500/10 border border-purple-500/20">
          <Users size={13} className="text-purple-400" />
          <span className="text-xs text-purple-400 font-medium">Admin uniquement</span>
        </div>
      </div>

      <div className="table-scroll">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-cyber-border bg-cyber-surface/50">
              <th className="px-4 py-3 text-left label">Utilisateur</th>
              <th className="px-4 py-3 text-left label">Inscription</th>
              <th className="px-4 py-3 text-left label">Rôles</th>
            </tr>
          </thead>
          <tbody>
            {users.map(u => (
              <UserRow key={u.id} user={u} onUpdated={fetchUsers} />
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}

function UserRow({ user, onUpdated }) {
  const [saving, setSaving]   = useState(false)
  const [message, setMessage] = useState(null)

  const toggleRole = async (role) => {
    const current  = user.roles ?? []
    const hasRole  = current.includes(role)
    const newRoles = hasRole
      ? current.filter(r => r !== role)
      : [...current, role]

    if (newRoles.length === 0) {
      setMessage({ ok: false, text: 'Au moins un rôle requis.' })
      return
    }

    setSaving(true)
    setMessage(null)
    try {
      const res = await fetch(`/api/admin/users/${user.id}/roles`, {
        method: 'PUT',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ roles: newRoles }),
      })
      const msg = res.ok
        ? { ok: true,  text: 'Mis à jour.' }
        : { ok: false, text: (await res.json())?.error ?? 'Erreur.' }
      setMessage(msg)
      if (res.ok) await onUpdated()
    } catch {
      setMessage({ ok: false, text: 'Erreur réseau.' })
    } finally {
      setSaving(false)
      setTimeout(() => setMessage(null), 3000)
    }
  }

  return (
    <tr className="border-b border-cyber-border/50 last:border-0 hover:bg-cyber-surface/40 transition-colors">
      <td className="px-4 py-3">
        <div className="font-medium text-cyber-text">{user.displayName}</div>
        <div className="text-xs text-cyber-muted font-mono">{user.email}</div>
      </td>
      <td className="px-4 py-3 text-xs text-cyber-muted font-mono">
        {new Date(user.createdAt).toLocaleDateString('fr-FR')}
      </td>
      <td className="px-4 py-3">
        <div className="flex items-center gap-2 flex-wrap">
          {ROLES.map(role => {
            const active = user.roles?.includes(role)
            return (
              <button
                key={role}
                onClick={() => toggleRole(role)}
                disabled={saving}
                title={active ? `Retirer ${role}` : `Ajouter ${role}`}
                className={[
                  'badge transition-all duration-200',
                  active ? ROLE_COLORS[role] : 'badge text-cyber-muted border border-cyber-border opacity-50',
                  saving ? 'cursor-wait' : 'cursor-pointer hover:opacity-100',
                ].join(' ')}
              >
                {active && <Check size={10} />}
                {role}
              </button>
            )
          })}
          {message && (
            <span className={`text-xs ${message.ok ? 'text-emerald-400' : 'text-red-400'}`}>
              {message.text}
            </span>
          )}
        </div>
      </td>
    </tr>
  )
}

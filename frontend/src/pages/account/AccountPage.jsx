import { useState } from 'react'
import { User, Key, CheckCircle, AlertCircle } from 'lucide-react'
import { useAuth } from '../../contexts/AuthContext'

export default function AccountPage() {
  const { user, refreshUser } = useAuth()

  return (
    <div className="page-content">
      <div className="page-header">
        <div>
          <h1 className="page-title">Mon compte</h1>
          <p className="page-subtitle">{user?.email}</p>
        </div>
        <div className="flex gap-2 flex-wrap">
          {user?.roles?.map(r => <span key={r} className={roleBadge(r)}>{r}</span>)}
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <ProfileForm user={user} onUpdated={refreshUser} />
        <ChangePasswordForm />
      </div>
    </div>
  )
}

function ProfileForm({ user, onUpdated }) {
  const [displayName, setDisplayName] = useState(user?.displayName ?? '')
  const [status, setStatus]           = useState(null) // 'success' | 'error'
  const [loading, setLoading]         = useState(false)

  const handleSubmit = async e => {
    e.preventDefault()
    setStatus(null)
    setLoading(true)
    try {
      const res = await fetch('/api/account/profile', {
        method: 'PUT',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ displayName }),
      })
      setStatus(res.ok ? 'success' : 'error')
      if (res.ok) await onUpdated()
    } catch {
      setStatus('error')
    } finally {
      setLoading(false)
    }
  }

  return (
    <section className="card space-y-5">
      <div className="flex items-center gap-2.5 mb-1">
        <User size={16} className="text-cyber-cyan" />
        <h2 className="section-title">Profil</h2>
      </div>
      <div className="divider" />

      <form onSubmit={handleSubmit} className="space-y-4">
        <div className="space-y-1.5">
          <label className="label block">Nom affiché</label>
          <input
            type="text"
            value={displayName}
            onChange={e => setDisplayName(e.target.value)}
            required
            className="cyber-input"
          />
        </div>
        <div className="space-y-1.5">
          <label className="label block">Email</label>
          <input type="email" value={user?.email ?? ''} disabled className="cyber-input opacity-50 cursor-not-allowed" />
          <p className="text-xs text-cyber-muted">L'email ne peut pas être modifié pour le moment.</p>
        </div>

        <StatusMessage status={status} successText="Profil mis à jour." errorText="Erreur lors de la mise à jour." />

        <button type="submit" disabled={loading} className="btn-primary flex items-center gap-2">
          {loading && <span className="w-3.5 h-3.5 border-2 border-current border-t-transparent rounded-full animate-spin" />}
          Enregistrer
        </button>
      </form>
    </section>
  )
}

function ChangePasswordForm() {
  const [form, setForm]       = useState({ currentPassword: '', newPassword: '', confirm: '' })
  const [status, setStatus]   = useState(null)
  const [errors, setErrors]   = useState({})
  const [loading, setLoading] = useState(false)

  const set = k => e => setForm(f => ({ ...f, [k]: e.target.value }))

  const handleSubmit = async e => {
    e.preventDefault()
    setStatus(null)
    setErrors({})
    if (form.newPassword !== form.confirm) {
      setErrors({ confirm: 'Les mots de passe ne correspondent pas.' })
      return
    }
    setLoading(true)
    try {
      const res = await fetch('/api/account/change-password', {
        method: 'POST',
        credentials: 'include',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ currentPassword: form.currentPassword, newPassword: form.newPassword }),
      })
      if (res.ok) {
        setStatus('success')
        setForm({ currentPassword: '', newPassword: '', confirm: '' })
      } else {
        const data = await res.json()
        setStatus('error')
        if (data?.errors) setErrors(data.errors)
      }
    } catch {
      setStatus('error')
    } finally {
      setLoading(false)
    }
  }

  return (
    <section className="card space-y-5">
      <div className="flex items-center gap-2.5 mb-1">
        <Key size={16} className="text-cyber-purple" />
        <h2 className="section-title">Changer le mot de passe</h2>
      </div>
      <div className="divider" />

      <form onSubmit={handleSubmit} className="space-y-4">
        {(['currentPassword', 'newPassword', 'confirm']).map((k, i) => (
          <div key={k} className="space-y-1.5">
            <label className="label block">
              {k === 'currentPassword' ? 'Mot de passe actuel' : k === 'newPassword' ? 'Nouveau mot de passe' : 'Confirmer'}
            </label>
            <input
              type="password"
              value={form[k]}
              onChange={set(k)}
              required
              autoComplete={i === 0 ? 'current-password' : 'new-password'}
              className="cyber-input"
            />
            {errors[k] && <p className="text-xs text-red-400">{Array.isArray(errors[k]) ? errors[k][0] : errors[k]}</p>}
          </div>
        ))}

        <StatusMessage status={status} successText="Mot de passe modifié." errorText="Erreur. Vérifiez votre mot de passe actuel." />

        <button type="submit" disabled={loading} className="btn-primary flex items-center gap-2">
          {loading && <span className="w-3.5 h-3.5 border-2 border-current border-t-transparent rounded-full animate-spin" />}
          Modifier
        </button>
      </form>
    </section>
  )
}

function StatusMessage({ status, successText, errorText }) {
  if (!status) return null
  const isOk = status === 'success'
  return (
    <div className={`flex items-center gap-2 text-sm px-3 py-2 rounded-lg ${isOk ? 'bg-emerald-500/10 border border-emerald-500/20 text-emerald-400' : 'bg-red-500/10 border border-red-500/20 text-red-400'}`}>
      {isOk ? <CheckCircle size={14} /> : <AlertCircle size={14} />}
      {isOk ? successText : errorText}
    </div>
  )
}

const ROLE_COLORS = { VIEWER: 'badge-cyan', EDITOR: 'badge-amber', ADMIN: 'badge-purple' }
const roleBadge = r => `badge ${ROLE_COLORS[r] ?? 'badge-cyan'}`

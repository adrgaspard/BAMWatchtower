import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { Eye, EyeOff, UserPlus } from 'lucide-react'
import { useAuth } from '../../contexts/AuthContext'

export default function RegisterPage() {
  const { register } = useAuth()
  const navigate     = useNavigate()

  const [form, setForm]       = useState({ email: '', displayName: '', password: '', confirm: '' })
  const [showPwd, setShowPwd] = useState(false)
  const [errors, setErrors]   = useState({})
  const [loading, setLoading] = useState(false)

  const set = k => e => setForm(f => ({ ...f, [k]: e.target.value }))

  const validate = () => {
    const e = {}
    if (!form.displayName.trim())           e.displayName = 'Le nom est requis.'
    if (form.password.length < 8)           e.password    = 'Minimum 8 caractères.'
    if (!/[A-Z]/.test(form.password))       e.password    = (e.password ?? '') + ' Au moins une majuscule.'
    if (!/[0-9]/.test(form.password))       e.password    = (e.password ?? '') + ' Au moins un chiffre.'
    if (form.password !== form.confirm)     e.confirm     = 'Les mots de passe ne correspondent pas.'
    return e
  }

  const handleSubmit = async e => {
    e.preventDefault()
    const validationErrors = validate()
    if (Object.keys(validationErrors).length) { setErrors(validationErrors); return }

    setErrors({})
    setLoading(true)
    try {
      await register({ email: form.email, password: form.password, displayName: form.displayName })
      navigate('/', { replace: true })
    } catch (err) {
      // Map server-side Identity errors
      const serverErrors = err.data?.errors ?? {}
      setErrors({ _global: err.message, ...serverErrors })
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="min-h-screen flex items-center justify-center p-4">
      <div className="w-full max-w-sm space-y-6">

        <div className="text-center space-y-1">
          <h1 className="text-2xl font-bold text-cyber-text tracking-tight">Créer un compte</h1>
          <p className="text-cyber-muted text-sm">Rejoignez la BAM Watchtower</p>
        </div>

        <form onSubmit={handleSubmit} className="card space-y-5">

          {errors._global && (
            <div className="px-3 py-2.5 rounded-lg bg-red-500/10 border border-red-500/20 text-red-400 text-sm">
              {errors._global}
            </div>
          )}

          <div className="space-y-1.5">
            <label className="label block">Nom affiché</label>
            <input
              type="text"
              value={form.displayName}
              onChange={set('displayName')}
              required
              className="cyber-input"
              placeholder="Votre pseudo"
            />
            {errors.displayName && <p className="text-xs text-red-400">{errors.displayName}</p>}
          </div>

          <div className="space-y-1.5">
            <label className="label block">Email</label>
            <input
              type="email"
              value={form.email}
              onChange={set('email')}
              required
              autoComplete="email"
              className="cyber-input"
              placeholder="vous@exemple.com"
            />
          </div>

          <div className="space-y-1.5">
            <label className="label block">Mot de passe</label>
            <div className="relative">
              <input
                type={showPwd ? 'text' : 'password'}
                value={form.password}
                onChange={set('password')}
                required
                autoComplete="new-password"
                className="cyber-input pr-10"
                placeholder="Min. 8 car., 1 majuscule, 1 chiffre"
              />
              <button
                type="button"
                onClick={() => setShowPwd(v => !v)}
                className="absolute right-3 top-1/2 -translate-y-1/2 text-cyber-muted hover:text-cyber-text transition-colors"
                tabIndex={-1}
              >
                {showPwd ? <EyeOff size={15} /> : <Eye size={15} />}
              </button>
            </div>
            {errors.password && <p className="text-xs text-red-400">{errors.password}</p>}
          </div>

          <div className="space-y-1.5">
            <label className="label block">Confirmer le mot de passe</label>
            <input
              type={showPwd ? 'text' : 'password'}
              value={form.confirm}
              onChange={set('confirm')}
              required
              autoComplete="new-password"
              className="cyber-input"
              placeholder="••••••••"
            />
            {errors.confirm && <p className="text-xs text-red-400">{errors.confirm}</p>}
          </div>

          <button type="submit" disabled={loading} className="btn-primary w-full justify-center flex items-center gap-2">
            {loading
              ? <span className="w-4 h-4 border-2 border-current border-t-transparent rounded-full animate-spin" />
              : <UserPlus size={15} />}
            {loading ? 'Création…' : 'Créer mon compte'}
          </button>
        </form>

        <p className="text-center text-sm text-cyber-muted">
          Déjà un compte ?{' '}
          <Link to="/login" className="text-cyber-cyan hover:underline">Se connecter</Link>
        </p>
      </div>
    </div>
  )
}

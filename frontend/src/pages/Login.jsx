import { useState } from 'react'

export default function Login() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [message, setMessage] = useState(null)

  const handleSubmit = async (e) => {
    e.preventDefault()
    setMessage(null)
    try {
      const res = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'include',
        body: JSON.stringify({ email, password }),
      })
      if (res.ok) {
        setMessage({ type: 'success', text: 'Connecté avec succès !' })
      } else {
        setMessage({ type: 'error', text: 'Identifiants invalides.' })
      }
    } catch {
      setMessage({ type: 'error', text: 'Erreur réseau.' })
    }
  }

  return (
    <div style={{ maxWidth: 400 }}>
      <h1>Connexion</h1>
      <form onSubmit={handleSubmit}>
        <div style={{ marginBottom: '0.5rem' }}>
          <label>Email<br />
            <input type="email" value={email} onChange={e => setEmail(e.target.value)} required style={{ width: '100%' }} />
          </label>
        </div>
        <div style={{ marginBottom: '0.5rem' }}>
          <label>Mot de passe<br />
            <input type="password" value={password} onChange={e => setPassword(e.target.value)} required style={{ width: '100%' }} />
          </label>
        </div>
        <button type="submit">Se connecter</button>
      </form>
      {message && (
        <p style={{ color: message.type === 'success' ? 'green' : 'red' }}>{message.text}</p>
      )}
    </div>
  )
}

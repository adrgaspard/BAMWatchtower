import { useState, useEffect } from 'react'
import { Navigate } from 'react-router-dom'
import LoadingSpinner from '../../components/LoadingSpinner'

export default function ActiveTown() {
  const [town, setTown] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    async function load() {
      try {
        const res = await fetch('/api/towns/active', { credentials: 'include' })
        if (!res.ok) throw new Error('error')
        const json = await res.json()
        setTown(json.data)
      } catch { setTown(null) }
      finally { setLoading(false) }
    }
    load()
  }, [])

  if (loading) return <LoadingSpinner text="Recherche de la ville active..." />
  if (!town) return <Navigate to="/" replace />

  return <Navigate to={`/towns/${town.myHordesTownId}`} replace />
}

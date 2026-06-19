import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { ChevronRight } from 'lucide-react'
import DataTable from '../components/DataTable'
import PageHeader from '../components/PageHeader'
import LoadingSpinner from '../components/LoadingSpinner'
import ErrorAlert from '../components/ErrorAlert'

const COLUMNS = [
  {
    key: 'name', label: 'Ville',
    render: (_, row) => (
      <Link to={`/towns/${row.myHordesTownId}`} className="text-cyber-cyan hover:underline font-medium">
        {row.name}
      </Link>
    )
  },
  { key: 'season', label: 'Saison', render: (v) => <span className="badge badge-purple">S{v}</span> },
  { key: 'day', label: 'Jour', render: (v) => <span className="font-mono text-cyber-text">{v}</span> },
  { key: 'citizenCount', label: 'Citoyens', render: (v) => <span className="font-mono text-cyber-text">{v}</span> },
  { key: 'constructionCount', label: 'Chantiers', render: (v) => <span className="font-mono text-cyber-text">{v}</span> },
  { key: 'mapBuildingCount', label: 'Batiments', render: (v) => <span className="font-mono text-cyber-text">{v}</span> },
  {
    key: 'myHordesTownId', label: '',
    render: (v) => (
      <Link to={`/towns/${v}`} className="text-cyber-muted hover:text-cyber-cyan transition-colors">
        <ChevronRight size={16} />
      </Link>
    )
  },
]

export default function TownsList() {
  const [towns, setTowns] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      try {
        const res = await fetch('/api/towns', { credentials: 'include' })
        if (!res.ok) throw new Error(`HTTP ${res.status}`)
        const json = await res.json()
        setTowns(json.data)
      } catch (e) {
        setError(e.message)
      } finally {
        setLoading(false)
      }
    }
    load()
  }, [])

  if (loading) return <LoadingSpinner />
  if (error || !towns) return <ErrorAlert message={error || 'Aucune ville'} />

  return (
    <div className="page-content">
      <PageHeader title="Villes" subtitle={`${towns.length} villes suivies`} />
      <DataTable columns={COLUMNS} rows={towns} />
    </div>
  )
}

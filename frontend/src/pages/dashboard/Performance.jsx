import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'
import { Trophy, Eye, Map } from 'lucide-react'
import PageHeader from '../../components/PageHeader'
import SectionHeader from '../../components/SectionHeader'
import LoadingSpinner from '../../components/LoadingSpinner'
import ErrorAlert from '../../components/ErrorAlert'
import DataTable from '../../components/DataTable'
import WonderCard from '../../components/WonderCard'

const TOWN_COLUMNS = [
  { key: 'name', label: 'Ville', render: (_, row) => <Link to={`/towns/${row.myHordesTownId}`} className="text-cyber-cyan hover:underline font-medium">{row.name}</Link> },
  { key: 'season', label: 'Saison', render: (v) => <span className="badge badge-purple">S{v}</span> },
  { key: 'day', label: 'Jour', render: (v) => <span className="font-mono text-cyber-text">{v}</span> },
  { key: 'constructionsBuilt', label: 'Chantiers', render: (v) => <span className="font-mono text-cyber-text">{v}</span> },
  { key: 'wondersBuilt', label: 'Merveilles', render: (v) => v > 0 ? <span className="badge badge-amber">{v}</span> : <span className="text-cyber-muted">—</span> },
  { key: 'explorationPercent', label: 'Exploration', render: (v) => {
    const pct = Math.round(v)
    return <div className="flex items-center gap-2"><div className="progress-bar w-14"><div className="progress-fill" style={{ width: `${pct}%`, background: v >= 100 ? '#10b981' : '#00d4ff' }} /></div><span className={`font-mono text-xs ${v >= 100 ? 'text-emerald-400' : 'text-cyber-muted'}`}>{pct}%</span></div>
  }},
]

export default function Performance() {
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      try {
        const res = await fetch('/api/towns/performance', { credentials: 'include' })
        if (!res.ok) throw new Error(`HTTP ${res.status}`)
        const j = await res.json()
        setData(j.data)
      } catch (e) { setError(e.message) }
      finally { setLoading(false) }
    }
    load()
  }, [])

  if (loading) return <LoadingSpinner />
  if (error || !data) return <ErrorAlert message={error || 'Erreur'} />

  return (
    <div className="page-content">
      <PageHeader title="Performance" subtitle="Efficacité sur les merveilles et l'exploration" />

      <div className="dual-grid">
        <div className="space-y-4">
          <SectionHeader icon={Trophy} iconColor="text-cyber-amber" title="Merveilles" />
          <div className="grid grid-cols-1 gap-3">
            {data.wonders.map(w => <WonderCard key={w.name} {...w} maxTowns={data.townPerformance.length} />)}
          </div>
        </div>

        <div className="space-y-4">
          <SectionHeader icon={Eye} iconColor="text-cyber-green" title="Exploration par saison" />
          <div className="card space-y-3">
            {data.explorationBySeason.map(s => (
              <div key={s.season} className="space-y-1.5">
                <div className="flex justify-between text-xs">
                  <span className="text-cyber-text flex items-center gap-2">
                    <span className="badge badge-purple text-[10px]">S{s.season}</span>
                    {s.townCount} villes
                  </span>
                  <span className="text-cyber-muted font-mono">
                    {Math.round(s.avgExploration)}% avg
                    {s.fullExplorationCount > 0 && ` · ${s.fullExplorationCount} à 100%`}
                  </span>
                </div>
                <div className="progress-bar">
                  <div className="progress-fill" style={{ width: `${Math.round(s.avgExploration)}%`, background: s.avgExploration >= 100 ? '#10b981' : '#00d4ff' }} />
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>

      <div className="space-y-4">
        <SectionHeader icon={Map} iconColor="text-cyber-cyan" title="Détail par ville" label={`${data.townPerformance.length} villes`} />
        <DataTable columns={TOWN_COLUMNS} rows={data.townPerformance} />
      </div>
    </div>
  )
}

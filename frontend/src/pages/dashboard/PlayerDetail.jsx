import { useState, useEffect } from 'react'
import { useParams, Link } from 'react-router-dom'
import { ArrowLeft, Users, Map, Skull, Briefcase } from 'lucide-react'
import PageHeader from '../../components/PageHeader'
import SectionHeader from '../../components/SectionHeader'
import LoadingSpinner from '../../components/LoadingSpinner'
import ErrorAlert from '../../components/ErrorAlert'
import StatCard from '../../components/StatCard'
import DataTable from '../../components/DataTable'
import BarChart from '../../components/BarChart'

const TOWN_COLUMNS = [
  { key: 'townName', label: 'Ville', render: (v, row) => <Link to={`/towns/${row.townId}`} className="text-cyber-cyan hover:underline font-medium">{v}</Link> },
  { key: 'season', label: 'Saison', render: (v) => <span className="badge badge-purple">S{v}</span> },
  { key: 'day', label: 'Jour', render: (v) => <span className="font-mono text-cyber-text">{v}</span> },
  { key: 'job', label: 'Metier', render: (v) => <span className="badge badge-cyan">{v}</span> },
  { key: 'deathDay', label: 'Mort J.', render: (v) => v ? <span className="font-mono text-cyber-text">J{v}</span> : <span className="text-emerald-400 text-xs">En vie</span> },
  { key: 'deathType', label: 'Cause', render: (v) => v ? <span className="text-cyber-red text-xs">{v}</span> : <span className="text-cyber-muted">-</span> },
]

const DEATH_COLORS = (pct) => pct > 70 ? '#ef4444' : pct > 35 ? '#f59e0b' : '#64748b'

export default function PlayerDetail() {
  const { id } = useParams()
  const [player, setPlayer] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      try {
        const res = await fetch(`/api/players/${id}`, { credentials: 'include' })
        if (!res.ok) throw new Error(`HTTP ${res.status}`)
        const json = await res.json()
        setPlayer(json.data)
      } catch (e) { setError(e.message) }
      finally { setLoading(false) }
    }
    load()
  }, [id])

  if (loading) return <LoadingSpinner />
  if (error || !player) return <ErrorAlert message={error || 'Joueur introuvable'} />

  return (
    <div className="page-content">
      <Link to="/players" className="inline-flex items-center gap-1.5 text-sm text-cyber-muted hover:text-cyber-cyan transition-colors mb-2">
        <ArrowLeft size={14} />
        Retour aux joueurs
      </Link>

      <PageHeader title={player.pseudo} subtitle={`${player.townCount} villes sur les saisons ${player.seasonNumbers.join(', ')}`} />

      <div className="kpi-grid">
        <StatCard label="Villes jouees" value={player.townCount} accent="purple" icon={Map} />
        <StatCard label="Saisons" value={player.seasonNumbers.length} accent="cyan" icon={Users} />
      </div>

      <div className="dual-grid">
        <div className="space-y-4">
          <SectionHeader icon={Briefcase} iconColor="text-cyber-cyan" title="Metiers joues" />
          <div className="card">
            <BarChart items={player.jobsPlayed.map(j => ({ key: j.job, value: j.count }))} />
          </div>
        </div>

        <div className="space-y-4">
          <SectionHeader icon={Skull} iconColor="text-cyber-red" title="Causes de deces" />
          <div className="card">
            <BarChart items={player.deaths.map(d => ({ key: d.deathType, value: d.count }))} colorScale={DEATH_COLORS} />
          </div>
        </div>
      </div>

      <div className="space-y-4">
        <SectionHeader title="Historique des villes" label={`${player.towns.length} villes`} />
        <DataTable columns={TOWN_COLUMNS} rows={player.towns} />
      </div>
    </div>
  )
}

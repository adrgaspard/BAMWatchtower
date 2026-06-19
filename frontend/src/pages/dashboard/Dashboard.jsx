import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'
import { Map, Users, Trophy, Eye, Skull, Briefcase, Play } from 'lucide-react'
import StatCard from '../../components/StatCard'
import PageHeader from '../../components/PageHeader'
import SectionHeader from '../../components/SectionHeader'
import LoadingSpinner from '../../components/LoadingSpinner'
import ErrorAlert from '../../components/ErrorAlert'
import WonderCard from '../../components/WonderCard'
import BarChart from '../../components/BarChart'

const DEATH_COLORS = (pct) => pct > 70 ? '#ef4444' : pct > 35 ? '#f59e0b' : '#64748b'
const JOB_COLORS = (pct) => pct > 60 ? '#00d4ff' : pct > 20 ? '#7c3aed' : '#64748b'

export default function Dashboard() {
  const [stats, setStats] = useState(null)
  const [active, setActive] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      try {
        const [statsRes, activeRes] = await Promise.all([
          fetch('/api/towns/stats', { credentials: 'include' }),
          fetch('/api/towns/active', { credentials: 'include' }),
        ])
        if (!statsRes.ok) throw new Error(`HTTP ${statsRes.status}`)
        const j = await statsRes.json()
        setStats(j.data)
        if (activeRes.ok) { const a = await activeRes.json(); setActive(a.data) }
      } catch (e) { setError(e.message) }
      finally { setLoading(false) }
    }
    load()
  }, [])

  if (loading) return <LoadingSpinner />
  if (error || !stats) return <ErrorAlert message={error || 'Erreur'} />

  const totalWonders = stats.wonders.reduce((sum, w) => sum + w.townsBuilt, 0)

  return (
    <div className="page-content">
      <PageHeader title="Dashboard" subtitle={`Saisons 18 & 19 — ${stats.totalTowns} villes analysées`} />

      {active && (
        <Link to={`/towns/${active.myHordesTownId}`}
          className="card-glow-amber flex items-center justify-between hover:brightness-110 transition-all">
          <div className="flex items-center gap-3">
            <Play size={18} className="text-cyber-amber" />
            <div>
              <div className="text-sm font-medium text-cyber-text">Ville en cours</div>
              <div className="text-xs text-cyber-muted">
                {active.name} — S{active.season} J{active.day}
                {' · '}{active.citizenCount} citoyens
                {active.wonderCount > 0 && ` · ${active.wonderCount} merveilles`}
              </div>
            </div>
          </div>
          <span className="badge badge-amber">Active</span>
        </Link>
      )}

      <div className="kpi-grid">
        <StatCard label="Villes" value={stats.totalTowns} accent="cyan" icon={Map} />
        <StatCard label="Joueurs" value={stats.totalPlayers} accent="purple" icon={Users} />
        <StatCard label="Merveilles" value={totalWonders} accent="amber" icon={Trophy} />
        <StatCard label="Exploration" value={stats.averageExploration != null ? Math.round(stats.averageExploration) : '—'}
          unit="%" accent="green" icon={Eye} trend={stats.averageExploration > 85 ? 'up' : 'down'} />
      </div>

      <div className="content-grid">
        <div className="lg:col-span-2 space-y-4">
          <SectionHeader icon={Trophy} iconColor="text-cyber-amber" title="Merveilles" label="Aperçu" />
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
            {stats.wonders.map(w => <WonderCard key={w.id} {...w} maxTowns={stats.totalTowns} />)}
          </div>
        </div>

        <div className="space-y-4">
          <SectionHeader icon={Skull} iconColor="text-cyber-red" title="Causes de décès" label="Top 10" />
          <div className="card">
            <BarChart items={stats.deathDistribution} colorScale={DEATH_COLORS} />
          </div>
          <SectionHeader icon={Briefcase} iconColor="text-cyber-cyan" title="Métiers joués" />
          <div className="card">
            <BarChart items={stats.jobDistribution} colorScale={JOB_COLORS} />
          </div>
        </div>
      </div>
    </div>
  )
}

import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'
import { Users, Briefcase } from 'lucide-react'
import PageHeader from '../../components/PageHeader'
import SectionHeader from '../../components/SectionHeader'
import LoadingSpinner from '../../components/LoadingSpinner'
import ErrorAlert from '../../components/ErrorAlert'
import BarChart from '../../components/BarChart'

const JOB_COLORS = (pct) => pct > 60 ? '#00d4ff' : pct > 25 ? '#7c3aed' : '#64748b'

export default function Players() {
  const [data, setData] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      try {
        const res = await fetch('/api/players/stats', { credentials: 'include' })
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
      <PageHeader title="Joueurs" subtitle={`${data.totalPlayers} joueurs uniques sur ${data.activeAcrossSeasons} saisons`} />

      <div className="content-grid">
        <div className="lg:col-span-2 space-y-4">
          <SectionHeader icon={Users} iconColor="text-cyber-purple" title="Top présence" label="Villes jouées" />
          <div className="card space-y-1.5 max-h-96 overflow-y-auto">
            {data.topByPresence.slice(0, 25).map((p, i) => (
              <Link to={`/players/${p.playerId}`} key={p.playerId}
                className="flex items-center justify-between py-1.5 px-1 rounded-lg hover:bg-cyber-surface/40 transition-colors">
                <div className="flex items-center gap-2.5 min-w-0">
                  <span className={`font-mono text-xs w-5 flex-shrink-0 ${i < 3 ? 'text-cyber-amber' : 'text-cyber-muted'}`}>{i + 1}</span>
                  <span className="text-sm text-cyber-cyan hover:underline truncate">{p.pseudo}</span>
                  <span className="text-cyber-muted text-xs">S{p.seasons.join(', ')}</span>
                </div>
                <span className="badge badge-purple flex-shrink-0 ml-2">{p.townCount}</span>
              </Link>
            ))}
          </div>
        </div>

        <div className="space-y-4">
          <SectionHeader icon={Briefcase} iconColor="text-cyber-cyan" title="Métiers joués" />
          <div className="card">
            <BarChart items={data.jobPreferences.map(j => ({ key: j.job, value: j.count }))} colorScale={JOB_COLORS} />
          </div>
        </div>
      </div>
    </div>
  )
}

import { useState, useEffect } from 'react'
import { useParams, Link } from 'react-router-dom'
import { ArrowLeft, Map, Users, Wrench, Eye, Hammer, Building2 } from 'lucide-react'
import StatCard from '../../components/StatCard'
import DataTable from '../../components/DataTable'
import SectionHeader from '../../components/SectionHeader'
import LoadingSpinner from '../../components/LoadingSpinner'
import ErrorAlert from '../../components/ErrorAlert'

const CITIZEN_COLUMNS = [
  { key: 'pseudo', label: 'Citoyen' },
  { key: 'job', label: 'Metier', render: (v) => <span className="badge badge-purple">{v}</span> },
  { key: 'isAlive', label: '', render: (v) => v ? <span className="badge badge-green">Vivant</span> : null },
  { key: 'deathDay', label: 'Mort J.', render: (v) => v ? <span className="font-mono text-cyber-text">J{v}</span> : <span className="text-cyber-muted">-</span> },
  { key: 'deathType', label: 'Cause', render: (v) => v ? <span className="text-cyber-red text-xs">{v}</span> : <span className="text-cyber-muted">-</span> },
]

const MAP_BUILDING_COLUMNS = [
  { key: 'name', label: 'Batiment' },
  { key: 'x', label: 'X', render: (v, row) => <span className="font-mono text-cyber-muted text-xs">{v},{row.y}</span> },
  { key: 'remainingDigs', label: 'Sable', render: (v) => v > 0 ? <span className="badge badge-cyan">{v} restants</span> : <span className="text-emerald-400 text-xs">Deterre</span> },
  { key: 'minDistance', label: 'Dist.', render: (v, row) => <span className="text-cyber-muted text-xs">{v}-{row.maxDistance} km</span> },
]

export default function TownDetail() {
  const { id } = useParams()
  const [town, setTown] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    async function load() {
      try {
        const res = await fetch(`/api/towns/${id}`, { credentials: 'include' })
        if (!res.ok) throw new Error(`HTTP ${res.status}`)
        const json = await res.json()
        setTown(json.data)
      } catch (e) {
        setError(e.message)
      } finally {
        setLoading(false)
      }
    }
    load()
  }, [id])

  if (loading) return <LoadingSpinner />
  if (error || !town) return <ErrorAlert message={error || 'Ville introuvable'} />

  const constructions = (town.constructions || []).map(c => ({
    day: c.day,
    name: c.constructionDefinitionName,
    icon: c.constructionDefinitionIcon,
    isWonder: c.isWonder,
  }))

  const constructionDays = [...new Set(constructions.map(c => c.day))].sort((a, b) => a - b)
  const totalConstructions = constructions.length
  const uniqueConstructions = [...new Set(constructions.map(c => c.name))].length

  const citizens = (town.citizens || []).map(c => ({
    pseudo: c.playerPseudo || `#${c.playerId}`,
    job: c.job,
    isAlive: c.deathDay == null && c.deathType == null,
    deathDay: c.deathDay,
    deathType: c.deathType,
  }))

  const mapBuildings = (town.mapBuildings || []).map(m => ({
    name: m.definitionName || `#${m.definitionId}`,
    x: m.x, y: m.y,
    remainingDigs: m.remainingDigs,
    minDistance: m.definitionMinDistance || 0,
    maxDistance: m.definitionMaxDistance || 0,
  }))

  const constructionsByDay = {}
  constructions.forEach(c => {
    if (!constructionsByDay[c.day]) constructionsByDay[c.day] = []
    constructionsByDay[c.day].push(c)
  })

  return (
    <div className="page-content">
      <Link to="/towns" className="inline-flex items-center gap-1.5 text-sm text-cyber-muted hover:text-cyber-cyan transition-colors mb-2">
        <ArrowLeft size={14} />
        Retour aux villes
      </Link>

      <div className="page-header">
        <div>
          <h1 className="page-title">{town.name}</h1>
          <p className="page-subtitle">
            Saison {town.season} — Jour {town.day}
            {town.explorationPercent != null ? ` · Exploration ${Math.round(town.explorationPercent)}%` : ''}
          </p>
        </div>
      </div>

      <div className="kpi-grid">
        <StatCard label="Citoyens" value={citizens.length} accent="purple" icon={Users} />
        <StatCard label="Chantiers" value={`${uniqueConstructions}/${totalConstructions}`} unit="total" accent="cyan" icon={Hammer} />
        <StatCard label="Batiments" value={mapBuildings.length} accent="green" icon={Building2} />
        <StatCard label="Exploration" value={town.explorationPercent != null ? Math.round(town.explorationPercent) : '-'}
          unit="%" accent="cyan" icon={Eye} />
      </div>

      <div className="space-y-4">
        <SectionHeader icon={Wrench} iconColor="text-cyber-cyan" title="Chantiers" label={`${constructionDays.length} jours`} />
        <div className="timeline">
          {constructionDays.map(day => (
            <div key={day}>
              <div className="timeline-day">
                <span className="badge badge-cyan font-mono text-xs">J{day}</span>
                <div className="divider flex-1" />
              </div>
              <div className="timeline-badge">
                {(constructionsByDay[day] || []).map((c, i) => (
                  <span key={i} className={`badge text-xs ${c.isWonder ? 'badge-amber' : 'badge-cyan'}`}>{c.name}</span>
                ))}
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="content-grid">
        <div className="space-y-4">
          <SectionHeader icon={Map} iconColor="text-cyber-green" title="Carte — Batiments trouves" label={`${mapBuildings.length} batiments`} />
          <DataTable columns={MAP_BUILDING_COLUMNS} rows={mapBuildings} />
        </div>

        <div className="space-y-4">
          <SectionHeader icon={Users} iconColor="text-cyber-purple" title="Citoyens" label={`${citizens.length} citoyens`} />
          <div className="max-h-[32rem] overflow-y-auto">
            <DataTable columns={CITIZEN_COLUMNS} rows={citizens} />
          </div>
        </div>
      </div>
    </div>
  )
}

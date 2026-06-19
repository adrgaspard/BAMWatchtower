import StatCard from '../../components/StatCard'
import TownCard from '../../components/TownCard'
import DataTable from '../../components/DataTable'
import ActivityFeed from '../../components/ActivityFeed'
import { Map, Trophy, Target, Clock, Zap, TrendingUp } from 'lucide-react'

const STATS = [
  { label: 'Villes chassées',    value: '47',  accent: 'cyan',   icon: Map,    trend: 'up',   trendValue: '+3 ce mois' },
  { label: 'Merveilles trouvées',value: '134', accent: 'amber',  icon: Trophy, trend: 'up',   trendValue: '+12 ce mois' },
  { label: 'Taux de réussite',   value: '78',  unit: '%', accent: 'green', icon: Target, trend: 'up',   trendValue: '+2% vs S-1' },
  { label: 'Moy. jours/ville',   value: '22',  unit: 'j', accent: 'purple',icon: Clock,  trend: 'flat', trendValue: 'stable' },
]

const TOWNS = [
  {
    name: 'Ruines de Kheldar', season: 14, day: 18, status: 'Active',
    wonders: [
      { name: 'Tour de Babel',       status: 'Found',      dayFound: 12 },
      { name: 'Jardin Suspendu',     status: 'InProgress', dayFound: null },
      { name: "Phare d'Alexandrie",  status: 'Missed',     dayFound: 28 },
    ],
  },
  {
    name: 'Fort Dernière Chance', season: 14, day: 30, status: 'Completed',
    wonders: [
      { name: 'Colosse de Rhodes', status: 'Found', dayFound: 21 },
      { name: 'Sphinx',            status: 'Found', dayFound: 14 },
    ],
  },
  {
    name: 'Citadelle Oubliée', season: 13, day: 7, status: 'Active',
    wonders: [
      { name: 'Arche de Noé',   status: 'InProgress' },
      { name: 'Temple de Zeus', status: 'InProgress' },
    ],
  },
]

const TABLE_COLS = [
  { key: 'wonder', label: 'Merveille' },
  { key: 'town',   label: 'Ville' },
  { key: 'season', label: 'Saison', render: v => <span className="badge-purple badge">S{v}</span> },
  { key: 'day',    label: 'Jour trouvé', render: v => v ? `J+${v}` : '—' },
  {
    key: 'status', label: 'Statut',
    render: v => <span className={v === 'Found' ? 'badge-green badge' : 'badge-cyan badge'}>{v === 'Found' ? 'Trouvée' : 'En cours'}</span>,
  },
]
const TABLE_ROWS = [
  { wonder: 'Tour de Babel',       town: 'Ruines de Kheldar',    season: 14, day: 12,   status: 'Found' },
  { wonder: 'Colosse de Rhodes',   town: 'Fort Dernière Chance', season: 14, day: 21,   status: 'Found' },
  { wonder: 'Sphinx',              town: 'Fort Dernière Chance', season: 14, day: 14,   status: 'Found' },
  { wonder: 'Jardin Suspendu',     town: 'Ruines de Kheldar',    season: 14, day: null, status: 'InProgress' },
  { wonder: 'Arche de Noé',        town: 'Citadelle Oubliée',    season: 13, day: null, status: 'InProgress' },
]

const EVENTS = [
  { type: 'wonder_found',  time: 'Il y a 2h', message: 'Tour de Babel localisée !',      detail: 'Ruines de Kheldar · J+12 · par Gaspard' },
  { type: 'hunt_started',  time: 'Il y a 5h', message: 'Nouvelle chasse démarrée',        detail: 'Citadelle Oubliée · Saison 13' },
  { type: 'town_complete', time: 'Hier',       message: 'Fort Dernière Chance terminé',    detail: '2/2 merveilles trouvées · 30 jours' },
  { type: 'alert',         time: 'Il y a 3j',  message: "Phare d'Alexandrie ratée",        detail: 'J+30 dépassé sans localisation' },
  { type: 'default',       time: 'Il y a 5j',  message: 'Saison 14 commencée',             detail: '6 membres actifs ce mois' },
]

export default function DemoPage() {
  return (
    <div className="page-content">

      {/* Header */}
      <div className="page-header">
        <div>
          <h1 className="page-title">Dashboard</h1>
          <p className="page-subtitle">Vue d'ensemble · Saison 14</p>
        </div>
        <div className="flex items-center gap-2 flex-wrap">
          <div className="flex items-center gap-1.5 px-3 py-1.5 rounded-lg bg-emerald-500/10 border border-emerald-500/20">
            <div className="w-1.5 h-1.5 rounded-full bg-emerald-400 animate-pulse-slow" />
            <span className="text-xs text-emerald-400 font-medium">3 chasses actives</span>
          </div>
          <button className="btn-primary flex items-center gap-2">
            <Zap size={14} />
            Nouvelle ville
          </button>
        </div>
      </div>

      {/* Stats — 1 col mobile, 2 col sm, 4 col lg */}
      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        {STATS.map((s, i) => <StatCard key={i} {...s} />)}
      </div>

      {/* Main grid — 1 col mobile, 3 col lg */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">

        {/* Town cards */}
        <div className="lg:col-span-2 space-y-4">
          <div className="section-header">
            <h2 className="section-title">Villes en cours</h2>
            <button className="btn-ghost text-xs">Voir tout</button>
          </div>
          <div className="grid gap-4">
            {TOWNS.map((t, i) => <TownCard key={i} town={t} />)}
          </div>
        </div>

        {/* Activity feed */}
        <div className="space-y-4">
          <div className="section-header">
            <h2 className="section-title">Activité récente</h2>
            <TrendingUp size={14} className="text-cyber-muted" />
          </div>
          <div className="card">
            <ActivityFeed events={EVENTS} />
          </div>
        </div>
      </div>

      {/* Table */}
      <div className="space-y-4">
        <div className="section-header">
          <h2 className="section-title">Historique des merveilles</h2>
          <span className="label">{TABLE_ROWS.length} entrées</span>
        </div>
        <DataTable columns={TABLE_COLS} rows={TABLE_ROWS} />
      </div>

    </div>
  )
}


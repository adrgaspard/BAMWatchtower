import { MapPin, Calendar, Trophy } from 'lucide-react'
import WonderProgress from './WonderProgress'

const statusConfig = {
  Active:    { badge: 'badge-cyan',   label: 'Active' },
  Completed: { badge: 'badge-green',  label: 'Terminée' },
  Abandoned: { badge: 'badge-red',    label: 'Abandonnée' },
}

export default function TownCard({ town }) {
  const cfg = statusConfig[town.status] ?? statusConfig.Active
  const found = town.wonders?.filter(w => w.status === 'Found').length ?? 0
  const total = town.wonders?.length ?? 0

  return (
    <div className="card group hover:border-cyan-500/30 transition-all duration-300 hover:shadow-glow-cyan">
      <div className="flex items-start justify-between mb-4">
        <div>
          <h3 className="font-semibold text-cyber-text group-hover:text-cyber-cyan transition-colors">{town.name}</h3>
          <div className="flex items-center gap-3 mt-1.5">
            <span className="flex items-center gap-1 text-xs text-cyber-muted">
              <Calendar size={11} /> Saison {town.season}
            </span>
            <span className="flex items-center gap-1 text-xs text-cyber-muted">
              <MapPin size={11} /> J+{town.day}
            </span>
          </div>
        </div>
        <span className={cfg.badge}>{cfg.label}</span>
      </div>

      {town.wonders?.length > 0 && (
        <>
          <div className="divider mb-4" />
          <div className="space-y-3">
            <div className="flex items-center justify-between mb-2">
              <span className="label">Merveilles</span>
              <span className="flex items-center gap-1 text-xs font-mono text-amber-400">
                <Trophy size={11} /> {found}/{total}
              </span>
            </div>
            {town.wonders.map((w, i) => (
              <WonderProgress key={i} {...w} />
            ))}
          </div>
        </>
      )}
    </div>
  )
}

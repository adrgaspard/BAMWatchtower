import ProgressBar from './ProgressBar'

export default function WonderCard({ name, townsBuilt, avgFirstDay, maxTowns = 48 }) {
  return (
    <div className="card space-y-3">
      <div className="flex items-center justify-between">
        <span className="text-sm font-medium text-cyber-text">{name}</span>
        <span className="badge badge-amber">{townsBuilt} villes</span>
      </div>
      <ProgressBar value={townsBuilt} max={maxTowns} color="#f59e0b" showLabel />
      <div className="flex justify-between items-center text-xs text-cyber-muted">
        <span>Jour moyen: <span className="font-mono text-cyber-text">{Math.round(avgFirstDay * 10) / 10}</span></span>
      </div>
    </div>
  )
}

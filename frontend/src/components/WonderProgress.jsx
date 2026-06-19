export default function WonderProgress({ name, status, dayFound, totalDays = 30 }) {
  const pct = dayFound ? Math.round((dayFound / totalDays) * 100) : null

  const statusConfig = {
    Found:      { badge: 'badge-green',  bar: 'bg-emerald-500', glow: 'shadow-glow-green' },
    InProgress: { badge: 'badge-cyan',   bar: 'bg-gradient-to-r from-cyan-500 to-blue-500', glow: '' },
    Missed:     { badge: 'badge-red',    bar: 'bg-red-500/50',  glow: '' },
  }
  const cfg = statusConfig[status] ?? statusConfig.InProgress

  return (
    <div className="flex flex-col gap-1.5">
      <div className="flex items-center justify-between">
        <span className="text-sm font-medium text-cyber-text">{name}</span>
        <div className="flex items-center gap-2">
          {dayFound && <span className="label">J+{dayFound}</span>}
          <span className={`badge ${cfg.badge}`}>
            <span className="w-1.5 h-1.5 rounded-full bg-current animate-pulse-slow" />
            {status === 'InProgress' ? 'En cours' : status === 'Found' ? 'Trouvée' : 'Ratée'}
          </span>
        </div>
      </div>
      <div className="progress-bar">
        <div
          className={`progress-fill ${cfg.bar} ${cfg.glow}`}
          style={{ width: status === 'InProgress' ? '60%' : status === 'Found' ? `${pct ?? 80}%` : '100%' }}
        />
      </div>
    </div>
  )
}

import { TrendingUp, TrendingDown, Minus } from 'lucide-react'

const trends = { up: TrendingUp, down: TrendingDown, flat: Minus }

export default function StatCard({ label, value, unit, trend = 'flat', trendValue, accent = 'cyan', icon: Icon }) {
  const TrendIcon = trends[trend]
  const accentClasses = {
    cyan:   { card: 'card-glow-cyan',   value: 'text-cyber-cyan',   trend: 'text-cyan-400' },
    purple: { card: 'card-glow-purple', value: 'text-purple-400',   trend: 'text-purple-400' },
    amber:  { card: 'card-glow-amber',  value: 'text-amber-400',    trend: 'text-amber-400' },
    green:  { card: 'card-glow-green',  value: 'text-emerald-400',  trend: 'text-emerald-400' },
  }
  const cls = accentClasses[accent]

  return (
    <div className={cls.card}>
      <div className="flex items-start justify-between mb-4">
        <span className="label">{label}</span>
        {Icon && (
          <div className={`p-2 rounded-lg bg-current/5 ${cls.value}`}>
            <Icon size={16} />
          </div>
        )}
      </div>
      <div className="flex items-end gap-2">
        <span className={`stat-value ${cls.value}`}>{value}</span>
        {unit && <span className="text-cyber-muted text-sm mb-1">{unit}</span>}
      </div>
      {trendValue && (
        <div className={`flex items-center gap-1 mt-3 text-xs ${cls.trend}`}>
          <TrendIcon size={12} />
          <span>{trendValue}</span>
        </div>
      )}
    </div>
  )
}

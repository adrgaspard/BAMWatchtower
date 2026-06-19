import { Shield, Trophy, Flame, AlertTriangle, CheckCircle } from 'lucide-react'

const eventConfig = {
  wonder_found:  { icon: Trophy,       color: 'text-amber-400',  bg: 'bg-amber-500/10',  border: 'border-amber-500/20' },
  town_complete: { icon: CheckCircle,  color: 'text-emerald-400',bg: 'bg-emerald-500/10',border: 'border-emerald-500/20' },
  hunt_started:  { icon: Flame,        color: 'text-cyan-400',   bg: 'bg-cyan-500/10',   border: 'border-cyan-500/20' },
  alert:         { icon: AlertTriangle,color: 'text-red-400',    bg: 'bg-red-500/10',    border: 'border-red-500/20' },
  default:       { icon: Shield,       color: 'text-purple-400', bg: 'bg-purple-500/10', border: 'border-purple-500/20' },
}

export default function ActivityFeed({ events }) {
  return (
    <div className="space-y-0">
      {events.map((event, i) => {
        const cfg = eventConfig[event.type] ?? eventConfig.default
        const Icon = cfg.icon
        const isLast = i === events.length - 1

        return (
          <div key={i} className="flex gap-3 relative">
            {!isLast && (
              <div className="absolute left-4 top-8 bottom-0 w-px bg-cyber-border" />
            )}
            <div className={`relative z-10 flex-shrink-0 w-8 h-8 rounded-full border ${cfg.bg} ${cfg.border} flex items-center justify-center mt-0.5`}>
              <Icon size={14} className={cfg.color} />
            </div>
            <div className="flex-1 pb-5">
              <div className="flex items-start justify-between gap-2">
                <p className="text-sm text-cyber-text leading-snug">{event.message}</p>
                <span className="label whitespace-nowrap flex-shrink-0">{event.time}</span>
              </div>
              {event.detail && (
                <p className="text-xs text-cyber-muted mt-1">{event.detail}</p>
              )}
            </div>
          </div>
        )
      })}
    </div>
  )
}

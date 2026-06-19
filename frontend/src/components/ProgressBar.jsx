export default function ProgressBar({
  value,
  max = 100,
  color = '#00d4ff',
  showLabel = false,
  labelValue,
  className = '',
}) {
  const pct = max > 0 ? Math.round((value / max) * 100) : 0
  return (
    <div className={`flex items-center gap-2 ${className}`}>
      <div className="progress-bar flex-1">
        <div className="progress-fill" style={{ width: `${pct}%`, background: color }} />
      </div>
      {showLabel && (
        <span className="text-cyber-muted text-xs font-mono flex-shrink-0">
          {labelValue ?? `${pct}%`}
        </span>
      )}
    </div>
  )
}

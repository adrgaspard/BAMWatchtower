export default function BarChart({ items, colorScale = ['#00d4ff', '#64748b'], showCount = true }) {
  if (!items || items.length === 0) return null
  const max = items[0]?.value || 1

  return (
    <div className="space-y-2.5">
      {items.slice(0, 12).map((item, i) => {
        const pct = Math.round((item.value / max) * 100)
        const color = typeof colorScale === 'function'
          ? colorScale(pct, i)
          : colorScale[i % colorScale.length] || colorScale[0]

        return (
          <div key={item.key || i} className="space-y-1">
            <div className="flex justify-between text-xs">
              <span className="text-cyber-text truncate mr-2">{item.key || 'Inconnu'}</span>
              {showCount && (
                <span className="text-cyber-muted font-mono flex-shrink-0">{item.value}</span>
              )}
            </div>
            <ProgressBar value={item.value} max={max} color={color} />
          </div>
        )
      })}
    </div>
  )
}

function ProgressBar({ value, max, color }) {
  const pct = max > 0 ? Math.round((value / max) * 100) : 0
  return (
    <div className="progress-bar">
      <div className="progress-fill" style={{ width: `${pct}%`, background: color }} />
    </div>
  )
}

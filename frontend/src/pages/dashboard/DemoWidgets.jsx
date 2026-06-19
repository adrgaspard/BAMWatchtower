import { useState, useEffect } from 'react'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, PieChart, Pie, Cell, ScatterChart, Scatter, AreaChart, Area, ComposedChart, Line, Legend } from 'recharts'
import ProgressBar from '../../components/ProgressBar'
import PageHeader from '../../components/PageHeader'
import LoadingSpinner from '../../components/LoadingSpinner'
import ErrorAlert from '../../components/ErrorAlert'
import useChartColors from '../../components/useChartColors'

const COLORS = ['#00d4ff', '#7c3aed', '#f59e0b', '#10b981', '#ef4444', '#f97316', '#06b6d4', '#8b5cf6', '#ec4899']

function Widget({ title, accent, children }) {
  const a = { cyan: 'card-glow-cyan', purple: 'card-glow-purple', amber: 'card-glow-amber', green: 'card-glow-green', red: 'card' }
  const d = { cyan: 'var(--cyan)', purple: 'var(--purple)', amber: 'var(--amber)', green: 'var(--green)', red: '#ef4444' }
  return (
    <div className={a[accent] || 'card'}>
      <div className="flex items-center gap-2 mb-3">
        <div className="w-1.5 h-4 rounded-full" style={{ background: d[accent] || d.cyan }} />
        <span className="label">{title}</span>
      </div>
      {children}
    </div>
  )
}

export default function DemoWidgets() {
  const [d, setD] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)
  const C = useChartColors()

  useEffect(() => {
    async function load() {
      try {
        const r = await fetch('/api/towns/demo-stats', { credentials: 'include' })
        if (!r.ok) throw new Error(`HTTP ${r.status}`)
        const j = await r.json()
        setD(j.data)
      } catch (e) { setError(e.message) }
      finally { setLoading(false) }
    }
    load()
  }, [])

  if (loading) return <LoadingSpinner />
  if (error || !d) return <ErrorAlert message={error || 'Erreur'} />

  const axis = { stroke: C.muted, fontSize: 11, tickLine: false, tick: { fill: C.muted } }
  const axisLabel = { fill: C.muted, fontSize: 11 }
  const grid = { stroke: C.border, strokeDasharray: '3 3' }
  const tooltip = {
    contentStyle: { background: C.card, border: `1px solid ${C.border}`, borderRadius: 8, color: C.text, fontSize: 12 },
    itemStyle: { color: C.text },
    labelStyle: { color: C.muted },
    cursor: { fill: C.border }
  }
  const legendWrap = { color: C.text, fontSize: 11, paddingTop: 8 }

  return (
    <div className="page-content">
      <PageHeader title="20 widgets — démonstration" subtitle="Couleurs adaptatives, légendes, axes complets" />

      {/* 1 */}
      <Widget title="1. Rythme de construction par jour" accent="cyan">
        <ResponsiveContainer width="100%" height={200}>
          <AreaChart data={d.constructionTempo} margin={{ top: 5, right: 10, left: 0, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis dataKey="day" {...axis} label={{ value: 'Jour', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis {...axis} label={{ value: 'Chantiers/jour', angle: -90, position: 'insideLeft', offset: 0, style: axisLabel }} />
            <Tooltip {...tooltip} />
            <Area type="monotone" dataKey="avgConstructions" stroke="#00d4ff" fill="#00d4ff" fillOpacity={0.12} />
          </AreaChart>
        </ResponsiveContainer>
      </Widget>

      {/* 2 */}
      <Widget title="2. Causes de décès par saison" accent="red">
        <ResponsiveContainer width="100%" height={280}>
          <BarChart data={d.deathCauseBySeason.slice(0, 8)} layout="vertical" margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis type="number" {...axis} label={{ value: 'Nombre de morts', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="deathType" type="category" {...axis} width={100} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <Tooltip {...tooltip} />
            <Legend wrapperStyle={legendWrap} verticalAlign="top" />
            <Bar dataKey="s18Count" stackId="a" fill="#7c3aed" name="Saison 18" />
            <Bar dataKey="s19Count" stackId="a" fill="#00d4ff" name="Saison 19" radius={[4,4,0,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 3 */}
      <Widget title="3. Distribution des jours de décès" accent="red">
        <ResponsiveContainer width="100%" height={200}>
          <BarChart data={[...d.topDeadlyDays].sort((a,b) => a.day - b.day)} margin={{ top: 5, right: 10, left: 0, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis dataKey="day" {...axis} label={{ value: 'Jour', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis {...axis} label={{ value: 'Morts', angle: -90, position: 'insideLeft', offset: 10, style: axisLabel }} />
            <Tooltip {...tooltip} formatter={v => [v, 'Morts']} />
            <Bar dataKey="deathCount" fill="#ef4444" radius={[4,4,0,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 4 */}
      <Widget title="4. Survie moyenne par métier (jours)" accent="green">
        <ResponsiveContainer width="100%" height={180}>
          <BarChart data={d.survivalByJob} layout="vertical" margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis type="number" {...axis} label={{ value: 'Jour de décès moyen', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="job" type="category" {...axis} width={80} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <Tooltip {...tooltip} formatter={v => [`Jour ${v}`, 'Décès moyen']} />
            <Bar dataKey="avgDeathDay" fill="#10b981" radius={[0,4,4,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 5 */}
      <Widget title="5. Vitesse de construction (chantiers/jour)" accent="cyan">
        <ResponsiveContainer width="100%" height={280}>
          <BarChart data={d.townSpeed.slice(0, 12)} layout="vertical" margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis type="number" {...axis} label={{ value: 'Chantiers / jour', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="townName" type="category" {...axis} width={110} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <Tooltip {...tooltip} />
            <Bar dataKey="constructionsPerDay" fill="#00d4ff" radius={[0,4,4,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 6 */}
      <Widget title="6. Vitesse d'exploration (cellules/jour)" accent="green">
        <ResponsiveContainer width="100%" height={280}>
          <BarChart data={d.explorationVelocity.slice(0, 12)} layout="vertical" margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis type="number" {...axis} label={{ value: 'Cellules / jour', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="townName" type="category" {...axis} width={110} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <Tooltip {...tooltip} />
            <Bar dataKey="cellsPerDay" fill="#10b981" radius={[0,4,4,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 7 */}
      <Widget title="7. À quel jour les merveilles sont construites" accent="amber">
        <ResponsiveContainer width="100%" height={200}>
          <BarChart data={d.wonderFirstDayBuckets} margin={{ top: 5, right: 10, left: 0, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis dataKey="range" {...axis} label={{ value: 'Plage de jours', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis {...axis} label={{ value: 'Nb merveilles', angle: -90, position: 'insideLeft', offset: 10, style: axisLabel }} />
            <Tooltip {...tooltip} formatter={v => [v, 'Merveilles construites']} />
            <Bar dataKey="count" fill="#f59e0b" radius={[4,4,0,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 8 */}
      <Widget title="8. Fenêtre de construction des merveilles (min-max)" accent="amber">
        <div className="space-y-3 pt-1">
          {d.wonderBuildWindows.map(w => {
            const maxDay = Math.max(...d.wonderBuildWindows.map(x => x.lastDay), 1)
            const left = (w.firstDay / maxDay) * 100
            const width = Math.max(3, ((w.lastDay - w.firstDay) / maxDay) * 100)
            return (
              <div key={w.wonderName} className="text-xs">
                <div className="flex justify-between mb-1">
                  <span className="text-cyber-text truncate font-medium">{w.wonderName}</span>
                  <span className="text-cyber-muted font-mono">J{w.firstDay} – J{w.lastDay}</span>
                </div>
                <div className="progress-bar relative" style={{ height: 8 }}>
                  <div className="absolute h-full rounded-full" style={{ left: `${left}%`, width: `${width}%`, background: '#f59e0b' }} />
                </div>
              </div>
            )
          })}
        </div>
      </Widget>

      {/* 9 */}
      <Widget title="9. Taille de carte vs nombre de merveilles" accent="cyan">
        <ResponsiveContainer width="100%" height={240}>
          <ScatterChart margin={{ top: 10, right: 10, left: 10, bottom: 10 }}>
            <CartesianGrid {...grid} />
            <XAxis dataKey="size" name="Taille" {...axis} label={{ value: 'Taille de la carte (cases)', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="avgWonders" name="Merveilles" {...axis} label={{ value: 'Merveilles (moy.)', angle: -90, position: 'insideLeft', style: axisLabel }} />
            <Tooltip {...tooltip} />
            <Scatter data={d.townSizeVsWonder} fill={C.cyan} />
          </ScatterChart>
        </ResponsiveContainer>
      </Widget>

      {/* 10 */}
      <Widget title="10. Ratio merveilles / chantiers par ville" accent="amber">
        <div className="space-y-1.5">
          {d.constructionRatios.slice(0, 10).map(c => {
            const max = Math.max(...d.constructionRatios.map(x => x.wonderRatio), 1)
            return (
              <div key={c.townName} className="flex items-center gap-2 text-xs">
                <span className="text-cyber-text w-32 truncate">{c.townName}</span>
                <span className="text-cyber-muted font-mono w-16 flex-shrink-0">{c.wonders}W / {c.regular}R</span>
                <ProgressBar value={c.wonderRatio} max={max} color="#f59e0b" className="flex-1" />
                <span className="text-cyber-muted font-mono w-10 text-right">{c.wonderRatio}%</span>
              </div>
            )
          })}
        </div>
      </Widget>

      {/* 11 */}
      <Widget title="11. Répartition des métiers joués" accent="purple">
        <div className="flex justify-center">
          <PieChart width={300} height={300}>
            <Pie
              data={d.survivalByJob.map(s => ({
                name: s.job,
                value: d.deathByJob.filter(x => x.job === s.job).reduce((sum, x) => sum + x.count, 0) || 1
              }))}
              dataKey="value" nameKey="name" cx="50%" cy="50%" outerRadius={110} innerRadius={60}
              label={({ name, percent }) => `${name} ${(percent * 100).toFixed(0)}%`}
              labelLine={{ stroke: C.muted, strokeWidth: 1 }}>
              {d.survivalByJob.map((_, i) => <Cell key={i} fill={COLORS[i % COLORS.length]} />)}
            </Pie>
            <Tooltip {...tooltip} />
          </PieChart>
        </div>
      </Widget>

      {/* 12 */}
      <Widget title="12. Empan des joueurs (S18 vs S19)" accent="purple">
        <div className="space-y-1.5 max-h-64 overflow-y-auto">
          {d.playerSeasonLoyalty.filter(p => p.s18Count > 0 && p.s19Count > 0).slice(0, 15).map(p => {
            const total = p.s18Count + p.s19Count
            const pct18 = total > 0 ? (p.s18Count / total) * 100 : 0
            return (
              <div key={p.playerId} className="flex items-center gap-2 text-xs">
                <span className="text-cyber-text w-24 truncate">{p.pseudo}</span>
                <div className="flex-1 h-2.5 rounded-full overflow-hidden bg-cyber-border flex">
                  <div className="h-full" style={{ width: `${pct18}%`, background: '#7c3aed' }} />
                  <div className="h-full" style={{ width: `${100 - pct18}%`, background: '#00d4ff' }} />
                </div>
                <span className="text-cyber-muted font-mono w-20 text-right">S18:{p.s18Count} S19:{p.s19Count}</span>
              </div>
            )
          })}
        </div>
      </Widget>

      {/* 13 */}
      <Widget title="13. Bâtiments découverts et exploration par ville" accent="green">
        <ResponsiveContainer width="100%" height={280}>
          <BarChart data={d.mapBuildingDiscoveries.slice(0, 14)} layout="vertical" margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis type="number" {...axis} label={{ value: 'Nombre', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="townName" type="category" {...axis} width={120} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <Tooltip {...tooltip} />
            <Legend wrapperStyle={legendWrap} verticalAlign="top" />
            <Bar dataKey="mapBuildingCount" fill="#f59e0b" name="Bâtiments" />
            <Bar dataKey="exploredCells" fill="#00d4ff" name="Explorées" radius={[0,4,4,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 14 */}
      <Widget title="14. Ratio merveilles / chantiers (%)" accent="amber">
        <ResponsiveContainer width="100%" height={280}>
          <BarChart data={d.constructionRatios.slice(0, 15)} layout="vertical" margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis type="number" {...axis} label={{ value: '% merveilles', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="townName" type="category" {...axis} width={120} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <Tooltip {...tooltip} formatter={(v) => [`${v}%`, 'Ratio merveilles']} />
            <Bar dataKey="wonderRatio" fill="#f59e0b" radius={[0,4,4,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 15 - NEW: Construction breakdown: wonders vs regular per town */}
      <Widget title="15. Merveilles vs chantiers réguliers par ville" accent="amber">
        <ResponsiveContainer width="100%" height={280}>
          <BarChart data={d.constructionRatios.slice(0, 16)} layout="vertical" margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis type="number" {...axis} label={{ value: 'Nombre de chantiers', position: 'insideBottom', offset: -4, style: axisLabel }} />
            <YAxis dataKey="townName" type="category" {...axis} width={120} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <Tooltip {...tooltip} />
            <Legend wrapperStyle={legendWrap} verticalAlign="top" />
            <Bar dataKey="wonders" stackId="a" fill="#f59e0b" name="Merveilles" />
            <Bar dataKey="regular" stackId="a" fill="#00d4ff" name="Réguliers" radius={[4,4,0,0]} />
          </BarChart>
        </ResponsiveContainer>
      </Widget>

      {/* 16 */}
      <Widget title="16. Joueurs les plus polyvalents (métiers × villes)" accent="purple">
        <div className="grid grid-cols-2 sm:grid-cols-4 gap-2 text-xs">
          {d.playerMultiRole.slice(0, 12).map(p => (
            <div key={p.playerId} className="card text-center space-y-1 py-2">
              <div className="text-cyber-cyan truncate font-medium">{p.pseudo}</div>
              <div className="text-lg font-bold text-purple-400">{p.uniqueJobs}</div>
              <div className="text-[10px] text-cyber-muted">métiers / {p.totalTowns} villes</div>
            </div>
          ))}
        </div>
      </Widget>

      {/* 17 */}
      <Widget title="17. Distribution du premier jour des merveilles" accent="amber">
        <div className="flex items-end gap-4 justify-center h-28 pt-2">
          {d.wonderFirstDayBuckets.map(b => {
            const max = Math.max(...d.wonderFirstDayBuckets.map(x => x.count), 1)
            const h = Math.max(8, (b.count / max) * 90)
            return (
              <div key={b.range} className="flex flex-col items-center gap-1.5">
                <span className="text-xs font-mono text-cyber-amber font-bold">{b.count}</span>
                <div className="w-12 rounded-t" style={{ height: `${h}%`, background: 'linear-gradient(180deg, #f59e0b, rgba(245,158,11,0.2))', minHeight: 4 }} />
                <span className="text-[9px] text-cyber-muted">{b.range}</span>
              </div>
            )
          })}
        </div>
      </Widget>

      {/* 18 */}
      <Widget title="18. Bâtiments découverts et jour de la ville" accent="green">
        <ResponsiveContainer width="100%" height={260}>
          <ComposedChart data={d.mapBuildingDiscoveries.slice(0, 15).sort((a,b) => a.day - b.day)} margin={{ top: 5, right: 10, left: 5, bottom: 5 }}>
            <CartesianGrid {...grid} />
            <XAxis dataKey="townName" {...axis} angle={-35} textAnchor="end" height={80} interval={0} tick={{ fill: C.text, fontSize: 10 }} />
            <YAxis yAxisId="left" {...axis} label={{ value: 'Bâtiments', angle: -90, position: 'insideLeft', style: axisLabel }} />
            <YAxis yAxisId="right" orientation="right" {...axis} label={{ value: 'Jour', angle: 90, position: 'insideRight', style: axisLabel }} />
            <Tooltip {...tooltip} />
            <Legend wrapperStyle={legendWrap} verticalAlign="top" />
            <Bar yAxisId="left" dataKey="mapBuildingCount" fill="#10b981" name="Bâtiments" radius={[4,4,0,0]} />
            <Line yAxisId="right" type="monotone" dataKey="day" stroke="#f59e0b" name="Jour" strokeWidth={2} dot={{ r: 4 }} />
          </ComposedChart>
        </ResponsiveContainer>
      </Widget>

      {/* 19 */}
      <Widget title="19. Répartition des causes de décès" accent="red">
        <div className="flex justify-center">
          <PieChart width={300} height={300}>
            <Pie
              data={d.deathCauseBySeason.slice(0, 8).map(dc => ({ name: dc.deathType, value: dc.s18Count + dc.s19Count }))}
              dataKey="value" nameKey="name" cx="50%" cy="50%" outerRadius={110} innerRadius={60}
              label={({ name, percent }) => `${name} ${(percent * 100).toFixed(0)}%`}
              labelLine={{ stroke: C.muted, strokeWidth: 1 }}>
              {d.deathCauseBySeason.slice(0, 8).map((_, i) => <Cell key={i} fill={COLORS[i % COLORS.length]} />)}
            </Pie>
            <Tooltip {...tooltip} />
          </PieChart>
        </div>
      </Widget>

      {/* 20 */}
      <Widget title="20. Meilleurs joueurs (villes + merveilles)" accent="amber">
        <div className="grid grid-cols-2 sm:grid-cols-3 gap-2 text-xs">
          {d.mvpPlayers.slice(0, 9).map(p => (
            <div key={p.playerId} className="card text-center space-y-1 py-2">
              <div className="text-cyber-cyan truncate font-medium">{p.pseudo}</div>
              <div className="flex justify-center gap-2">
                <span className="badge badge-cyan text-[10px]">{p.townCount} villes</span>
                <span className="badge badge-amber text-[10px]">{p.wonderCount} W</span>
              </div>
            </div>
          ))}
        </div>
      </Widget>
    </div>
  )
}

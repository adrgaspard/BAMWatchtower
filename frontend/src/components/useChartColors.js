import { useTheme } from '../contexts/ThemeContext'

export default function useChartColors() {
  const { dark } = useTheme()
  return dark ? {
    text:    '#e2e8f0',
    muted:   '#64748b',
    border:  '#1e293b',
    card:    '#111827',
    surface: '#0d1424',
    cyan:    '#00d4ff',
    purple:  '#7c3aed',
    amber:   '#f59e0b',
    green:   '#10b981',
    red:     '#ef4444',
  } : {
    text:    '#0f172a',
    muted:   '#64748b',
    border:  '#e2e8f0',
    card:    '#f1f5f9',
    surface: '#ffffff',
    cyan:    '#0891b2',
    purple:  '#7c3aed',
    amber:   '#b45309',
    green:   '#059669',
    red:     '#dc2626',
  }
}

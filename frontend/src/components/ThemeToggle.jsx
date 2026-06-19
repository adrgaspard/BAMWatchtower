import { Sun, Moon } from 'lucide-react'
import { useTheme } from '../contexts/ThemeContext'

export default function ThemeToggle() {
  const { dark, toggle } = useTheme()

  return (
    <button
      onClick={toggle}
      className="w-full flex items-center gap-3 px-3 py-2 rounded-lg text-xs text-cyber-muted
                 hover:text-cyber-text hover:bg-cyber-border/50 transition-colors"
      aria-label={dark ? 'Passer en mode clair' : 'Passer en mode sombre'}
    >
      {dark ? <Sun size={14} /> : <Moon size={14} />}
      <span className="font-medium">{dark ? 'Mode clair' : 'Mode sombre'}</span>
    </button>
  )
}

import { Menu, Eye } from 'lucide-react'

/**
 * Top bar visible only on mobile — contains hamburger menu and logo.
 * On desktop the sidebar handles branding and navigation.
 */
export default function TopBar({ onMenuClick }) {
  return (
    <header className="md:hidden flex items-center gap-3 h-14 px-4 border-b border-cyber-border bg-cyber-surface/80 backdrop-blur-sm flex-shrink-0">
      <button
        onClick={onMenuClick}
        className="p-2 -ml-1 rounded-lg text-cyber-muted hover:text-cyber-text hover:bg-cyber-border/50 transition-colors"
        aria-label="Ouvrir le menu"
      >
        <Menu size={20} />
      </button>

      <div className="flex items-center gap-2">
        <div className="w-7 h-7 rounded-lg bg-cyan-500/10 border border-cyan-500/30 flex items-center justify-center shadow-glow-cyan">
          <Eye size={14} className="text-cyber-cyan" />
        </div>
        <div className="flex items-baseline gap-1.5">
          <span className="text-sm font-bold text-cyber-text tracking-wide">BAM</span>
          <span className="text-[10px] text-cyber-muted tracking-widest uppercase">Watchtower</span>
        </div>
      </div>
    </header>
  )
}

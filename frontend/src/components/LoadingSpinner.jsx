import { Loader2 } from 'lucide-react'

export default function LoadingSpinner({ text = 'Chargement...' }) {
  return (
    <div className="page-content flex flex-col items-center justify-center min-h-[40vh] gap-3">
      <Loader2 size={28} className="text-cyber-cyan animate-spin" />
      <span className="text-cyber-muted text-sm">{text}</span>
    </div>
  )
}

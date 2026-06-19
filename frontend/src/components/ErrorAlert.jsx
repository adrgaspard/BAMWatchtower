import { AlertCircle } from 'lucide-react'

export default function ErrorAlert({ message = 'Une erreur est survenue' }) {
  return (
    <div className="page-content">
      <div className="flex items-center gap-2 text-sm px-4 py-3 rounded-xl bg-red-500/10 border border-red-500/20 text-red-400">
        <AlertCircle size={16} className="flex-shrink-0" />
        <span>{message}</span>
      </div>
    </div>
  )
}

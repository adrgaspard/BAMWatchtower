export default function SectionHeader({ icon: Icon, iconColor = 'text-cyber-cyan', title, label }) {
  return (
    <div className="section-header">
      <h2 className="section-title flex items-center gap-2">
        {Icon && <Icon size={16} className={iconColor} />}
        {title}
      </h2>
      {label && <span className="label">{label}</span>}
    </div>
  )
}

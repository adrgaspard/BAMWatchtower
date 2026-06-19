export default function DataTable({ columns, rows }) {
  return (
    <div className="table-scroll">
      <table className="w-full text-sm">
        <thead>
          <tr className="border-b border-cyber-border bg-cyber-surface/50">
            {columns.map(col => (
              <th key={col.key} className="px-4 py-3 text-left label">{col.label}</th>
            ))}
          </tr>
        </thead>
        <tbody>
          {rows.map((row, i) => (
            <tr
              key={i}
              className="border-b border-cyber-border-light last:border-0 hover:bg-cyber-surface/40 transition-colors"
            >
              {columns.map(col => (
                <td key={col.key} className="px-4 py-3 text-cyber-text/90 font-mono text-xs">
                  {col.render ? col.render(row[col.key], row) : row[col.key]}
                </td>
              ))}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

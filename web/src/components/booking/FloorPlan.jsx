// A made-up room seen from above. Placement is automatic, so tables added in the
// admin panel appear without code changes; only the size follows the capacity.

const tableSize = (capacity) => {
  if (capacity <= 2) return 'h-14 w-14 rounded-full'
  if (capacity <= 4) return 'h-16 w-16'
  if (capacity <= 6) return 'h-16 w-28'
  return 'h-16 w-40'
}

function Chairs({ count }) {
  return (
    <span aria-hidden="true" className="flex h-3 justify-center gap-2">
      {Array.from({ length: count }, (_, i) => (
        <span key={i} className="h-3 w-5 rounded-sm bg-ivory/40 group-has-checked:bg-brass" />
      ))}
    </span>
  )
}

function PlanTable({ table, status, checked, onSelect }) {
  const available = status === 'free'
  const statusText = { free: 'ledigt', booked: 'bokat', tooSmall: 'för litet' }[status]
  const chairsTop = Math.ceil(table.capacity / 2)

  return (
    <label
      className={`group flex flex-col items-center gap-1.5 ${available ? 'cursor-pointer' : 'pointer-events-none opacity-40'}`}
    >
      <input
        type="radio"
        name="table"
        className="sr-only"
        required
        disabled={!available}
        checked={checked}
        onChange={() => onSelect(table.tableId)}
        aria-label={`${table.tableNr}, ${table.capacity} platser, ${statusText}`}
      />
      <Chairs count={chairsTop} />
      <span
        aria-hidden="true"
        className={`flex flex-col items-center justify-center border border-ivory/40 transition-colors duration-500 motion-reduce:transition-none group-hover:border-ivory group-has-checked:border-ivory group-has-checked:bg-ivory group-has-checked:text-ink group-has-focus-visible:outline-1 group-has-focus-visible:outline-offset-4 group-has-focus-visible:outline-brass ${tableSize(table.capacity)}`}
      >
        <span className="font-display text-xl leading-none lining-nums">{table.tableNr}</span>
        <span className="text-[0.7rem] leading-tight">{table.capacity} pl.</span>
      </span>
      <Chairs count={table.capacity - chairsTop} />
      {!available && <span aria-hidden="true" className="text-[0.7rem] uppercase tracking-[0.2em]">{statusText}</span>}
    </label>
  )
}

export default function FloorPlan({ tables, freeTableIds, guests, selectedId, onSelect }) {
  const statusOf = (table) => {
    if (freeTableIds.has(table.tableId)) return 'free'
    return table.capacity < guests ? 'tooSmall' : 'booked'
  }
  const sorted = [...tables].sort((a, b) => a.tableNr.localeCompare(b.tableNr, 'sv', { numeric: true }))

  return (
    <div className="border border-ivory/40">
      <div aria-hidden="true" className="mx-auto w-2/3 border-x border-b border-ivory/40 py-2 text-center text-xs uppercase tracking-[0.4em] text-ivory/70">
        Bar
      </div>
      <div className="flex flex-wrap items-end justify-center gap-x-10 gap-y-8 px-6 py-10">
        {sorted.map((table) => (
          <PlanTable
            key={table.tableId}
            table={table}
            status={statusOf(table)}
            checked={selectedId === table.tableId}
            onSelect={onSelect}
          />
        ))}
      </div>
      <div aria-hidden="true" className="flex items-center justify-center gap-4 pb-3 text-xs uppercase tracking-[0.4em] text-ivory/70">
        <span className="h-px w-10 bg-brass" />
        Entré
        <span className="h-px w-10 bg-brass" />
      </div>
    </div>
  )
}

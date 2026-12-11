export default function StepIndicator({ steps, current }) {
  return (
    <>
      <p className="text-xs uppercase tracking-[0.3em] text-brass md:hidden">
        Steg {current + 1} av {steps.length}
      </p>
      <ol className="hidden grid-cols-4 gap-6 md:grid">
        {steps.map((label, i) => (
          <li
            key={label}
            aria-current={i === current ? 'step' : undefined}
            className={`border-b pb-4 text-xs uppercase tracking-[0.2em] ${
              i === current ? 'border-brass text-ivory' : 'border-ivory/15 text-ivory/60'
            }`}
          >
            {i + 1}. {label}
          </li>
        ))}
      </ol>
    </>
  )
}

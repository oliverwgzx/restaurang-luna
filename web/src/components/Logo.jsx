export default function Logo({ className = '' }) {
  return (
    <span role="img" aria-label="Luna" className={`inline-flex items-baseline font-display ${className}`}>
      <svg aria-hidden="true" viewBox="1 1 30 29" className="mr-[0.02em] h-[0.92em] w-auto translate-y-[0.1em] fill-ivory">
        <path d="M11.66 2.7A14 14 0 1 0 29.3 20.35 12.5 12.5 0 0 1 11.66 2.7Z" />
      </svg>
      <span aria-hidden="true">una</span>
    </span>
  )
}

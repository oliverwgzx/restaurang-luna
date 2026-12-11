export default function Choice({ children, ...props }) {
  return (
    <label className="relative cursor-pointer border border-ivory/40 px-6 py-4 text-center transition-colors duration-500 motion-reduce:transition-none hover:border-ivory has-checked:border-ivory has-checked:bg-ivory has-checked:text-ink has-disabled:pointer-events-none has-disabled:opacity-40 has-focus-visible:outline-1 has-focus-visible:outline-offset-4 has-focus-visible:outline-brass">
      <input type="radio" className="sr-only" required {...props} />
      {children}
    </label>
  )
}

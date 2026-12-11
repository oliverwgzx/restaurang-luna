const base =
  'inline-block cursor-pointer text-center text-xs uppercase transition-colors duration-500 motion-reduce:transition-none focus-visible:outline-1 focus-visible:outline-offset-4 disabled:pointer-events-none disabled:opacity-40'

const onInk = 'border border-ivory/60 text-ivory hover:bg-ivory hover:text-ink focus-visible:outline-brass'
const onIvory = 'border border-ink text-ink hover:bg-ink hover:text-ivory focus-visible:outline-ink'

const variants = {
  primary: `${onInk} px-10 py-4 tracking-[0.3em]`,
  compact: `${onInk} px-4 py-3 tracking-[0.2em] sm:px-5`,
  onIvory: `${onIvory} px-10 py-4 tracking-[0.3em]`,
  text: 'px-2 py-4 tracking-[0.3em] text-ivory/70 hover:text-ivory focus-visible:outline-brass',
}

export default function Button({ variant = 'primary', className = '', ...props }) {
  const Tag = props.href ? 'a' : 'button'
  return <Tag className={`${base} ${variants[variant]} ${className}`} {...props} />
}

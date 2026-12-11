import Logo from './Logo'

export default function Footer() {
  return (
    <footer className="border-t border-ivory/15 px-6 py-16">
      <div className="mx-auto flex max-w-6xl flex-col gap-6 md:flex-row md:items-end md:justify-between">
        <div>
          <Logo className="text-4xl font-light" />
          <p className="mt-3 text-xs uppercase tracking-[0.4em] text-brass">Stockholm</p>
        </div>
        <p className="text-sm text-ivory/70">Ett portfolioprojekt. Restaurangen är påhittad.</p>
      </div>
    </footer>
  )
}

import { useEffect, useState } from 'react'
import Button from './Button'
import Logo from './Logo'

export default function Navigation() {
  const [scrolled, setScrolled] = useState(false)

  useEffect(() => {
    const onScroll = () => setScrolled(window.scrollY > 40)
    onScroll()
    window.addEventListener('scroll', onScroll, { passive: true })
    return () => window.removeEventListener('scroll', onScroll)
  }, [])

  return (
    <header
      className={`fixed inset-x-0 top-0 z-10 border-b transition-colors duration-500 motion-reduce:transition-none ${
        scrolled ? 'border-ivory/15 bg-ink/90 backdrop-blur' : 'border-transparent'
      }`}
    >
      <nav aria-label="Huvudmeny" className="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
        <a
          href="#start"
          className="font-display text-3xl focus-visible:outline-1 focus-visible:outline-offset-4 focus-visible:outline-brass"
        >
          <Logo />
        </a>
        <div className="flex items-center gap-4 sm:gap-8">
          <a
            href="#meny"
            className="py-3 text-xs uppercase tracking-[0.2em] transition-colors duration-500 hover:text-brass focus-visible:outline-1 focus-visible:outline-offset-4 focus-visible:outline-brass motion-reduce:transition-none"
          >
            Meny
          </a>
          <Button href="#boka" variant="compact">Boka bord</Button>
        </div>
      </nav>
    </header>
  )
}

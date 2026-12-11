import { useEffect, useState } from 'react'
import { getMenu } from '../api/menuApi'
import { formatPrice } from '../utils/format'
import Button from './Button'

export default function Menu() {
  const [dishes, setDishes] = useState([])
  const [status, setStatus] = useState('loading')
  const [attempt, setAttempt] = useState(0)
  const [showAll, setShowAll] = useState(false)

  useEffect(() => {
    let stale = false
    setStatus('loading')
    getMenu()
      .then((menu) => {
        if (stale) return
        setDishes(menu)
        setStatus('ready')
      })
      .catch(() => {
        if (!stale) setStatus('error')
      })
    return () => {
      stale = true
    }
  }, [attempt])

  const popular = dishes.filter((dish) => dish.isPopular)
  const visible = showAll || popular.length === 0 ? dishes : popular

  return (
    <section id="meny" className="bg-ivory px-6 py-24 text-ink md:py-32">
      <div className="mx-auto max-w-3xl">
        <p className="text-xs uppercase tracking-[0.4em] text-smoke">Ur köket</p>
        <h2 className="mt-6 font-display text-4xl font-light md:text-5xl">Menyn</h2>
        <div className="mt-6 h-px w-16 bg-brass" />

        <div className="mt-12 min-h-40">
          {status === 'loading' && <p role="status" className="text-smoke">Hämtar menyn…</p>}

          {status === 'error' && (
            <div role="alert">
              <p>Menyn kunde inte hämtas just nu.</p>
              <Button type="button" variant="onIvory" className="mt-6" onClick={() => setAttempt((n) => n + 1)}>
                Försök igen
              </Button>
            </div>
          )}

          {status === 'ready' && (
            <>
              <ul className="space-y-8">
                {visible.map((dish) => (
                  <li key={dish.menuId}>
                    <div className="flex items-baseline gap-4">
                      <h3 className="font-display text-2xl">{dish.menuItem}</h3>
                      <span aria-hidden="true" className="h-px flex-1 bg-sand" />
                      <span className="font-display text-xl whitespace-nowrap lining-nums tabular-nums">
                        {formatPrice(dish.price)}
                      </span>
                    </div>
                    <p className="mt-1 max-w-prose text-smoke">{dish.description}</p>
                  </li>
                ))}
              </ul>
              {popular.length > 0 && popular.length < dishes.length && (
                <Button
                  type="button"
                  variant="onIvory"
                  className="mt-14"
                  aria-expanded={showAll}
                  onClick={() => setShowAll((open) => !open)}
                >
                  {showAll ? 'Visa färre' : 'Hela menyn'}
                </Button>
              )}
            </>
          )}
        </div>
      </div>
    </section>
  )
}

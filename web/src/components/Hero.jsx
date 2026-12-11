import { useEffect, useRef, useState } from 'react'
import Button from './Button'

export default function Hero() {
  const videoRef = useRef(null)
  const [playing, setPlaying] = useState(false)

  useEffect(() => {
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return
    // Browsers may refuse autoplay; the first frame then stays as a still image.
    videoRef.current?.play().catch(() => {})
  }, [])

  function togglePlayback() {
    const video = videoRef.current
    if (video.paused) video.play().catch(() => {})
    else video.pause()
  }

  return (
    <section
      id="start"
      className="relative flex min-h-svh items-end overflow-hidden px-6 pt-28 pb-24 md:items-center md:pb-28"
    >
      <video
        ref={videoRef}
        src="/video/hero.mp4"
        muted
        loop
        playsInline
        preload="auto"
        aria-hidden="true"
        tabIndex={-1}
        onPlay={() => setPlaying(true)}
        onPause={() => setPlaying(false)}
        className="absolute inset-0 size-full object-cover object-[58%_50%]"
      />
      <div className="absolute inset-0 bg-ink/30" />
      <div className="absolute inset-0 bg-linear-to-t from-ink via-ink/70 to-ink/30 md:bg-linear-to-r md:from-ink/95 md:via-ink/70 md:to-transparent" />
      <div className="absolute inset-x-0 top-0 h-32 bg-linear-to-b from-ink/80 to-transparent" />
      <div className="absolute inset-x-0 bottom-0 h-40 bg-linear-to-t from-ink to-transparent" />

      <div className="relative mx-auto w-full max-w-6xl">
        <p className="text-xs uppercase tracking-[0.4em]">Stockholm</p>
        <h1 className="mt-6 font-display text-6xl font-light md:text-8xl">
          En kväll
          <br />
          under <span className="text-brass">månen</span>
        </h1>
        <div className="mt-8 h-px w-16 bg-brass" />
        <p className="mt-8 max-w-sm leading-relaxed text-ivory/90">
          Ett stillsamt rum för långa middagar.
        </p>
        <div className="mt-10 flex flex-wrap items-center gap-x-8 gap-y-2">
          <Button href="#boka">Boka bord</Button>
          <Button href="#meny" variant="text">Se menyn</Button>
        </div>
      </div>

      <button
        type="button"
        onClick={togglePlayback}
        aria-label={playing ? 'Pausa bakgrundsfilmen' : 'Spela bakgrundsfilmen'}
        className="absolute right-6 bottom-6 cursor-pointer p-3 text-ivory/70 transition-colors duration-500 hover:text-ivory focus-visible:outline-1 focus-visible:outline-brass motion-reduce:transition-none"
      >
        <svg aria-hidden="true" viewBox="0 0 16 16" className="size-4 fill-current">
          {playing ? <path d="M3 2h3v12H3zM10 2h3v12h-3z" /> : <path d="M4 2l10 6-10 6z" />}
        </svg>
      </button>
    </section>
  )
}

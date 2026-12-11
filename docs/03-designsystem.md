# Designsystem – Restaurang Luna

**Känsla:** exklusiv, lugn, "fine dining". Mer som ett hotell eller en stjärnkrog än en snabbmatskedja. Lugnt och återhållsamt: hellre för lite än för mycket.

## Principer
1. **Luft.** Generösa marginaler (`py-24`/`py-32` mellan sektioner), lite innehåll per skärm, max textbredd `max-w-prose`.
2. **Typografi bär designen.** Serif för rubriker, ren sans-serif för brödtext, små versaletiketter med brett teckenavstånd.
3. **Mestadels mörkt:** nästan svart bakgrund (`bg-ink`), elfenbensfärgad text och en enda accentfärg (mässing). En ljus paus: menylistan på `bg-ivory`.
4. **Stora, mörka, stämningsfulla bilder** med mörk overlay bakom text.
5. **Linjer i stället för boxar:** 1 px-avdelare, knappar med kantlinje, inga eller mycket små hörnradier (`rounded-none` / `rounded-sm`), inga kraftiga skuggor.
6. **Långsam, subtil rörelse:** övergångar 500–700 ms, fade/blur-in på rubriker. Inga studsar, gnistor, neon eller parallax-överdrifter.
7. **Tillgänglighet är inte valfritt:** kontrast WCAG AA, synligt fokus, `prefers-reduced-motion` respekteras.

## Tokens (Tailwind v4, `web/src/index.css`)

```css
@import "tailwindcss";

@theme {
  --font-display: "Cormorant Garamond", serif;
  --font-sans: "Inter", sans-serif;

  --color-ivory: #f7f3ec;   /* text på mörkt, bakgrund för menylistan */
  --color-sand:  #e9e1d3;   /* avdelare på ljus bakgrund */
  --color-ink:   #1c1a17;   /* standardbakgrund, text på ljust */
  --color-smoke: #6b645b;   /* sekundär text på ljus bakgrund */
  --color-brass: #b08d57;   /* accent – används sparsamt */
}
```

Typsnitt i `web/index.html`:
```html
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link href="https://fonts.googleapis.com/css2?family=Cormorant+Garamond:wght@300;400;500&family=Inter:wght@300;400;500&display=swap" rel="stylesheet">
```

Standard på `body`: `bg-ink text-ivory font-sans font-light`.

Kontrastregel (WCAG AA: 4.5:1 för text, 3:1 för kantlinjer och fokus):

| Roll | På mörkt (`bg-ink`) | På ljust (`bg-ivory`) |
|---|---|---|
| Rubrik och viktig text | `text-ivory` | `text-ink` |
| Brödtext | `text-ivory/70` | `text-smoke` |
| Etikett/eyebrow | `text-brass` | `text-smoke` |
| Avdelare (dekor) | `bg-ivory/15` | `bg-sand` |
| Fältlinje | `border-ivory/40` | `border-ink/60` |
| Fokusram | `outline-brass` | `outline-ink` |

Använd inte `text-brass` på `bg-ivory` eller `text-smoke` på `bg-ink` – båda har för låg kontrast.

## Typografisk skala

| Användning | Klasser |
|---|---|
| Hero-rubrik | `font-display font-light text-6xl md:text-8xl` |
| Sektionsrubrik | `font-display font-light text-4xl md:text-5xl` |
| Underrubrik | `font-display text-2xl` |
| Etikett/eyebrow | `font-sans text-xs uppercase tracking-[0.4em]` + färg enligt kontrastregeln |
| Brödtext | `font-sans font-light text-base leading-relaxed` + färg enligt kontrastregeln |
| Pris i meny | `font-display text-xl tabular-nums` |

## Komponenter

**Primär knapp (på mörk bakgrund)**
```
border border-ivory/60 px-10 py-4 text-xs uppercase tracking-[0.3em] text-ivory
transition-colors duration-500 motion-reduce:transition-none hover:bg-ivory hover:text-ink
focus-visible:outline focus-visible:outline-1 focus-visible:outline-offset-4 focus-visible:outline-brass
```
**Primär knapp (på ljus bakgrund):** samma men `border-ink text-ink hover:bg-ink hover:text-ivory focus-visible:outline-ink`.
**Dekorlinje:** `h-px w-16 bg-brass`.
**Formulärfält:** endast underlinje, etikett i eyebrow-stil ovanför.
```
border-0 border-b border-ivory/40 bg-transparent py-3 text-ivory focus-visible:border-brass
focus-visible:outline focus-visible:outline-1 focus-visible:outline-offset-4 focus-visible:outline-brass
```
**Menyrad:** namn och pris på samma rad med prickad/tunn linje emellan, beskrivning i `text-smoke` under (på `bg-ivory`).
**Stegindikator (bokning):** fyra numrerade steg i versaletiketter, aktivt steg i `text-ivory` med mässingslinje under, övriga `text-ivory/60`.

## Sidstruktur (web, en sida)
1. **Navigering** – transparent över hero, blir `bg-ink/90 backdrop-blur` vid scroll; logotyp i `font-display`, länkar i eyebrow-stil med `text-ivory`, "Boka bord"-knapp till höger, alltid synlig.
2. **Hero** – helskärmsbild + `bg-ink/60`-overlay, eyebrow "Stockholm" i `text-ivory`, rubrik, mässingslinje, knapp "Boka bord".
3. **Om oss** – mörk sektion, två kolumner på desktop: hög bild + text, mycket luft.
4. **Meny** – populära rätter från `GET api/menu/popular`, ljus sektion (`bg-ivory text-ink`) med menyrader enligt ovan, länk "Hela menyn".
5. **Bokning** – mörk sektion (`bg-ink text-ivory`), stegindikator, ett steg i taget.
6. **Öppettider & kontakt** – mörk sektion, tre kolumner på desktop, tunna avdelare.
7. **Footer** – `bg-ink`, små versaletiketter.

## Rörelse
- Rubriker: fade + lätt blur in vid scroll (t.ex. `BlurText` från React Bits, eller egen `IntersectionObserver` + Tailwind-klasser).
- Bildzoom på hover i menykort: `transition-transform duration-700 hover:scale-105` inuti `overflow-hidden`.
- Stegbyten i bokningen: kort fade (300–500 ms).
- Allt animerat ska ha `motion-reduce:transition-none motion-reduce:animate-none`.

## Bilder
- Källa: Unsplash (sök "fine dining", "restaurant interior dark", "plated dish", "wine glass candle").
- Optimera: WebP, max ~1920 px bred för hero, `loading="lazy"` på allt utom hero.
- Beskrivande `alt` på innehållsbilder, `alt=""` på rent dekorativa.

## Admin (mvc)
Samma typsnitt och färger, men funktionellt: ljus bakgrund (`bg-ivory`), tabeller med tunna avdelare, tydliga statusfärger för bokningar (dämpade toner, inte neon). Läsbarhet går före stämning.

## Inspiration
- Awwwards – kategori restauranger och hotell
- Godly (godly.website)
- Dribbble – "fine dining website"
- Komponenter: React Bits (endast subtila effekter), Aceternity UI (sparsamt), Uiverse (formulärelement till MVC)

# Designsystem – Restaurang Luna

**Känsla:** exklusiv, lugn, "fine dining". Mer som ett hotell eller en stjärnkrog än en snabbmatskedja. Lugnt och återhållsamt: hellre för lite än för mycket.

## Principer
1. **Luft.** Generösa marginaler (`py-24`/`py-32` mellan sektioner), lite innehåll per skärm, max textbredd `max-w-prose`.
2. **Typografi bär designen.** Serif för rubriker, ren sans-serif för brödtext, små versaletiketter med brett teckenavstånd.
3. **Dämpad palett:** elfenben, nästan svart och en enda accentfärg (mässing).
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

  --color-ivory: #f7f3ec;   /* ljus bakgrund */
  --color-sand:  #e9e1d3;   /* sekundär ljus yta, avdelare på ljus bakgrund */
  --color-ink:   #1c1a17;   /* text, mörk bakgrund */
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

Kontrastregel: `text-brass` på `bg-ivory` klarar **inte** AA för brödtext – använd mässing bara för dekor, linjer, små versaletiketter på mörk bakgrund och hover-tillstånd. Brödtext är `text-ink` eller `text-smoke` på ljust, `text-ivory` på mörkt.

## Typografisk skala

| Användning | Klasser |
|---|---|
| Hero-rubrik | `font-display font-light text-6xl md:text-8xl` |
| Sektionsrubrik | `font-display font-light text-4xl md:text-5xl` |
| Underrubrik | `font-display text-2xl` |
| Etikett/eyebrow | `font-sans text-xs uppercase tracking-[0.4em] text-brass` |
| Brödtext | `font-sans font-light text-base leading-relaxed text-smoke` |
| Pris i meny | `font-display text-xl tabular-nums` |

## Komponenter

**Primär knapp (på mörk bakgrund)**
```
border border-ivory/60 px-10 py-4 text-xs uppercase tracking-[0.3em] text-ivory
transition-colors duration-500 hover:bg-ivory hover:text-ink
focus-visible:outline focus-visible:outline-1 focus-visible:outline-offset-4 focus-visible:outline-brass
```
**Primär knapp (på ljus bakgrund):** samma men `border-ink text-ink hover:bg-ink hover:text-ivory`.
**Dekorlinje:** `h-px w-16 bg-brass`.
**Formulärfält:** endast underlinje – `border-0 border-b border-ink/30 bg-transparent py-3 focus:border-brass focus:ring-0`, etikett som eyebrow-stil ovanför.
**Menyrad:** namn och pris på samma rad med prickad/tunn linje emellan, beskrivning i `text-smoke` under.
**Stegindikator (bokning):** fyra numrerade steg i versaletiketter, aktivt steg i `text-ink` med mässingslinje under, övriga `text-smoke`.

## Sidstruktur (web, en sida)
1. **Navigering** – transparent över hero, blir `bg-ivory/90 backdrop-blur` vid scroll; logotyp i `font-display`, länkar som eyebrow-stil, "Boka bord"-knapp till höger.
2. **Hero** – helskärmsbild + `bg-ink/60`-overlay, eyebrow "Stockholm", rubrik, mässingslinje, knapp "Boka bord".
3. **Om oss** – två kolumner: text + bild, mycket luft.
4. **Meny** – populära rätter från `GET api/menu/popular`, menyrader enligt ovan, länk "Hela menyn".
5. **Bokning** – mörk sektion (`bg-ink text-ivory`), stegindikator, ett steg i taget.
6. **Öppettider & kontakt** – tre kolumner, tunna avdelare.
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

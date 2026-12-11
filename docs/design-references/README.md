# Design references

Put inspiration images here (PNG, JPG or WebP). They show mood and layout;
[the design system](../03-designsystem.md) decides colors, fonts and components.

Images in this folder are ignored by git, since they are usually other people's work.
Images used on the site itself belong in `web/`, not here.

Name files by section and device: `hero-desktop.png`, `booking-mobile.png`, `menu-desktop.png`.

## Notes

Say what to take from each image and what to ignore.

| Image | Use | Ignore |
|---|---|---|
| _Example: `hero-desktop.png`_ | _Spacing, heading placement, dark overlay_ | _Colors, logo_ |

## Website reference: Qissa

<https://www.qissa.co.uk/> (viewed December 2026). Use it for mood, layout and motion.
Do not copy its images, text, logo or code.

| Take | How it applies to Luna |
|---|---|
| Full-screen hero video under a dark overlay | Slow, dark video or photo; still image for reduced motion |
| Large, light serif headings with one phrase in gold | `font-display font-light`; `text-brass` phrase on `bg-ink` only |
| Small spaced label with a thin line above headings | Eyebrow style from the design system |
| About section: tall photo left, text right | Same on desktop; stacked on mobile |
| Signature dishes drifting slowly sideways | Pause control, swipe on mobile, static for reduced motion |
| Photo tiles for dishes that zoom slightly on hover | Optional; `duration-700 hover:scale-105` |
| Header that darkens on scroll, booking button always visible | Same, in ink with a bordered button |
| Headings fade and rise about 1 s as they scroll into view | 500–700 ms, fade and short rise |

Ignore:

- Navy palette, gold gradients, pill buttons and glowing shadows
- Starfield over body text and the scrolling word band
- The page length (12 sections); Luna keeps its planned sections
- Content that stays invisible until its scroll animation runs: Luna's text must show without it

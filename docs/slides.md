---
order: 75
icon: play
label: Slides
---
# Presenter Slides

Each module has a self-contained slide deck. They open in the browser, work offline (no
internet needed once the page loads), and print straight to PDF. Present from the site, or
download the repo and open the HTML files directly.

| Deck | Covers |
|---|---|
| [Welcome & the Roastery Tour](slides/welcome.html) | The day, the domain, the checkpoint system |
| [Module 1 — Fundamentals](slides/module-1.html) | Route groups, binding, `TypedResults`, filters, OpenAPI |
| [Module 2 — Data & Validation](slides/module-2.html) | EF Core, DTOs, validation, `ProblemDetails`, paging |
| [Module 3 — Security](slides/module-3.html) | Identity, JWT, policies, resource authz, hardening |
| [Module 4 — Production Readiness](slides/module-4.html) | Caching, background work, resilience, health, tests |
| [Module 5 — Shipping](slides/module-5.html) | Aspire, containers, versioning |
| [**Print all decks**](slides/print-all.html) | Every slide stacked, one per page, for a single combined PDF |

## Presenting

Bullet points **build in** one at a time: each press of <kbd>→</kbd> reveals the next
bullet on a slide, then advances to the next slide. Deep links and the print view show
every bullet at once.

The decks are driven entirely by the keyboard:

| Key | Action |
|---|---|
| <kbd>→</kbd> <kbd>Space</kbd> | Next slide |
| <kbd>←</kbd> | Previous slide |
| <kbd>Home</kbd> / <kbd>End</kbd> | First / last slide |
| <kbd>g</kbd> | Overview grid (click a slide to jump) |
| <kbd>s</kbd> | Speaker notes |
| <kbd>t</kbd> | Light / dark theme |
| <kbd>f</kbd> | Fullscreen |
| <kbd>p</kbd> | Print (use your browser's "Save as PDF") |
| <kbd>?</kbd> | Keyboard help |

Slides deep-link by number (`…/module-1.html#5`), so you can hand out a link to a specific
slide, and a refresh keeps your place. On a touch screen, swipe left and right.

## Making a PDF handout

For one deck: open it, press <kbd>p</kbd> (or your browser's Print), and choose **Save as
PDF** — the print stylesheet lays every slide out one per page. For the whole set at once,
open [Print all decks](slides/print-all.html) and use its **Print / Save as PDF** button.

## Editing the decks

The decks are edited by hand; there is no build step. Each slide exists in three places, so
make the same change in all of them:

1. The deck, `docs/slides/<deck>.html`. Each slide is one `<section>`, with its speaker notes
   in `data-notes`.
2. `docs/slides/print-all.html`. Copy the whole changed `<section>` over the old one. The
   sections must stay identical to the decks.
3. The PowerPoint version, `docs/slides/pptx/<deck>.pptx`: the same text, code line breaks and
   notes.

Style rules are repeated inside every HTML file, so a CSS change goes into all of them.

Keep code lines under about 80 characters. Longer lines are cut off at the right edge of a
portrait PDF. Check a changed slide at 1280×720 and in the browser's print preview.

## Changing the logo

The logo is an inline `<svg class="logo">` in each HTML file: on the title slides, in each
deck's footer and in the print page's toolbar. Replace every copy with your own SVG, and use
`currentColor` for fills and strokes so it adapts to light and dark. The PowerPoint decks use
pictures of the logo instead; replace those in PowerPoint.

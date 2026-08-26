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

## Presenting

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

Open a deck, press <kbd>p</kbd> (or your browser's Print), and choose **Save as PDF**. The
print stylesheet lays every slide out one per page.

## Editing the decks

The decks are generated from a single source so they stay consistent. Edit the content in
`slides-src/build.py` and regenerate:

```bash
python3 slides-src/build.py
```

This rewrites the HTML files in `docs/slides/`. There are no build dependencies beyond
Python 3.

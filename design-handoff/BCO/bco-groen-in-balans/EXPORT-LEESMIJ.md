# Bco — ontwerpvariant "groen in balans"

Export van het ontwerp-prototype voor bouwenconstructie.be (stand: 23 december 2026).

## Wat zit erin
- `src/` — de volledige broncode (TanStack Start, React, Tailwind CSS v4).
  - `src/styles.css` — design tokens (merkkleur #00532D) en eigen utilities (`green-plane`, `joint`, `page-title`, `action-link`, `eyebrow`, `container-site`).
  - `src/routes/` — de pagina's: Home, `/Projects`, `/Projects/ProjectBySlug/<slug>`, `/References`, `/References/ReferenceBySlug/<slug>`, `/Contact`.
  - `src/components/` — header, footer, mobiele belknop, titelvlak, projectdetail, kubuslijnen uit het logo.
  - `src/lib/site.ts` en `src/lib/projects.ts` — bedrijfsgegevens en projectinhoud.
- `media/` — de echte beeldbestanden (logo's, projectfoto's, openingsvideo).
- `docs/` — de ontwerp- en inhoudsafspraken (stijl, schrijfregels, technische eisen).
- `AGENTS.md` — projectregels voor wie aan de code verder werkt.

## Belangrijk
- De bestanden `src/assets/*.asset.json` zijn verwijzingen die alleen binnen Lovable werken. Buiten Lovable gebruikt u de bestanden met dezelfde naam uit `media/`.
- Het contactformulier is enkel een ontwerp: het verzendt niets. Het wordt later aangesloten op de ASP.NET MVC-site.
- `[AAN TE VULLEN]` markeert ontbrekende inhoud. Verzin geen cijfers, getuigenissen, prijzen of certificaten.
- Merknaam: Bco (niet volledig in hoofdletters, niet "Bco Aannemingen").

## Lokaal starten
`bun install` en daarna `bun run dev`.

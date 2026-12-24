<!-- Promoted from design-handoff/DESIGN.md.gl-v2-draft.md on 2026-09-23: gl-v2 is the confirmed
     admin-shell direction (see PRODUCT.md, Capabilities and Constraints). Rollout is still
     incremental — pages not yet ported to gl-v2 (`*V2.cshtml`, `useGlV2Layout`) still render the
     legacy Porto-theme shell described in git history / the old design system, until migrated.
     This file is the design authority for any gl-v2 surface and for all new work going forward;
     the draft file remains at design-handoff/DESIGN.md.gl-v2-draft.md as the live editing copy
     kept in sync with this one during rollout. -->

---
name: CPM — Group LN (gl-v2)
description: Floating-card icon-rail admin shell for CPM — the confirmed direction, rolling out one page at a time
colors:
  bg: "#F2F5EF"
  surface: "#ffffff"
  ink: "#2C3B2A"
  muted: "#5a6b58"
  muted-soft: "#4A5B48"
  primary: "#00532D"
  primary-tint: "#D6E5CC"
  accent-sage: "#7A9E6E"
  gold: "#C9A96E"
typography:
  display:
    fontFamily: "Playfair Display, 'Times New Roman', Georgia, serif"
    fontSize: "19px"
    fontWeight: 500
    lineHeight: 1.25
    letterSpacing: "normal"
  body:
    fontFamily: "'IBM Plex Sans', -apple-system, 'Segoe UI', Helvetica, sans-serif"
    fontSize: "15px"
    fontWeight: 500
    lineHeight: "normal"
    letterSpacing: "normal"
  label:
    fontFamily: "'IBM Plex Sans', -apple-system, 'Segoe UI', Helvetica, sans-serif"
    fontSize: "10.5px"
    fontWeight: 500
    lineHeight: 1
    letterSpacing: "normal"
rounded:
  sm: "8px"
  md: "12px"
  lg: "16px"
  pill: "999px"
spacing:
  xs: "6px"
  sm: "10px"
  md: "14px"
  lg: "18px"
  xl: "22px"
components:
  rail-item:
    backgroundColor: "{colors.surface}"
    textColor: "{colors.ink}"
    rounded: "{rounded.md}"
    size: "48px"
  rail-item-active:
    backgroundColor: "{colors.primary}"
    textColor: "{colors.surface}"
    rounded: "{rounded.md}"
    size: "48px"
  button-primary:
    backgroundColor: "{colors.primary}"
    textColor: "{colors.surface}"
    rounded: "{rounded.sm}"
    height: "36px"
    padding: "0 16px"
  button-sage:
    backgroundColor: "{colors.accent-sage}"
    textColor: "{colors.surface}"
    rounded: "{rounded.sm}"
    height: "36px"
    padding: "0 16px"
  flyout-panel:
    backgroundColor: "{colors.surface}"
    textColor: "{colors.ink}"
    rounded: "{rounded.lg}"
    width: "262px"
  mobile-menu-item:
    backgroundColor: "transparent"
    textColor: "{colors.ink}"
    rounded: "10px"
    padding: "13px 10px"
  mobile-menu-item-expanded:
    backgroundColor: "{colors.primary-tint}"
    textColor: "{colors.primary}"
    rounded: "10px"
    padding: "13px 10px"
---

# Design System: CPM — Group LN (gl-v2)

> **Vóór je nieuwe pagina-CSS schrijft: grep dit bestand eerst op het zelfstandig naamwoord.**
> "Ik gebruik DESIGN.md" beschermt enkel tegen een fout die je actief opzoekt — niet tegen het
> opnieuw uitvinden van iets dat hier al staat. Een bespoke, zelfgebouwde oplossing kan werken en tóch
> verkeerd zijn: `ChangeOrderDetailV2.cshtml` kreeg ooit een eigen `.gl-v2-co-actionbar`
> (`position:sticky;bottom:0`) die in de meeste gevallen prima oogde, maar bij een korte kaart niet
> onderaan bleef hangen — exact het probleem dat `.gl-v2-form-actionbar` (zie "Actiebalk voor
> formulieren" hieronder) al voor de hele app had opgelost, mét de reden waarom in de tekst erbij.
> Dezelfde logica geldt voor elk ander projectwijd onderdeel: **modal**, **tabbar**, **badge**,
> **melding/notice**, **stappenplan**, **select/dropdown**, **KPI-kaart**, **menu/⋯-paneel**, … —
> zoek het woord op vóórdat je iets nieuws tekent, ook als je eigen versie "gewoon lijkt te werken."

> **Waar staat een pagina?** Views/ heeft 15 modulemappen: Account, Deadlines, DocumentenCentrum,
> Home, Instellingen, Invoices, Klanten, Leveranciers, Marktanalyse, MijnTaken, Ondertekenen, Projecten,
> Search, Werfportaal en Shared. Binnen een module staat een pagina in een **functiemap** met dezelfde naam
> als de controller-partial: `Views/Projecten/Budget/BudgetIndex.cshtml` ↔ `ProjectenController.Budget.cs`
> (Projecten: Core, Clients, Units, Contracts, IncomingInvoices, ChangeOrders, Weather, Media, Docs,
> Insurances, Sales, Coordinatie, Invoicing, Budget; Instellingen: Algemeen, Facturatie, Budget, Marktdata;
> Klanten: Core, ClientAccount; Invoices: Core, Editor, Send; Leveranciers: Core).
> Een **satelliet-controller** woont in de map van zijn module: `Views/Instellingen/UserAdmin/`,
> `Views/Projecten/Issues/` (ProjectsIssuesController), `Views/Ondertekenen/SigningAdmin/`,
> `Views/Werfportaal/ContractorPortal/`. Gedeelde stukken blijven in `…/Partials/` en `…/Modals/`,
> projectwijde componenten in `Views/Shared/GlV2/`. Controllers en URL's veranderen hier niet door en
> doen gewoon `return View(model)`: `Helpers/CustomViewLocationExpander.cs` kent de functiemappen en de
> satellieten (een nieuwe naam hoort daar erbij). Zie `docs/archive/STRUCTUREREN_VOORTGANG.md`.

> **Waar staat gl-v2-CSS?** `gl-v2-tokens.css` en `gl-v2-shell.css` (enkel nog de shell-chrome: rail, flyout,
> topbar, body-kaart, knoppen, userbox, mobiel menu, breakpoints, snelactiebalk) staan in `wwwroot/css/`; de
> projectwijde componenten zijn er in okt. 2026 uitgelicht naar `wwwroot/css/gl-v2/`: `forms` (select,
> datumkiezer, tekstvelden), `modals`, `toasts` (+ blokkerende inline fout), `kpi`, `contextmenu`, `meldingen`
> (meldingenscherm, bel, snooze), `progress`, `projectcard` (+ grid, pin, snelacties-kaart), `forms-extra`
> (genummerde/contact-/zoekvelden, getal met eenheid, schakelaar), `page` (badges, tabbar, kaarten, actiebalk,
> tabel, detail-grid), `notices` (foutoverzicht 24, meldingskaders 25), `mobile-search`, `steps` (27).
> `_LayoutV2.cshtml` laadt ze in exact die volgorde, ná alle pagina-CSS; de regels over laadvolgorde en
> specificiteit hieronder gelden voor de hele familie. Waar dit document "gl-v2-shell.css" zegt bij een
> component, is dat bestand bedoeld. Pagina-eigen CSS blijft `gl-v2-<module>-<pagina>.css`.

> **Staande regel — elke nieuwe functie krijgt ook een help-artikel.** Zodra een nieuwe pagina of
> functie gebouwd wordt (gl-v2 of niet), hoort daar een artikel in het Helpcentrum bij op de juiste
> pagina/topic (zie "Helpcentrum — design-handoff punt 41" verderop voor hoe: frontmatter-velden,
> `parent:`/`treeOrder`/`treeLabel` voor de boom, `screens:` om het "?"-zijpaneel te koppelen).
> Geen losse to-do-lijst bijhouden — dit document is de ene plek waar "nog te schrijven" artikels
> instaan (zie "Nog te bouwen"/"Bewuste vereenvoudiging" onder Helpcentrum).
> **Lees vóór het schrijven altijd `HELP_SCHRIJFGIDS.md`** (toon, vaste opbouw, woordenlijst,
> bedrijfslogica, `[VRAAG: ...]`-regel). Het stappenplan hieronder gaat over de techniek, die gids over de inhoud.

> **Staande regel — elke pagina die je aanraakt, controleer je ook op gsm.** Bewerk je een pagina, partial of modal (nieuw of
> bestaand), check dan telkens of de gsm-weergave (≤ 767 px, ontwerpbreedte 390) overeenstemt met "Mobiele componenten
> (design-handoff 65a–g)" verderop: topbar = veilige zone + 56, snelactiebalk of formulier-actiebalk onderaan, tabs/filterpillen,
> bottom sheet i.p.v. keuzelijst, toasts bovenaan, raakvlakken ≥ 44, zijmarge 12. Gebruik de bestaande gl-v2-componenten en
> `var(--gl-v2-m-topbar-h)`; maak geen eigen gsm-variant. Wijkt de pagina bewust af, noteer dat bij de pagina in dit document.
> Verandert er door die controle iets aan wat de gebruiker op gsm ziet of doet (andere knop, andere plek, ander gedrag), dan pas je
> **ook het help-artikel** aan, volgens de staande regel hierboven en `HELP_SCHRIJFGIDS.md`; nieuwe schermafbeeldingen schrijf je op in
> `docs/archive/help/HELP_SCREENSHOTS.md` (niet meteen nemen). Pure maat- of kleurcorrecties zonder zichtbaar gedragsverschil vragen geen help-update.

> **Staande regel — foto's en documenten laden en uploaden altijd op dezelfde manier.** Toon, bewaar of upload je een foto of
> document (nieuw of aangepast), volg dan de sectie "Foto's en documenten — laden en uploaden" hieronder: skeleton tijdens het laden
> (gebeurt vanzelf), geen Storage-aanroep per rij in een lijst, bestanden via een gecachte proxy, uploaden via `GlV2/_Dropzone` en de
> gedeelde uploadmethoden. Wijk je ervan af, zeg dan waarom in de sectie.

> **Staande regel — elke nieuwe functie op een bestaande pagina krijgt ook een coachmark.** Een nieuw
> onderdeel op een pagina die gebruikers al kennen (nieuw zoekvak, nieuwe knop of kaart, een veld dat een
> andere taak overneemt) wordt aangekondigd met een coachmark, zodat niemand het toevallig moet ontdekken.
> Een volledig nieuwe pagina krijgt er geen: daar volstaat het help-artikel. Hoe:
> 1. De pagina zet `ViewData["CoachmarkPageKey"] = "<Module>.<Pagina>"` (bv. `Projects.Recalculation`). `_LayoutV2.cshtml`
>    laadt `coachmarks.css`, `_Coachmarks.cshtml` en `coachmarks.js`; zonder sleutel of zonder actieve coachmark gebeurt er niets.
> 2. Voeg een `CoachmarkDefinition` toe in `Models/Coachmarks/CoachmarkRegistry.cs`: `FeatureKey` (uniek,
>    `Module.Pagina.Functie`), `PageKey`, `TargetSelector` (een stabiel `id`, geen gegenereerde klasse),
>    `Title` (wat je kan doen, max. 5 woorden, niet "Nieuw"), `Message` (max. 2 zinnen met één concreet voorbeeld in `**vet**`,
>    Nederlands, geen jargon, geen uitroeptekens; zie "Coachmarks — design-handoff punt 58"), `Placement`, `ReleaseDate` (de opleverdatum) en `MaxShowDays` (30 tot 60).
>    Hoort een functie met meerdere onderdelen bij elkaar, gebruik dan een `SequenceKey` met oplopende `StepIndex`.
> 3. Het doelelement moet ook op telefoon bestaan of bewust ontbreken: `coachmarks.js` slaat een ontbrekend
>    doel stil over. Een coachmark blijft per gebruiker staan tot hij gesloten wordt of `MaxShowDays` verstreken is.
> 4. Vermeld het in het help-artikel van de pagina (de coachmark verdwijnt, het artikel blijft).
> Eerste toepassing: Nacalculatie, "Factuur zoeken" (`Projects.Recalculation.InvoiceSearch`).

## Overview

**Creative North Star: "The Elevated Rail"**

The confirmed direction for the CPM admin shell, sourced from a Claude Design wireframe
exploration (`design-handoff/CRM Menu Wireframes.dc.html`, options 2a/2b/2c/3a/3b/3e/4a) and
now replacing the prior near-flat, solid full-height green sidebar system page by page. gl-v2 is
composed of distinct floating white cards — an icon-only rail, a body card, hover/click flyout
panels — all resting on a warm sage-tinted page (`#F2F5EF`), each with its own soft ambient
shadow. A serif display face (Playfair Display) marks page titles and panel headers, breaking
from the prior system's Poppins-only rule; body and label text stay a humanist sans (IBM Plex
Sans). This pairing is drawn from the public groupln.be site's own brand voice, brought into the
admin tool for the first time.

Rollout is **incremental, one page at a time**, not a big-bang switch — see
`layout-experiment` branch history for scope and sequencing. A per-session
`gl_v2_preview` cookie (`LayoutPreviewController`) still gates preview access while migration is
in progress; only pages ported to gl-v2 (`*V2.cshtml`, `_LayoutV2.cshtml`, `useGlV2Layout`)
render this system — everything else keeps rendering the prior shell until it is migrated. Any
**new** screen or component should be built in gl-v2 from the outset; this file, not the prior
shell's conventions, is the design authority for new work. Deliberately still out of scope:
flyout pin-to-push, tablet inner-menu variants.

**Decided against:** the mockup's bottom-nav pattern (options 3a/3b's phone-width bottom bar) will
not be built. The topbar's quick-actions slot (see `_LayoutV2.cshtml`, filled per-page — e.g.
`IndexV2.cshtml` for Facturen) already surfaces page-level actions, and on phone width those stay
reachable through the hamburger menu. A separate bottom-nav would duplicate that path, so it's out
of scope permanently, not just deferred.

**Key Characteristics:**
- Floating-card identity: every distinct surface (rail, body, flyout, mobile menu) is its own
  white card with a soft shadow on a tinted page, never a flush/edge-to-edge panel.
- Icon-only rail (72px), no persistent text labels — labels surface via tooltip-on-hover and the
  flyout panel's own heading.
- Serif display type for anything that names a page or panel ("Dashboard", "Facturen - BCO",
  "Menu"); everything else stays the humanist sans.
- 8 / 12 / 16px radius scale, one step up from the current system's 7 / 14 / 16px scale.

## Colors

A single deep green (`#00532D`) over a warm sage-tinted page, distinct from the current system's
paler `#f5f5f8` — the tint itself carries more of the "grounded" identity than any one accent does.

### Primary
- **Deep Green** (`#00532D`): rail-item active state, primary buttons, flyout "current" link,
  expanded mobile-menu-item background text color, mobile topbar background.

### Secondary
- **Sage** (`#7A9E6E`): the "Boeken facturen"-class secondary action button — a muted, lower-
  emphasis green sibling to Primary, never used for a destructive or negative action.

### Tertiary
- **Gold** (`#C9A96E`): reserved for the active-tab underline pattern from the mockup's dashboard
  option (2a) — not yet built on any page in this pilot (no page with a tab strip has been
  implemented). Do not use it for anything else until a tabbed screen actually needs it. It is
  also, separately, the focus-ring color on every `.gl-v2-btn` (`:focus-visible`) — that usage
  predates this pilot's tab strip and stays as-is.
- **Warning** (`#8A6A32`, tint `#F6EEDC`): added in the 4j button-states refinement pass — the
  modal-confirm "irreversible but not destructive" tone (`.is-warning`, `.gl-v2-btn-warning`).
  Deliberately a separate token from Gold above: Gold is a decorative accent (tab underline, focus
  ring) at a light, jewelry-like saturation, while Warning is a semantic status color at a much
  darker, legible-as-text/legible-as-a-filled-button-background shade. Don't reach for Gold where
  Warning is meant, even though both read as "gold" at a glance.

### Neutral
- **Ink** (`#2C3B2A`): default text.
- **Muted** (`#5a6b58`) / **Muted Soft** (`#4A5B48`): secondary text, breadcrumb, icon-muted state.
- **Page Background** (`#F2F5EF`): the sage-tinted page behind every card.
- **Surface** (`#ffffff`): every card, flyout, and panel.
- **Primary Tint** (`#D6E5CC`): hover/active fill for flyout links, expanded mobile-menu items,
  topbar-icon chip background, avatar background.
- **Hairline** (`rgba(44,59,42,.12)`) / **Hairline Soft** (`rgba(44,59,42,.08)`): dividers.
- **Dashed** (`rgba(44,59,42,.18)`): the wireframe-placeholder dashed-border treatment, carried
  into real UI for genuinely-unresolved slots (e.g. the mobile topbar's search-icon stub, which
  is intentionally not wired to real search yet).

### Named Rules
**The Floating-Card Rule.** Every distinct navigational surface (rail, body, flyout, mobile menu
panel) is its own white, shadowed card — never a flush panel sharing an edge with the page
background. If two things visually touch with no gap and no shadow break between them, they are
the same card, not two.

## Typography

**Display Font:** Playfair Display (with 'Times New Roman', Georgia, serif fallback)
**Body/Label Font:** IBM Plex Sans (with -apple-system, 'Segoe UI', Helvetica, sans-serif fallback)

**Character:** The serif is reserved for naming something at the *page/panel* tier — a page title,
a flyout/mobile-menu panel heading, a company name inside a flyout title. It never appears on a
control (button, chip, nav item, form field), and it does not reach down into the *dense label*
tier either — see `.gl-v2-section-card-title` below. Everything that isn't a page/panel name stays
in the sans.

### Hierarchy
- **Display** (500, 19px, 1.25): topbar page title, mobile-menu panel title, flyout panel title
  (18px there — see Named Rule below).
- **Body** (500, 15px): mobile-menu item labels, primary button labels (600 weight there).
- **Label** (500, 10.5px, line-height 1): breadcrumb/subtitle text, rail tooltips (600, 12px).
- **Dense label** (700, 13px, sans): `.gl-v2-section-card-title` — a content card's own name
  ("Traject," "Klant," "Documentgegevens") *inside* a page that already has its own serif topbar
  title naming the page as a whole. Deliberately sans, not a drift — see Named Rule below.

### Named Rules
**The Naming-Only Serif Rule.** Playfair Display marks the name of the thing you're looking at —
a page, a panel, a person's company. It never appears on a control (button, chip, nav item, form
field). Reach for weight in the sans face for everything else.

**The One-Name-Per-Page Rule.** A page gets exactly one serif name: its own topbar title. Every
`<h2>` naming a content card *inside* that page (`.gl-v2-section-card-title`) stays sans/dense —
promoting it to serif would put 6-8 serif names on one screen (see Projecten/DetailV2's Traject/
Eenheden/Algemene gegevens/Voortgang/Facturatie/Documenten/Foto's cards), diluting "serif = the name
of the thing you're looking at" into "serif = any heading," which is exactly the genericization the
Naming-Only Serif Rule exists to prevent. `.gl-v2-empty-state-title` *is* serif despite sitting one
level down from a section card — that's a different situation, not a contradiction: an empty state
is its own small, self-contained announcement ("Nog geen traject") shown *instead of* the card's
content, closer in spirit to a panel's own naming moment than to a dense list of card labels a user
scans past on a populated page.

## Layout

Rail (72px, sticky) + gap (12px) + floating body card, all on a 12px page inset — every edge of
the composition sits 12px off the viewport, unlike the current system's edge-to-edge sidebar.

Body card: topbar (62px, hairline-bottom) + content area (20-22px padding, `#F7F9F5` background,
one shade cooler/lighter than the page's own `#F2F5EF` — a card's content area is not the same
tone as the page behind the card).

**Responsive:**
- **≥768px**: rail + flyouts, as above.
- **<768px** (phone breakpoint — matches the current system's own ≤767px convention): rail and
  flyouts hidden entirely. Topbar switches to solid Primary-green, white text, and shows, left to
  right: the real `groupln-logo.png` mark (32px box, 26px image, no background/border needed — it
  reads fine directly on the green topbar; was a dashed-border placeholder box before the real
  asset was wired in, 2026-09-21, same swap on `.gl-v2-rail-logo`), title + single-line subtitle
  (last breadcrumb crumb only, not the full trail), a spacer, a circular search-icon stub (34px,
  not wired to real search yet), and a circular hamburger trigger (34px) — see Mobile Topbar under
  Components. The
  userbox/avatar is **not** shown in the mobile topbar at all; the profile moved entirely into
  the mobile menu panel's footer (see Mobile Menu Panel). A page can also render a full-width
  "quick actions" bar pinned under the scrollable content, just above the safe-area — see Mobile
  Quick-Actions Bar under Components.

### Named Rules
**The 12px Inset Rule.** The whole rail+body composition sits 12px off every viewport edge at
desktop width. Nothing in gl-v2 is edge-to-edge except the phone breakpoint's body card, which
intentionally loses its radius/shadow and goes flush (see Elevation).

**The One-Line Topbar Rule.** A page's title and breadcrumb never wrap, never repeat the same
name/word twice between them, and the breadcrumb's last item is never the title itself — the title
answers "wát," the breadcrumb answers "wáár." Only the title, then the breadcrumb's middle segment,
truncate with an ellipsis and a tooltip; chips, actions, and the avatar never do. See "Topbar title &
breadcrumb — long names" under Components for the full rule set and its two applied examples.

**The Clickable-Crumb Rule (standing rule).** Every breadcrumb item that is *not the current page itself*
is a link — always, including the last item. The last crumb is normally the page itself and renders as
plain text, but a page that deliberately ends its trail at an *overarching* page (because repeating its own
title would break the One-Line Topbar Rule — e.g. `Projecten/Toevoegen`, title "Nieuw project", trail
`Dashboard / Projecten`) must not leave that last crumb dead. Mechanism: the action sets
`ViewData["BreadcrumbLastIsLink"] = true` next to its `ViewData["BreadcrumbNode"]`;
`BreadcrumbsViewComponent` hands it to `Views/Shared/Components/Breadcrumbs/Default.cshtml`, which then
renders the last node as a link too. Opt-in per action, so every page whose last crumb *is* the page keeps
plain text. Applied: `ProjectenController.SetToevoegenBreadcrumbV2` (`Projecten` → `Projecten/Index`); any
new gl-v2 page whose trail stops above itself sets the same flag.

## Elevation & Depth

Floating, not flat. Every card carries a real ambient shadow — the opposite of the current
system's near-flat, hairline-bordered philosophy. Depth communicates hierarchy: flyouts (which
float highest, over the body) get the strongest shadow; the body card itself gets a lighter one;
rail items get the lightest (`shadow-tile`).

### Shadow Vocabulary
- **Tile** (`0 1px 2px rgba(0,83,45,.06), 0 8px 18px -10px rgba(44,59,42,.28)`): rail items at
  rest.
- **Tile Active** (`0 2px 6px rgba(44,59,42,.22), 0 12px 26px -12px rgba(44,59,42,.5)`): the
  active rail item — a visibly heavier lift than the resting tile shadow.
- **Card** (`0 1px 2px rgba(0,83,45,.06), 0 22px 46px -26px rgba(44,59,42,.38)`): the body card,
  and any content card inside it (toolbar card, table card).
- **Flyout** (`0 1px 2px rgba(0,83,45,.06), 0 30px 60px -28px rgba(44,59,42,.45)`): flyout panels
  and the mobile menu — the strongest shadow in the system, reserved for things that float above
  the body card itself.

### Named Rules
**The Shadow-Ranks-Depth Rule.** Shadow strength is not decorative — it's a literal z-order cue.
Flyout > Card > Tile Active > Tile. Never give a resting element a stronger shadow than something
that's meant to visually float above it.

## Shapes

8 / 12 / 16px radius scale — one notch up from the current system's 7 / 14 / 16px. Rail items and
mobile-menu items use 10-12px (rounder than a plain content-chrome radius, since they're
navigation, matching the current system's own "navigation is rounder" instinct). Flyouts and the
mobile menu panel use the largest radius (16px) or, at phone width, none at all (the body card
goes flush/edge-to-edge below 768px — see Layout).

## Components

### Rail item
Eight defined states (design-handoff reference sheet, 48px tile, real size):
1. **Rest:** white fill, Tile shadow, Ink icon, no label.
2. **Hover:** fill → Hover Tint (`#EDF3E8` — distinct from Primary Tint `#D6E5CC`, a lighter mint
   reserved for hover only), icon → Primary. Tooltip appears after a 150ms delay, with a small
   triangle connector into the tile, not just a floating bubble.
3. **Active (current page):** Primary fill, white icon, Tile Active shadow, **plus a 3px gold
   stripe in the rail's own gutter** just left of the tile (`left:-8px`, 24px tall) — the "where
   you are" indicator. Not a tile border; it reads as a rail-level marker.
4. **Active + hover:** one step darker (`--gl-v2-primary-deep`, `#00401F`).
5. **Pressed:** shadow flips inward (`inset 0 2px 4px rgba(0,0,0,.15)`), icon shrinks 1px (19→18px).
6. **Keyboard focus:** gold outline, 2px offset — `:focus-visible` only, so a mouse click never
   shows it, only Tab.
7. **Badge (counter):** top-right circular badge, small red pill, "9+" past nine — component
   defined (`.gl-v2-rail-badge`) but not wired to a real count on any item yet.
8. **Disabled (no access):** grey fill/icon, no shadow, no hover — component defined
   (`.gl-v2-rail-item.is-disabled`) but not used yet; the rail currently hides no-access items
   entirely rather than showing them greyed out (see Do's and Don'ts).

### Named Rules
**The Flyout-Open-Is-Active Rule.** A trigger tile gets the exact same visual treatment (state 3
above, gold stripe included) for as long as its flyout is open — regardless of whether that item
is the actual current-page route. Two separate classes drive this: `.is-active` (server-rendered,
permanent, the real current page) and `.is-flyout-open` (JS-toggled on open/close, temporary).
Closing a flyout only ever removes `.is-flyout-open`; it must never touch `.is-active`.

### Flyout panel
- **Shape:** 262px wide, 16px radius, Flyout shadow.
- **Trigger:** hover (with a 250ms close-delay on leave) or click — click always ensures open,
  never toggles closed (a real mouse fires hover-then-click on the same interaction, and a
  toggle-on-click would immediately re-close what hover just opened).
- **Close:** outside click, Esc, or the 250ms mouseleave delay.
- **Position:** `position:fixed`, JS-positioned via the trigger's bounding rect — must render as a
  sibling of the rail in the DOM, never a descendant. The rail uses `position:sticky`, which
  creates its own stacking context; a fixed-position descendant of it gets trapped inside that
  context and can render behind unrelated content elsewhere on the page despite its own z-index.
  **Follow-up, real report ("flyout/tooltip renders under a project card"):** rendering the flyout
  as a sibling isn't the whole fix — `.gl-v2-rail-tooltip` (the hover label on each rail icon) is a
  genuine *descendant* of `.gl-v2-rail`, not a sibling, so it stayed exposed to the exact same trap.
  Root cause, precisely: `.gl-v2-rail`'s own `z-index` was `auto`, so its whole stacking context
  (tooltip included, however high the tooltip's own z-index) only won paint order against other
  page content by DOM position — any later-in-DOM `position:relative` element (a project/supplier
  card, a table row) tied and then beat it. Fixed at the source instead of per-descendant: `.gl-v2-
  rail` now carries an explicit `z-index: 20`, which promotes its whole subtree into CSS's
  numerically-ranked stacking tier — reliably above ordinary page content, still comfortably below
  real overlays (modals/toasts/quick-actions sheet, z-index 500+). This also retroactively covers
  any future rail descendant, not just the flyout/tooltip pairing that prompted it.
- **Current-selection highlight:** when a flyout lists per-company links (Leveranciers, Klanten,
  Facturatie) and one of them matches the page you're actually on (`issuerCompanyId` query value),
  that link gets `.is-current` (Primary fill, white text) — e.g. opening the Facturatie flyout
  while on the BCO invoices page highlights "BCO" in the list.

### Buttons
Design-handoff optie 4e ("KNOPPEN — DEFAULT · HOVER · ACTIEF · FOCUS · DISABLED"). Five families,
all sharing the same shape (`.gl-v2-btn`: 38px height, 8px radius, `0 16px` padding, 600 12px
sans) — only colors differ per family and per state. `:focus-visible` is identical across every
family: a 3px gold ring (`box-shadow: 0 0 0 3px var(--gl-v2-gold)`), placed after hover/active in
the stylesheet so it wins if both could apply; `:focus-visible` only, so a mouse click never shows
it, only Tab.

- **Primair** (`.gl-v2-btn-primary`) — the one emphasized action on a page (e.g. "+ Nieuwe
  Factuur"). Rest: Primary-green fill. Hover: one step lighter (`#006638`) + a soft green glow
  (`0 8px 18px -10px rgba(0,83,45,.75)`). Active: one step darker (`#003d21`), glow removed.
  Disabled: `#DCE4D7` fill, `#7C8C7A` text — not just a lower-opacity primary green.
- **Secundair** (`.gl-v2-btn-secondary`) — a real but lower-emphasis action sitting next to a
  Primary one (e.g. "Boeken facturen" beside "+ Nieuwe Factuur"), never destructive. Rest: white
  fill, Sage border, `#2F6038` text. Hover: Hover-tint fill, Primary border/text. Active: solid
  `#2F6038` fill and border, white text — the only family whose active state is a *different* fill
  color from its hover, not just a darker version of it. Disabled: white fill, hairline border,
  `#9AA898` text.
- **Tekstknop** (`.gl-v2-btn-text`) — lowest emphasis, e.g. "Annuleren" in a modal footer. Rest:
  transparent, Primary-green text, no border. Hover: `#E4EBDE` fill. Active: Primary-tint fill,
  `#003d21` text. Disabled: transparent, `#9AA898` text.
- **Icoonknop** (`.gl-v2-icon-btn`) — its own square family (38×38, not a `.gl-v2-btn` modifier),
  used for the topbar's Excel/PDF export triggers. Rest: white fill, hairline border, Primary-green
  icon. Hover: Hover-tint fill, Primary border (icon color unchanged — only the container reacts).
  Active: solid Primary fill, white icon — the only state where the icon itself inverts. Disabled:
  hairline-soft border, white fill, `#B6C1B4` icon. Previously used a *dashed* border as an
  intentional "not fully designed yet" marker (same convention as the mobile search stub) — that's
  gone now that this family has a real state set; a dashed border elsewhere in gl-v2 still means
  "acknowledged placeholder," just not here anymore.
- **Verwijderen** (`.gl-v2-btn-danger`) — destructive actions only. Rest: white fill,
  `rgba(139,42,42,.4)` border, `#8B2A2A` text. Hover: `#F8EBEB` fill, solid `#8B2A2A` border. Active:
  solid `#8B2A2A` fill, white text. Disabled: white fill, hairline border, `#9AA898` text — same
  disabled treatment as Secundair/Tekstknop, deliberately not a "greyed-out red" that could still
  read as dangerous.

### Rij-acties in een lijst of tabel — chevron in rust, acties bij hover (referentie: Projecten/Issues, okt. 2026)
**Zo ziet elke tabel/lijst met acties er projectwijd uit** (Niels, 26/10/2026; referentie is Projecten/Issues, daar zijn maat en gedrag goed):
in rust zijn de iconen **verborgen**; staat de rij in hover (of `:focus-within`), dan kleurt de rij in `--gl-v2-hover-tint` en verschijnen de
acties; **kan de rij doorklikken, dan staat in rust een chevron naar rechts** (`ph-caret-right`) die bij hover plaatsmaakt voor de acties.
Een rij zonder doorklik toont in rust niets in die cel.

Component (shell: `gl-v2-shell.css`, vóór `.gl-v2-btn`; JS: einde `gl-v2-shell.js`):
```html
<tr|div class="gl-v2-listrow" data-row-href="/url/van/detail">          <!-- div-rijen: .gl-v2-listrow; <tr> hoeft niet; data-row-href enkel als de rij doorklikt -->
  <td|span><span class="gl-v2-rowact">
    <i class="ph ph-caret-right gl-v2-rowact-chev" aria-hidden="true"></i>   <!-- weglaten als de rij niet doorklikt -->
    <span class="gl-v2-rowact-btns">
      <a class="gl-v2-icon-btn" title aria-label><i class="ph ph-pencil-simple"></i></a>
      <form …data-bv-*><button class="gl-v2-icon-btn is-danger" title aria-label><i class="ph ph-trash"></i></button></form>
    </span>
  </span></td|span>
```
Acties zijn gewoon `.gl-v2-icon-btn` (32×32 binnen `.gl-v2-rowact-btns`, icoon 15px, gap 4px, `is-danger` hover `#F8EBEB`/`#8B2A2A`);
de actiecel krijgt een vaste breedte (±140px voor 3 acties, 168px bij 4) en geen verticale padding, zodat de rijhoogte bij hover niet verspringt. **De knoppen staan met `visibility:hidden` gereserveerd (niet `display:none`) en de chevron ligt er in rust absoluut bovenop** (`.gl-v2-rowact{position:relative}`), zodat de breedte van de actiecel altijd gelijk is aan de knoppen en een kolom/rij nooit verspringt bij hover, ook niet als DataTables de kolombreedte uit de inhoud afleidt (Facturen sprong ondanks een vaste breedte van 278px). Zonder hover-apparaat
(`@media (hover:none)`) zijn de acties altijd zichtbaar en is de chevron weg. `data-row-href`: klik buiten links/knoppen/formulieren/tekstselectie navigeert.
**Geen eigen `.gl-v2-row-action`-kopieën meer** voor nieuwe pagina's; `.gl-v2-row-action` is het oude compacte recept (26/28px) en moet verdwijnen.

**Paginering** (`.dt-paging` / `.gl-v2-auto-pg`): knoppen 28×28, radius 7, 6px gap, info links ("10 van 37 uitvoeringen", 11.5px) — gelijk aan Issues. Leveranciers/Facturen/Klanten
gebruiken 30×28 (`gl-v2-leveranciers.css`, `gl-v2-invoices.css`): 2px breder, bij de eerstvolgende pass op 28 zetten.

**Omgezet naar dit patroon (26/10/2026, nog niet browser-getest):** Instellingen › Vacatures, Trajectsjablonen, Puntmeldingen (schema's), Bouwindexen, Prijsreferenties,
Referentieprojecten, Blog (index + blokken/FAQ), Kostprijs, Activiteiten; Facturen, Klanten, Leveranciers (index + details); Projecten › Issues, Budget (versies, oppervlakte-/gevelrijen,
gegevens, params), bijbestellingen, Traject (tabel + tijdlijnrij), Coördinatie (regie), Contacten, foto-secties.
- *Facturen/Klanten/Leveranciers/Details:* de acties behouden hun eigen `.gl-v2-row-action`-anker (wordt ook gekloond in het "···"-menu/bottom sheet en de mobiele kaarten), maar de CSS trekt die gelijk met het icoonknop-recept (32px, hairline). Hover-patroon vanaf 1200px (Facturen, tot 7 acties, cel 278px) resp. 1024px (de rest); daaronder blijft het "···"-menu. Facturen-tabel staat in een `<form>`, daarom heeft `gl-v2-invoices.js` een eigen rijklik-handler (de shell-handler negeert klikken binnen een form).
- *Doorklikrij met eigen detail-url:* Budget-versietabel gebruikt `data-detail-url` (bestaande JS) i.p.v. `data-row-href` om dubbel navigeren te vermijden.
- *Pagina's met inline-bewerkformulieren* (Bouwindexen, Prijsreferenties, Kostprijs, Activiteiten): Opslaan/Annuleren blijven `.gl-v2-row-action`; dat is bewust geen hover-actie.

**Bewust nog niet omgezet:** rij-acties die op mobiel in JS naar kaarten gekloond worden en 4+ acties hebben (`DetailClientsV2`, `DetailContractsV2`, `DetailUnitsV2`, `_ChangeOrdersRowV2`, `DetailInsurancesV2`, documententabel, `_CoordinatieV2Schijven`) — blijven "···"-menu tot de kaartbouwers in `gl-v2-projecten-detailclients/-contracts/-detailunits.js` herwerkt zijn; documentenpaneel-voettekstknoppen (geen lijstrij); inline-formulierrijen (budgetwizard-chips, referentie overnemen, `js-pt-edit` in Verslagen/Edit).

**"Meer acties" (···) die wel altijd zichtbaar is** (`.gl-v2-icon-btn.js-gl-v2-menu-trigger` in een rij): 32×32 en rechts in de laatste kolom (regel in `gl-v2/buttons.css`, geen eigen CSS per pagina). Het icoon is projectwijd `ph-dots-three-outline`.

**Verwijderen vraagt altijd een bevestiging** (zie ook de bvBevestigd-regel: nooit `data-bv-ok` als "al bevestigd"-vlag, dat is het knoplabel). Audit 26/10/2026 herstelde ontbrekende bevestigingen bij: Budget gegevens-lijnen en aankoopdelen, foto-sectie verwijderen/foto vervangen (native `confirm()` → `GlV2Dialog.confirm`), dossier-checklistitem, dossier-mijlpaal ontkoppelen, borg-vrijgave ongedaan maken, inhouding-afhandeling ongedaan maken. Rijen in formulieren die pas bij Opslaan definitief verdwijnen (betaalgroep-schijven, tarieven, ruimtes, termijnen, offerteregels, …) hebben bewust geen modal. Archiveren/Herstellen (Prijsreferenties) is omkeerbaar en vraagt er geen.

### Gedeelde componenten uit de CSS/JS-consolidatie (26/10/2026) — gebruik die, schrijf geen kopie
Volledig plan en voortgang: `E:\TFS\docs/archive/CSS_CONSOLIDATIE_PLAN.md`. Regel: een pagina schrijft geen eigen versie meer van wat hieronder staat; alleen een echte variant blijft in de pagina-CSS.

**Laadvolgorde in `_LayoutV2.cshtml` (belangrijk voor specificiteit):** libs → `gl-v2/filters.css`, `gl-v2/skeleton.css`, `gl-v2/list.css` → `@RenderSection("PageStyle")` (pagina-CSS, incl. DataTables-CDN-CSS) → tokens → shell → `gl-v2/*.css` componenten → `gl-v2/page.css` → `gl-v2/datatable.css`, `gl-v2/check.css`. Een gedeeld bestand dat een paginavariant moet laten winnen laadt VÓÓR de pagina-CSS (filters, skeleton, list); een gedeeld bestand dat DataTables/Bootstrap moet overschrijven laadt NA de pagina-CSS (datatable). `:where()` is hier niet geschikt (forms.css/DataTables winnen dan).

**Twee lessen over verhuizen van CSS:**
1. Verhuis nooit een regel waarvan paginavarianten bestaan: een gedeelde regel lekt zijn extra eigenschappen naar pagina's die er maar één van overschrijven (`.gl-v2-filters-grid{max-width:480px}` maakte de Leveranciers-filterbalk smal en gecentreerd). Enkel consolideren wat in álle bestanden exact identiek is; een variant blijft per pagina volledig.
2. Controleer regels die op bronvolgorde leunen: `.gl-v2-filters-card` overschreef `.gl-v2-toolbar-card` alleen doordat het later in hetzelfde bestand stond; na het verhuizen won de pagina-regel. Opgelost met specificiteit (`.gl-v2-filters-card.gl-v2-filters-card`).

| Component | Bestand | Wat |
|---|---|---|
| Filterbalk + toolbar-kaart | `css/gl-v2/filters.css`, `js/gl-v2-filters.js` | `.gl-v2-filters-*`, `.gl-v2-toolbar-*`. JS: `#filters-toggle`/`#mobile-filters-toggle` openen `#filters-panel` (bottom sheet <768px met `#filters-panel-backdrop`, `#filters-show-btn` sluit, Esc sluit), per delegatie op `document`; `window.GlV2Filters.setOpen(bool)`. Per pagina blijft: de filters zelf, chips, tellers (`#filters-toggle-count`, `#filters-sheet-badge`), `#filters-show-count`. `.gl-v2-filters-grid` (2 kolommen, 1 op mobiel), `.gl-v2-toolbar-card` en `.gl-v2-toolbar-search` (min-width 180px) staan nu ook als basis in `filters.css` (12/11/2026: de "hersteld"-kopieën in 11 pagina-CSS-bestanden zijn weg). Wil een pagina andere kolommen, schrijf dan in je eigen CSS een eigen klasse (bv. `.gl-v2-pt-filters-grid { grid-template-columns: repeat(4, …) }`) en zet die naast `.gl-v2-filters-grid` in de markup: pagina-CSS laadt na `filters.css` en wint bij gelijke specificiteit. Kopieer die basisregels nooit meer naar een pagina-CSS. |
| Laadstaat | `css/gl-v2/skeleton.css` | `.gl-v2-loading-skeleton`, `-skeleton-box/-text/-footer/-cards/-card`, pulse-keyframes. De kolomindeling van `-skeleton-header/-row` is per entiteit (blijft in de pagina). |
| Foto laadt (skeleton) | `css/gl-v2/skeleton.css`, `js/gl-v2-img-skeleton.js` | Geldt voor **elke** `<img>` binnen `.gl-v2`, ook later toegevoegde (kaartlijsten, panelen) en bij een gewijzigde `src`: tot hij geladen is krijgt hij `.is-img-loading` (rustige shimmer), daarna `.is-img-in` (zachte fade); bij een fout `.is-img-error`. Niets per pagina doen. Een foto zonder vaste afmetingen krijgt `.is-img-min` (96 px) zodat het skeleton zichtbaar is. Geef een foto liefst vaste afmetingen of `aspect-ratio`, en `loading="lazy"` als hij onder de vouw staat. |
| DataTables-voettekst | `css/gl-v2/datatable.css` | `.gl-v2 .dt-info`, `.dt-paging` (knoppen 28×28, radius 7). Issues en Leveranciers-details hebben een eigen scope. |
| Selectievakje | `css/gl-v2/check.css` | `.gl-v2-check` (`<span class="gl-v2-check"><input type="checkbox" id=x><label for=x></label></span>`): vinkje, indeterminate (streepje), gouden focusring, disabled = neutraal, disabled+aangevinkt = goud ("verplicht meegetrokken"); `.is-solid` = disabled+aangevinkt blijft primair (bv. "al geboekt" in Facturen). Vervangt `.gl-v2-co-check`, `-inv-check`, `-ps-check` (Betalingsschijven) en `.checkbox-custom` in de Facturen-tabel. NIET dit component: `.gl-v2-ps-check` in Issues/SendV2 (native vakje in een tabelcel). |
| Instellingen-lijsten | `css/gl-v2/list.css` | `.gl-v2-list-head`, `-list-toolbar`, `-list-toolbar-spacer`, `-list-empty` (+`.t`/`.s`). Staat NAAST de paginaklasse (`class="gl-v2-list-head gl-v2-act-head gl-v2-act-grid--act"`): de paginaklasse houdt de `display:grid`-kolommen. Gebruikt door Activiteiten, Bouwindexen, Budgetreferenties (niet de leeg-staat), Kostprijs, Gebruikers. Inhoud/Automatisatie hebben een andere kopstijl (10px, .12em) en blijven eigen. |
| Toast (JS) | `js/gl-v2-shell.js` | `window.GlV2Toast.notify(tone, title, body)`; pagina-scripts: `var toast = (window.GlV2Toast && window.GlV2Toast.notify) || function () {};`. De varianten `toast(msg)` / `toast(title, body, tone)` zijn nog eigen. |
| Rij-acties | `gl-v2-shell.css` / `gl-v2-shell.js` | zie "Rij-acties in een lijst of tabel" hierboven (chevron in rust, `visibility`-gereserveerde knoppen bij hover, `data-row-href`). |

**Stap 7–9 (26/10/2026) — extra gedeelde onderdelen, alle in `css/gl-v2/list.css` (laadt vóór de pagina-CSS) tenzij anders vermeld:**
- `.gl-v2-blank` — groot leeg-staatblok (icoon 32px + vette titel 15px + grijze toelichting, padding 64/24). Staat NAAST de paginaklasse (`gl-v2-blank gl-v2-bf-blank`); een pagina met andere padding houdt enkel die ene regel (`.gl-v2-inh-sol-blank{padding:48px 12px}`, `.gl-v2-auto-none.is-big{padding:56px 24px}`). Gebruikt door Formules, E-mailtemplates, Blog/Vacatures/Sollicitaties, Trajectsjablonen.
- `.gl-v2-navlist` + `.gl-v2-navitem` — keuzelijst-items links (knop met `.l` code, `.n` naam, `.c` aantal; `is-active` = primaire tint + 3px accent), eerder `.gl-v2-act-lot`/`.gl-v2-kp-lot` (Activiteiten, Kostprijs; ook JS-gerenderd). `.gl-v2-ua-roleitem` en `.gl-v2-set-nav-item` zijn een afwijkende variant en blijven eigen.
- `.gl-v2-stack` — tekstkolom (titel + subregel) die de rij vult: `display:flex; column; flex:1; min-width:0; gap:2px`; `.is-tight` = 1px, `.is-loose` = 3px, `.is-flat` = geen gap. 32 elementen omgezet (Help, Budget, Facturen-aanmaken, Klanten, Projecten, Documenten, Units, Coördinatie, Dossiers, Verzekeringen, …).
- `.gl-v2-formscroll` — scrollende kolom van een formulierpagina (gap 16px, `.is-tight` = 14px).
  Toepassingsregel van de automatische omzetting: enkel een selector die nergens anders (ook niet in een media query) een regel heeft, en waarvan elke markup-plek een `class="…"`-literal is (bij een JS-concatenatie is overgeslagen). Risico: een omgezette `.gl-v2 .xxx`-regel had specificiteit 0,2,0 en kan nu van een andere regel van 0,1,0 verliezen die dezelfde eigenschap zet — controleer bij een visueel verschil eerst of de pagina een eigen `gap`/`flex` zet.
- NIET gedaan (onderzocht): leeg-staat/tabelkop in de ~45 andere bestanden (nauwelijks identieke blokken), badge/chip/tag/pill-familie (vormen verschillen per pagina), `.gl-v2-ellipsis` (compound selectors, 6 bestanden), de standalone/publieke CSS (`gl-v2-public.css`, `gl-v2-signing.css`, `gl-v2-pwa.css` laden niet via `_LayoutV2`, dus geen `list.css`).
- **JS:** `window.GlV2.byId(id)` (shell) vervangt de 12 lokale `$(id)`-kopieën (`var $ = window.GlV2.byId;`); `js/gl-v2-datatable.js` → `window.GlV2DataTable.language(entity, zeroRecordsHtml)` (Nederlandse DataTables-teksten) voor Facturen, Klanten, Leveranciers (`buildLanguage` is daar nog een éénregelige wrapper). Per pagina blijft: kolommen, sortering, `stateSave`, `infoCallback`, de lege-staat-HTML.

**Stap 10–11 (26/10/2026) — tokens en bestandsindeling:**
- Nieuwe tokens in `gl-v2-tokens.css`: `--gl-v2-radius-xs: 6px`, `--gl-v2-radius-s: 7px` (naast `--gl-v2-radius-sm: 8px`) en `--gl-v2-disabled-ink: #C0CABE`. Alle losse `border-radius: 6|7|8px` (225 plekken, 78 bestanden) en `#C0CABE` (12 plekken) in `gl-v2*.css` en `gl-v2/*.css` gebruiken nu `var(--gl-v2-radius-xs, 6px)` e.d. **met fallback**, want `--gl-v2-*`-tokens bestaan enkel binnen `.gl-v2`. Schrijf geen losse `border-radius: 6/7/8px` of `#C0CABE` meer. Niet vervangen: afwijkende radii (5px, 9px, 10px, 14px) en samengestelde waarden (`8px 8px 0 0`); `#8B2A2A`/`#F8EBEB` zijn al `--gl-v2-danger(-tint)` (stap 1).
- **`gl-v2-shell.css` is opgesplitst in volgorde** (bronvolgorde en cascade ongewijzigd): `gl-v2-shell.css` (rail, flyouts, body/topbar) → `gl-v2/buttons.css` (knoppen, icon-btn, rij-acties) → `gl-v2/userbox-hamburger.css` → `gl-v2/mobile-menu.css` → `gl-v2/breakpoints.css` (tablet/telefoon-regels van de shell) → `gl-v2/quickactions.css` (snelactiebalk) → de bestaande componenten (`forms.css`, …). De `<link>`-volgorde in `_LayoutV2.cshtml` is de oude volgorde binnen één bestand: niet herschikken. Alleen `_LayoutV2` laadt `gl-v2-shell.css`.
- **`gl-v2-shell.js` is opgesplitst** (zelfstandige IIFE's, dus zonder gedragsverschil): `gl-v2-mobile-search.js` (GlV2MobileSearch) en `gl-v2-fields.js` (valuta, telefoon/gsm, spaties trimmen) laden direct na `gl-v2-shell.js`; die houdt rail/flyouts, topbar, toasts (`GlV2Toast`, `GlV2.byId`), keuzelijsten, datumkiezer, meldingskaders en de rijklik (`data-row-href`). Een nieuwe pagina-JS die `window.GlV2*` gebruikt moet na die scripts laden (PageScripts doet dat al).

**Overschakelen naar de gl-v2-layout (26/10/2026):** `BaseController.OnActionExecuting` zet `ViewData["UseGlV2Layout"]` (→ `_LayoutV2` via `Views/_ViewStart.cshtml`) als de cookie `gl_v2_preview` = "1" is, OF als de standaardinstelling `Layout:GlV2Default` (appsettings, standaard `false`) aanstaat en de gebruiker niet bewust voor klassiek koos (cookie "0"). `/LayoutPreview/On` zet de cookie op "1" (365 dagen), `/LayoutPreview/Off` op "0" (de link "terug naar klassiek" staat in het gebruikersmenu van `_LayoutV2`). `[CPMCore.Attributes.ClassicLayout]` op een controller of actie houdt die in de klassieke shell, ook als gl-v2 aanstaat: nu op `DocumentenCentrumController`, `ContractorPortalController` en `ContractorInviteController` (geen V2-versie / eigen doelgroep). Haal het attribuut weg zodra zo'n scherm een V2-versie heeft. Per pagina bestaat daarnaast `?classic=true` (acties met een `bool classic`-parameter) om de legacy-view van een gl-v2-pagina te tonen.

**Keuzelijst met zoekveld als multi-filter:** `GlV2ComboVm.ClearOnSelect = true` (`data-clear-on-select="true"` in `_GlV2Combo.cshtml`, afhandeling in `gl-v2-combo.js` `choose()`): het veld meldt de keuze (`gl-v2:combo-select`) en maakt zichzelf weer leeg; de pagina houdt de gekozen waarden bij als chips (Leveranciers › Activiteit; vervangt de Select2-lijst).

**Bevestigingsmodal:** de "al bevestigd"-vlag van `_BevestigModal.cshtml` heet `data-bv-bevestigd` (`dataset.bvBevestigd`), NIET `data-bv-ok` (dat is het knoplabel; als vlag gebruikt sloeg het script de modal over en verwijderde alles direct). Elke verwijderknop toont eerst de modal; herstelde plekken (26/10): Budget-lijnen/aankoopdelen, foto-sectie/foto vervangen, dossier-checklist/mijlpaal ontkoppelen, borg-vrijgave, inhouding-afhandeling.

**Shell-layout (desktop/tablet):** de rail (`.gl-v2-rail`) en het projectmenu-slot (`.gl-v2-project-menu-slot`) zijn `position:sticky` met `align-self:flex-start` en schermhoog (`100dvh − 24px`; 8px padding op 768–1399px → `100dvh − 16px`), zodat ze meeschuiven en nooit hoger zijn dan het scherm (zonder `align-self` stretchen ze mee tot de paginahoogte en doet sticky niets). Rail: `min-height` (geen overflow, tooltips staan buiten de rail); Instellingen en Help zijn de laatste twee items, de spacer staat erna. De gap tussen rail en inhoud is 12px: `.gl-v2-flyouts{display:contents}` (de wrapper was een lege flex-item die een tweede gap veroorzaakte).

**Mobiele zoekbalk (GlV2MobileSearch, kind "page"):** de vastgezette zoekbalk laat géén lege plek achter op de oorspronkelijke plek (spacer is 0 hoog, enkel scrolldoel met `scroll-margin-top` = hoogte balk); de pagina krijgt tijdens het zoeken bovenaan evenveel `padding-top` als de balk hoog is via `--gl-v2-pinned-h` (gezet door het script op `<html>`, gebruikt in `gl-v2/mobile-search.css`: `body.is-searching .gl-v2-content`), zodat niets achter de balk verdwijnt. Boekjaar-dropdown (Facturen) op mobiel: backdrop + paneel verhuizen bij openen naar `.gl-v2` (verdedigend tegen afknippende voorouders; tokens blijven gelden binnen `.gl-v2`).

**Breadcrumbs (aanvulling):** Marktanalyse: Gemeenteanalyse/Vergelijkbare panden = `Dashboard / Marktanalyse` (sectie zonder eigen pagina, platte tekst); Projectdetail = `… / Marktanalyse / Gemeenteanalyse` met `BreadcrumbLastIsLink`. Help-artikel = `Dashboard / Help / {onderwerp} / {bovenliggende artikels uit de helpboom}` (onderwerp linkt naar het eerste artikel, laatste kruimel klikbaar). Invoices/Detail: `SetDetailBreadcrumb` zet `BreadcrumbLastIsLink` (de index-kruimel draagt de `issuerCompanyId`-filter mee). BudgetPdfOpmaken/BudgetExcelOpmaken: `… / Budgetten / {versie} / Resultaat` via `SetBudgetOpmakenBreadcrumb` (laatste kruimel klikbaar; de titel "… opmaken" wordt niet herhaald).

### Punten, lijst op tablet (design-handoff 70k/70l/70m, 11/12/2026, niet in de echte app getest)
Bereik 768–1399.98px. `css/gl-v2-projecten-punten-tablet.css` + `js/gl-v2-punten-tablet.js` (klassen `gl-v2-pttb-*`), bovenop de bestaande DataTable: de tabel en KPI-kaarten zijn verborgen, de rijen worden uit hun `data-*` opgebouwd en filters/selectie lopen via `window.GlV2PuntenList`. Elementen die enkel op tablet bestaan krijgen `.gl-v2-pttb-only`; zet binnen de media query ook hun `display` (met `.gl-v2` ervoor). Het zijpaneel (400px) en de donkere selectiekop zijn de eerste toepassing van 71e/71d, nog niet als gedeeld component.

### Tablet componenten (design-handoff 71, 10/12/2026, niet in de echte app getest)
Bron: `design-handoff/Menu en toast design updates - CRM Tablet componenten.html`. Bereik 768–1399.98px; liggend = vanaf 1024px. Alles zit in `css/gl-v2/tablet.css` (laadt als laatste) en `js/gl-v2-tablet.js`; zet nieuwe tabletregels van de shell daar. **De linkerbalk (`.gl-v2-rail`) is op vraag van Niels niet aangepast.**

- **Projectmenu (71c):** het volledige paneel van 232px met rijen van 44px (de icoonkolom van 9b is op tablet weg). Liggend open, inklappen met ‹, openen met `#gl-v2-pm-toggle` in de kop; keuze in `localStorage` per pad zonder id's. `Compact = true` en de planning starten dicht. Staand: altijd een overlay met donkere laag, en de projecttabs (`.gl-v2-pm-tabs`) staan onder de kop.
- **Kop (71d):** 64px, raakvlakken 44px, titel 20px, geen paginaicoon, enkel de avatar.
- **Snelacties (71f):** geen balk onderaan of rechts. Dezelfde `@section MobileQuickActions` opent als paneel onder de bliksemknop (`#gl-v2-tb-qa`), zodat geen actie verdwijnt.
- **Meldingen (71e):** 12px onder de kop, gecentreerd, max. 440px.
- **Nog niet gebouwd:** zijpaneel 400px voor het detail van een rij, blad van onderen voor filters in staand formaat, contextmenu bij lang drukken, selectiekop, formulierkop met Annuleren/Bewaren, en "wisselen ▾" bovenaan het projectmenu. Pagina's die hun hoofdknop staand naar een ⋯-menu of onderbalk verplaatsen doen dat nog steeds.

### Mobiele componenten (design-handoff 65a–g "Mobiele componenten") — dé gsm-bouwstenen, vervangen de losse varianten uit 3, 40, 59, 61 en 64
Bron: `design-handoff/Menu en toast design updates – CRM Mobiele componenten.html`. Geldt voor elk gsm-scherm (≤ 767 px); de CSS staat
in `gl-v2/breakpoints.css` (topbar, zijmarge), `quickactions.css`, `toasts.css`, `page.css` (tabs, actiebalk), `pills.css`, `modals.css`.
Sinds 19/11/2026 doorgevoerd in de CSS; **niet in een browser getest** — controleer op 390 px (en 360/430).

- **Toestel en maten (65a):** ontwerpbreedte 390 (werkt 360–430). Viewport `viewport-fit=cover` en `theme-color #00532D` (staan in `_LayoutV2`/`_PwaHead`).
  Veilige zone boven altijd `env(safe-area-inset-top)`, nooit een vaste 47 px; onder `env(safe-area-inset-bottom)`. Achter de klok/het eiland
  staat nooit inhoud of een knop. Zijmarge en tussenruimte **12**. Achtergrond `#F2F5EF`, kaarten wit, radius **14**
  (op gsm staat `--gl-v2-radius-lg` daarom op 14). Raakvlak overal minimaal **44 × 44**, ook als het icoon kleiner is
  (36-ring + `::after` met `inset:-4px`).
- **Topbar (65b):** veilige zone + **56**, groen, token `--gl-v2-m-topbar-h`; sticky, krijgt schaduw bij scrollen, klapt niet in.
  Links één knop: terug (chevron in ring 36), logo op startschermen, × in een formulier of selectie. Titel Playfair **19**, één regel,
  afkappen met …; daarboven een kicker óf eronder een subregel, niet allebei. Rechts max. 2 ringknoppen: één contextueel (help, zoeken
  of ⋯) + menu altijd uiterst rechts. Binnen een project: titel met ▾ → bottom sheet met de andere secties (vervangt het groene
  uitklapblok). Formulier: rechts tekstknop "Opslaan" i.p.v. iconen. Selectie: donkere balk `#1F2A1E`.
- **Kopkaart, tabs, filterpillen (65c):** kopkaart enkel op detailpagina's (wit, avatar/icoon 52, naam 16/600, max. 2 chips, scrolt mee).
  Tabs = secties van hetzelfde ding: 48 hoog, actieve tab vet met gouden lijn 3 px, tellers in grijs bolletje, horizontaal scrollen met
  vervaging, plakken onder de topbar. Filterpillen = filteren in een lijst: 36 hoog, actief groen gevuld; **nooit als tabs gebruiken**.
  Geen groene uitklapblokken als navigatie.
- **Onderaan (65d):** snelactiebalk groen `#00532D`, 64 + veilige zone, 3–5 gelijke vakken (icoon 21 wit + label 10,5), altijd zichtbaar.
  Start = snel iets maken; lijst = wat je met de lijst doet + toevoegen; detail = wat je met dít ding doet. Max. één hoofdactie, witte pil
  met groen icoon, net vóór **Meer**; Meer opent altijd een bottom sheet. Formulier = geen snelactiebalk maar witte actiebalk met
  Annuleren + primaire knop (48 hoog, radius 12); bij toetsenbord schuift de actiebalk mee omhoog en verdwijnt de snelactiebalk.
- **Bottom sheet (65e):** vervangt keuzelijsten en bevestigingen op gsm: wit, radius **20** boven, grijper 36 × 5, titel 16/600, rijen min. **56**,
  onderaan Annuleren (50) + veilige zone, max. 90 % van het scherm (langer = scrollen in de sheet). Sluiten: vegen, overlay of Annuleren.
  Formuliermodals met invoervelden blijven op gsm volledig scherm (`modal-fullscreen-md-down`, zie Modals) — een sheet zou met het toetsenbord het venster halveren.
- **Kaarten, rijen, knoppen, typografie (65f):** kaart wit radius 14, kop 52 (icoontegel 28 · titel 14/700 groen · teller · link rechts);
  rij min. 56 (2 regels 64), hele rij tikbaar, chevron als ze opent; bedragen rechts met tabelcijfers, minbedrag "− € 982" groen;
  ronde knop 44 `#EDF2E8` met groen icoon; primaire knop 48/radius 12; tekstlink 600 13 groen met raakvlak ≥ 44; lijst afsluiten met "Alle 5 …" als rij van 48.
  Typografie: topbartitel Playfair 19, hoofdbedrag 26/600, naam in kopkaart 16/600, kaarttitel 14/700, tekst 14 (inhoud nooit < 12), meta 12 `#5a6b58`, kicker 10 hoofdletters.
- **Toasts op gsm (65g):** altijd bovenaan, **10 px onder de topbar** (`top: calc(var(--gl-v2-m-topbar-h) + 10px)`), nooit onderaan. Zes soorten,
  duur, stapelen (max. 3, nieuwste bovenaan, fouten altijd bovenaan) en sluiten (omhoog vegen; enkel een fout heeft ×) zoals Meldingen (4g). Veld- of formulierblokkerende
  fouten horen inline bij het veld (foutoverzicht), niet in een toast.
- **Gedrag dat JS + markup vraagt (19/11/2026, niet browsergetest):**
  - *Projecttopbar ▾:* `gl-v2-project-inner-menu.js` maakt van `.gl-v2-topbar-titles` een knop (gsm: role, tabindex, `aria-expanded`, caret via CSS); tikken opent de bestaande sectie-sheet. Het groene uitklapblok `.gl-v2-pm-phone` staat op `display:none` (de knop blijft in de DOM als verborgen trigger).
  - *Selectiemodus:* `window.GlV2Selection.set(aantal, { onCancel, label })` (gl-v2-shell.js) toont de donkere balk `.gl-v2-selbar`; 0 verbergt hem. Een pagina met eigen selectie roept dit aan bij elke wijziging. Aangesloten: Facturen-lijst (`gl-v2-invoices.js`). Andere selectiepagina's volgen volgens de staande regel.
  - *Formulier-topbar:* elke pagina met `.gl-v2-form-actionbar` krijgt op gsm `body.is-form-page`, een × i.p.v. de chevron en een tekstknop **Opslaan** (`.gl-v2-topbar-save`) die de primaire knop van de actiebalk indrukt (volgt `disabled`). Menu/help/zoek-stub zijn dan verborgen.
  - *Toetsenbord:* `visualViewport` zet `--gl-v2-kb-inset` en `body.is-keyboard-open`: de actiebalk staat op `bottom: var(--gl-v2-kb-inset)`, de snelactiebalk verdwijnt.
  - *Toasts:* `GlV2Toast.show({ tone: "busy" | "success" | "info" | "warning" | "danger", action, onAction, undo: true })` en `GlV2Toast.update(el, opts)` (bezig → succes). Duur 5 s / waarschuwing 8 s / ongedaan maken 8 s met afloopbalkje; fout en bezig blijven staan; tikken houdt vast; max. 3, nieuwste bovenaan, fout altijd bovenaan, derde enkel nog een rand; omhoog vegen sluit; enkel een fout krijgt een × (44). Een fout krijgt `role="alert"`.
  - Help: artikel "Werken met CPM op je gsm" (`HelpContent/aan-de-slag/werken-op-je-gsm.md`).
- **Tweede pas: exact het voorbeeld (19/11/2026, `.mx-*` uit de handoff-CSS):** snelactiebalk = 64 + veilige zone, 6px rondom, geen tussenruimte, elk icoon in een vak van 44 × 30 (radius 15), label 10,5/500, **hoofdactie = witte pil 52 × 32 met groen icoon en vet label** (`.gl-v2-mobile-quickaction-primary`, max. één per balk, `gl-v2-shell.js` zet hem net vóór Meer); sheet = overlay `rgba(31,42,30,.42)`, grijper 36 × 5 `#C9D1C5`, titel "Meer acties", onderaan **Annuleren** (50, `#EDEFEB`), het × is op gsm weg. Topbar = sticky (`.gl-v2-body{overflow:clip}` op gsm, schaduw via `body.is-scrolled`), padding `0 10px 0 8px`, gap 8, ringknoppen 44 met ring 36 (`::before`, wit .38), subregel 11/500, formulier-titel 16/600 sans; de vastgeprikte pin-knoppen zijn op gsm weg. Tabs = 48 hoog, 14/500 `#5A6B58`, actief 600 met gouden lijn 3px, teller als bolletje, vervaging rechts, plakkend onder de topbar (`--gl-v2-m-topbar-live`). Filterpil 13/500. Sectiekaart-kop min. 52, padding `0 10px 0 14px`, titel 14/700, icoontegel 28 `#D6E5CC`. Formulier-actiebalk: padding `10px 12px`, gap 10, hoofdknop 1,4 ×, tweede knop 1 × met rand `#7A9E6E`, 15/600. Toast: padding 12, titel 13/600, tekst 12/1,5, actie 12,5/600, fout met rode rand links (`inset 3px 0 0 #8B2A2A`, geen border), afloopbalkje spoor `#EDEFEB` + vulling `#7A9E6E`.
- **Nog niet als component gebouwd (per pagina te kiezen):** kopkaart (`.mx-hero`), rij met avatar en ronde knop (`.mx-row`, `.mx-rb`), "Alle N …"-rij (`.mx-all`), zoekveld in sheets (`.mx-search`). Bouw ze bij de eerste detailpagina die ze nodig heeft, met exact de maten uit de handoff-CSS.
- **Dashboard:** hoofdactie gemarkeerd (Projectleider "Punt", Boekhouding "Factuur"). De Start-balk uit 65d is "Taak · Klant · Factuur · Notitie · Meer"; de huidige dashboardbalken tonen andere acties (zoeken, vastzetten) — beslissing van Niels nodig.
- **Projectpagina's op gsm: 64c (klantenlijst) en 64e (projectdetail), 19/11/2026, niet browsergetest.** Handoff: `Menu en toast design updates – CRM Mobiel.html`.
  - *Gedeelde componenten* (`gl-v2/mobile-components.css`, klassen `gl-v2-m-*`, maten 1-op-1 uit de handoff-CSS): `gl-v2-m-hero` (kopkaart), `-chip` (`is-ok`/`is-gold`/`is-red`), `-card` + `-card-head` + `-card-icon` + `-count` + `-link`, `-row`/`-rt`/`-all`/`-roundbtn`/`-avatar`/`-amt`/`-nr`/`-eur`/`-pdf`/`-total`, `-search` + `-pills` + `-tool` (sticky zoek/filter onder de tabs) + `-countline`, `-bar`, `-kpi` (2 × 2), `-tr`/`-tl`/`-next` (traject), `-adr`/`-dl`/`-gap`/`-b2` (gegevens, budget), `-gal`/`-tile`/`-more` (foto's), `-va*` (vraagt actie compact, rest in `<details>`), `-client*` + `-steps`/`-step` (klantkaart met verkooptraject in 3 stappen). Gebruik die i.p.v. eigen gsm-varianten.
  - *Dubbele weergave:* een pagina met een eigen gsm-opbouw zet het gsm-blok in `.gl-v2-m-only` en de desktopweergave in `.gl-v2-d-wrap` (`display:contents` ≥ 768, weg op gsm); losse elementen krijgen `.gl-v2-d-only`. Zo blijft de desktopmarkup ongewijzigd.
  - *Topbar:* `ViewData["TopbarKicker"]` ("Project · 132-23-05") komt op gsm boven de titel; `ViewData["TitleMobile"]` = projectnaam; `ViewData["BadgesDesktopOnly"] = true` laat de statuschips weg uit de topbar (ze staan dan in de kopkaart).
  - *Projecttabs:* `_ProjectInnerMenuV2` (Phone-modus) toont op elke projectpagina de tabs Overzicht · Klanten · Leveranciers · Planning · Punten · Verslagen · Documenten + **Alle N** (opent het blad met alle ingangen). Het groene uitklapblok en de ▾-titel zijn weg. Tellers komen uit `GlV2ProjectMenuVm.ItemCounts`. Een pagina met een eigen `.gl-v2-tabbar` krijgt op gsm twee tabbalken; die moet bij aanpassing mee onder de projecttabs (nog niet nagelopen).
  - *64c:* klantkaart per klant (`gl-v2-projecten-detailclients.js`, uit `data-*` van de tabelrij), initialen = eerste letter van elke achternaam (ook op desktop), pillen op verkoopstand (akte verleden / akte te plannen / opgeleverd), tellerregel met Sorteren (op lot / op naam), ⋯ als ronde knop met Klant openen · Bellen · Mailen · Documenten · Verwijderen, snelactiebalk Klantenlijst · Mailen (BCC alle klanten) · Klant (hoofdactie). Niet gebouwd: "Meer" met importeren/Excel (bestaat niet in CPM) en de "Nog geen klant"-rijen op gsm.
  - *64e:* volgorde kopkaart → tabs → Vraagt actie (3 dringendste, rest onder "Alle N bekijken") → kerncijfers 2 × 2 → Traject → Eenheden (rijen) → Gegevens (adres met kopieer/route, 6 velden, gouden "N velden leeg", rest onder "Alle gegevens") → Budget → Facturatie (totaal + Alle facturen) → Documenten → Foto's (raster van 3). Snelactiebalk Foto · Document · Planning · Werfpunt (hoofdactie); **Rondgang** en **Inspreken** uit het voorbeeld ontbreken omdat ze op deze pagina nog niet bestaan. "Alle 8 bekijken" opent een inline uitklap i.p.v. de aparte lijst 64f (die bestaat niet).
  - *64d (20/11/2026):* geen kruimelpad onder de kicker-titel (`.gl-v2-topbar-titles.has-kicker`); kopkaart sluit direct aan op de tabbalk (blokafstand op gsm 12); tabbalk heeft 56px eindruimte zodat "Alle N" buiten de vervaging valt. **Bladen** (`.gl-v2-menu` op gsm en `.gl-v2-pm-sheet`): grabber, titel `gl-v2-menu-sheet-title`, rijen 56 met ronde icoonknop 44 en twee regels (`gl-v2-menu-item-text` + `-label`/`-sub`), scheidingslijn + rode Verwijderen, Annuleren-knop (shell-JS voegt hem toe). **Bellen** bij meerdere nummers: knop `.js-gl-v2-dc-call` opent een tweede blad "Wie wil je bellen?" met `gl-v2-menu-call`-rijen (avatar, naam, nummer, rol, sms + bel); bij één nummer belt "Bellen" meteen. **Projectblad "Alle secties · {project}"**: groepen "Vast in de tabs" en "Andere secties · N", tellers, vinkje bij de huidige, zonder zoekveld. **Zoeken** op de klantenlijst: veld krijgt groene rand + wis-knop, pillen en tabs verdwijnen (`body.gl-v2-searching`), naam markeert de zoekterm, teller "1 van 2 klanten". Niet gebouwd: "gebeld 12/11" (CPM registreert dat niet), tellers op tabs Punten/Documenten op de klantenlijst, toetsenbord-tekening (is systeemtoetsenbord).
- **Snelactiebalk op gsm (design-handoff 65h–65k, 20/11/2026, niet browsergetest).** Eén projectwijd component: `<nav class="gl-v2-mobile-quickactions" aria-label="Snelacties">` in `_LayoutV2.cshtml`, gevuld via `@section MobileQuickActions`; stijl `gl-v2/quickactions.css`, gedrag `initMobileQuickActions()` in `gl-v2-shell.js`. Enkel gsm/tablet-staand; de tablet-liggende rail (7g) is ongewijzigd. De handoff kent op tablet/desktop geen balk (acties staan dan in de paginakop) — dat is nog niet doorgevoerd.
  - *Anatomie (65h):* 64 + veilige zone, groen `#00532D`, geen rand of schaduw; 3 tot 5 vakken met gelijke breedte (flex 1, hele vak tikbaar); icoon 21 wit in een vak 44 × 30 (radius 15); label 10,5/500 wit, één woord, nooit afkappen; hoofdactie = witte pil 52 × 32 met groen icoon en vet label, altijd net vóór **Meer**; Meer altijd uiterst rechts.
  - *Tegel in de pagina:* `<a class="gl-v2-mobile-quickaction [gl-v2-mobile-quickaction-primary]" data-subtitle="…" data-qa-key="…"><i class="ph ph-…"></i>Label</a>`. Max. één `-primary`. Label = één woord ("Klant", niet "Klant toevoegen"). Verwijderen/afwijzen komt nooit in de balk.
  - *Toestanden (65i):* ingedrukt = icoonvlak wit 16 % (hoofdactie: pil `#E3EDE0`, schaal .96) + korte trilling (`navigator.vibrate(10)`); **teller** = `data-badge="12"` (+ `data-badge-tone="danger"` voor dringend, anders goud), bolletje 18 rechtsboven op het icoon, label wordt "Rondgang, 12 open" (`data-badge-label` wijzigt "open"); **niet beschikbaar** = `aria-disabled="true"` + `data-off-message="Geen telefoonnummer bij deze klant"` → 45 % dekking, blijft tikbaar en toont een info-toast, nooit verbergen (vakken mogen niet verspringen). Runtime: `GlV2QuickActions.setBadge(key, n, tone)` en `.setDisabled(key, off, message)` (via `data-qa-key`).
  - *Meer (65k):* verschijnt zodra er acties naar het blad moeten: tegel 5+ of tegels met `gl-v2-mobile-quickaction-extra` (staan enkel in het blad). Max. 8 rijen, elk icoon in een cirkel van 44 + titel 14/600 + `data-subtitle` 12; sheet staat onderaan het scherm over de balk (overlay `rgba(31,42,30,.42)`), titel "Meer acties · {naam}" via `ViewData["QuickActionsMoreTitle"]`, Annuleren onderaan.
  - *Inspreken loopt (65i/65k):* `GlV2QuickActions.record({ subtitle: "Opname voor werfpunt · Villa Cauxyde", onStop: function (seconds) { … } })` vervangt de balk door een opnamebalk (rode stip, tijd in mono, golf, **Stop**), geen andere acties tot Stop. Geeft `{ setSubtitle, stop }` terug. De pagina zorgt voor de live tekst-kaart en opent bij Stop het formulier om na te lezen; het eigenlijke opnemen/transcriberen hangt de pagina zelf aan (zie `gl-v2-punt-spraak-m.js`).
  - *Gedrag (65k):* de balk blijft altijd staan bij scrollen; inhoud krijgt 12px extra onderruimte; in een formulier (`.is-form-page`) of bij open toetsenbord verdwijnt de balk en staat de witte actiebalk boven het toetsenbord; toegankelijk als `nav` met links/knoppen (geen tabs, geen "geselecteerd").
  - *Welke acties op welke pagina (65j, voorstel):* Start: Taak · Klant · Werfpunt · Inspreken · Meer. Projectenlijst: Kaart · Exporteren · **Project** · Meer. Project Overzicht/Punten: Rondgang · Inspreken · Foto · **Werfpunt** · Meer (blijven op dezelfde plek voor spiergeheugen). Klanten: Klantenlijst · Mailen · **Klant** · Meer. Leveranciers: Bellen · Mailen · **Leverancier** · Meer. Planning: Vandaag · Verletdag · **Taak** · Meer. Verslagen: Inspreken · Foto · **Verslag** · Meer. Documenten: Foto · Scannen · **Uploaden** · Meer. Klantdetail: Bellen · Mailen · Route · **Wijziging** · Meer. Inkomende factuur: Vraag · Document · **Goedkeuren** · Meer. Formulier: geen snelactiebalk maar de witte actiebalk. Regel: kies eerst de hoofdactie, dan max. 3 andere, de rest in Meer; lukt dat niet, dan hoort de pagina geen balk te hebben. Pagina's moeten hier nog per stuk op aangepast worden (Rondgang bestaat nog niet; Inspreken enkel op Punten).
  - *Niet gebouwd:* offline-wachtrij met info-toast ("Zonder verbinding blijft alles tikbaar"), balk weglaten op tablet/desktop.
  - *Leveranciers en contract (64g–64j, 20/11/2026, niet browsergetest):* **lijst** (`Projecten/DetailContractsV2`): gsm-blok in `.gl-v2-m-only` (desktoptabel/tabs/filters `gl-v2-d-only`), zoek + pillen (Alle · Niet getekend · Getekend · Zonder contract), groepskaarten `gl-v2-m-lv` (niet getekend = goud met "verstuurd dd/MM · N dagen open"; getekend = gefactureerd/contract als balk, goud bij "+ N % boven contract", eerste 6 + "Alle N getekende"; zonder contract = rij van 56, eerste 4), ⋯ opent per leverancier een blad (`.gl-v2-menu`) met kop + chip, hoofdknop `gl-v2-m-lv-pri` (Herinnering sturen / Contract toevoegen) en rijen met uitgrijsbare acties (`is-off`); filter/zoek/"Alle N" in `gl-v2-projecten-contracts.js`; contactgegevens per leverancier uit `ProjectenController.FillSupplierRowContacts` (werfleider, anders eerste contactpersoon met nummer, anders de fiche). Snelactiebalk Afdrukken · Exporteren · **Leverancier**. **Detail** (`DetailContractV2`): kicker "Contract · {project}", kopkaart met icoon (`gl-v2-m-hero-ic`) en chips, geen projecttabs (een niveau dieper), de eigen tabs Contract/Facturen/Leverancier/Portaal blijven; contracttab op gsm = `RenderContractMobile` (Vraagt actie in goud met de actie rechts, kerncijfers 2 × 2 + btw/datum, Werfleider, Veiligheid & attesten met vinkje/kruisje, Loten + tip + totaal), desktop in `.gl-v2-d-wrap`; **Werfleider kiezen** (64j) = blad met radiorijen uit de contactpersonen → `POST Projecten/SetContractSiteManager` (zet `Contract.SiteManagerContactId`, enkel contactpersonen van het bedrijf); snelactiebalk Bellen · Mailen · Attest · **Bijbestelling** · Meer, grijs met uitleg wanneer niet mogelijk, Meer = Voorwaarden bewerken · Leverancierfiche · Contract verwijderen (uitgegrijsd zolang er facturen zijn). Meer-tegels met `gl-v2-mobile-quickaction-extra` krijgen `data-tone="danger"` voor rood. Bewust anders/niet gebouwd: Contract-pdf en Afdrukken in Meer (bestaan niet), "Getekend op" = verzenddatum (geen tekendatum in CPM), "Bijbestelling" opent Contract bewerken (de bijbestelmodal is nog legacy), ⋯ i.p.v. chevron op "zonder contract"-rijen zodat het blad bereikbaar is, "Nieuwe contactpersoon" opent Leverancier bewerken, de tabs Facturen/Leverancier/Portaaltoegang zijn nog niet naar gsm herwerkt.
  - *Contract-tabs en formulier (64k–64n, 20/11/2026, niet browsergetest):* in `DetailContractV2` krijgt elk tabpaneel een gsm-blok in `.gl-v2-m-only` (desktop in `.gl-v2-d-wrap`), met de gedeelde `gl-v2-m-*`-componenten: **Facturen** (kerncijfers met echt percentage ook > 100 %, Vraagt actie als samenvatting + gemiste korting + "Controle starten" naar de oudste te controleren factuur, factuurlijst met pillen Alle/Te controleren/Te betalen/Betaald, eerste 5 + "Nog N facturen"/"Minder tonen", balk "Tegenover het contract" `gl-v2-m-ov` met contract groen en het deel erboven goud, Waarborg als `gl-v2-m-dl`), **Leverancier** (blauwe infolijn `gl-v2-m-info`, bedrijfsgegevens als rijen `gl-v2-m-k2` met actie, contactpersonen met chips en bel/mail, Controles met resultaat in de titel, In andere projecten met huidig project gemarkeerd en totaal), **Portaal** (tablabel korter via `.gl-v2-tab-d`/`.gl-v2-tab-m`, kaart `gl-v2-m-port-h`, chips per persoon, Intrekken/Opnieuw uitnodigen met de bestaande formulieren, twee vakken Beperkt/Volledig, Iemand uitnodigen). **Contract bewerken** (`EditContractV2`) blijft hetzelfde formulier, enkel gsm-CSS in `gl-v2-projecten-editcontract.css` (`.gl-v2 `-voorvoegsel, laadt vóór page.css) plus kleine markupklassen: projecttabs weg, btw als 4 keuzes (`#gl-v2-ec-vat-seg`, schrijft in het gewone veld; JS in `gl-v2-projecten-editcontract.js`), korting contant als tekst + schakelaar + twee velden met kort label (`gl-v2-ec-disc`), tienjarige als keuzerondjes met uitleg (`gl-v2-ec-ten`, `gl-v2-ec-m-desc`), lot als kaartje met "Bedrag lot" en een ronde verwijderknop, totaal als `pd-tot`-regel, "Opslaan en verder" verborgen. Hulpklassen: `.gl-v2-ec-m-only` (enkel gsm) en `.gl-v2-ec-d-only` (enkel groter). Bewust anders/niet gebouwd: werfleider blijft de bestaande keuzelijst (het blad uit 64j wordt enkel op het detail gebruikt; "nieuwe werfleider" is op gsm verborgen), "Opnieuw sturen" voor een hangende uitnodiging bestaat niet in de backend (alleen opnieuw uitnodigen na mislukt/ingetrokken), de vakken Beperkt/Volledig zijn informatief (het niveau wijzig je door opnieuw uit te nodigen), "Uitgenodigd 12/11" toont de stand i.p.v. de uitnodigingsdatum (die wordt niet bewaard), website en interne notitie ontbreken op gsm bij Leverancier.
  - *Planning (64p–64r, 20/11/2026, niet browsergetest):* `Projecten/Planning/IndexV2` krijgt op gsm géén Gantt maar `#gl-v2-pl-m` (`.gl-v2-m-only`, getekend door `renderMobile()` in `gl-v2-projecten-planning.js` uit dezelfde JSON-staat; tabs/kop/kaart `#gl-v2-pl-tabs/-kop/-card` blijven in de DOM maar zijn op gsm verborgen). Kicker "Project · planning", titel = projectnaam. Plakkende werkbalk `gl-v2-m-tool`: **planningkeuze als één regel** (`gl-v2-pl-m-pick`, opent blad `#gl-v2-pl-m-pick` met de plannings, Globaal overzicht, Per aannemer en Planning toevoegen) + schakelaar **Week · Lijst · Tijdlijn** (`ui.mview`, per project in localStorage). **Week**: kopkaart met één voortgangsbalk (verstreken werkdagen van het totaal, gouden streepje = vandaag) en gouden links wanneer deadline/weerstation ontbreken, compacte "Schijf bereikt"-kaart met **Markeren** (de grote groene melding `.gl-v2-pl-notice-schijf` is op gsm verborgen), dan groepen Te laat (rood) · Vandaag (gouden kader) · Rest van deze week · Volgende week (ma–vr) · Daarna (max. 5 + "Volledige lijst"); taakrij = datumblok + naam + fase + meta ("N werkdagen te laat", "laatste dag", "start na {blokkerende voorganger}") + ronde vinkknop van 52 (klaar = voortgang 100). **Lijst**: fases als openklapbare rijen met percentage en minibalk, taken met rondje (vol = klaar, rood = te laat, goud = vandaag) en "Taak in deze fase"; standaard open: fases met een late of lopende taak. **Tijdlijn**: één balk per fase, maanden van 34 px, veegbaar met de fasenaam plakkend links, gouden lijn voor vandaag, tik op een fase springt naar de Lijst. **Taakblad (64r)** = `.gl-v2-menu` (`#gl-v2-pl-m-task`, geopend via `js-gl-v2-menu-trigger` op de rij): start/einde/duur/aannemer, Na/daarna-regel, **Klaar markeren**, **Verschuiven** ±1 werkdag (zet een beperking op de startdatum, zelfde commando als slepen op desktop), Werkelijke start invullen, Werfpunt aanmaken, Taak bewerken (het bestaande zijpaneel). Snelactiebalk (65j): **Vandaag** · **Verletdag** · **Taak** (hoofdactie) · Meer = Fase toevoegen · Per aannemer · Basis vastleggen · Importeren · Sjablonen (blad `#gl-v2-pl-m-sj`) · Instellen · Projectgegevens. Bewust anders/niet gebouwd: **Verletdag** opent de pagina Weerverlet (een verletdag per project registreren bestaat niet: verlet komt uit het weerstation), **Afdrukken (A3)** bestaat niet in CPM en staat dus niet in Meer, **Werfpunt** is niet aan de taak gekoppeld (opent de punten van het project), **Instellen** wijzigt naam/woningen/startdatum van de planning terwijl werkdagen, verlof, weerstation en deadline bij Projectgegevens staan, het schuifgetal in het taakblad telt enkel wat je in dat blad schoof, de wijzigingsbalk met Ongedaan maken blijft bovenaan de pagina staan (niet in beeld na scrollen), Per aannemer en Planning bewerken gebruiken de bestaande desktopkaart/-modals.
  - Help: `project-klanten-overzicht.md` en `project-detail-overzicht.md` kregen een sectie "Op je gsm"; `project-leveranciers-overzicht.md` en `project-leverancier-detail.md` idem; ook `project-leverancier-facturen.md`, `-gegevens.md`, `-portaaltoegang.md` en `project-leverancier-toevoegen.md`.

### Mobile menu panel
- **Header:** Primary-green fill, the real `groupln-logo.png` mark (32px box, 26px image, no
  border/background needed — reads fine directly on the green header) + serif panel title, circular
  close button (34px) — positioned as the header's last child, deliberately the same on-screen spot
  as the topbar's hamburger trigger (see Mobile Topbar) so open/close reads as one control morphing
  in place, not two unrelated buttons in different corners. Was a dashed-border "LN" text
  placeholder box (the same "nog niet ingevuld" convention `.gl-v2-rail-logo`/`.gl-v2-mobile-logo`
  used before the real asset was wired in on 2026-09-21) — that earlier swap covered the rail and
  the mobile topbar but missed this panel header, only caught and fixed in a later pass.
- **Search:** pill-shaped input, hairline border — visually present per the mockup but not yet
  wired to real search (client-side label-filter over the visible menu only).
- **Item:** 13px/10px padding, 10px radius, icon + label + chevron.
- **Item, expanded (has an open sub-group):** Primary-tint background, 3px Primary-green left
  border, Primary-green icon/text, 600 weight — not just a rotated chevron; the whole row commits
  to the "this is open" state.
- **Sub-item:** indented 30px, 9px radius, its own leading icon (every sub-item gets one, not just
  the top-level items — this was a real gap in an earlier pass, since fixed).
- **Footer — profile card:** the whole profile is one tappable card (avatar 36px + name + email,
  ellipsis-truncated + trailing chevron), hairline border, 12px radius, 8px padding — not a bare
  row of text like the first version of this panel had.
- **Footer — actions:** two equal-width buttons below the profile card, "Mijn profiel" and
  "Afmelden", 36px height, 9px radius, hairline border. "Mijn profiel" links to the closest real
  existing page (Mijn handtekening/Account) — the app has no dedicated profile screen, and this
  pilot doesn't invent one just because the mockup's label implies it exists.
- **Footer, overall:** `env(safe-area-inset-bottom)` padding so it clears the home-indicator area
  on notched phones.

### Mobile Topbar
Left to right: brand logo (32px box, real `groupln-logo.png`, 26px image — was a dashed-border
placeholder box, see Layout above) → title/subtitle block → spacer → search-icon slot (34px, full
circle, white 1px border — see "search-icon stub" below, now suppressed by default) → hamburger
trigger (34px, full circle, white 1px border, same shape/size). Both circular icon buttons share
one shape language distinct from the rest of the system's rounded-square icon buttons — mobile-
topbar icon buttons are circles, everywhere else they're 8-16px-radius squares.

**The logo yields to a back button, project-wide.** A page that sets `ViewData["BackUrl"]` (see
Topbar back-button below) gets that button *in the logo's own spot*, not next to it — two "where am
I / where does this go" icons side by side on an already-narrow bar was one too many. One CSS rule
does it everywhere, no page opts in itself: `.gl-v2-mobile-logo:has(+ .gl-v2-topbar-back) { display:
none; }` (the back button is always the logo's immediate next sibling in `_LayoutV2.cshtml`'s
markup, present or not, so `:has(+ …)` is enough — no extra `ViewData` flag needed). The back
button's own desktop styling (light card, hairline border, muted icon) is unreadable on the
now-solid-green mobile topbar, so it gets the same white-circle-on-green treatment as the search
slot/hamburger next to it at this breakpoint, rather than looking like a stray light chip.

**The search-icon stub is suppressed everywhere, not shown as a disclosed placeholder.** Earlier
iteration: it stayed an honest, unclickable placeholder (`aria-hidden`, no handler) — "wireframe-
dashed" language carried into real UI for a genuinely-unresolved slot, same idea as a dashed-border
icon button. Revised on request: a dead icon reads as more of a mistake than a deliberate "not
built yet" signal once it's not visually dashed/marked as such, so `.gl-v2-mobile-search-stub` is
now `display:none` unconditionally (no mobile-breakpoint override re-enabling it). **The slot itself
is still claimable** — unchanged, this only affects the fallback stub. `_LayoutV2.cshtml` renders
`@@section MobileTopbarAction` in that exact position when a page defines it (same optional-slot
pattern as `PageActions`/`MobileQuickActions`); `Views/Leveranciers/Core/IndexV2.cshtml` puts its filter
toggle there instead of a search icon — this page's search already lives in its own toolbar field,
and on a phone the fastest-reachable action is "open filters," not "search." The pill shape (not a
circle) is deliberate there — see "Leveranciers" below for the reasoning and the rest of the filter
system it belongs to.

### Mobile Quick-Actions Bar
A page-specific, optional bar, only rendered <768px, `position:fixed` to the bottom of the
viewport (option 4c) — Primary-green fill, no page-content-flow placement, no "SNELACTIES" label.
Tiles are bare icon-over-label, no border, no fill (Phosphor icon 21px, label 10px, white on the
green bar); `:hover`/`:focus-visible` get a faint white tint, nothing else distinguishes one tile
from another — 4c itself makes no primary/secondary distinction, so gl-v2 doesn't invent one
either. This is the mobile equivalent of a page's `PageActions` — the two present different-enough
markup (compact topbar button vs. a full tile) that a page defines both, once each, rather than
one shared partial trying to serve both shapes. See `Views/Invoices/Core/IndexV2.cshtml` (2 actions,
canWriteInvoices-gated) and `Views/Home/Index.cshtml` (5 actions, Projectleider-only — see "Real
example" below) for the reference pairing (`@@section PageActions` + `@@section
MobileQuickActions`).

**A page that defines `@@section PageActions` for list/toolbar-style actions (export, print, "add
X", a ⋯-menu — anything that isn't a single record's own save/cancel/delete) MUST also define
`@@section MobileQuickActions` mirroring those same actions, styled as this bar — never leave gsm
with nothing just because the topbar's own actions vanish there (`.gl-v2-topbar-actions` is
`display:none` below 768px, shell-wide, so an omitted `MobileQuickActions` section means those
actions simply disappear on phone, silently, with no error to catch it.** Caught on
`Projecten/DetailContractsV2.cshtml` (2026-09-24): its three topbar actions (Exporteren/Afdrukken/
Leverancier toevoegen) had no `MobileQuickActions` counterpart at all, so a phone user had no way to
reach any of them — while `Projecten/DetailClientsV2.cshtml`, built in the same pass, got this right.
Do not confuse this with `.gl-v2-form-actionbar` (**"Actiebalk voor formulieren"** below): a
single-record detail/form page's Bewerken/Toevoegen/Verwijderen-style actions belong there instead,
already correctly `position:fixed` at every width including phone — that pattern is a deliberate,
already-consistent alternative for that page shape, not a gap to backfill with quick-action tiles.
The question to ask for any new page: does `@@section PageActions` hold list/toolbar actions (→ needs
a `MobileQuickActions` twin, this section) or does the page instead already have/need a
`.gl-v2-form-actionbar` (→ nothing further needed, it already covers phone)?

**Fixed height, not measured.** The bar's height is one CSS custom property,
`--gl-v2-qa-bar-h: 64px` (set on `.gl-v2`, covers the icon row only — `env(safe-area-inset-bottom)`
is added separately in every `calc()` that uses it, never baked into the 64px itself, so it doesn't
eat into the icon row's budget on a notched phone). The bar's own `height` and every other rule
that needs to know where the bar ends (content `padding-bottom`, the quick-actions-sheet backdrop,
the sheet itself) all reference this one variable via the same `calc(var(--gl-v2-qa-bar-h) +
env(safe-area-inset-bottom, 0px))`. Earlier attempts guessed a pixel number for the bar's *auto*
height (content-driven, no explicit `height`) and then reused that guess elsewhere — the guess
didn't match the real rendered height, so the sheet/backdrop landed a few px inside the bar instead
of flush above it. Also tried: measuring the real height in JS (`bar.offsetHeight`) and writing it
to the CSS variable at runtime — works, but is strictly more moving parts than just declaring the
height explicitly and letting content clip/center within it (`align-items:center` on the bar; tiles
never come close to 64px of content, so there's nothing to clip in practice).

**Overflow (option 6b).** Generic shell behaviour, not per-page logic: `gl-v2-shell.js` counts the
tiles a page provided and, past 4, hides tile 5+ (`hidden` attribute) and appends one more tile —
"Meer" (`ph-dots-three-outline`) — so the bar never shows more than 4 real actions + this one. Three
states: **rest** (identical to any other tile), **pressed** (pure `:active`, a faint white fill
that disappears the instant the finger/pointer lifts — no JS), **open** (JS-toggled `.is-open`:
the same white fill persists, icon/label swap to `ph-x`/"Sluiten" via two extra
`hidden`-attribute-toggled elements each, and every other tile in the bar drops to `opacity:.45`
via `.gl-v2-mobile-quickactions.has-open-sheet`). Tapping it opens the **quick-actions sheet**: a
bottom sheet (`.gl-v2-quickactions-sheet`, 16px top corners, Flyout shadow, drag handle) titled
"Snelacties op {pageTitle}" with a list of rows built from the hidden overflow tiles — icon, title
(the tile's own label text), an optional subtitle (`data-subtitle` attribute on the source tile,
entirely opt-in — nothing fabricates one), and a trailing chevron. Each row delegates to the
original (hidden) tile via `.click()` rather than re-implementing its `href`/form-submit, so a
disabled source button's row is correctly inert without any extra state-sync code. Esc, backdrop
click, or the sheet's own × close it.

**The bar stays visible while the sheet is open.** The `.gl-v2-quickactions-backdrop` and the sheet
itself both stop their `bottom` edge at the bar (the same `calc(var(--gl-v2-qa-bar-h) + safe-area)`
as the bar's own height) instead of running to the true bottom of the viewport — the backdrop must
NOT cover the bar, or the bar reads as "disappeared" under the dimming layer even though it's still
there in the DOM. Tried raising the bar's own `z-index` above the backdrop's instead: works for
this case but then the bar would also float above the full-screen hamburger menu (`z-index:99999`)
if that ever opened at the same time, which is a worse bug — geometry (stop short of the bar) beats
stacking order (out-z-index the backdrop) here.

**Real example: Projectleider dashboard.** `Views/Home/Index.cshtml` defines
`@@section MobileQuickActions` unconditionally (Razor forbids `@@section` inside `@@if`) but only
emits tiles when `Model.DashboardType == Projectleider`, gated behind
`ViewData["HasMobileQuickActions"]` — see "Empty-bar guard" below for why that flag exists. Five
tiles, ported from the desktop "Snelacties" card + the pre-existing (now gl-v2-only, see below)
`.gl-mob-nav`: **Punt**, **Leverancier** (zoeken), **Klant** (zoeken), **Vastzetten** (Project
vastzetten) visible, **Nieuwe leverancier** (Leverancier toevoegen, `data-subtitle="Nieuw contact
aanmaken"`) overflows into the Meer sheet — 5 tiles is the first real page to exercise the overflow
path. Leverancier/Klant zoeken and Vastzetten carry fresh ids (`gl-v2-qa-lev-search`,
`gl-v2-qa-klant-search`, `gl-v2-qa-pin`) added onto the *existing* jQuery selectors in
`_DashboardProjectleider.cshtml` that already open the right modal — converted from direct
`$(selector).on(...)` binding to `$(document).on('click', selector, ...)` delegation in the same
edit, because the gl-v2 tiles render outside `<main>` (in the layout's bar), after that inline
`<script>` block has already run; a direct binding would've found nothing.
**Punt was revised after the first pass**: it originally reused `openPuntSheet()` (the legacy
project-choice sheet below), rendering unstyled on gl-v2 since that sheet's own CSS never got a
gl-v2 treatment. It's now `<a>` markup carrying `.js-gl-v2-sa-project-action` and
`data-url-template="/Projects/{id}/Issues/Create"` — the *same* class/attribute the desktop
Snelacties-kaart's "Punt toevoegen" row already used (see `initActiveProject()` above) — so it gets
identical behaviour for free: navigate straight there when a project is already active, otherwise
open the project-picker modal first. Zero new JS for this tile.
Still deliberately **not** ported: the 5 project-scoped Snelacties (Contract, Inkomende factuur,
Wijzigingsopdracht, Nacalculatie, Document uploaden) — none of them has a project-picker wired up
yet the way Punt now does.
The old `.gl-mob-nav` bottom nav in `_DashboardProjectleider.cshtml` is now suppressed
(`@@if (!useGlV2Layout)`) so it can't render underneath/alongside the new gl-v2 bar — same
`ViewData["UseGlV2Layout"]` flag `_ViewStart.cshtml` reads to pick the layout in the first place.
Two more legacy-only removals, on user request rather than from the outset: `_MijnKeypointsWidget`/
`_MijnTakenWidget` ("Mijn mijlpalen"/"Mijn taken", unrestyled Porto cards) no longer render on the
gl-v2 dashboard at all — they stay for the legacy layout, gl-v2 simply drops that `<div class="row">`
rather than showing them ungl-v2-ified between styled cards.

**Empty-bar guard.** Because `@@section` must stay unconditionally registered even when a page's
condition makes it render nothing for the current request (the Projectleider-only tiles above; also
`IndexV2.cshtml`'s two tiles behind `canWriteInvoices`), `IsSectionDefined` alone would make
`_LayoutV2.cshtml` show an empty green strip on every dashboard type and for read-only invoice
users. Pages that can go either way set `ViewData["HasMobileQuickActions"]` to the same boolean that
guards their section's content; the layout only renders the bar when both `IsSectionDefined` AND
that flag (defaulting to `true` when a page never sets it, so every other/simpler page keeps working
unchanged) agree there's really something to show.

### Table (Facturen)
Design-handoff optie 4e ("TABEL — RIJSTATEN EN ACTIES IN DE RIJ") + optie 4a (layout/pagination) +
optie 4f (laad-/lege staat + "TABLET — ···-MENU IN DE RIJ"). Reskins the **existing**
`<table>`/DataTables markup in `Views/Invoices/Core/IndexV2.cshtml` — no CSS-grid rewrite; the mockup
renders rows as `display:grid` divs, but that would mean re-implementing DataTables'
sort/search/paging from scratch, so this stays a real `<table>` throughout, styled to look like
the mockup's grid rows (`gl-v2-invoices.css`).

**Tablet (768–1023.98px, optie 4b/4f).** Same range as the userbox's own tablet state in
`gl-v2-shell.css` — one tablet concept for the page, not a Facturen-specific breakpoint. Five
columns hide outright (Type, Datum, Excl. BTW, Project, Verzendwijze — the same five 4b itself
drops), leaving Boeken/Factuurnr/Klant/Totaal/Status/Acties. The Acties column becomes a single
"···" trigger (`.gl-v2-row-menu-trigger`, states: bare/muted at rest, filled Primary-green on
hover, same filled look held via a JS-toggled `.is-menu-open` class while the panel is open — same
`.is-flyout-open` idea the rail flyouts already use) that opens a floating menu
(`.gl-v2-row-menu.is-open`, positioned with `getBoundingClientRect()` exactly like
`gl-v2-shell.js`'s rail-flyout `positionFlyout()`) listing the same actions the desktop/mobile
icon row already has — same `<a>`/`<button>` elements, no duplicated markup, just restyled from
26×26 icon squares into full-width icon+label rows for this one breakpoint. Two things that made
this possible without new markup per action:
  - Every row action now carries a `.gl-v2-row-action-label` span (previously only some did, and
    inconsistently as `visually-hidden`) — a menu row needs visible text for actions like PDF
    Export or Verzenden that were icon-only everywhere else. This is a from-scratch class, not
    Bootstrap's `.visually-hidden`: that utility sets every property with `!important`, which would
    have to be fought with more `!important` to reveal the label inside the open menu — simpler to
    own the hide-technique here and just not fight it.
  - A `.gl-v2-row-menu-divider` div (hidden everywhere except inside an open tablet menu) sits
    right before the Verwijderen link in markup, giving the reference's divider-before-delete
    treatment without needing separate desktop/tablet action lists.
  - Inside the open menu, the Primair/Danger family colors drop their button-chip fill (solid
    green / light-red background) and become plain colored text+icon rows instead — a filled chip
    reads as a button in a horizontal icon row, but as a stray colored box in a vertical menu list;
    the reference's own tablet Verwijderen row is red text+icon on a transparent row, not a red
    button.

**Mobiel (<768px, optie 4c "Mobiel — facturen als kaarten") — genuinely separate markup, not a
reskin.** Unlike the tablet range above, this is **not** the same `<tr>`/`<td>` elements rearranged
with CSS. Two earlier attempts tried exactly that (`grid-template-areas`, then `display:flex` with
`order` on the `<tr>` itself) and both ran into real problems: CSS Grid's `auto`/`1fr` track sizing
either let unbreakable text push the card wider than the viewport, or squeezed the flexible column
down to almost nothing depending on which items shared which track — and even once that was tamed,
table-specific chrome (Bootstrap's row borders/background, DataTables' own layout rows) kept
bleeding through a card that was never really anything but a table row in a costume. The `<table>`
now goes `display:none` entirely below 768px, full stop — no reflow attempt. In its place,
`Views/Invoices/Core/IndexV2.cshtml` has one empty `<div id="gl-v2-mobile-invoice-list">` after the
table, and `renderMobileCards()` (`gl-v2-invoices.js`) builds real `<div class="gl-v2-invoice-card">`
elements into it from the table's own current `<tr>`s — called on every DataTable `"draw"` (init,
search, sort, page), so the card list always mirrors whatever the (hidden) table currently shows
without re-implementing any of that filtering/sorting/paging logic here.

**Checkbox and actions stay single, real elements — the card reaches them, it doesn't duplicate
them.** A second `name="invoiceIds"` checkbox per invoice, or a second copy of the action list,
would be invalid HTML and would double-count a selection (`syncBookButton()`'s `:checked` count).
Instead each card gets a **proxy checkbox** (`.gl-v2-mc-checkbox`, a plain `<button>` — deliberately
*not* carrying the `.invoice-book-checkbox` class, so it never enters `getBookingCheckboxes()`'s own
count) that forwards a click to the real, hidden checkbox and mirrors its checked/disabled state
back (`syncMobileCardCheckboxStates()`, called from `applyBookingRules()` so a cascading "select
everything up to this one" click updates every visible card, not just the one tapped). The "···"
trigger's panel is a **clone** of the real `.gl-v2-row-menu` (`.clone()`, given a fresh id) rather
than a reference to the original — cloning works because every handler that acts on it
(`.deleteInvoice`, `.js-issue-invoice`, the row-menu-open logic itself) is delegated on `$(document)`
by CSS class, not bound to the specific DOM node, so it fires identically on the clone with no new
JS per action.

**No card-in-a-card.** `.gl-v2-table-card` is normally its own white, shadowed card (same as the
toolbar card) — nested white cards inside it would have no contrast. Below 767.98px it goes
transparent/flat instead (`background:transparent; box-shadow:none; border-radius:0`), so the
individual invoice cards sit directly on `.gl-v2-content`'s own `#F7F9F5`, the same depth
relationship every other floating card in gl-v2 has to its background.

**Pagination.** `syncTablePageLength()` (optie 4a, above) assumes a fixed 54px row — cards are
taller and variable, so below 768px it skips that math and sets a flat `MOBILE_PAGE_LENGTH` (15).
No internal scroll container is needed here (an earlier version gave `.table-responsive-md` its own
`overflow-y:auto`, back when the *table* was still the thing rendering on phone) — the page just
scrolls over the card list like an ordinary list, since nothing downstream of it still depends on
the table's own flex-height chain.

### Rij-acties als bottom sheet op telefoon (optie 4j, TYPE 3 "KEUZELIJST/ACTIES")
The "···" panel itself (built above) is a **clone** of the same `.gl-v2-row-menu` the tablet range
already uses as a floating panel — below 768px its *positioning* changes from "floating, JS-placed
near the trigger" to "bottom sheet, pinned by CSS," matching the reference's own split between
"DESKTOP · acties als zwevend menu" and "TABLET & MOBIEL · actiesheet met scrim." This app only
applies the sheet variant at phone width, not tablet — tablet already has a working floating panel
(optie 4f) and nothing asked for it to change.

- **Scrim** — one shared `.gl-v2-row-menu-backdrop` (`rgba(18,28,18,.45)`, `position:fixed;inset:0`),
  not one per card: only one panel is ever open at a time, so a single backdrop element toggled by
  `.is-open` is enough, same economy as the bookyear-select/quick-actions backdrops elsewhere in
  gl-v2. `closeAllRowMenus()` removes `.is-open` from it alongside the panel itself; the existing
  "click outside closes" `document` listener already closes on a backdrop click too, since the
  backdrop matches neither `.gl-v2-row-menu` nor `.gl-v2-row-menu-trigger`.
- **Sheet** — `.gl-v2-row-menu.is-open` gets `left:0;right:0;bottom:0`, `border-radius:18px 18px 0
  0`, a 42×4px drag-handle (`::before`, same dashed-grey token every other sheet in gl-v2 uses), and
  `env(safe-area-inset-bottom)` padding. `positionRowMenu()` (the tablet range's JS positioner)
  explicitly skips itself below 768px — same "just don't reposition, let CSS pin it" pattern
  `positionBookyearPanel()` already uses for the bookyear filter's own mobile sheet — otherwise a
  JS-set inline `top`/`left` would win over the CSS position (inline styles beat stylesheet rules
  without `!important`).
- **Title** — "Factuur {nr}" (serif, per the Naming-Only Serif Rule — this names the specific
  invoice the sheet's actions apply to), added only for the mobile sheet: the tablet floating panel
  has no room/need for one. `renderMobileCards()` prepends it to the cloned panel via `.text()`, not
  string concatenation, so it can't be misread as HTML.
- **Rows** — 44px per the reference ("rijen 44px"), icon 17px, label 13.5px, `padding:13px 10px`,
  `border-radius:10px`. Styled from scratch for this breakpoint (`.gl-v2-row-menu.is-open
  .gl-v2-row-action` with no `#datatable-invoice-list` prefix) rather than reusing the tablet
  block's own menu-row rules: those are deliberately `#id`-scoped to out-specificity the desktop
  bare-icon rule they share an ancestor table with, but the mobile clone lives inside
  `.gl-v2-invoice-card` now, outside the table entirely — nothing else styles `.gl-v2-row-action`
  there, so no specificity fight, no need to carry the id.
- **Not done:** Bootstrap tooltips on the row-action links/status icons inside a cloned or
  `.html()`-copied element don't fire (Bootstrap only wires up elements that exist at page load) —
  accepted as-is, a touch sheet has no hover state for a tooltip to serve anyway.

**Column layout (standard).** The 11 visible columns, in order, are the same set option 4a's own
`display:grid` mockup describes (`grid-template-columns:52px 70px 112px 96px minmax(0,1fr) 112px
106px 66px 116px 92px 158px`): **Boeken** (checkbox) · **Type** · **Factuurnr** · **Datum** ·
**Klant** (the one `grow` column — every other column is `width:"1%"`/content-fit via
`columnDefs`) · **Totaal** (`text-end`) · **Excl. BTW** (`text-end`) · **Status** (centered) ·
**Project** · **Verzendwijze** · **Acties** (`text-end`, not orderable). A 12th column
(**Boekjaar**) exists but is `d-none` — it only feeds the bookyear filter's `column().search()`,
never rendered. This exact column set/order is the reference point for anything else that needs to
represent "the Facturen table" without being the real, live table — see Loading state below, which
mirrors it directly rather than the mockup's own simplified 4-column LADEN demo.
- Row height 54px (`tbody td { height: 54px }`), header row 44px content height. Cell padding:
  10px left/right generally, first column 14px left (matches the toolbar-card/table-card's own
  14px edge inset), Acties 20px right (its icon row needs more breathing room than plain text), and
  **every orderable header** 26px right — not a design choice, a correction: DataTables' own CSS
  reserves `padding-right:30px` on orderable `<th>` cells for its absolutely-positioned sort icon
  (`span.dt-column-order{position:absolute;right:12px;width:12px}`, so it occupies the 12-24px
  zone from the cell's right edge); this file's `thead th` rule carries an `#id` selector, which
  beats DataTables' class-only rule regardless of load order, so without restating that padding
  here it collapsed to this file's own 10px and the icon rendered on top of the text — on
  `text-end` columns (Totaal, Excl. BTW) that reads as "icon before the title" since the
  right-aligned text reaches into the icon's zone. 26px (not DataTables' own 30px) is the
  tightest value that still fully clears the icon without padding every column wider than it
  needs to be.
- Footer/pagination row: padding lives on `.dt-info` (14px left) and `.dt-paging` (14px right)
  directly — matching the table's own edge insets — rather than on the row wrapper around them (an
  earlier attempt put `padding: 0 20px 0 14px` on `.dt-layout-row:last-child`, but that didn't
  visibly move anything, so the padding moved onto the two elements that actually needed it).
  Top/bottom uses `padding: 10px 0` on the row itself rather than a fixed `height: 48px` +
  `align-items: center` — the fixed-height approach left the vertical space above and below the
  pagination buttons at the mercy of how centering happened to round, not guaranteed equal; equal
  padding on both sides is equal by construction.

- **Row, rest:** 54px, hairline-soft bottom border.
- **Row, hover:** Hover-tint background (whole row, `tbody tr:hover td`).
- **Row, geselecteerd:** Primary-tint background + a 3px Primary-green inset stripe on the row's
  first cell only (`tr.is-selected td:first-child` — an inset box-shadow on *every* `td` would give
  every column its own left stripe, not one clean one at the row's edge). This is **not** a separate
  demo state: it's the existing "Boeken"-checkbox selection, now also reflected on the row itself.
  `gl-v2-invoices.js`'s `syncSelectedRows()` toggles `.is-selected` on a row's `<tr>` whenever its
  checkbox's checked state changes (checkbox change handler, table draw, and init all already ran
  `applyBookingRules()` — `syncSelectedRows()` hooks into that same call, no new event wiring).
- **Row, vergrendeld** (`.gl-v2-row-locked`) — defined for parity with the reference (`#FBFBF9`
  background, `#9AA898` text, muted+inert row actions) but **applied nowhere**. The reference's
  "DISABLED" row is a locked invoice; the closest real signal, a checkbox being
  `disabled` (not bookable / already booked), does not mean the invoice itself is locked — most
  invoices aren't bookable via this checkbox yet are completely normal, editable rows. Applying the
  muted treatment there would mislabel ordinary invoices as inaccessible. Same call as the rail's
  badge/disabled states: build the component, don't wire it to a condition that doesn't actually
  mean what the visual implies.
- **Row action buttons** (`.gl-v2-row-action`, 26×26, 7px radius) — bare by default (no border, no
  fill, muted icon, 15px) exactly like the reference's DEFAULT row; the bordered/filled "chip" look
  is the reference's HOVER row, gated per-icon here — `:hover`/`:focus-visible` on the button
  itself only, deliberately **not** a row-wide reveal (hovering one icon must not light up its
  neighbours in the same row; tried row-hover first, wrong reading of the reference). Three
  families, indistinguishable at rest, diverging only once hovered/focused — reflecting the real
  hierarchy of what each action does, not one uniform icon treatment:
  - **Neutral** (default family) — duplicate, details, PDF, print, nummeren/issue, verzenden:
    Hover-tint fill, Primary border/icon on hover.
  - **Primair** (`.gl-v2-row-action-primary`) — bewerken (edit) only: solid Primary fill (one step
    darker, `#006638`, than the standalone Primary button's hover — same idea, this is *already*
    the hover state), white icon. The one action in the row that changes the invoice, so it's the
    one visually promoted.
  - **Danger** (`.gl-v2-row-action-danger`) — verwijderen only: `#F8EBEB` fill, solid `#8B2A2A`
    border/icon — same red vocabulary as `.gl-v2-btn-danger`.
  - **GESELECTEERD rows** get the muted default treatment promoted straight to Primary-colored bare
    icons (no chip) even without hovering — matches the reference's selected-row icons, which are
    green-stroke but still borderless.
  - **VERGRENDELD** (unused, see below) rows stay inert via `pointer-events:none` alone — no extra
    override needed now that there's no row-wide reveal rule to fight.
- **Checkboxes:** built fully self-contained under `.gl-v2`, not as an override of the site-wide
  `.checkbox-custom` component — `_LayoutV2.cshtml` never loads `theme.css`/`custom.css` (only the
  old `_Layout.cshtml` does), so that component's box/checkmark (`label:before`/`:after`
  pseudo-elements) simply doesn't exist on gl-v2 pages; the markup (`.checkbox-custom` div +
  hidden input + empty `<label>`) is unchanged from `Views/Invoices/Core/Index.cshtml`, but every pixel
  of its visual is gl-v2's own (18px, 5px radius, filled Primary-green checked state, white
  Font-Awesome checkmark glyph — same `\f00c` trick `theme.css` uses, just redirected). Checked
  always wins over disabled (declared after it in the stylesheet) — an already-booked invoice's
  checkbox stays visibly green even though it's inert, rather than looking unchecked/muted.
- **Selectie-toolbar** (`.gl-v2-selection-toolbar`) — appears as the table card's own bottom edge
  (inside the card's `overflow:hidden`, so its corners get clipped by the card's own radius for
  free) once ≥1 row is selected: Primary-green fill, white "N facturen geselecteerd" count,
  spacer, action button(s). The reference shows three buttons (Boeken/Verzenden/Verwijderen) as if
  a generic multi-select existed for all three — this table only has **one** real bulk action
  (Boeken, the existing checkbox → `invoice-book-form` flow); Verzenden and Verwijderen are
  per-row-only actions with no bulk endpoint in this app today, so the toolbar ships with Boeken
  alone rather than two buttons that look real but do nothing. The toolbar's button shares the
  `.js-book-invoices-btn` class with the topbar button and the mobile quick-action tile (three
  elements, one class) — `gl-v2-invoices.js` already enables/disables all of them together;
  adding this third instance needed zero new JS for that part. The toolbar (`flex:none`) sits as
  the next element right after the table area in normal flow — since the "kaart krimpt mee" fix
  below, there's no stretched empty space left for it to need pushing into anymore.
- **Pagination/density (optie 4a), "kaart krimpt mee" fix (iPad Pro 13, 2026-09-21):** the table
  tries to fill the available screen height — page size is computed from real available space, not
  the other way around — **but never asks for more rows than actually exist.** Originally
  `.gl-v2-table-card` was itself `flex:1` (always stretched to the full column height regardless of
  content) and `syncTablePageLength()` set the page length to whatever fit that stretched height,
  full stop. That combination broke visibly on a tall viewport with a small dataset: an issuer with
  only 18 invoices on an iPad Pro 13 (1376px tall, portrait) computed room for ~20 rows, all 18
  rendered, and the leftover capacity sat there as bare card underneath the last row — reading as
  "the screen isn't filled" even though nothing was actually broken. Fixed two ways together:
  `.gl-v2-table-card` is now `flex:none` (sizes to its real rows, header and footer — no more
  min-height:0/flex:1 chain down through `.datatables-header-footer-wrapper`/`<form>`/
  `.table-responsive-md`, since there's no stretched height left to propagate), and
  `syncTablePageLength()` now clamps its computed row count with `Math.min(maxRows, recordsTotal)`
  — `maxRows` is still measured the same way (now from `.gl-v2-content`, a stable `flex:1` ancestor
  that doesn't collapse once the card itself stops stretching, minus the toolbar card and column
  gap above it, the `<thead>`, the DataTables footer row, and the same always-reserved selection-
  toolbar constant as before), divided by the fixed 54px row height. When a company/bookyear has
  fewer invoices than fit the screen, the card now simply ends after the real data — `.gl-v2-
  content`'s own, slightly cooler background (`#F7F9F5` vs. the page's `#F2F5EF`) shows underneath,
  which is already-documented, existing visual language, not a new pattern introduced by this fix.

  **"Kaart krimpt mee," part two — the gap moved, it didn't disappear.** The fix above only stopped
  `.gl-v2-table-card` from over-reaching; it did nothing about the *column that card sits in*.
  `.gl-v2-content` was still `flex:1` inside `.gl-v2-body` (itself always stretched to
  `.gl-v2-app`'s full row height via `align-items:stretch`, the default, never overridden, forced
  tall by `.gl-v2-app`'s own `min-height:100vh`) — so on the same short-dataset/tall-viewport case,
  the *content column* kept filling that full stretched height regardless of what its children
  actually needed, leaving the exact same amount of dead space one level up: no longer bare white
  card underneath the table, now the content column's own `#F7F9F5` tint doing the same job, plainly
  visible below a correctly-short table card with nothing to justify it. Confirmed via
  `getBoundingClientRect()` on the real iPad Pro 13 case: `.gl-v2-content` measured taller than the
  sum of its own children (toolbar card + gap + table card + its own padding) by over 100px — the
  gap, precisely quantified. Fixed by letting the "shrink to real content" idea propagate one more
  level: `.gl-v2-body` gets `align-self: flex-start` (desktop/tablet only, `≥768px` — opts out of
  `.gl-v2-app`'s stretch, so the white card itself now sizes to its own content instead of the row's
  forced height) and `.gl-v2-content` goes `flex: none` (same breakpoint) instead of `flex: 1`.
  `.gl-v2-app` keeps `min-height: 100vh` throughout — the sage page background behind everything
  still always reaches the full viewport height; only the *white card on top of it* is now allowed
  to be shorter than that when its content doesn't need the space, exactly mirroring what the table
  card fix already did one level down. **Deliberately not applied below 768px:** the mobile body
  card is edge-to-edge/full-bleed by design (no radius/shadow there, see the phone breakpoint) and
  renders a different thing entirely on that path (`.gl-v2-mobile-invoice-list`, a plain scrolling
  card list at a fixed `MOBILE_PAGE_LENGTH`, no "available height" row-fitting math at all) — letting
  the body card go short there would expose the page's sage color at the bottom of an otherwise
  full-bleed phone screen, a worse-looking inconsistency than the one being fixed. `syncTablePageLength()`
  (`gl-v2-invoices.js`) had to change again too: it previously read `.gl-v2-content`'s own
  `clientHeight` as a "stable, still-stretched" reference for the *maximum* available row space —
  now that `.gl-v2-content` no longer stretches either, that reference collapses to whatever height
  its children currently need, which is circular (row count needs max-height needs row count). The
  function now measures from `window.innerHeight` instead — the one figure in this chain that's
  still genuinely independent of how much content exists — and explicitly subtracts every fixed
  piece of chrome between the viewport and the table body (`.gl-v2-app`'s padding, the topbar, `.gl-v2-
  content`'s own padding, the toolbar card and its gap, the `<thead>`, the DataTables footer row, and
  the same always-reserved selection-toolbar constant as before) to arrive at the same "how many
  54px rows actually fit" number the old, now-invalid measurement used to give.

  Runs once after init and again on window resize (150ms debounce); guarded to only redraw when the
  computed count actually changed. The manual page-length dropdown (10/25/50) is gone —
  `layout.topStart` was already overridden to an empty button row, so there was nothing to
  additionally hide. Footer copy is "N van TOTAAL facturen" (via `infoCallback`, not DataTables'
  default `_START_ tot _END_` range string) and pagination buttons are 30×28/7px-radius squares with
  `‹`/`›` glyphs (`language.paginate`) — both matching option 4a exactly rather than DataTables'
  Bootstrap defaults.
- **Icons:** row actions and the Status column both moved off Boxicons/Font Awesome onto Phosphor
  (see the Icons section below for why that's the rule everywhere in gl-v2) — `fs-5` (Bootstrap's
  20px utility) came off with them, sizing is this file's own now (15px row actions, 16px status).
  Status icon/color is a 4-family palette reused from the buttons/row-actions above rather than the
  page's old per-status Bootstrap colors (`#0dcaf0`, `#ffc107`, `#fd7e14`, `#dc3545`, `#6f42c1`,
  `#0d6efd`, …): **muted** (`--gl-v2-muted`) = nothing's happened yet (Draft, Cancelled), **gold**
  (`--gl-v2-gold`) = in progress (Issued, Sent, PartiallyPaid, Generating), **Primary-green** =
  done/succeeded (Paid, Booked), **`#8B2A2A`** (the danger red) = needs attention (Overdue).
  PartiallyPaid reuses Paid's own glyph (`ph-check-circle`) in gold rather than a different icon —
  reads as a step toward the same end state, not an unrelated status. `Generating`'s spinner has no
  Phosphor/Boxicons equivalent of Boxicons' `bx-spin` utility class, so it's `ph-spinner-gap` plus
  a small `.gl-v2-spin` `@@keyframes` rotation defined here. Every status icon (and the separate
  "verzonden via peppol" `ph-planet` indicator next to it) carries a real Bootstrap tooltip
  (`data-bs-toggle="tooltip"`, initialized globally by `common.js` for anything with that attribute
  present at page load) — `r.StatusLabel` (already existed, used for the column's `data-order`) is
  the tooltip text, so no new label had to be invented.
- **Loading state (optie 4f "LADEN"):** visible from first paint with no JS required to *show* it —
  only `gl-v2-invoices.js` adding `.is-ready` to `.gl-v2-table-card` (right after DataTable init +
  the first `syncTablePageLength()`) hides it again. This isn't decorative: without it, the raw,
  un-paginated `<table>` (every row the server sent, unsorted) would flash on screen for however
  long jQuery/DataTables takes to parse and initialize before shrinking down to the real page size.
  Column layout mirrors the real table's 11 columns exactly (see "Column layout" above) rather than
  the mockup's own simplified 4-column LADEN demo — a skeleton that doesn't share the real table's
  column count/order would visibly reflow the instant it's replaced. Fixed 6 placeholder rows (not
  the computed real count) since it's on screen for a fraction of a second at most.
- **Empty states (optie 4f "LEGE STAAT"):** two, for two different real conditions, sharing one
  `.gl-v2-empty-state` treatment (62px tinted icon badge, serif heading, muted description,
  action buttons) — **not** the same message, because they're not the same situation:
  - *Server-side* (`IndexV2.cshtml`'s own `else` branch, `Model` has zero invoices at all): "Geen
    facturen gevonden" / "Er zijn nog geen facturen aangemaakt voor dit bedrijf.", one button
    (+ Nieuwe factuur, `canWriteInvoices`-gated). No "Filters wissen" button — nothing is filtered,
    this company just has no invoices yet.
  - *Client-side* (`DataTable.language.zeroRecords` in `gl-v2-invoices.js`, invoices exist but the
    current search/bookyear filter matches none): same visual shell, but built as an HTML string
    (DataTables renders `zeroRecords` unescaped) with the reference's own copy ("Er zijn geen
    facturen die aan deze filters voldoen. Pas de filters aan of maak een nieuwe factuur.") and
    **two** buttons — Filters wissen (real: clears `#search-term` + resets the bookyear select to
    its default, then redraws) plus + Nieuwe factuur. `config.createUrl`/`config.canWrite` (new
    entries in `window.glV2InvoicesConfig`) carry the Create-URL and write-permission into the
    plain-.js file, same pattern already used for `deleteUrl`/`defaultBookyear`.

### Select / Dropdown

> **Regel: elke keuzelijst in een formulier is een gl-v2-component, NOOIT een `<select>`.** Ook niet als
> `<select class="gl-v2-field-input">` binnen `.gl-v2-field-box`: het veldcontract (`.gl-v2-field-box > .gl-v2-field-input`)
> geldt voor tekst-, getal-, datum- en tekstvak-invoer, niet voor keuzelijsten. Een native `<select>` krijgt wel de rand van
> het veld, maar de open lijst tekent de browser zelf (verkeerde lettertype, kleuren en rijhoogte). Kies:
> - lijst uit code of database: `Html.PartialAsync("GlV2/_SelectList", new GlV2SelectListVm { Name, Label, Value, Items, Placeholder, EmptyText })`
>   (voorbeeld: `Views/Account/MijnProfielV2.cshtml`; in een lus geef je `Id` mee);
> - enum: `EditorFor` met `GlV2Select`;
> - lange lijst of zoeken: `GlV2/_GlV2Combo` (zie "Keuzelijst met zoekveld en knop").
> De hoogte volgt vanzelf `--gl-v2-field-h`. Een foto-, fase- of typelijst is dus gewoon een `_SelectList` met `GlV2SelectItem`s.

Design-handoff optie 4h ("Dropdowns — gesloten veld, basis, met zoekveld, met 'nieuw item',
telkens ook met icoon"). A generic, reusable component (`gl-v2-shell.css`, not page-specific) built
for the Facturen bookyear filter — the only real instance today — but specified in full per the
reference, same "build the whole system, apply the part that's real" approach used elsewhere in
this pilot. A native `<select>` can't render any of this: the browser draws its own open listbox,
entirely outside CSS reach, so this is a from-scratch trigger + JS-positioned panel
(`gl-v2-invoices.js`) — same shape as the rail flyouts and the table's own tablet ···-menu
(`getBoundingClientRect`-based positioning, outside-click/Esc closes).

- **Trigger** (`.gl-v2-select-trigger`) — four states: **leeg** (placeholder text, muted),
  **ingevuld** (real value, darker/600-weight, icon turns Primary), **hover/focus** (hover: Primary
  border + `#F7F9F5` tint; `:focus-visible`: Primary border + 2.5px gold outline, 2px offset —
  same gold-ring language as buttons, just an outline instead of a box-shadow since this element
  already has a real border to keep), **fout/geblokkeerd** — two distinct disabled-ish states, not
  one: `.is-error` (`#8A3B2A` border/text, `#FBF4F2` fill — a real validation failure) vs `:disabled`
  (hairline border, `#F2F2F0` fill, `#A8B3A6` text — inert, not invalid). Bookyear only ever uses
  leeg/ingevuld/hover/focus — it's an optional filter, never actually invalid or disabled, so
  `.is-error` ships unused (component ready, nothing to wire it to, same call as the rail's
  badge/disabled states).
- **Icon slot** — optional leading icon, "refers to the kind of data, not the action" (the
  reference's own phrase) — bookyear's is `ph-calendar`. Recolors with the trigger's state (muted
  at rest, Primary once filled/open, error/disabled red-ish or muted-light).
- **Panel — three variants**, only the first wired to anything real:
  - **Basis** (`.gl-v2-select-panel`, used by bookyear) — plain option list, no header. Each row
    (`.gl-v2-select-option`) reserves a 15px leading icon slot for a checkmark that's
    `visibility:hidden` unless `.is-selected` (keeps every row's text aligned regardless of which
    one is currently picked, rather than the selected row alone shifting over). Bookyear's list is
    short and fixed (a handful of years) — exactly what this variant is for.
  - **Met zoekveld** (`.gl-v2-select-panel-search`) — adds a bordered search input header + a
    "N RESULTATEN" label above the list. Defined, unused: nothing on this page needs to search a
    dropdown's own options today.
  - **Met zoekveld + nieuw item** (`.gl-v2-select-panel-newitem`) — the search variant plus a fixed
    footer (outside the scrollable option list, `max-height:196px` on the list itself) holding a
    dashed-border "+ Nieuw item toevoegen" button — the reference's own reasoning for the dashed
    border applies here too (a real but placeholder-flavored affordance, same dashed-border
    vocabulary used elsewhere in gl-v2 for "acknowledged, not fully wired yet"). Also unused today.
- **Tablet (768–1023.98px)** — same range as the userbox/table's own tablet states, not a
  component-specific breakpoint. Despite the reference's own "COMPACTER" heading, the actual
  numbers grow (44px trigger/rows, up from 40px/9px×10px) — "compacter" describes the panel as a
  whole next to its surroundings, not the touch targets themselves.
- **Mobiel (<768px) — bottom sheet.** The same panel becomes a `position:fixed` bottom sheet
  (rounded top corners, drag-handle `::before`, a title + "Sluiten" header that only exists for
  this form factor) with a dimming backdrop — `gl-v2-invoices.js`'s `positionBookyearPanel()`
  explicitly skips its `getBoundingClientRect()` math below 768px and lets this CSS pin the panel
  instead. `.gl-v2-select-backdrop`/`.gl-v2-select-sheet-header` are `display:none` outside this
  breakpoint by default — without that base rule they'd render as bare unstyled `<div>`s at
  desktop/tablet widths instead of not existing at all.

### Tekstvelden
Design-handoff optie 4i ("Tekstvelden — label, placeholder, met en zonder icoon, zelfde 40px als
de dropdown"). Generic, reusable component (`gl-v2-shell.css`, not page-specific), same height/
radius language as the Select/Dropdown component above (40px/8px desktop, 44px/10px tablet+phone
— unlike the dropdown, one shared media query, since a text field never becomes a bottom sheet on
phone). Built for the Facturen search field — the only real instance today — same "build the whole
system, apply the part that's real" approach used elsewhere in this pilot.

- **Structure** (`.gl-v2-field`) — an optional `.gl-v2-field-label` (uppercase, 9px), the
  `.gl-v2-field-box` shell (border, icon slot, `.gl-v2-field-input`), and an optional
  `.gl-v2-field-help` line below. All three stack in one `flex-direction:column;gap:5px` wrapper.
- **State without JS.** Most states are pure CSS, no state class needed from the caller: **leeg vs.
  ingevuld** (`:not(:placeholder-shown)` on the input — darker/600 text, icon turns Primary; this
  means every field using this component must always carry a real `placeholder` attribute, or the
  pseudo-class never matches and the field reads as permanently "empty"), **focus**
  (`:focus-within` on the *whole* `.gl-v2-field`, not just the box — the label sits as the box's
  sibling, so a box-only `:focus-within` can never reach it; same gold-ring language as the
  dropdown/buttons, `outline: 2.5px solid gold, offset 2px`), **geblokkeerd**
  (`:has(.gl-v2-field-input:disabled)` on the box — the native `disabled` attribute alone drives
  the whole visual, no companion class to remember). **Fout** stays an explicit `.gl-v2-field.is-
  error` class — there's no native pseudo-class for "this value failed validation", so this one
  state still needs the caller (or a future form's JS) to set it.
- **Icon slot** — same "refers to the kind of data, not the action" rule as the dropdown's icon,
  16px desktop / 17px touch, muted at rest, Primary once filled/focused, error/disabled red-ish or
  muted-light (mirrors the icon-recoloring rules already established for the dropdown/buttons).
- **Clear ("×") button** (`.gl-v2-field-clear`) — shown only once the field has content, via the
  same `:not(:placeholder-shown)` trick (no JS-toggled class to show/hide it, only the click itself
  needs a handler). Used by the Facturen search field: clicking it empties `#search-term`, re-runs
  `table.search("").draw()`, and returns focus to the field (`gl-v2-invoices.js`).
- **Prefix/suffix slots** (`.gl-v2-field-prefix` — plain inline text like `€`; `.gl-v2-field-suffix`
  — a small pill-chip like a currency-code badge) and the **meerregelig** variant
  (`.gl-v2-field-box-textarea`, 104px, top-aligned content, 1.6 line-height) are built per the
  reference but unused today — no field on any gl-v2 page needs a suffix or multiple lines yet.
  A `.Currencymask` field with a `.gl-v2-field-suffix` (`€`) hides the suffix when the value no longer fits:
  `currency.js` toggles `.is-suffix-hidden` on the `.gl-v2-field-box` (CSS in `gl-v2/forms.css`).
  Give such a box at least ~110px so `10.000,00` stays visible next to the `€`.

**Veldhoogte = één variabele.** `.gl-v2-field-box` én `.gl-v2-select-trigger` (en dus ook de datumkiezer) nemen hun hoogte uit `--gl-v2-field-h` (standaard 40px, `gl-v2/forms.css`). Wil een pagina compactere velden (tabelcellen, toolbars), zet dan `--gl-v2-field-h: 34px` op de *container* — NIET `height` op `.gl-v2-field-box` — zodat een dropdown naast een tekstveld nooit een andere hoogte krijgt.

- **Field group** (`.gl-v2-field-group`) — two `.gl-v2-field`s in a row (e.g. street + number),
  sharing the same 40/44px height as the dropdown so a row mixing a field and a dropdown still
  lines up. `.gl-v2-field-narrow` fixes one member to 92px instead of splitting the row evenly.
  Defined, not applied on any real form yet.
- **Real example: Facturen search field.** `Views/Invoices/Core/IndexV2.cshtml`'s toolbar search
  replaced Bootstrap's `.input-group`/`bx-search` markup with `.gl-v2-field` + `.gl-v2-field-box`
  (icon + input + clear button) — no `.gl-v2-field-label` here, a label above a toolbar search box
  doesn't fit that context the way it would in an actual form. `.gl-v2-toolbar-search` (page CSS,
  `gl-v2-invoices.css`) gives it `flex:1;min-width:0` so it still shares the toolbar row with the
  bookyear dropdown and shrinks correctly on a phone-width screen — same min-width:0 fix the old
  `.input-group` needed before it.

### Modals
Design-handoff optie 4j ("Modals per type en per schermformaat — desktop, tablet, mobiel"). Generic,
reusable component (`gl-v2-shell.css`, not page-specific) for two of the reference's four modal
types — **TYPE 1 "Bevestiging"** (`.gl-v2-modal-confirm`, small, no input) and **TYPE 2 "Formulier"**
(`.gl-v2-modal-form`, medium, with fields). TYPE 3 ("Keuzelijst/Acties") is the Facturen row-actions
sheet, documented separately above under its own heading since it's specific to that one component
rather than a general-purpose modal; TYPE 4 ("Melding", a toast) isn't built yet — no gl-v2 page has
needed one so far, same "don't build ahead of a real need" call as the rail's badge/disabled states.

**Foundation, not a rebuild.** Both types sit on top of Bootstrap's own `.modal`/`.modal-dialog`/
`.modal-content` structure and its JS (`new bootstrap.Modal(el, {...})`, already loaded app-wide) —
that engine already handles show/hide, focus trap, Esc, scroll-lock, and backdrop injection
correctly, so there was no reason to reimplement any of it. What's entirely gl-v2's own is the
*visual* layer: every rule here is scoped under `.gl-v2-modal-confirm`/`.gl-v2-modal-form`, and none
of it assumes a single Bootstrap default (padding, radius, shadow, color) — border, radius, shadow,
spacing, and typography are all set explicitly, nothing inherited from Bootstrap's own `.modal-*`
look. The one piece left alone is Bootstrap's own `.modal-backdrop` (the scrim): Bootstrap's JS
appends that element as a direct child of `<body>`, outside the `.gl-v2` wrapper div entirely — a
`.gl-v2 .modal-backdrop` rule simply wouldn't match it, and restyling `.modal-backdrop` unscoped
would leak onto every non-gl-v2 page in the app that also opens a Bootstrap modal, which the Do's/
Don'ts rule below ("keep every new gl-v2 CSS selector scoped under `.gl-v2`") rules out. Bootstrap's
own `rgba(0,0,0,.5)` scrim stays as-is — close enough to gl-v2's own `rgba(18,28,18,.45)` elsewhere
that it doesn't read as a real inconsistency.

**TYPE 1 — Bevestiging, three color variants.** Desktop 460px, centered, `border-radius:14px`,
Flyout-strength shadow. Body is a flex row: a 38px icon circle (`.gl-v2-modal-icon`) + a text block
(`.gl-v2-modal-title`, serif 500/18px; `.gl-v2-modal-desc`, muted 12.5px/1.6). Footer has a hairline
top border, buttons right-aligned. The variant lives on the icon —
**`.is-danger`** (`--gl-v2-danger-tint` bg, `--gl-v2-danger` icon — destructive actions, e.g.
deleting an invoice), **`.is-warning`** (`--gl-v2-warning-tint` bg, `--gl-v2-warning` icon —
irreversible but not destructive, e.g. issuing/locking an invoice), **`.is-success`**
(`--gl-v2-primary-tint` bg, `--gl-v2-primary` icon — confirms a positive outcome) — **and, since the
4j button-states refinement pass, also on `.modal-content` itself**: `.is-warning`/`.is-danger` add
a 3px top accent stripe (`--gl-v2-warning`/`--gl-v2-danger`) matching the reference's "gouden streep
boven"/"rode streep boven"; `.is-success` deliberately adds none (the reference's own primary
example carries no stripe, just a green icon and a green button). The icon *glyph* itself (which
Phosphor class) is the caller's choice; the variant classes only ever touch color, never layout.
`--gl-v2-danger`/`--gl-v2-danger-tint`/`--gl-v2-warning`/`--gl-v2-warning-tint` are tokens
(`gl-v2-tokens.css`) — danger red existed only as a repeated raw `#8B2A2A` literal before this;
tokenizing it here doesn't retrofit every existing usage elsewhere in the file, just gives new code
a name to reach for. Warning used to reuse the decorative `--gl-v2-gold`/`--gl-v2-gold-tint` tokens;
the refinement pass split it into its own `--gl-v2-warning` (`#8A6A32`, darker/more legible than
Gold's `#C9A96E`) once the reference's own button-states matrix made clear the two were never meant
to be the same color — see the Colors section above.

**Modal-footer button states (4j "KNOPSTATEN IN DE MODAL," refinement pass).** A modal confirmation
is always the highest-emphasis action on screen, so its footer buttons go filled/high-emphasis with
the reference's exact rust/hover/ingedrukt/uit hex per family — this **supersedes** the original
"Annuleren reuses `.gl-v2-btn-text` as a plain reuse, no new look" note above: the class stays
`.gl-v2-btn-text` (still true, no fourth button family invented), but scoped inside a modal footer
(`.gl-v2-modal-confirm .modal-footer`, `.gl-v2-modal-form .modal-footer`) it now renders the
matrix's neutral bordered "SECUNDAIR" look instead of a pure ghost button. `.gl-v2-btn-primary`/
`.gl-v2-btn-danger` get the same scoped treatment — both already exist as lower-emphasis looks
*outside* modals (row actions, toolbars) and that existing look is deliberately left alone; only
their footer-context rendering changes. `.gl-v2-btn-warning` is new (first use is exactly this
matrix) and needed no scoping — there was no prior outside-modal look to preserve, so its one
definition in the Buttons section already matches the modal spec everywhere. The matrix's sixth
state, "bezig" (loading), is a generic `.is-loading` utility on `.gl-v2-btn` (opacity `.75`,
`cursor:wait`, not modal-scoped — any button may carry it) — `gl-v2-shell.js`'s
`initModalButtonLoading()` applies/clears it automatically on a modal form's submit button, and
exposes `window.GlV2Modal.setButtonLoading/clearButtonLoading` for a button-triggered (non-form)
confirm action to call itself.

**Reusable partial.** `Views/Shared/GlV2/_ModalConfirm.cshtml` + `Models/GlV2/GlV2ModalConfirmVm.cs`
— the "one fixed confirm target per page" case (e.g. a detail page's own delete button) can now
`@@await Html.PartialAsync("GlV2/_ModalConfirm", new GlV2ModalConfirmVm { ... })` instead of hand-
rolling the dialog/content/icon/form/footer markup. A per-row confirmation with swappable content
(the Facturen list's own delete modal) still doesn't fit a static partial and keeps the AJAX-loaded-
partial pattern documented below.

**TYPE 2 — Formulier.** Desktop 500px, header (serif 19px title + `.gl-v2-modal-close`, a from-
scratch 30px circular icon button — not Bootstrap's own `.btn-close`, which draws itself from a
background-image rather than an icon font and would need just as much overriding to reach the gl-v2
look), body as a 2-column field grid (`gap:12px` — a `.gl-v2-field-group`/`.gl-v2-field-full` child
spans both columns), footer matching TYPE 1's. Built in full per the reference; not wired to a real
page yet, so treat it the same as the Select's search-panel variant or the Field's prefix/suffix —
ready, unused, don't remove it for looking idle.

**Tablet (768–1023.98px).** TYPE 1 narrows to 420px and its footer buttons go `flex:1;height:44px`
each (full-width, side by side, replacing the desktop's right-aligned natural width). TYPE 2 narrows
to 380px (fixed during the 4j refinement pass — the reference's own card was already drawn at
380px, its label just used to misname it "480px"; the code briefly matched neither number at 420px,
now corrected to the reference's actual 380px), drops to one field column, and its close button
grows to 36px — same numbers/reasoning as every other tablet touch-target bump elsewhere in gl-v2
(Select, Field).

**Mobile (<768px) — the two types deliberately diverge here.** TYPE 1 becomes a **bottom sheet**,
same recipe as the row-actions sheet and the bookyear dropdown's own mobile panel: `.modal-dialog-
centered` is already a flex container (`align-items:center`), so tipping just that one property to
`flex-end` is enough — no `!important` needed to fight Bootstrap's own inline `display:block` on
`.modal`, because that inline style lives on `.modal` itself, not on the alignment property being
overridden. A drag-handle (`::before`, same dashed-grey token as every other gl-v2 sheet) marks the
sheet's top edge, and the footer switches to `flex-direction:column-reverse` — the buttons' *DOM*
order stays Annuleren-then-primary (keyboard/reading order untouched), the CSS reversal alone puts
the primary action visually on top, matching the reference's own "primaire actie bovenaan" without
needing the caller to reorder markup per breakpoint.

TYPE 2 becomes **full screen**, not a sheet — a sheet would halve the available window the moment a
field's on-screen keyboard opens, which is exactly the reason the reference itself gives ("geen
sheet maar een volledige pagina"). Rather than hand-rolling "force `.modal-dialog` to 100vw/100dvh,"
this reuses Bootstrap's own `.modal-fullscreen-md-down` utility class (added in markup, not CSS) —
Bootstrap's own `md` breakpoint (768px) happens to land on gl-v2's own phone threshold exactly, so
there's no reason to duplicate that behavior by hand. gl-v2's layer on top is purely visual: the
header goes solid Primary-green with a white serif title (same language as the mobile topbar
elsewhere in gl-v2) and `.gl-v2-modal-close` reorders to the front (`order:-1`) and recolors for the
dark header; the footer again goes `column-reverse` for a stacked, primary-on-top button order, with
`env(safe-area-inset-bottom)` padding added at both breakpoints' sheets/full-screens so content
clears the home-indicator area on notched phones.

**Real example: Facturen confirmation modals.** Both of `Views/Invoices/Core/IndexV2.cshtml`'s modals are
TYPE 1. The **delete** confirmation (`.is-danger`) used to load its content into a magnific-popup/
`.modal-block` (`Views/Invoices/Core/Index.cshtml`'s older, non-gl-v2 pattern) — it's now a Bootstrap
modal (`#deleteInvoiceConfirmModal`) whose `.modal-content` is filled via the same AJAX call as
before, just pointed at a new controller action (`InvoicesController.ModalDeleteV2`, sharing its
row-lookup/permission logic with the original `ModalDelete` through one extracted private method) and
a new, from-scratch partial (`Views/Invoices/Modals/_ModalDeleteInvoiceV2.cshtml`) — only the wording
carried over from the old partial, no markup or class. The legacy `Index.cshtml` page and its
`ModalDelete` action/partial are untouched, so nothing about the old page's look or behavior moved.
The **nummeren** (issue) confirmation (`.is-warning`) was already a plain Bootstrap modal; it's now
skinned the same way, no controller/partial changes needed since its content was always static markup
in the page itself. Its confirm button was originally `.gl-v2-btn-primary` (green) despite the
modal's own warning tone — a real mismatch the 4j refinement pass caught and fixed to
`.gl-v2-btn-warning`, matching the reference's own warning-modal example (gold confirm button, not
green). `#invoiceProcessingModal` (a transient "please wait" spinner, not a TYPE 1/2 confirmation or
form) is deliberately left as plain Bootstrap styling — it doesn't fit either type, and reskinning it
wasn't asked for.

### Meldingen (toasts)
Design-handoff optie 4g ("Mobiele filters, foutmelding, modals en meldingen (toasts)"), the
"MELDINGEN — TOASTS" part specifically. Generic, reusable, project-wide component — one shared
container (`#gl-v2-toast-container`, rendered once in `_LayoutV2.cshtml`) rather than a per-page
element, filled/emptied through `window.GlV2Toast.show(opts)` / `.dismiss(el)` (`gl-v2-shell.js`).
`opts`: `tone` (`success`/`danger`/`warning`/`info`, defaults to `info`), `title`, `body`, optional
`icon` (a Phosphor class overriding the tone's default glyph), optional `action` (label — clicking
it dismisses the toast and calls `onAction`), optional `sticky` (keep it even for a non-`danger`
tone). Card: `.gl-v2-toast` (12px radius, white, the same flyout-strength shadow as the Type 1/2
modals) — icon circle (`.gl-v2-toast-icon`, tone-tinted exactly like `.gl-v2-modal-icon`: success
uses `--gl-v2-primary`/`-tint`, danger `--gl-v2-danger`/`-tint`, warning `--gl-v2-warning`/`-tint`
(the same token the 4j refinement pass split off from decorative Gold), info a flat neutral
`#EDEFEB`/`--gl-v2-muted`), title (sans 600/12.5px), body (muted, 11.5px/1.5), an optional action
link, and — desktop/tablet only — a `ph-x` close button (the reference's own literal "×" glyph is
replaced with a real Phosphor icon, per the existing Icons rule below: every gl-v2 icon is a
confirmed Phosphor Regular glyph, not ad-hoc text).

**CSS Grid, not flexbox, for the card.** Icon/title/body/action/close are five flat grid items
(`grid-template-areas`), not title+body nested in their own wrapper div. The reason: mobile moves
the action link from "beside the text, right-aligned" to "under the text, in the same column" —
flexbox has no way to relocate a sibling into a different parent per breakpoint, but
`grid-template-areas` can reposition any item anywhere, purely in CSS, off the exact same flat DOM
`gl-v2-shell.js` always builds. No JS branching needed for the two layouts.

**Two locations, by type — the reference's own rule, read carefully.** Toasts (any tone, including
a *failed* async result like "Verzenden mislukt") live bottom-right on desktop/tablet. The
reference's explanatory text names two exceptions to that single spot, and it's easy to misread the
first one as a second *toast* location — it isn't: **a blocking validation error** (one that
prevents an action from even starting, e.g. a required field) gets shown **inline**, next to the
field or above the table, and is **not part of this component at all** — no inline-error component
was built here, since nothing in this pass needed one (Facturen/IndexV2's table is server-rendered
from the initial request, so it has no "table failed to load" ajax-failure case to wire one to).

**Update (2026-09-30): that component now exists** — `.gl-v2-inline-error` (`gl-v2/toasts.css`, right
after the toast block), `.is-danger`/`.is-warning`, same color tokens and icon-circle idea as the
toast so the two read as one family, but deliberately **no JS factory** like `GlV2Toast.show(...)`: a
toast can originate from anywhere (any AJAX response, any page), so it needs a shared container and a
runtime API; an inline error always belongs to one fixed spot already in that page's own markup, so
it's just the CSS class plus a `hidden` toggle the page's own script flips. Built while chasing down
`Projecten/InvoicingV2`'s eindafrekening-blocking case (checking the last schijf of a group while the
account still has an unsigned WO) — an earlier attempt used a TYPE 1 `.gl-v2-modal-confirm.is-warning`
for that, which the 4g reference's own placement advice rules out for a blocking error ("inline bij
het veld of boven de tabel", not centered). Niels then chose a toast for that *specific* interaction
after all — it's a condition only discovered after a checkbox click, not a static field validation,
so the toast's "mislukte actie" framing fit better than a wall of inline text under a table header —
so `.gl-v2-inline-error` stays defined and ready for the next case that's a better fit (e.g. a form
field failing to validate before submit), but has no live caller yet.

The second, real exception is breakpoint-based, not type-based: **mobile** moves the *whole* toast stack
from bottom-right to **top, under the topbar** (`top: 72px` — the 62px topbar plus a 10px gap) so it
never sits under the bottom quick-actions bar or a thumb. Tablet keeps the desktop corner, just
narrower (380px, matching the reference's own "TABLET · RECHTSONDER, 380PX BREED" label) with a
bigger icon/text and no × (see below).

**Auto-dismiss, persistence, and the swipe gesture.** Any non-`danger` toast self-dismisses after 5
seconds (`AUTO_DISMISS_MS`); a `danger` toast (or one passed `sticky: true`) stays until the user
closes it — the reference's own rule ("fouten blijven staan tot ze gesloten worden"). At most 3
toasts show at once (`MAX_VISIBLE`); a 4th push silently drops the oldest rather than growing the
stack unbounded. Tablet and mobile show no × — "kruisje vervalt — vegen naar rechts sluit" — so
`enableSwipeDismiss()` (Pointer Events, works for mouse and touch alike) lets a rightward drag past
an 80px threshold dismiss the card; it's wired on every toast regardless of breakpoint (harmless
extra affordance on desktop, where the × still does the same job), not conditionally on screen
width, since there's no reason to withhold a working gesture just because a viewport happens to be
wide.

**Replaces the existing PNotify-via-TempData system, on gl-v2 pages only.** `_Layout.cshtml` (the
current, shipped shell) still shows a PNotify popup for any `TempData["Message"]` a controller set
via `BaseController.AddMessage(type, message, title)` — a pattern used by dozens of controllers app-
wide, not just Invoices. `_LayoutV2.cshtml`'s own `$(window).on('load', ...)` block reads that exact
same `TempData` contract but now calls `GlV2Toast.show(...)` instead of `new PNotify(...)`, with a
small tone remap (PNotify's `type` was `success`/`error`/`notice`/`info` → `success`/`danger`/
`warning`/`info`). **This means every existing `AddMessage(...)` call anywhere in the app already
shows as a gl-v2 toast the moment a user is on a gl-v2 page and that redirect lands — no per-
controller changes were needed or made.** `_Layout.cshtml` itself is untouched; PNotify's own
CSS/JS includes stay in `_LayoutV2.cshtml` too (some page-level `@@section PageScripts` still call
`new PNotify(...)` directly for their own reasons — out of scope to hunt those down and convert them
in this pass) — only the one shared TempData-driven block changed.

**Real example: Facturen.** `InvoicesController.Delete` already calls
`AddMessage("success", "Factuur verwijderd.", "Factuur")` before redirecting back to `Index` (which
dispatches to `IndexV2` on a gl-v2 session) — deleting any invoice from `Facturen - BCO` (or any
other issuer) now shows a gl-v2 success toast on the reload instead of a PNotify popup, with zero
Invoices-specific code written for it. `BookInvoices`/`Issue`'s own `AddMessage("error", ...)` calls
(missing permissions, no linked Octopus dossier, etc.) show the same way, as danger toasts.

### KPI-kaarten
Design-handoff optie 7a ("KPI-kaarten — max 8 naast elkaar op desktop, herschikt op tablet en
mobiel") — the first piece of the gl-v2 **Dashboard** pass (`Views/Home/*`), distinct from the
Facturen work above. Generic, project-wide component (`Views/Shared/GlV2/_KpiStrip.cshtml` +
`Models/GlV2/GlV2KpiItemVm.cs`), not dashboard-specific — any page can render a
`List<GlV2KpiItemVm>` (`Label`, `Value`, `IconClass`, `Tone`: `Primary`/`Warning`/`Danger`) through
it.

**Two card shapes, one shared DOM — but *not* the toast card's flat-grid trick.** First attempt
copied the toast card's approach directly: icon/label/value as three flat `grid-template-areas`
items, no wrapper. That broke visibly — "ruim" needs the icon to span both the label row and the
value row (`"icon label" "icon value"`), and CSS Grid's own spec requires the tracks a spanning item
covers to grow enough to fit it; with label+value's own tiny content height nowhere near the icon's
48px, the browser inflated the auto rows unevenly to compensate, showing up as a visible gap between
title and value the toast card's icon-in-a-single-row case never has to deal with. The reference
itself, read closely, was never a flat-DOM reflow to begin with: "ruim" is a flex row (icon + a
*separate* flex column holding label+value snugly together); "compact" is a flex column (a row of
icon+label, then value on its own line) — two genuinely different nestings, not one reordered via
media query. Fixed by matching that: `.gl-v2-kpi-text` wraps label+value in the DOM; under compact
it's `display: contents` (dissolves the wrapper, label/value go back to being two independent grid
items — the icon only ever spans *one* row there, so the original inflation problem can't occur);
under "ruim" (`:not(.is-compact)`, `≥1024px`) `.gl-v2-kpi-card` itself switches from `display: grid`
to a plain flex row, and `.gl-v2-kpi-text` becomes a real `flex-direction: column` holding label and
value tight together as their own block beside the icon — exactly the reference's own structure,
reached from one shared markup via `display: contents` rather than two server-rendered variants.

**Which shape, when — driven by item count, not breakpoint alone.** The reference shows "ruim" only
at desktop width and only up to 4 cards; 5-8 cards at desktop, and tablet/phone regardless of count,
always get "compact." The partial counts `Model.Count` and adds `.is-compact` to the strip from 5
items up — the CSS never re-counts, it only ever reads that one class. Desktop column count
(`--gl-v2-kpi-desktop-cols`, a CSS custom property set inline by the partial) is `Math.Min(count, 8)`,
or `4` once there are more than 8 — "boven de acht: nooit een negende kolom maar een tweede rij van
vier," so the grid wraps to a second row instead of ever going to 9 across. Tablet and phone ignore
count entirely and always use their own fixed column count (4 / 2) — the reference's per-count
distinction is drawn only for desktop.

**One breakpoint axis, not two.** The reference separately notes tablet portrait shows 3 per row,
landscape 4 ("de kaart zelf verandert niet") — an orientation-based split. Not built: gl-v2's
breakpoints have been width-only everywhere else in this pilot (768px/1024px, never
`orientation:`), and a landscape tablet's width mostly already crosses the 1024px desktop threshold
in that same scheme anyway — adding a second, orientation-based axis just for this one component
would be a real, un-asked-for precedent, not a faithful copy of the reference's own device-based
thinking translated into gl-v2's already-established width-based one.

**Mobile "Toon alles."** The reference's own rule — "de vier belangrijkste eerst; de rest achter
'toon alles' zodat de werven zichtbaar blijven" — is phone-only: the partial renders a toggle
button whenever there are more than 4 items, but the button (and the `:nth-child(n+5) { display:
none }` rule hiding cards 5+) is itself only visible under 768px via CSS — at tablet/desktop widths
the button exists in the DOM but stays hidden and every card shows. `initKpiToggle()`
(`gl-v2-shell.js`, delegated on `document` like every other gl-v2 toggle) flips `.is-expanded` on
the strip and swaps the button's expand/collapse label spans.

**Real example: Projectleider dashboard.** `Views/Home/_DashboardProjectleider.cshtml`'s existing
KPI strip (4 cards: Actieve projecten / Open punten / Urgent / Achterstallig — Bootstrap
`.card-featured-left`/`.widget-summary` markup from the legacy Porto admin theme, not anything in
`dashboard-projectleider.css` itself, which only ever supplied the severity border/icon-color
overrides) is now branched on the existing `useGlV2Layout` flag: the `else` branch is the untouched
legacy markup; the gl-v2 branch builds the exact same four values (`nietOpgeleverd.Count`,
`Model.OpenIssuesCount`, `urgentMeldingen.Count`, `overdueCount`) into `GlV2KpiItemVm`s with the same
tones (Primary/Primary/Danger/Warning) the legacy cards already used, and renders `_KpiStrip`. Icons
moved Boxicons → Phosphor per the existing icon rule: `bx-buildings`→`ph-buildings`,
`bx-alert-circle`→`ph-warning` (not `ph-warning-circle` — that glyph is already used for the "Punt"
mobile quick-action elsewhere in gl-v2's own Home chrome, and reusing it for "Urgent" too would put
two identical icons in the same KPI row), `bx-task`→`ph-warning-circle` (for "Open punten," matching
that same "Punt" quick-action glyph on purpose — same underlying concept), `bx-timer`→`ph-timer`.
The other 4 role dashboards (`_DashboardCeoCfo`/`Boekhouding`/`Ontwikkelaar`/`Verkoper`) each still
have their own Bootstrap KPI strip, untouched — same component, same VM, ready for them whenever
that pass happens; this round only converted the one with the most concrete, already-real data to
verify against.

### Contextmenu (generic)
Extraction of Invoices' "···" row-actions menu recipe (`gl-v2-invoices.css`/`.js`,
`.gl-v2-row-menu`) into the shared shell (`gl-v2-shell.css`/`.js`, `.gl-v2-menu` +
`window.GlV2Menu`) — that recipe had been rebuilt ad hoc 3-4 times already (row menu, boekjaar
select panel, rail flyouts, mobile quick-actions sheet), each its own trigger/position/backdrop
code. This is the first shared version: a floating panel (`≥768px`, positioned via
`getBoundingClientRect`, same math as `positionRowMenu`) and a bottom sheet with scrim (`<768px`,
CSS-only — JS skips positioning below that width, same "just skip it" convention used everywhere
else in gl-v2). Deliberately has no "always-visible inline row" third state the way Invoices'
version does — every caller here opens from a real button, never an always-shown icon strip.
Trigger appearance is intentionally left to the caller (the snooze clock icon looks nothing like a
"···" button); only the panel/items are themeable. First consumer: the meldingenscherm's snooze
menu below.

### Meldingenscherm
Design-handoff optie 7b ("Meldingenscherm — paneel op desktop, volledig scherm op mobiel"). Second
piece of the gl-v2 **Dashboard** pass, after the KPI strip. Generic component
(`Views/Shared/GlV2/_MeldingenPaneel.cshtml` + `_SnoozeMenu.cshtml` +
`Models/GlV2/GlV2MeldingenPanelVm.cs`), wired into `Home/Index` for the Projectleider dashboard
first (same "convert the one with concrete real data first" call as the KPI strip — the other 4
role dashboards keep their own, simpler meldingen sections untouched for now).

**One DOM, three presentations, same trick as the KPI strip's "shrink to fit" work.** `.gl-v2-mc-
panel` is `display:none` by default; a `≥768px` override forces `display:flex` back on regardless
of open/closed state (the desktop panel has no open/closed concept — it just always sits in the
dashboard column); a `768–1023.98px` override instead makes `.is-open` a `position:fixed` popover
(360px, max 420px tall then scrolls — the reference's own note); below `768px`, `.is-open` is a
full-screen overlay. Two header variants render server-side every time (`.gl-v2-mc-header` for
desktop/tablet, `.gl-v2-mc-mobile-header` + filter chips for phone) and CSS shows exactly one —
same "two variants, CSS picks" pattern as the desktop/mobile userbox elsewhere in gl-v2, chosen
over building the header client-side. The bell trigger itself (`.gl-v2-topbar-bell`, `_LayoutV2.
cshtml`) is optional chrome, gated on `ViewData["HasNotificationsBell"]` (same pattern as
`@@section MobileQuickActions`'s own `HasMobileQuickActions` flag) — no bell renders on a page
that never gave the layout anything to open.

**Why the badge count has to be computed in the controller, not the partial.** The obvious place
to compute "how many meldingen" is right where the groups themselves get built —
`_DashboardProjectleider.cshtml`. But that runs as part of `@@RenderBody()`, which executes
*after* `_LayoutV2.cshtml`'s topbar has already rendered; `ViewData` set inside the partial simply
can't reach back up into already-emitted markup. `HomeController.Index()` therefore re-derives
just the count (same three sources, same project filter, same danger/warning-only rule as "de
teller telt alleen de eerste twee") before returning the view, and sets `ViewData[
"NotificationsBellCount"]` there. This is the one piece of this feature with real duplicated
logic between controller and partial — accepted rather than restructuring `HomeModel` into a
"dashboard sections know their own counts up front" shape, which is a bigger refactor than this
pass earned.

**Snooze needs a stable identity for something that doesn't have one.** The three melding sources
(insurance warnings, project-info flags, contractor comments) are computed live on every page load
from three unrelated queries — none of them is a real, persisted "Melding" row with its own Id.
The *existing* (pre-gl-v2) meldingencentrum already solved this the same way this pass does:
identify a melding by a hash of `projectId|category|tekst`. That old version hashed it client-side
into a `localStorage` key (`gl-snz-{hash}`) with a hardcoded 7-day expiry and no server
persistence — snoozing didn't survive a different browser, a cleared cache, or actually meaning
what the reference's "Morgenochtend/Over 3 dagen/Volgende week/eigen datum" options imply. This
pass replaces that with a real table (`MeldingSnooze`, migration `043`, `UserId` + `MeldingKey`
(`CHAR(64)`, a SHA-256 hex digest) + `SnoozedUntil`, unique on `(UserId, MeldingKey)`) and a
matching `MeldingKeyHelper.ComputeKey(projectId, MeldingType category, tekst)` in
`CPMCore.Models` — deliberately typed to take the *enum*, not a raw string, because the three
sources don't agree on category casing (`WarningBO.Category` arrives lowercase from one source,
title-case from the VM elsewhere) and hashing the raw string would silently produce a different
key for the same melding depending which code path touched it last. Every caller — the controller's
badge count, the partial's group-vs-snoozed split, the `SnoozeMelding`/`UnsnoozeMelding` AJAX
actions — normalizes through `MeldingTypeHelper.FromString` first so they all agree.

**Snooze menu — two pages, one `.gl-v2-menu`.** `_SnoozeMenu.cshtml` renders both
`.gl-v2-snooze-page-options` (Morgenochtend / Over 3 dagen / Volgende week / Eigen datum kiezen)
and `.gl-v2-snooze-page-calendar` inside the same panel; `gl-v2-dashboard.js` toggles which one
carries `.is-active` instead of closing and reopening a different menu — matters because "Terug"
needs to return to the exact options list, not a fresh one. The three relative options' sub-labels
("ma 22 sep · 08:00") are computed client-side *at open time*, not render time or page-load time —
a dashboard tab left open overnight would otherwise show a stale "morgenochtend" by the time
someone actually clicks it. The calendar itself (`gl-v2-dashboard.js`, `renderCalendar()`) is a
plain from-scratch month grid — Monday-first per the reference's own `calHead` (M/D/W/D/V/Z/Z),
past days disabled, today outlined, selection filled — rebuilt on month navigation; no calendar
library, this is a small enough widget not to need one.

**Toast confirms, "Ongedaan maken" undoes.** On a successful snooze, the row is removed from the
DOM immediately (no reload) and `window.GlV2Toast.show(...)` fires with the exact "Gesnoozed tot …"
label the server computed, an `action: "Ongedaan maken"` that calls `UnsnoozeMelding` and reloads
on success — matching the reference's own line, "Toast bevestigt de keuze." An already-snoozed
row's own "Nu tonen" button (in the panel's own snoozed-items footer) does the same unsnooze-then-
reload; reloading rather than patching the item back into its live severity group client-side is a
deliberate simplification — correct end state, just via a round-trip instead of rebuilding the
group logic twice.

**Known gaps, left for a later pass.** "Alles gelezen" renders (both header variants) but is
disabled with reduced opacity and no click handler — read-state persistence is a separate feature
this pass didn't build, and the Do's/Don'ts "honest disclosed placeholder" rule applies here rather
than shipping a button that visibly does nothing. The badge count goes stale by however many items
were snoozed in the current page view until the next reload (the controller-computed number isn't
re-fetched after a client-side snooze). Tablet's own portrait/landscape distinction from the
reference isn't built, same reasoning as the KPI strip's identical call. The other 4 role
dashboards' meldingen sections stay on the legacy, client-side-snooze implementation until they get
their own conversion pass.

### Progress bar (7c) — global, reusable
`GlV2ProgressBarVm` (`CPMCore.Models.GlV2`) + `Views/Shared/GlV2/_ProgressBar.cshtml`. Not tied to
projects — any label/value/percentage triple can render through it. `Tone` (`Primary`/`Complete`/
`Over`/`Behind`) picks the fill color and, on `Complete`, adds the reference's checkmark; the bar
itself never compares numbers to decide its own tone — a caller passes the tone it already decided
on. This split matters because the one caller built so far (the project card, see 7d below) has a
genuinely business-specific rule for `Behind` (Fysiek noticeably behind Financieel, not any
Fysiek-vs-Financieel gap at all) that has no business living inside a generic bar component. The
fill width itself is always `Math.Clamp(Pct, 0, 100)` — an `Over` bar can show "134%" as its
`ValueLabel` while the visual track still stops at 100%, matching the reference's own over-budget
example. `ShowValue: false` drops the label/value row entirely for compact contexts (used by the
project card's mobile row, see below) while keeping the same track/fill/tone markup.

### Project card (7d)
`Views/Shared/GlV2/_ProjectCardV2.cshtml`, wired into the Projectleider dashboard's "Mijn Werven"
grid (`_DashboardProjectleider.cshtml`) behind the existing `useGlV2Layout` branch. Reuses
`ProjectWerfCardVM` as-is — no new query, no new data plumbing — and deliberately keeps every
functional hook class/id/attribute from the legacy card (`.gl-werf-col`, `.gl-arrange-bar`/
`.gl-drag-grip`/`.gl-arrange-up`/`.gl-arrange-down`, `.gl-pin-toggle`, `data-project-id`/`-status`/
`-search`) unchanged, so the dashboard's existing inline jQuery UI Sortable + Pin/Unpin/Reorder AJAX
needed zero JS changes to work against the new markup — only new `gl-v2-project-*` classes were
added alongside for presentation.

**Deliberate behavior change from the legacy card.** The legacy `_ProjectWerfCard` silently forced
progress to 100% and showed a green "Opgeleverd op …" message once the delivery date had passed —
an assumption, not an actual delivery record. 7d's own stated rule ("bij nadering wordt de tekst
goud, bij overschrijding rood") is explicit and replaces that guess: the card always shows the real
Fysiek/Financieel percentages, and only the footer date row's *tone* changes — gold under
`is-near` (`daysLeft < 14`, not yet overdue) or red under `is-over` (`daysLeft < 0`) — reusing
`--gl-v2-warning`/an existing danger token rather than inventing a new status color.

**Two DOM shapes, one card, CSS picks.** Same precedent as the Invoices table/mobile-card split:
the full desktop card and a compact `.gl-v2-project-mobile-row` (58×58 thumbnail + name/location +
two unlabeled bars) both render inside the same `<a>`, and CSS toggles which is visible per
breakpoint. A single flexible DOM (the trick used for the KPI/toast cards) didn't fit here — the
mobile row drops badges, the footer, and the full-size photo entirely rather than just reflowing,
so it's a genuinely different shape, not a resize of the same one.

**Layout.** Desktop: CSS Grid, `repeat(auto-fill, minmax(300px, 1fr))`. Tablet (768–1023.98px):
forced to exactly 2 columns (`repeat(2, minmax(0, 1fr))`) per explicit requirement, not
auto-fill's natural 2-or-3-depending-on-width. Mobile (<768px): single column, desktop-shaped
elements hidden, `.gl-v2-project-mobile-row` shown instead.

**Rearranging on mobile.** The pin/rearrange chrome (drag grip, up/down arrows) is visually
restyled but functionally the same Sortable-plus-AJAX system as before. The one real fix: the drag
grip (both the legacy `.gl-drag-grip` and the new gl-v2 one) now has `touch-action: none`. Without
it, dragging on a phone was unreliable — the browser could claim a touchmove on the grip as a page
scroll before `jquery.ui.touch-punch.js` (already loaded globally) got a chance to translate it
into the synthetic mouse events Sortable needs. This was the actual root cause, not a missing
library or a Sortable config gap.

**"Mijn Werven" section header.** The vastzetten button (`#mw-add-project`) and the Rangschikken
toggle (`#mw-arrange-toggle`) got gl-v2 companion classes (`.gl-v2-mw-add-btn`,
`.gl-v2-mw-arrange-toggle`) added unconditionally rather than behind a markup branch — safe because
`gl-v2-shell.css` only ever loads on gl-v2 pages, so the same classes are simply inert on the
legacy dashboard. The toggle's active/inactive icon swap (previously hardcoded to Boxicons in the
`enterArrangeMode()`/`exitArrangeMode()` JS) now uses Phosphor (`ph-arrows-down-up` / `ph-check`)
to match the rest of the migration.

### Snelacties-kaart (7f), zoekmodal (7e), tablet-rail/bar (7g)
The old "Snelacties" card (six accordions, each expanding to a full project list) is gone for gl-v2,
replaced by `Views/Shared/GlV2/_SnelactiesCard.cshtml`: one active project chosen at the top, after
which every action is a single click instead of expand-then-pick. Desktop-only — the card renders in
a `col-xxl-2 d-none d-xxl-block` wrapper, so it only exists at ≥1400px (Bootstrap `xxl`, the same
breakpoint this dashboard already uses for `col-xxl-8`/`col-xxl-2`). Below that, the mobile
quick-actions bar/rail (below) is the only place for these actions — never both at once.

**Active project is client-side state, not a new backend column.** `window.GlV2ActiveProject`
(`gl-v2-dashboard.js`) reads/writes `localStorage['gl-v2-active-project']` on this device, falling
back to the first *pinned* project (`window.glV2SnelactiesConfig.pinnedProjects`, server-rendered in
`_DashboardProjectleider.cshtml`) when storage is empty — a new device or cleared cache. Picking a
project in the picker modal only sets this local state; "Dit project vastzetten" in that same modal
is what makes the choice durable across devices/logins, by calling the *existing* `PinProject`
endpoint — same mechanism as pinning a card in "Mijn Werven", not a new one. This is a deliberate
simplification over a real "last active project" server column, disclosed rather than silently
dropped: on a second device that never pinned anything, the card falls back to "Kies een project"
until the user picks (or pins) one there too.

**"OP DIT PROJECT" rows are URL templates, not six lists.** Each of the six project-scoped actions
(Contract, Punt, Factuur, Wijziging, Nacalculatie, Document) carries a `data-url-template="{id}"`
attribute built server-side from the *same* `Url.Action(...)` calls the old accordion used — a
sentinel value (`"__ID__"`) is passed as the route parameter and swapped for the `{id}` placeholder
afterward, so the real route shape (query string vs. segment) never has to be hand-duplicated in JS.
`initActiveProject()` rewrites all six `href`s whenever the active project changes. With no project
chosen, the rows dim and their first click opens the picker instead of navigating (matching 7f's own
"GEEN PROJECT GEKOZEN" callout) rather than landing on a broken link.

**Project picker is one modal, not a card-anchored popover.** 7f's own mockup draws it as a popover
under the card's active-project row, but the same picker is also needed from the "Mijn Werven" `+`
button and the mobile quick-actions bar's "Vastzetten" tile — three different trigger points that
don't all live near the card. Building it as `#glV2ProjectPickerModal`
(`Views/Shared/GlV2/_ProjectPickerModal.cshtml`), opened the same way everywhere via
`data-bs-toggle="modal"`, avoided either duplicating the popover three times or inventing a
positioning system for a popover triggered from arbitrary places. It reuses the Type-3 zoekmodal
visual classes (`.gl-v2-modal-search-*`) rather than a fourth CSS family, plus two additions those
don't have: a "Recent" group (`werfProjects`, client-filtered exactly like the legacy
legacy `#gl-punt-sheet`, before that sheet itself was retired for gl-v2 — see below) and the "Dit
project vastzetten" footer action. Two fixes on top of the first pass: each Recent row now shows a
push-pin glyph next to a project that's already pinned (`Model.PinnedProjectIds`, passed in via a
new `GlV2ProjectPickerVm` wrapper instead of the bare project list the partial originally took —
7f's own mockup draws this pin, the first build of the modal had dropped it), and the footer button
got its own `.gl-v2-modal-search-pin-btn` class instead of reusing `.gl-v2-modal-search-create` (the
Type-3 "add a new record" button, dashed-border variant) — pinning an existing project isn't
"create new", and borrowing that class meant any future restyling of the real create buttons would
silently drag this one along too.

**Klant/Leverancier zoeken (7e) is a real modal now, not a bottom sheet.** New generic component:
`GlV2SearchModalVm` + `Views/Shared/GlV2/_SearchModal.cshtml`, rendered twice (Klant, Leverancier)
with the *existing* `Lookup` endpoints (`Leveranciers/Lookup`, `Klanten/Lookup`) — no backend change.
Centered ~440px on desktop; full screen on mobile via Bootstrap's own `.modal-fullscreen-md-down`
(same convention already used by the Type-2 form-modal, and for the same reason: a bottom sheet plus
an on-screen keyboard would halve the usable window). One disclosed simplification: `Lookup` returns
only `{ id, text }`, no secondary line (VAT number, address) — the result row shows name and an
initials avatar only, rather than adding a backend field purely for a cosmetic second line.

**Tablet rail/bar (7g) reuses the existing mobile quick-actions bar — no parallel implementation.**
The bar (`#gl-v2-mobile-quickactions`, generic across every gl-v2 page via `@section
MobileQuickActions`) previously only showed `<768px`. Its visibility now extends to `<1400px` in two
tiers: `<1024px` (phone and tablet-portrait) keeps today's horizontal bottom bar unchanged; a new
`1024–1399.98px` tier (tablet landscape) reshapes the *same* DOM into a vertical green rail on the
right (`flex-direction:column`, fixed to the right edge), with the "Meer" overflow sheet (already
generic, unchanged JS — `initMobileQuickActions()` in `gl-v2-shell.js`) docking beside the rail
instead of at the bottom. No new overflow logic was written; only the container's CSS shape changes
per breakpoint. An informational "active project" tile (`#gl-v2-qa-rail-active`, per 7g: "zo weet je
waarop de acties werken") sits above the icons in the rail tier only — purely display, no click
action in this pass, reading the same `GlV2ActiveProject` state as the desktop card.

**Dashboard opts out of the tablet rail.** `Views/Home/Index.cshtml` sets
`ViewData["NoTabletQuickActionsRail"] = true`, which `_LayoutV2.cshtml` turns into a
`.gl-v2-qa-no-rail` class on the outer `.gl-v2` wrapper. `gl-v2-shell.css` then re-declares the
`<1024px` bottom-bar shape (position, `flex-direction:row`, height, padding — the same properties
the rail media query overrides) under `.gl-v2-qa-no-rail .gl-v2-mobile-quickactions` inside the
*same* `1024–1399.98px` media query, at two classes of specificity instead of the rail rule's one —
that wins regardless of source order, so the rail rule itself needed no `:not()` guard and stays
byte-for-byte what every other gl-v2 page still gets. Duplicating the bottom-bar declarations here
(rather than sharing them with the `<1024px` block) was deliberate: the two breakpoints don't
overlap, so there's no single existing rule to just re-scope. Reason: the dashboard's own desktop
Snelacties-kaart only appears at `≥1400px` (`xxl`), so tablet-landscape had nothing better than the
rail to fall back to when this pilot started — once the dashboard had accumulated enough of its own
gl-v2 chrome, the rail there felt like a second, half-finished shell competing with the first;
falling back to the familiar bottom bar reads as more finished than a rail nobody asked for on this
one page. Every other `<1400px` gl-v2 page keeps the rail unchanged.

**Known gap, left for a later pass.** The mobile "Meer" sheet does not get 7f's mobile-mockup
treatment (an active-project header with a "Wijzig" link inside the sheet itself) — it stays the
existing generic icon/label row list. Doing so would mean teaching the shared, page-agnostic
`initMobileQuickActions()` about a Projectleider-specific concept, which the rest of this component
is deliberately kept clear of (see its own "generic chrome, not Facturen-specific" comment).

**Removed for gl-v2 (legacy untouched).** The four old bottom panels this replaced —
`#gl-lev-sheet`, `#gl-klant-sheet`, `#gl-pin-sheet`, and (once Punt moved to the project-picker
modal, see above) `#gl-punt-sheet`/`#gl-issues-modal` (the "Punt toevoegen" project-choice sheet +
its fullscreen iframe) — now all render only `@if (!useGlV2Layout)`; the legacy dashboard keeps them
exactly as before, still driven by `#mob-nav-punt`/`openPuntSheet()`. Before this fix,
`#gl-punt-sheet` was the one exception left unconditionally in the DOM regardless of layout — it
rendered with none of its legacy CSS (that stylesheet isn't loaded on `_LayoutV2.cshtml`) whenever a
gl-v2 user reached it, the plain-HTML "Kies een project" list that prompted this whole fix.

### Leveranciers — second application of the Facturen table (design-handoff optie 4a/4e/4f/4j)
`Views/Leveranciers/Core/IndexV2.cshtml`, toggled from `LeveranciersController.Index` the same one-line
way as Invoices (`ViewData["UseGlV2Layout"] as bool? == true ? "IndexV2" : "Index"`). Same
`SupplierIndexViewModel`/query as `Index.cshtml` — this is presentation only, no new controller
logic beyond the toggle itself and a `ModalDeleteV2` action mirroring `InvoicesController`'s. Title
and subtitle are gone from the page body — `SetPageHeader("bx bx-hard-hat", "Leveranciers")` already
puts the name in the topbar (`ViewData["Title"]`/`["PageIcon"]`), the same header block Invoices'
`IndexV2` also leaves un-repeated inline — and "+ Leverancier toevoegen" moved out of the old
title-row into `@@section PageActions`, the same topbar-button slot as "+ Nieuwe factuur".

**Own CSS/JS files, not shared with Invoices.** `gl-v2-leveranciers.css`/`gl-v2-leveranciers.js`
duplicate the reusable pieces of the Facturen build — table-card shell, loading skeleton, empty
state, row-`···`-menu (its tablet floating-panel and mobile bottom-sheet forms), pagination/footer —
rather than loading `gl-v2-invoices.css`/`.js` a second time. Those two files don't separate
"generic table chrome" from "Facturen-only" (status icons, the boeken-checkbox, the boekjaar
column) — nothing today does — so reusing them wholesale meant pulling in dead, invoice-shaped rules
for a page with none of that data, or a bigger extraction refactor of a page that already works.
Duplicating stayed inside this pass's actual scope; promoting the shared pieces into `gl-v2-
shell.css` is the natural next step once a *third* page needs the same table language.
Column widths: Bedrijfsnaam/Ondernemingsnummer/Contracten stay compact (20%/14%/10%), GSM/Email/
Bedrag get more room (18%/20%/15%) — on request, the opposite of DataTables' own `autoWidth`
instinct to shrink every column to its shortest visible content.
Two removed, both duplicating something the page already had: the colvis ("kolommen tonen/
verbergen") button — `layout.topStart` keeps its empty `{ buttons: [] }` shape (Invoices' own
precedent for "no default page-length dropdown, no button row") rather than reintroducing it — and
DataTables' own built-in search box (`.dt-search`, hidden via jQuery, same one-liner Invoices uses),
which duplicated the page's own toolbar search field.

**Filters redesigned to match 4f's "FILTERS OPEN" state, not the plain filter row `Index.cshtml`
had.** A `.gl-v2-filters-toggle` button (funnel icon, badge count) next to the search field expands
two rows beneath it: a 3-column field grid (Facturatiebedrijf/Status — the BASIS `.gl-v2-select`
variant, relabelled above the trigger instead of icon-in-trigger, since 4f's own filter fields put
the label outside the box; Activiteit stays Select2, the multi-select `.gl-v2-select` variant
doesn't exist yet — see "Select / Dropdown" above) and a badge row. One deliberate divergence from
4f's own mockup: **no "Toepassen" button.** Every filter here already applied itself immediately on
change before this redesign (the issuer/status/activity handlers were never wired to a submit step),
so a confirm button would do nothing a live filter doesn't already do — 4f's mockup mixes an
auto-apply table beneath a filter panel that still draws a Toepassen button, which reads as the
wireframe's own generic filter-panel template rather than a considered choice for *this* page's
already-live filtering.
**Badges are individually removable, one per non-default filter.** `updateFilterChips()` reads the
three filter states and rebuilds `#filters-chip-list` (a wrapper dedicated to just the badges,
kept separate from the "Wissen" button next to it — an earlier version rebuilt directly inside the
shared container and needed a fragile `insertBefore` ordering; splitting them into two elements
made a plain `.empty()`+append the whole rebuild, no ordering assumption left to get wrong). Status
gets a badge only when it's off the default ("Enkel actief" is the page's normal baseline, not
itself a filter worth flagging); issuer and each selected activity always do when set. Each badge's
`×` calls back into the same `.gl-v2-select`'s exposed `select(value, fireOnChange)` — added so a
badge click and a real dropdown click share one code path instead of the badge duplicating the
select's label/`is-filled`/`aria-expanded` bookkeeping. "Wissen" resets all three at once
(`fireOnChange:false` on the first two, letting the third's own change event fire the single
resulting redraw, rather than three separate `table.draw()` calls for one click).

**Mobile: the filters panel becomes a bottom sheet, reachable from the topbar.** Same
`#filters-panel` element, no duplicated markup — at `<768px` it switches from "inline block below
the toggle" to `position:fixed`, bottom-anchored above the mobile quick-actions bar (`bottom:
calc(var(--gl-v2-qa-bar-h, 64px) + safe-area)`, the same offset math the row-menu sheet and the
Facturen "Meer" sheet already use), with its own backdrop (`#filters-panel-backdrop`). It's opened
by either the inline `.gl-v2-filters-toggle` (still present, all widths) or the new topbar filter
button (`@@section MobileTopbarAction`, see "Mobile Topbar" above) — one `setFiltersPanelOpen()`
keeps both triggers' `is-open`/`aria-expanded` state and the shared badge count in sync, so opening
via one and closing via the other (or the backdrop, or Esc) never leaves a trigger showing the wrong
state. The topbar button is a pill (icon + count side by side), not the topbar's usual circle —
4f's own reference draws the "Filters [3]" trigger as one shape holding both, and a circular icon
button has no room for a second glyph, so the pill is 4f's own shape carried into the topbar rather
than a new invention.

**Mobile row-menu (the "···"-actions sheet) also sits above the quick-actions bar.** Copied from
Facturen's mobile sheet, its `bottom:0` was correct there because that page's mobile quick-actions
bar and the row-menu sheet rarely needed to coexist stacked; Leveranciers always has a candidate
quick-actions tile ("Nieuwe leverancier"), so `bottom:0` let the sheet cover the bar instead of
sitting above it. Fixed the same way as the filters sheet: `bottom: calc(var(--gl-v2-qa-bar-h, 64px)
+ safe-area)` on both the sheet and its backdrop.

**Mobile empty state builds a real card, not a garbled row-turned-card.** `renderMobileCards()`
naively rebuilt one "card" per `<tr>` in the (hidden, `display:none` on mobile) table — with zero
matching suppliers, DataTables replaces the whole `<tbody>` with a single cell holding the
zero-records HTML, which doesn't have 7 real `<td>`s for `buildMobileCard()` to read from. It now
checks `table.rows({ search: "applied" }).count() === 0` first and, when true, reuses the same
`buildEmptyStateHtml()` the desktop empty state renders, wrapped in `.gl-v2-supplier-card` (padding
zeroed) purely for the white/shadowed card shell — `.gl-v2-table-card` itself goes transparent on
mobile (every real supplier card already carries its own background), so the empty state needs its
own card here where it didn't on desktop/tablet. That shared HTML builder also lost the one `id` it
used to set (`add-supplier-empty-button`) — harmless on desktop where only one zero-records row ever
exists, but the mobile card and the table's own (still-present, just `display:none`) zero-records
row would otherwise both carry it into the DOM at once.

**Delete confirmation is gl-v2's Type-1 modal, not `Index.cshtml`'s magnific-popup fragment.**
`ModalDeleteV2` (mirroring `InvoicesController.ModalDeleteV2`) returns
`Modals/_ModalDeleteSupplierV2.cshtml` — text reused from `_ModalDeleteSupplier.cshtml`, no classes
— into a Bootstrap modal shell already on the page, same AJAX-load-then-show pattern as the invoice
delete modal.

### Leveranciers/Klanten-tabellen — e-mail (8g), klikbare rij, dynamische titel/breadcrumb
Three small, related fixes applied to both `Views/Leveranciers/Core/IndexV2.cshtml` and
`Views/Klanten/Core/IndexV2.cshtml` in the same pass, all generic/shell-level (`gl-v2-shell.css`/
`gl-v2-shell.js`, not page-specific) since both tables needed the identical behavior.

**E-mail in a table cell (design-handoff optie 8g).** Both pages rendered e-mail as a raw
`<a href="mailto:...">` — exactly the mockup's own "NIET · BLAUWE ONDERLIJNDE LINK" anti-pattern
(every row is already clickable, so the link adds nothing and a whole underlined-blue column reads
as a stripe pattern). Replaced with the mockup's own "AANBEVOLEN" treatment via a new generic
`.gl-v2-table-email` component: plain 13px/450 ink-colored text, `min-width:0` +
`text-overflow:ellipsis` so it never wraps (full address in a `title` tooltip), and a `mailto:` +
"copy" action pair that only appears via `.gl-v2-table-email:hover`/`:focus-within` — never a
separate actions column. `.gl-v2-table-email-empty` renders the em dash for "no email". The "copy"
button's click handler (`initTableEmailActions()`, `gl-v2-shell.js`, delegated on `document`) uses
`navigator.clipboard.writeText` + the existing `window.GlV2Toast` for confirmation — no new toast
plumbing. **Deliberately not built:** the mockup's fourth state (bounced/invalid address → amber
warning triangle after the text) has no backing data — neither `SupplierListItemViewModel` nor
`ClientListItemViewModel` carries a bounce/validity flag — so this pass only ships the three states
that have real data (filled, empty, and the two "don't do this" examples were simply not built at
all, they're anti-patterns). Klanten's "Contact" column shows phone as a fallback when there's no
email (pre-existing behavior, untouched) — only the email branch itself was restyled.

**Row click → detail, buttons are the exception.** New opt-in, generic behavior: a `<tr
data-detail-url="...">` becomes `cursor:pointer` and clicking anywhere in it navigates to that URL,
via a new `initClickableRows()` delegated handler (`gl-v2-shell.js`). It explicitly ignores clicks
that land inside `a`, `button`, `input`, `select`, `textarea`, or `label` — so the name link and the
"···" row-menu (and everything inside it) keep doing their own thing, exactly the "buttons in the row
are the exception" rule this was built for. Both tables' `<tr>`s now carry `data-detail-url` pointing
at their own `Details` action. Nothing else on the page needed to change — the row-menu's own click
handling already lives inside a `<button>`, so it was already implicitly excluded once the tag-based
exclusion was in place.

**Dynamic title/breadcrumb when a facturatiebedrijf filter is active.** Both `Index` actions accept
an optional `issuerCompanyId` query parameter (an existing filter, pre-dating this pass). Previously
the page title/breadcrumb stayed the generic "Leveranciers"/"Klanten" regardless of that filter. Now,
once the selected issuer company's name is resolved from the already-loaded `issuers`/
`issuerCompanies` list (falls back to the generic title if the id is invalid/not visible to the
user — same list the filter dropdown itself is built from, so "not in the list" already means "don't
show it"), `SetPageHeader` gets `"Leveranciers {naam}"` / `"Klanten {naam}"` and `ViewData
["BreadcrumbNode"]` is overridden with a manual `SmartBreadcrumbs.Nodes.MvcBreadcrumbNode` chain
(Home → Leveranciers/Klanten → `{naam}`, `RouteValues = new { issuerCompanyId }`) — the exact same
pattern each controller's own `Details` action already uses to show a record's name in the
breadcrumb, since the static `[Breadcrumb("Leveranciers")]`/`[Breadcrumb("Klanten")]` attribute can't
express a route-dependent label. Falls back to the plain static title/breadcrumb when no filter (or
an invalid one) is active.

### Projectwijde componenten (opties 8f "Veldtypes" en 8e "Onderdelen uitgewerkt")
First pass that builds components *before* a concrete consuming page exists — the user explicitly
asked to "define reusable pieces first, apply them later." Generic, `gl-v2-shell.css`-only additions
(plus two new tokens in `gl-v2-tokens.css`), same "component ready, nothing manufactures a use for it
yet" discipline `.gl-v2-select-panel-search`/`-newitem` already established. Nothing below is wired
to a real *page* today — the field types (8f) did later gain a Razor-template layer (see the last
subsection here), but that's still just a reusable building block, not a consuming form.

New tokens: `--gl-v2-neutral-tint` (`#EDEFEB`, a neutral grey-green distinct from the existing
green-tinted `--gl-v2-hover-tint` — recurs across badges, multi-select chips, and the dropdown's
inactive-record avatar background) and `--gl-v2-shadow-actionbar` (the only *upward* shadow in the
token set, for the form action bar below). Everywhere else reuses existing tokens even where the
mockup's own hex values differ slightly (e.g. its card shadow vs. the existing `--gl-v2-shadow-card`)
— same near-duplicate-avoidance judgment call made earlier for other components.

**Numbered fields — ondernemingsnummer & btw-nummer (8f·1).** Builds on `.gl-v2-field`/
`.gl-v2-field-box` (optie 4i) above, not a new field component. New primitives: `.gl-v2-field-divider`
(1px vertical hairline for a fixed prefix like "BE", "+32", "https://" — the mockup's own rule is
that these prefixes always sit inside the box behind a divider, never as a separate dropdown or in
the placeholder), `.gl-v2-field-input.is-tabular` (tabular-nums for the masked value),
`.gl-v2-field-counter` (the "8/10" typing counter — structurally ready, unwired, a form's own JS
would update it; no fake blinking caret is built, the native text cursor already does that job in a
real `<input>`). `.gl-v2-field-icon-trailing` is new too — `.gl-v2-field-box` only ever had a leading
icon slot before this; the error state's warning triangle is the first trailing icon. Btw-nummer's
attached "Controleren" button is a new `.gl-v2-field-attached` wrapper (not `.gl-v2-btn` — that
family is 38px/free-standing, this needs 40px flush against the field box, outer-radius-only) with
`.gl-v2-field-attach-btn`, three states (rust, `.is-busy` with a new `.gl-v2-spinner`, `.is-checked`
swapping to an outline "Opnieuw" via `.gl-v2-field-attach-btn.is-outline`). `.gl-v2-spinner` itself is
a new, generic CSS-ring primitive — the existing `.gl-v2-btn.is-loading` (`gl-v2-shell.js`) stays
opacity-only, unchanged; this is a new opt-in sibling, not a retrofit of that existing behavior.

**Telefoon, gsm, e-mail, website (8f·2).** Same field-box skeleton + a new `.gl-v2-field-action`
(right-aligned text or icon action — "Bellen"/"Sms"/"Mailen", or website's arrow icon — shown only
once the value is valid, via the same `:has(...:not(:placeholder-shown))` trick `.gl-v2-field-clear`
already uses, no JS needed to show/hide it). E-mail's error state reuses plain `.gl-v2-field.is-error`.

**Dropdown met zoekveld, groepen en suggesties (8f·3).** An extension of `.gl-v2-select-panel-search`
above (optie 4h), not a new parallel component — "one component for every picklist" is the mockup's
own closing line for this section. New sub-parts: `.gl-v2-select-group-header` (group label + rule +
count, reusing the existing `.gl-v2-select-results-label` look), `<mark class="gl-v2-select-match">`
(bold/primary-green highlighted substring), `.gl-v2-select-option.is-active` (keyboard-active row,
gold left-stripe — same gold language as the active tab), `.gl-v2-select-option-2line` +
`.gl-v2-select-option-avatar`/`-body`/`-title`/`-meta` (28px-avatar "record" rows, optionally pairing
with a `.gl-v2-badge` on the right), `.gl-v2-select-empty-suggestion` (no-results panel: message +
"did you mean" + add-new link — never a bare "nothing found"), `.gl-v2-select-addnew-row` (the
inline "+ … toevoegen" suggestion row that appears conditionally among the results — deliberately a
different class from `.gl-v2-select-panel-newitem`'s fixed footer button, since this one is
conditional and inline, not a permanent footer), `.gl-v2-select-hint-footer` (either the
"N of M · tap to filter further" line or the keyboard-shortcuts hint). Multi-select: a new
`.gl-v2-select-trigger-multi` trigger variant (becomes a wrapping chip container) +
`.gl-v2-select-chip`/`-remove`. No highlight/group/keyboard-nav JS in this pass — same "component
ready, nothing consumes it yet" discipline as the rest of this component.

**Badges (8e·1).** New `.gl-v2-badge` base + five tone modifiers, almost entirely existing tokens:
`.is-positive` (primary-tint/primary), `.is-neutral` (new neutral-tint/muted-soft), `.is-attention`
(warning-tint/warning), `.is-blocked` (danger-tint/danger), `.is-inactive` (neutral-tint/muted +
strikethrough). Max-3-then-"+n" placement is a markup convention (multiple `.gl-v2-badge` spans),
no container class needed. **Known pre-existing divergence, not touched by this pass:**
`gl-v2-leveranciers.css`'s `.gl-v2-inactive-badge` (Leveranciers table) already shipped its own
slightly different ad hoc badge (20px/radius 5px/`#FBEDEA`) before this generic component existed —
left as-is per this pass's CSS-only scope; a future pass could migrate it to `.gl-v2-badge.is-inactive`.

**Tabbar (8e·2), always positioned like 8d.** New `.gl-v2-tabbar` — meant to sit as the
`flex:none` sibling directly after the topbar and before the scrolling content block, in whatever
vertical flex column a future detail/form page uses (no `position:sticky` needed, exactly how 8d
itself builds it — no layout change in this pass, since no gl-v2 detail page exists yet).
`.gl-v2-tabbar-tab` states: `.is-active` (2.5px gold underline), hover, `.gl-v2-tabbar-count`,
`.gl-v2-tabbar-error-dot`, `.is-disabled` ("no rights": not hidden, disabled — "don't hide it, turn
it off" is the mockup's own rule, so every role sees the same tab set). `.gl-v2-tabbar-more` pill for
overflow. `overflow-x:auto` handles the <900px horizontal-scroll requirement; keeping the active tab
in view on open would need `scrollIntoView` JS — not built, noted as a known next step like the
component's other unwired pieces.

**Basiskaart + varianten (8e·3).** New `.gl-v2-card` (white, `--gl-v2-radius-md`,
`--gl-v2-shadow-card`, icon+title header, body). `.gl-v2-card-header-action` reuses `.gl-v2-btn-text`
for the header's trailing text action, no new button CSS. `.gl-v2-card-empty` variant for the
never-a-bare-empty-card rule (dimmed header + centered message + `.gl-v2-btn-secondary`).

**Acties in een kaartkop (24/11/2026).** Knoppen uiterst rechts in de kop van een kaart (Dupliceren, Verwijderen, + Actie, Exporteren, ...) staan in een `<span class="gl-v2-card-acts">` (`gl/page.css`: `margin-left:auto`, `inline-flex`, 8 px ertussen, `flex:none`; `is-wrap` laat ze op smalle kaarten naar een tweede regel lopen). Het werkt in elke kop: `.gl-v2-section-card-header`, `.gl-v2-card-header` en eigen koppen zoals `.gl-v2-tsa-detail-head`. Inhoud is altijd `.gl-v2-icon-btn` (`is-danger` voor verwijderen) of `.gl-v2-btn.gl-v2-btn-secondary`; een pagina maakt geen eigen wrapper of eigen knopstijl meer (`gl-v2-row-action` bestaat enkel binnen de budgetwizard). Gebruikt op Trajectsjabloon bewerken, Bouwindexen en Kostprijs materialen; een tekstlink in de kop blijft `.gl-v2-card-header-action`.

**Sectiekaart (8e·4).** `.gl-v2-section-card` builds on the same header language as `.gl-v2-card`,
plus `.gl-v2-section-card-desc` (one-line explanation) and a trailing meta ("3 of 6 filled in").
Body is `.gl-v2-section-grid` (12-column CSS grid) + `.gl-v2-col-1/-3/-4/-5/-6/-12` helpers — kept
`.gl-v2`-scoped rather than mixing Bootstrap's `col-*` into a gl-v2 page. Tablet (768–1023.98px)
reflows 3/4/5→6 (1→3, 6 stays 6); mobile (<768px) reflows everything to 12. A consuming page that
wants the mobile collapsible-header behavior opts in with `.is-collapsible` + `[aria-expanded]` — the
CSS state is ready, the click-to-toggle itself is unwired JS, left to whichever real form needs it
first.

**Standing rule, not just a Leveranciers/EditV2 choice: `.gl-v2-section-grid` always caps at
`max-width: 1420px`, the card itself never does.** Settled via design-handoff 8i/8b·B ("KAART VOLLE
BREEDTE, VELDBLOK GECAPT OP 1420PX") after a first attempt capped the whole tab panel and shrank the
card's white background/header along with the fields — wrong, per the user's own correction. The rule,
explicitly confirmed as the default for **every** gl-v2 form going forward (deviations will be called
out individually if/when they're needed): the card (`.gl-v2-card`/`.gl-v2-section-card`, background +
header) always fills its column; only the field grid inside is capped and left-aligned (no
`margin:auto`) — "wit is geen verspilde ruimte, het is wat de velden links leesbaar houdt." The
reclaimed margin is reserved for a future fixed section-nav (8b) or a help panel — never another
column of fields, which would defeat the cap. Because the cap lives on `.gl-v2-section-grid` itself
(`gl-v2-shell.css`, not page CSS), this already applies automatically to any future gl-v2 form without
needing to be re-added per page.

**Actiebalk voor formulieren (8e·5), always at the bottom like 8d.** New `.gl-v2-form-actionbar` —
the last `flex:none` child in the same vertical flex column as the tabbar above, "stuck" to the
bottom purely by flex layout, no `position:fixed`, exactly how 8d builds it. Buttons reuse the
existing `.gl-v2-btn-text`/`-secondary`/`-primary` families (optie 4e) — no new button CSS; the busy
"Opslaan …" state reuses `.is-loading` plus the new `.gl-v2-spinner` from 8f·1.
**Judgment call, flagged for correction if wrong:** the mockup's own 8d example colors its error
status text with `--gl-v2-warning`, while this section's dedicated 8e·5 component spec colors the
same kind of message with `--gl-v2-danger`. Treated as inconsistency between two separately-drawn
mockup instances, not a deliberate two-tier rule — this component follows 8e·5's own color (danger)
as canonical.

**Razor layer for the field types — EditorTemplates/DisplayTemplate (follow-up to 8f).** The CSS
above only becomes reusable-with-little-code the way the user wanted once it's wrapped the same way
this codebase already wraps its *legacy* field types: `Views/Shared/EditorTemplates/*.cshtml` +
`@Html.EditorFor(m => m.X, "TemplateName", new {...})`, documented for the legacy system in
`Views/Projecten/FORMULIER-STRAMIEN.md` §5f/§7 (`Phone`, `Cellphone`, `Currency`,
`CurrencyWithActions`, …). Six new EditorTemplates mirror that exact idiom for 8f·1/8f·2/8f·3 —
`GlV2OndernemingsNummer`, `GlV2BtwNummer`, `GlV2Telefoon`, `GlV2Gsm`, `GlV2Email`, `GlV2Website`,
`GlV2SearchSelect` — plus one DisplayTemplate, `GlV2Badge`, for 8e·1. Each reads
`ViewData.TemplateInfo.GetFullHtmlFieldName("")` for the real, binding-correct field name (same
technique `CurrencyWithActions.cshtml` already uses for its raw `<input>`) and
`ViewContext.ModelState` for the per-field error state/message — extra per-instance config (a
lookup URL, a placeholder, an already-verified flag, a badge tone, …) comes through the same
`additionalViewData`/`ViewData["…"]` mechanism `CurrencyWithActions`'s `ShowDelete`/`DeleteId`
already established, not a bespoke ViewModel per field.

**Deliberately `GlV2`-prefixed names, never the bare DataType/UIHint name a legacy page might
already rely on.** ASP.NET Core resolves an EditorTemplate by an explicit template-name string *or*
implicitly from `[DataType(...)]`/`[UIHint(...)]` — e.g. any property tagged
`[DataType(DataType.EmailAddress)]` anywhere in the app would silently start rendering through a
file literally named `EmailAddress.cshtml` in `Views/Shared/EditorTemplates/`. Naming these
`GlV2Email`/`GlV2Website`/… instead of `EmailAddress`/`Url`/… means a legacy page can never
accidentally inherit gl-v2 styling just because it happens to carry that attribute — the same
"scoped so it can't leak onto a page that hasn't opted in" discipline the CSS side already follows
via the `.gl-v2` class, just applied to template-name resolution instead. Every one of these is
invoked *only* by its explicit string name; none of the new model properties in this codebase (there
aren't any yet — still nothing wired to a real form) carry a matching `[UIHint]`.

**`GlV2SearchSelect` binds a real id, same as every other EditorTemplate — the rich open-panel
behavior (8f·3's groups/highlighting/suggestions) stays unwired.** It renders a `<input
type="hidden">` for the bound value plus the closed `.gl-v2-select-trigger` and an empty
`data-role="panel"` container carrying `data-lookup-url` — round-trips correctly on a normal form
POST like any other bound field, but a consuming page still has to write its own small JS (same as
the base `.gl-v2-select-panel-search` component already requires for Facturen's bookyear filter) to
actually open/search/populate the panel. Building a full generic version of that JS was out of scope
here — the point of this EditorTemplate is the markup/binding contract, not the interaction.

### Leveranciers/EditV2 — the first gl-v2 form page (optie 8b/8d, herzien via 8i)
First real consumer of every 8f/8e component above. `Controllers/LeveranciersController.cs`'s `Edit`
GET/POST and `BlankDepartmentRow`/`BlankContactRow` branch to gl-v2 views the same one-line
`ViewData["UseGlV2Layout"]`-ternary `Index` already used; validation/save/VAT/postal-resolution logic
is untouched — only the view path and the two blank-row partials vertakken.

**Tab content comes from what `_SupplierForm.cshtml` already edits, not from 8a.** The user explicitly
ruled 8a (detail-page layout, 5 tabs incl. read-only Contracten/Facturen) out of scope for this pass —
those two tabs have no fields in `SupplierFormViewModel` and a one-Opslaan form shouldn't carry a tab
that saves nothing. Three tabs instead: **Algemene gegevens** (identification/address/contact/
switches — see the 8i rework below), **Afdelingen**, **Contacten** — the latter two get their own tab
because they're repeatable rows with their own lifecycle, matching FORMULIER-STRAMIEN.md's own
"sectiekaarten tot ±25 velden, daarboven of bij een eigen levensloop → tabbar" rule. Per-tab error
state (`.gl-v2-tabbar-error-dot`, `.gl-v2-tabbar-count`) is computed server-side from `ModelState` by
prefix (`Departments`/`Contacts` vs. "everything else") so it doesn't need to enumerate every
top-level field by name.

**Card layout was reworked mid-build per design-handoff 8i ("Jouw formulier heringericht").** 8i is a
direct, itemized critique of the first pass's two wide sectiekaarten (fields stretching to fill the
window, no reading-width cap, Nr/Bus columns as wide as Straat, ondernemingsnummer/btw-nummer stacked
instead of paired, four switches scattered across two cards, address buried inside "Algemene info").
The rebuild follows 8i's own four-card regrouping exactly:
- **Identificatie** — Bedrijfsnaam/Bedrijfsvorm/Facturatiebedrijven on one row, Ondernemingsnummer/
  Btw-nummer/Btw-status on the next (paired specifically because "meestal hetzelfde nummer" — a new
  `HelpText` ViewData param on `GlV2BtwNummer` renders that as a neutral hint below the field,
  suppressed whenever a real validation error is present).
- **Adres** — its own card now (was folded into "Algemene info"); Straat/Nr/Bus/Gemeente-postcode on
  one row, **Land moved after Gemeente/postcode** (8i: "bepaalt diens vorm" — the country determines
  which postal-input variant applies, so it reads more sensibly second).
- **Bereikbaarheid** — Telefoon/GSM/E-mail/Facturatie-e-mail/Website, contact-only, no switches.
- **Samenwerking & facturatie** — all four boolean switches grouped in one shaded block
  (`.gl-v2-switch-group`, new generic component) instead of scattered: Actief, Digitale facturatie
  vereist, UBL standaard meesturen (indented — `.gl-v2-switch-row.is-dependent` — and only enabled
  while digital-invoice is on, see below), a divider, then Ook klant; Activiteiten sits alongside as
  the card's other half.

**New generic pieces this reorg needed**, all in `gl-v2-shell.css` (not page CSS, since none of them
are specific to Leveranciers): `.gl-v2-col-1`/`.gl-v2-col-6` (8i genuinely needs narrower-than-3 and
half-width columns — Nr/Bus at span 3 would be exactly the "field as wide as Straat" bug 8i is
pointing at, so the earlier "only 3/4/5/12" rule is refined here, not replaced: 1 and 6 are additive,
not a license to use arbitrary spans), `.gl-v2-switch-group`/`-divider`/`.gl-v2-switch-row.is-dependent`
(the grouped-switches block), and a `max-width: 1420px` cap moved onto `.gl-v2-section-grid` itself
(`gl-v2-shell.css`, generic — not `.gl-v2-tab-panel`, a first attempt that also shrank the card's own
white background/header, which a follow-up mockup (8b·B, "KAART VOLLE BREEDTE, VELDBLOK GECAPT")
explicitly corrects: the *card* stays full width — its header explicitly "mag wél de volle breedte
gebruiken" — only the field grid inside it is capped, left-aligned, no `margin:auto`. The reclaimed
margin is reserved for a future fixed section-nav or help panel, never another column of fields.).

**UBL depends on Digitale facturatie vereist, enforced both visually and on save.** New
`initUblDependency()` (`gl-v2-leveranciers-edit.js`) disables the UBL checkbox whenever "Digitale
facturatie vereist" is off. No new save-side logic needed for this: `Html.CheckBoxFor`'s own hidden
`false`-shadow input keeps submitting regardless of the visible checkbox's `disabled` state, while a
*disabled* checkbox is excluded from the POST entirely — so disabling UBL when its dependency is off
already forces it to save as `false`, exactly the intended behavior, for free.

**Components used for real for the first time here:** `GlV2OndernemingsNummer`/`GlV2BtwNummer`/
`GlV2Telefoon`/`GlV2Gsm`/`GlV2Email`/`GlV2Website`, `.gl-v2-badge` (ACTIEF/INACTIEF/OOK KLANT next to
the title), `.gl-v2-tabbar`, `.gl-v2-section-card`, `.gl-v2-form-actionbar`, and `GlV2SearchSelect`
(the postcode/gemeente picker — `data-lookup-url` wired to the existing `Shared/GetPostcodesByCountry`
POST endpoint, not `Leveranciers/FindPostalMatch`, which turned out to be a single-best-match resolver
used only as the *second* step after the VAT-modal "Gegevens overnemen" flow, not a search endpoint).

**Placeholders were deliberately stripped from every field except the postcode/gemeente search field**
(explicit user correction) — `GlV2OndernemingsNummer`/`GlV2BtwNummer`/`GlV2Telefoon`/`GlV2Gsm`/
`GlV2Email`/`GlV2Website` no longer ship a default placeholder (still overridable via `Placeholder`
ViewData for a future caller that genuinely needs one); the hand-written Naam/Straat/Nr/Bus fields
across `EditV2.cshtml` and the two row partials never got one back. A label repeating itself as a
placeholder was already against this component family's own stated rule ("placeholder toont de vorm,
nooit het woord [veldnaam]") — the first pass had drifted from that rule in several places, this
corrected it project-wide rather than just on this page.

**`--gl-v2-muted-light` (`#9aa898`) is a new token**, separate from `--gl-v2-muted` — placeholder text
and any other genuine "leeg"-state text (tab counts, hint footers, disabled-adjacent-but-not-disabled
text) use it now; `--gl-v2-muted` stays for labels/help text/icons that are always meant to be legible,
not signal emptiness. `.gl-v2-field-box:has(...:placeholder-shown)` also dims the leading icon/prefix
to this same token when the field is empty, matching design-handoff 8f·2's own "GSM — LEEG" example —
deliberately *not* touched: the existing "icon turns primary green once filled" rule inherited from
optie 4i, since 8f·2's own filled-state icon color differs from that rule too and changing it would
ripple into the already-shipped Facturen search field.

**`GlV2SearchSelect`'s trigger is a `<div role="button">`, not a `<button>`** — a real `<button>`
cannot contain interactive children, and the trigger now nests a "×" clear control (shown instead of
the chevron once a value is picked, replacing "reopen the picker just to empty it") the same way
`.gl-v2-select-trigger-multi` already had to be a `<div>` for its per-chip remove buttons. Keyboard
activation (Enter/Space) is wired by hand in `wireSearchSelect()` since a plain div doesn't get that
for free. Its results list also now marks the currently-selected row with the existing
`.gl-v2-select-option.is-selected` checkmark treatment (compares each result's id against the bound
hidden value) — the multi-select variant already had this via its checkbox-style `.is-multi` rows;
this was the single-select gap.

**The search-select panel bug: rewrote the panel content model.** The first version rebuilt the
entire panel's `innerHTML` on every keystroke, which also destroyed the `<input>` the user was
actively typing into (typing one character replaced the whole panel — including the input — with a
"type 2+ characters" message). Fixed by building the search-header + results-container skeleton once
(`.gl-v2-select-search`/`.gl-v2-select-options`, the same sub-parts `.gl-v2-select-panel-search`
already names) and only ever replacing the results container afterward.

**Closing an open picker on outside click needed a new, generic listener.** `.gl-v2-select-backdrop`
(the shared component from optie 4h) is only ever visible below 768px by design — desktop/tablet keep
it permanently `display:none`, so there was never an outside-click-closes mechanism there for any
`.gl-v2-select` instance, gl-v2-invoices.js's bookyear filter included. `gl-v2-leveranciers-edit.js`
now runs one document-level click listener that closes every open panel unless the click landed inside
some `.gl-v2-select`/`.gl-v2-select-panel` — page-local for now since it's the first page to need it,
but a natural future candidate for `gl-v2-shell.js` if a second page needs the same fix.

**Required-field feedback runs twice: on blur (live) and on submit (authoritative).** Only the fields
genuinely `[Required]` on `SupplierFormViewModel` (Bedrijfsnaam/Straat/Nr/Gemeente-postcode — Bus,
contact fields, and every `Departments`/`Contacts` field are optional in the model, so nothing to
flag there) carry `data-gl-v2-required`. A `focusout` listener delegated on the form validates whichever
field was just left and refreshes that tab's error dot; submit re-validates everything, blocks the
POST and jumps to the first invalid tab/field if anything's still empty. The server remains the real
source of truth (email format, duplicate ondernemingsnummer, VAT-service validation) — this only
catches "forgot to fill it in" before a round trip.

**"Niet-opgeslagen wijzigingen" badge (8b/8d) is purely client-side** — no dirty-tracking or autosave
exists server-side, and none was built. `markDirty()` fires on any `input`/`change` bubbling through
the form, plus is called explicitly from the few places that change state without a native DOM event
(chip toggle, row add/remove, "Gegevens overnemen"). Placed in `@section PageActions` — right-aligned,
before the notifications bell/userbox — not `@section PageTitleBadges` (left, next to the title, where
ACTIEF/INACTIEF/OOK KLANT stay): the user asked for it specifically at the far right, "vóór de userbox
of de eventuele knoppen", which is exactly where `PageActions` already renders in `_LayoutV2.cshtml`.
`.gl-v2-badge[hidden] { display:none }` had to be added explicitly — `.gl-v2-badge`'s own
`display:inline-flex` otherwise beats the browser's `[hidden]` default at equal specificity, the same
trap this draft's own Do/Don't section already warns about.

**Layout: tabbar/actionbar are edge-to-edge, the card fills the viewport height — both deviate from
`.gl-v2-content`'s normal padding model, by request.** `.gl-v2-tabbar`/`.gl-v2-form-actionbar` now
carry a negative margin (`calc(-1 * var(--gl-v2-content-pad-x/y))`, two new tokens replacing the
hardcoded `20px 22px` `.gl-v2-content` padding used to carry) that cancels `.gl-v2-content`'s own
padding on the relevant sides, so their background/border spans the full card width and the tabbar
sits flush against the topbar — matching how 8d's own mockup draws that band, full-bleed, with only
the scrolling body between them padded. `.gl-v2-tabbar` also needed an explicit `overflow-y: hidden`
— `overflow-x: auto` alone implicitly makes the other axis `auto` too per the CSS spec, which was
producing a stray vertical scrollbar on the bar itself. Separately, `.gl-v2-body` normally shrinks to
its content's height (`align-self: flex-start`, a deliberate earlier fix so short table pages like
IndexV2 don't show a tall dangling white card) — a tabbar+pinned-actionbar page needs the opposite, so
a new opt-in `ViewData["GlV2FullHeightBody"]` (→ `.gl-v2-body.is-full-height`) restores
`align-self: stretch` and re-enables `.gl-v2-content`'s `flex:1;min-height:0` specifically for pages
that set it, leaving every other page's shrink-to-content behavior untouched. 8i's own mockup shows
the field-block (not the chrome) capped at `max-width:1420px` instead — that cap was applied to
`.gl-v2-tab-panel` (see above), not to the now-edge-to-edge tabbar/actionbar, since those two are a
separate, earlier, explicit instruction from the user about the actual page chrome.

**Font: IBM Plex Sans replaces Open Sans as `--gl-v2-font-sans`'s primary face** (`Avenir` — never
actually loadable as a web font — dropped from the stack entirely). `_LayoutV2.cshtml`'s Google Fonts
link swapped `Open+Sans` for `IBM+Plex+Sans` (same weights: 400/500/600/700); every gl-v2 page picks
this up for free through the one shared token, no other file needed a change.

**Pre-existing bug found and fixed, unrelated to this page specifically:** `_Layout.cshtml` (legacy)
threw `InvalidOperationException: ... sections have been defined but have not been rendered` the
moment the gl-v2 preview cookie was turned off on *any* page that defines `@section
MobileTopbarAction`/`MobileQuickActions` (`Home/Index`, `Home/_DashboardProjectleider`, every
`IndexV2`) — Razor doesn't allow conditionally registering a section, so those pages always define
them, but `_Layout.cshtml` (unlike `_LayoutV2.cshtml`) never renders them. Fixed with two
`IgnoreSection(...)` calls in `_Layout.cshtml` — the standard, documented way to acknowledge "this
section may exist, I'm not using it" instead of erroring.

**Regression, found and fixed: stripping default placeholders broke every `:placeholder-shown`-driven
CSS state.** The Tekstvelden component's own documentation already flagged this exact trap: "zonder
placeholder-attribuut matcht `:placeholder-shown` nooit, dus zou `:not()` hier altijd waar zijn — elk
veld dat dit component gebruikt krijgt er daarom altijd een." Removing the *visible* default
placeholder text (an earlier, correct fix for label-repeating placeholders) also removed the
placeholder *attribute* entirely, which silently broke every "leeg vs. ingevuld"-driven style on
those fields — most visibly, `GlV2Telefoon`/`GlV2Gsm`/`GlV2Email`/`GlV2Website`'s trailing action
(Bellen/Sms/Mailen/the external-link icon) stayed permanently visible even on an empty field, since
`.gl-v2-field-box:has(...:not(:placeholder-shown)) .gl-v2-field-action` could never tell empty from
filled without a placeholder to key off. Fixed the same way everywhere it applies (all six
EditorTemplates plus every hand-written `Html.TextBoxFor`/`<input>` across `EditV2.cshtml` and the two
row partials): default to a **single-space placeholder** (`placeholder = ViewData["Placeholder"] as
string ?? " "`) instead of `null`. A lone space satisfies the spec's "placeholder attribute present
and not the empty string" requirement (so `:placeholder-shown`/`:not(:placeholder-shown)` work
correctly again) while rendering nothing visible — the no-label-repeating-text goal stays intact, only
the invisible attribute comes back.

**Bug, found and fixed: client-side required-field errors didn't visually match server-rendered
ones on `GlV2SearchSelect` fields.** The `data-gl-v2-required` marker for the postcode/gemeente
picker sits on the *wrapper* div around the `GlV2SearchSelect` output (`data-role="be-address-
wrapper"`), not on the template's own `.gl-v2-field` root rendered inside it — a plain text field's
marker sits directly on its `.gl-v2-field`. The blur/submit validation JS was toggling `.is-error` on
whatever element `data-gl-v2-required` happened to be on, which for the search-select landed on the
wrong element: none of the `.gl-v2-field.is-error` CSS (red border/background/text) or the separate
`.gl-v2-select-trigger.is-error` rule (a standalone rule, not a `.gl-v2-field.is-error` descendant)
ever matched, so the field silently failed to show any error styling at all while a plain text field
right next to it did. Fixed with a small `resolveFieldTarget()` helper — if the marked element isn't
itself `.gl-v2-field`, it finds the real `.gl-v2-field` nested inside it — used everywhere `.is-error`
gets toggled, and also explicitly re-applies `.is-error` to a nested `.gl-v2-select-trigger` when
present, since that rule doesn't cascade from an ancestor `.gl-v2-field.is-error` the way the plain
field-box rules do.

**Annuleren and a successful Opslaan both return to wherever the user came from, not to a hardcoded
Details/Index.** Same `Referrer` convention already used elsewhere in this app (`Klanten`-/
`ProjectenController`): `Edit` GET captures `Request.Headers["Referer"]` into `TempData["Referrer"]`;
the Annuleren link reads it via `TempData.Peek(...)` (peek, not a real read — has to survive into a
POST that fails validation and redisplays the same page, which a real read would have already
cleared); the POST's final success redirect does a real `TempData["Referrer"]` read and `Redirect(...)`
to it, falling back to `Details`/`Index` respectively only when no referrer was captured (e.g. the URL
was opened directly).

**Belgian ondernemings-/btw-nummer fields format themselves live to `0000.000.000`.** New
`formatBeNumber()`/`initBeNumberFormatting()` in `gl-v2-leveranciers-edit.js`, targeting the existing
`.gl-v2-field-input.is-tabular` class both `GlV2OndernemingsNummer` and `GlV2BtwNummer` already carry
— digits only, dots inserted after the 4th and 7th digit, capped at 10 digits, applied on load (in
case the stored value wasn't already dotted) and on every keystroke with a simple distance-from-end
caret preservation. Purely a display convenience: the server already strips every non-digit character
(`SanitizeDigits`) before using the value for anything (saving, the VAT-check call), so this changes
nothing about what gets validated or stored — it just guarantees the value handed to "Controleren"
reads the way 8f·1's own example shows it, matching the user's explicit ask.

**Annuleren asks first if the form is dirty.** A new self-contained `.gl-v2-modal-confirm` (Type 1,
`.is-warning`, same family as the delete-confirmation modals — this one just isn't AJAX-loaded, since
there's no server round trip needed to decide whether to show it) intercepts the Annuleren link's
click only when the "niet-opgeslagen wijzigingen" badge is currently visible; "Wijzigingen niet
opslaan" navigates to the same referrer-aware href the link already carried, "Terug naar het
formulier" just dismisses. An unchanged form still navigates away immediately, no modal.

**Mobile (<768px): tabbar and actionbar are now pinned explicitly, not just via flex order.**
`.gl-v2-tabbar` gets `position: sticky; top: 0` and `.gl-v2-form-actionbar` gets `position: fixed`
(bottom, full-width, `env(safe-area-inset-bottom)`-aware) below 768px specifically — belt-and-braces
on top of the flex-column placement that already keeps them out of the scrolling middle on desktop,
since a full-bleed mobile card with a potentially long, scrolling tab body is a less predictable
container to reason about than the fixed-height desktop shell. `.gl-v2-supplier-edit-scroll` gets a
generous `padding-bottom: 140px` at the same breakpoint so the now out-of-flow fixed actionbar never
covers the tail end of the scrolling content (sized for its tallest state: status text + button row
on separate lines). Also removed the default mobile topbar search-icon stub on this page specifically
— `@section MobileTopbarAction { }`, claimed empty, since `_LayoutV2.cshtml` only falls back to that
non-functional placeholder icon when a page doesn't claim the slot at all, and this page has no
search feature for it to represent.

**Mobile: `.gl-v2-field-group` stacks its fields one per row, except deliberately-paired short
fields.** A generic addition to `.gl-v2-field-group` itself (`gl-v2-shell.css`, not page CSS — any
future gl-v2 form reusing this component gets it for free): below 768px it becomes
`flex-direction: column` by default, so a row like Naam+Email or Telefoon+GSM in the Afdelingen/
Contacten row cards no longer squeezes both fields onto one cramped line. The one deliberate
exception — Nr and Bus, which read as a single "house number" unit and shouldn't separate — opts back
into a row via a new `.gl-v2-field-group.is-compact` modifier on a small *nested* field-group;
`_SupplierDepartmentRowV2.cshtml`'s Straat/Nr/Bus row was restructured from one flat three-field group
into Straat + a nested `.is-compact` group holding just Nr/Bus, so the exception is expressed once in
markup rather than as a one-off CSS override.

### Topbar back-button (`.gl-v2-topbar-back`)
Generic addition to the shared shell, not page-specific: a secondary/outline icon-button (34px,
same height as `.gl-v2-topbar-icon` so the two sit flush together) rendered immediately to the
*left* of the topbar icon, a plain chevron-left (`ph ph-caret-left`). Opt-in per page via
`ViewData["BackUrl"]` — `_LayoutV2.cshtml` only renders the `<a>` when that ViewData key is a
non-empty string, so pages that don't set it (most of the app, still) see no change at all. Both
`Leveranciers/EditV2.cshtml` and `Klanten/EditV2.cshtml` set it to the exact same value already
computed for the Annuleren link (`TempData.Peek("Referrer") ?? Url.Action("Details", ...)`) — one
`backUrl` variable feeds both the button and the link, not two independent "where did the user come
from" calculations.

### Topbar title & breadcrumb — long names (design-handoff punt 13 "Topbar met lange namen")
The mockup's own diagnosis (`design-handoff/CRM Menu Wireframes.dc.html#13a`): a detail page whose
title repeats a word already in its breadcrumb ("Verkaveling Ketenhoekstraat - Inkomende factuur"
over a "Projecten / Verkaveling Ketenhoekstraat / Nacalculatie / Inkomende factuur" path) grows past
one line and drags a second, redundant "← Aankoop"-style back button along with it. The mockup's own
"REGELS VOOR ELKE TOPBAR" (rules for every topbar), transcribed as the system rule below — this is a
shell-wide contract every gl-v2 page's title/breadcrumb should follow, not a one-page fix:

1. **The topbar never wraps to a second line.** Grid: `[terug] [icoon] [titel 1fr, min-width:0]
   [acties auto] [gebruiker auto]`. Only the title column shrinks; every button-shaped thing has a
   fixed width.
2. **Titel = wát het is, kruimelpad = wáár het zit — op ELKE breedte, geen uitzondering.** The page's
   `ViewData["Title"]` is always just the current page's own name/type (e.g. "Leveranciers",
   "Contract bewerken", "Van Hoecke") — never the project/company/parent name glued in front of it.
   The breadcrumb node chain (`ViewData["BreadcrumbNode"]`) is always the chain of ANCESTORS only —
   it must stop at the current page's PARENT, and must never itself add a leaf node whose text is (or
   restates) the current page. **Concrete test before shipping any new/changed page: read the title
   out loud, then read the breadcrumb's last visible segment out loud — if they say the same thing,
   or the breadcrumb segment is the page you're already on, it's wrong.** This has gone wrong on
   *every* punt-14 page built so far (`DetailContracts`/`DetailContract`/`DetailSupplier`/
   `EditContract` in `ProjectenController` all built themselves a self-referencing breadcrumb leaf
   before the 2026-09-23 fix) — do not assume a controller action copied from a working sibling got
   this right; verify it explicitly, on every breakpoint (see rule 4/5: only desktop shows the *full*
   ancestor chain unabridged — tablet/phone still never show the current page in it, they just also
   truncate/hide some of the ancestors).
3. **Truncate with … in this order:** the middle breadcrumb item first, then the title. Chips,
   actions, and the avatar never truncate. Truncated text gets the full text as a tooltip.
4. **Per width something drops, nothing reflows:** <1200px — username drops, avatar stays. <1024px —
   first breadcrumb segment becomes "…", the primary action moves to the fixed bottom actionbar.
   <768px — solid-green phone bar: back, title + one context line, ⋯, hamburger.
5. **On phone the title is the type or the short name** ("Inkomende factuur"); number, kind, and
   project move to the context line underneath.
6. **One back button.** The topbar chevron (`ViewData["BackUrl"]`, see above) is the only one — a
   page-level "← Aankoop" row is replaced by a type chip next to the title (`@@section
   PageTitleBadges`, already a generic slot every gl-v2 page can use).

**What's actually shared/implemented vs. page-specific:** Rules 1, 4, 5, 6 were already true
project-wide before this pass — `.gl-v2-topbar-title` already had
`white-space:nowrap;overflow:hidden;text-overflow:ellipsis` (rule 1/3 for the title), the
`ViewData["BackUrl"]`/`PageTitleBadges` mechanisms already gave every page a single back button and
an optional title-chip slot (rule 6), and the tablet/phone actionbar-move + phone-bar collapse (rule
4/5) were already built per-page (see Invoices/DetailV2 and its tablet actionbar note below). Two
things were genuinely missing and are now shared, project-wide, in `gl-v2-shell.css`/
`Components/Breadcrumbs/Default.cshtml` — not scoped to the two pages below:
- **Breadcrumb truncation (rule 3) didn't exist at all.** `.gl-v2-topbar .breadcrumbs` had no
  `overflow`/`min-width:0`, so a long segment would simply overflow the topbar rather than ellipsis.
  Fixed generically: every `<li>` defaults to `flex:none` (nothing shrinks by accident), only
  `li:not(:first-child):not(:last-child)` (a genuine middle segment) gets `flex:0 1 auto` +
  `max-width:160px` + ellipsis, and `li:last-child` gets its own `max-width:260px` + ellipsis too —
  needed because a 2-segment breadcrumb (Home + one node, see Invoices/DetailV2 below) has no middle
  item at all, so the *only* real segment must still be able to shrink on its own.
- **No tooltip on truncated text (rule 3's last sentence).** Added `title="@@pageTitle"` on
  `.gl-v2-topbar-title` (`_LayoutV2.cshtml`) and `title="@@node.Title"` on every breadcrumb `<a>`/
  `<span>` (`Components/Breadcrumbs/Default.cshtml`) — harmless on the legacy (non-gl-v2) topbar too,
  since nothing there truncates, so a tooltip on already-full text is a no-op.

**Rule 2 (title/breadcrumb redundancy) is a per-controller fix, not a shell one** — the shell only
renders whatever title/breadcrumb text a controller hands it, so this is where the two target pages
actually changed:
- **`InvoicesController`**: `Detail`'s own title builder (`BuildInvoiceDisplayTitle`, `"{bedrijf} -
  {factuurnummer}"`) duplicated the issuer name that `SetDetailBreadcrumb`'s breadcrumb chain
  ("Facturen - {bedrijf}") already carried, *and* `SetDetailBreadcrumb` then appended a further
  breadcrumb leaf repeating that same string a third time. Both removed: the Detail page now reuses
  `BuildInvoiceDetailBreadcrumbTitle` (`"Factuur/Creditnota/Draft {nummer}"`, no bedrijfsnaam —
  already correct and already used by Edit, just not by Detail/Send until now) as its title, and
  `SetDetailBreadcrumb` stops the chain at the index node instead of adding a same-text leaf.
  Send/Edit's own breadcrumb middle segment ("Facturen - BCO / Factuur X / Verzenden") is untouched —
  that's not the redundant case, since the page's own title there is "Verzenden"/"Bewerken", not the
  invoice identity.
- **`ProjectenController.IncommingInvoiceDetail`**: title was literally `"{ProjectName} - Inkomende
  factuur"` — the exact shape the mockup diagnosed, down to the same words, repeating the project
  name that the breadcrumb's "Projecten / {ProjectName} / Nacalculatie" already carries. A fourth
  breadcrumb node ("Inkomende factuur", parented to "Nacalculatie") also repeated the new title text.
  New title: `BuildIncommingInvoiceDisplayTitle` → `"Inkomende factuur {leveranciersreferentie}"`
  (`InvoiceExternalId`, the "Referentie" field already shown in Documentgegevens; falls back to
  `#{id}`). Breadcrumb now stops at "Nacalculatie" — no fourth node. The AANKOOP type chip next to
  the title (`@@section PageTitleBadges`, blue, reversed arrow) already existed before this pass; it
  was already correctly implementing rule 6, just paired with a title that broke rule 2.

Both fixes apply to the legacy (non-`V2`) views too, since title/breadcrumb are built once in the
controller and shared by both the gl-v2 and legacy `View()` branches — a strict improvement there as
well (a shorter, non-repeating title/breadcrumb), not a gl-v2-only change riding along.

**Not done this pass**: no other gl-v2 detail page was audited for the same title/breadcrumb
redundancy (rule 2) — Invoices/DetailV2 and Projecten/IncommingInvoiceDetailV2 were the two the user
named. Worth a project-wide sweep later rather than assuming these were the only two offenders.

### Klanten/EditV2 — Leveranciers/EditV2's pattern re-applied to `ClientFormViewModel`
Direct re-application of everything documented above under "Leveranciers/EditV2" to the Klanten
edit form — same tabbar/actionbar shell, same 8i-style sectiekaart split, same required-field/dirty-
badge/discard-modal/mobile-pinning machinery, own page files (`gl-v2-klanten-edit.css`/`.js`) rather
than sharing Leveranciers' — the two entities' field sets diverge enough (no Afdelingen concept at
all; a bedrijf/particulier toggle; a second, independent facturatieadres block; per-contact UBL
switches) that a shared JS/CSS file would need as much branching as just writing two files. Notable
differences from the Leveranciers version:

- **Two tabs, not three** — "Algemene gegevens" + "Contacten". No Afdelingen-equivalent exists on
  `ClientFormViewModel`, so there was nothing to give a third tab to.
- **Bedrijf/particulier is a `.gl-v2-switch`, not the legacy `<select>`.** `IsCompany` is already a
  plain `bool` on the view model, so `Html.CheckBoxFor` binds it directly (same "disabled checkbox
  still posts false" mechanism the other switches rely on) — no need for the legacy dropdown-with-
  two-string-values hack. Toggling it shows/hides a `data-role="company-fields"` block
  (Bedrijfsnaam + Ondernemingsnummer, via `GlV2BtwNummer` again — Klanten has only the one number
  field, doing double duty as identification *and* VAT-check input, unlike Leveranciers' separate
  Ondernemingsnummer/VatNumber fields) or a `data-role="person-fields"` block (Aanspreking + Naam).
  Required-field validation needs nothing special for this: `validateField()` already skips any
  field inside a `[hidden]` ancestor, so whichever block is currently hidden is automatically
  exempt, and required fields are simply marked on both blocks unconditionally.
- **A second, independent BE/non-BE address toggle for the facturatieadres.** Leveranciers only
  ever has one address; Klanten's `UseInvoiceAddress` switch reveals a whole second address block
  (own Straat/Nr/Bus, own `GlV2SearchSelect` postcode/gemeente, own Land) that needs its own
  Belgian/non-Belgian branching, independent of the main address's country. `initAddressToggle()`
  from the Leveranciers JS was generalized into `wireAddressToggle(refs)` (takes a refs object
  instead of five hardcoded `querySelector` calls) and is now called twice — once per address block.
- **Fixed a latent gap while generalizing that toggle.** The Leveranciers version declares
  `otherPostalInput`/`otherCityInput` (the manual, non-BE postcode/gemeente `<input>`s) but never
  actually wires an input listener to them — they're dead variables today. The manual fields
  themselves can't carry `name="PostalCode"`/`name="City"` directly without colliding with the
  always-present (but `hidden`-attribute-only, still-submitted) BE-branch hidden fields of the same
  name — so without a sync listener, typing a non-BE postcode/city silently never reaches the model
  on submit. `wireAddressToggle()` in `gl-v2-klanten-edit.js` adds the missing `input` listener
  (manual field → the shared hidden field), so this works correctly for Klanten from the start. Not
  back-ported to the Leveranciers file in this pass — flagged here rather than changed silently,
  since that page's JS wasn't part of this request.
- **"Gegevens overnemen" fills `CompanyName`, not `Name`** (Klanten's `Name` is the particulier
  field, a different property than Leveranciers' single company-name field), and only ever resolves
  into the *main* address, never the facturatieadres — a VAT lookup describes the entity's legal
  seat, not a separately-chosen invoice address, so extending it into that block would be filling in
  a value the user deliberately chose to diverge from.
- **UBL-dependency is wired per-pair, not by two hardcoded element ids.** Klanten has the
  digitale-facturatie/UBL switch pair in two places — once on the main form ("Facturatievoorkeuren"
  card) and once per contact row (`ContactInputViewModel` carries its own
  `RequiresDigitalInvoice`/`AttachUblByDefault`, which Leveranciers' contact rows don't have at all).
  Both pairs share a `data-role="ubl-pair"` wrapper; a `wireUblPair()` helper is called once at init
  for every existing pair and again for each newly-added contact row, instead of Leveranciers'
  single `initUblDependency()` hardcoded to two specific ids.
- **Fixed the multiselect required-validation false-positive before it could ship.** Leveranciers
  never marked its multiselect fields (Facturatiebedrijven/Activiteiten) `data-gl-v2-required`, so an
  existing bug in `isFieldElementEmpty()` never surfaced: with zero chips selected there is no hidden
  input at all (not one with an empty value), so the old fallback logic — "find an input or select
  and check its value" — would instead read the *filter textbox's* typed text, giving a false
  "not empty" reading the moment the user typed a search term with nothing actually selected. Klanten
  *does* require `SelectedIssuerCompanyIds` (`[Required]` on the view model), so this needed fixing:
  `isFieldElementEmpty()` in `gl-v2-klanten-edit.js` now checks for a `data-role="hidden-inputs"`
  host first and counts its `hidden-input` children, before falling back to the single-hidden-input/
  plain-input-or-select checks.
- **New controller action `BlankClientContactRow`** (`KlantenController.cs`) returns
  `Partials/_ClientContactRowV2` bound to a blank `ContactInputViewModel`. Deliberately a new name,
  not a reuse of the existing `BlankContactRow` action — that one already exists for an unrelated
  legacy flow (`ClientContactBO`/co-owner quick-add), a different model entirely.
- **`Edit` GET now captures `TempData["Referrer"]`** the same way Leveranciers' does, and both the
  invalid-`ModelState` POST branch and the GET branch on `ViewData["UseGlV2Layout"]` the same way;
  the POST's success path now redirects to that referrer (falling back to `Index`) instead of always
  hardcoding `Index`, matching the "Annuleren and a successful Opslaan return to wherever the user
  came from" rule already established for Leveranciers.

### Leveranciers/DetailsV2 — the first gl-v2 detail page (optie 8a)
First gl-v2 page in the read-only "detail" family, after the two form pages (Leveranciers/EditV2,
Klanten/EditV2). Scope explicitly narrowed by the user to *exactly* what the legacy `Details.cshtml`
already shows — same five sections (Algemene gegevens as two cards, Afdelingen, Contacten,
Contracten, Facturen) restyled per 8a's own six rules (topbar carries the name/chips/actions, tabbar
directly under it, one card per section with icon+title+divider+one line of explanation, 4-column
label/value grid, empty = em dash never an empty box, tablet 2 columns/mobile 1). Deliberately *not*
built: the Afdelingen-preview-inside-the-Algemeen-tab 8a's own mockup shows, a "Contact toevoegen"
topbar button, a "last modified by" meta line, a BTW-status field, a tab-overflow "meer ▾" mechanism,
or query-param deep-linking from a card's own "Bewerken" link into a specific EditV2 tab — every one
of those would need new data plumbing or new EditV2 machinery that isn't part of "what Details
already shows today."

**New generic component: `GlV2DetailField` (`Views/Shared/DisplayTemplates/`) + `.gl-v2-detail-grid`
family (`gl-v2-shell.css`).** The read-only counterpart to the EditorTemplates: small grey uppercase
label above a value, em dash when empty, `.is-wide`/`.is-full` modifiers for fields that span columns
(Adres, Activiteiten) — 4 columns down to 2 (≤1023px) down to 1 (≤767px), exact 8a spacing (18/20px
padding, 16/26px gap). Bound via `Html.DisplayFor` for plain string properties (including on a
`foreach`-loop variable like `department.Phone` — the expression's `Body.Member` is what
`ExpressionMetadataProvider` actually reflects on, so this works correctly even though the lambda
ignores its own `m` parameter and closes over the loop variable instead); two computed display-only
properties were added to `SupplierDetailViewModel` itself (`EnterpriseNumberDisplay`,
`IssuerCompaniesDisplay`) so the existing `EnterpriseNumberFormatter`/join logic stays in the model,
not the view. Fields needing their own markup (multi-line Adres, mailto/https links, the two
Aanlevering badges) are hand-written with the same CSS classes directly, same discipline EditV2
already uses for fields a template doesn't fit.

**Topbar ⋯-menu reuses an existing, already-wired, more-generic component than expected.** Went
looking for IndexV2's own `.gl-v2-row-menu` (the rij-⋯-menu on the suppliers table) to copy for
"verwijderen in het ⋯-menu" (8a rule 2), and found something better already sitting in
`gl-v2-shell.css`/`gl-v2-shell.js`: `.gl-v2-menu`/`.gl-v2-menu-backdrop`/`.gl-v2-menu-item` +
`initContextMenus()` — a generic contextmenu extracted earlier from that same row-menu pattern
specifically so future callers wouldn't have to reimplement open/close/position/backdrop/Escape
themselves (its own comment: "elke aanroeper heeft een eigen icoon/knopstijl — enkel het paneel/de
items vastgelegd"). `#gl-v2-menu-backdrop` is already rendered once, globally, in `_LayoutV2.cshtml`.
Net result: the topbar's ⋯-trigger needed zero page JS — just `.js-gl-v2-menu-trigger` +
`aria-controls` on a `.gl-v2-icon-btn`, and a `.gl-v2-menu` with one `.gl-v2-menu-item.is-danger`
inside. Added one small generic follow-on to `gl-v2-shell.css`: `.gl-v2-icon-btn.is-menu-open` (the
same hover tint, applied while `initContextMenus()` has the panel open) — the trigger contract left
that state's *look* up to each caller, and no caller had opted in yet.

**Delete confirmation reuses the existing `Modals/_ModalDeleteSupplierV2.cshtml` + `ModalDeleteV2`
action untouched** — same AJAX-fragment-into-an-empty-`.modal-content`-shell recipe as IndexV2's own
row-delete, just with the page's own container id and a small, self-contained
`gl-v2-leveranciers-details.js` (tabs + this fetch-and-show, nothing else) rather than pulling in the
heavier, IndexV2-specific `gl-v2-leveranciers.js` (DataTable init, mobile-card rendering, etc.) that
this page has no use for and that regression risk wasn't worth avoiding for one small fetch handler.

**Tab meta line (8a rule 3b, "mag per tab verschillen") kept honest, not decorative.** 8a's own
mockup shows "Facturatiebedrijf BCO · 24 facturen · laatst gewijzigd 12/09/2026 door Niels Lataire" —
none of that (issuer name in the meta line specifically, or any modified-by/modified-at data) is
available without new queries beyond the small already-loaded `IssuerCompanies` list, so the meta
line here is limited to a plain, already-known count ("3 afdelingen", "7 contacten"). Kept only on
Afdelingen/Contacten (card-list tabs); dropped again from Contracten/Facturen once those became real
tables in the follow-up pass below — a count sitting above a table repeats what its own tabbar-count
already says right above it, in a way it didn't for a card list. Omitted entirely on Algemeen.

**Per-card "Bewerken" link (8a rule 4) reuses `.gl-v2-card-header-action`'s own styling even though
it lives in a `.gl-v2-section-card-header`** — that class turned out not to be scoped to the other
card variant it was first used in (`.gl-v2-card-header`, the Afdelingen/Contacten row-card family in
EditV2); its rule is just `border:0;background:transparent;font:600 11.5px;color:primary`, which
applies identically wherever it's placed. No new CSS needed for this link.

#### Follow-up pass — topbar delete button, phone formatting, copyable e-mail, real tables for Contracten/Facturen
Same-day refinements after first review of the page above.

**Topbar "Verwijderen" is now a standalone red icon-button, not tucked in a menu.** User feedback:
a single danger action doesn't need a menu to hide behind — 8a rule 2 ("verwijderen in het
⋯-menu") was written with more actions in mind than this page turned out to need. Dropped the
`.gl-v2-menu` wrapper entirely for this one button; new generic `.gl-v2-icon-btn.is-danger`
modifier in `gl-v2-shell.css` (same palette as `.gl-v2-btn-danger` — bordered, red text/icon,
filled red on `:active`) so any future icon-only danger action can reuse it without repeating the
color rules.

**Phone numbers now format the same way the Leveranciers/IndexV2 table already does.** That
formatting (Belgian national-number grouping, `+32`-prefix handling, generic digit-grouping
fallback) lived as three `private static` methods directly on `SupplierListItemViewModel` — good
enough when only that one view model needed it, not once a second one did. Extracted to
`Helpers/PhoneNumberFormatter.cs` (same shape/namespace as the existing `EnterpriseNumberFormatter`
there), `SupplierListItemViewModel.PrimaryPhoneDisplay` now calls the shared helper instead of its
own now-deleted copy, and `SupplierDetailViewModel`/`SupplierDepartmentDetailViewModel`/
`SupplierContactDetailViewModel` each gained `PhoneDisplay`/`MobileDisplay` computed properties
built on it. Also fixed a labeling miss caught in the same pass: the main "Contact & facturatie"
card's `Html.DisplayFor(m => m.Phone, "GlV2DetailField")` call had no `Label` override, so it fell
back to the bare property name "Phone" instead of "Telefoon" — every other Phone/Mobile field on the
page already had the override, this was the one that got missed the first time round.

**E-mail fields reuse `.gl-v2-table-email` verbatim** (design-handoff 8g, the same component
`Leveranciers`/`Klanten` `IndexV2` tables already use) — mail icon + copy-to-clipboard, actions
revealed on hover, wherever an e-mail is shown as a detail-grid value (main Contact & facturatie
card, each Afdelingen-rijkaart, each Contacten-rijkaart). No new JS: `initTableEmailActions()`
(`gl-v2-shell.js`) is already global and delegates on `.js-gl-v2-copy-email`/`data-email`, so this
markup just works the moment it's on the page.

**Contracten/Facturen became real tables** — first pass (superseded below, kept here only for the
"what changed and why" trail) used the generic `.gl-v2-menu` context-menu for row actions and a
plain hand-rolled table with no pagination. User feedback made clear that wasn't the ask: "dezelfde
styling als leveranciers index" meant literal parity, not a spiritually-similar-but-lighter
substitute — see the corrected version directly below.

Detail/Bewerken destinations (unchanged by the correction): Contracten → `Projecten/DetailContract`
and `Projecten/EditContract` (both already exist, keyed on `projectid`+`contractid`); Facturen →
`Projecten/IncommingInvoiceDetail` and `Projecten/EditIncommingInvoice` (keyed on `projectid`+
`invoiceid`) — none of these are new, just newly linked from here.

#### Second correction — Contracten/Facturen now real DataTables, matching IndexV2 exactly
User pushback after the first pass: no pagination, wrong row buttons, and a "···" context menu
showing even on desktop where IndexV2 never shows one there. Traced the actual desktop/tablet split
in `gl-v2-leveranciers.css`: `.gl-v2-row-menu-trigger, .gl-v2-row-menu-divider { display: none; }`
is the *base* (desktop) rule — `.gl-v2-row-menu` itself has no `display:none` at the base, it's a
plain `display:flex` row of always-visible `.gl-v2-row-action` icon buttons sitting inline in the
cell. Only inside `@media (max-width: 1023.98px)` does the trigger appear and `.gl-v2-row-menu` flip
to `display:none` / `.is-open{position:fixed;…}` — i.e. tablet and mobile share one "···"-opens-a-
floating-panel behavior, desktop never has a menu at all. One div, same children, pure CSS
media-query switches its rendering mode — no separate "desktop markup" vs "mobile markup".

Replaced the generic `.gl-v2-menu` row actions with this exact `.gl-v2-row-menu`/
`.gl-v2-row-menu-trigger`/`.gl-v2-row-action`/`.gl-v2-row-action-label` markup and CSS (copied from
`gl-v2-leveranciers.css`, re-scoped from `.gl-v2 #datatable-suppliers` to `.gl-v2-detail-table` since
this page doesn't load that file), including the visually-hidden `.gl-v2-row-action-label` that
becomes real, visible text once the tablet/mobile panel is open. The JS (open/position/close/
Escape/backdrop/outside-click) is the same ~40-line recipe `gl-v2-leveranciers.js` uses for its own
row menu, reimplemented in vanilla JS in `gl-v2-leveranciers-details.js` rather than pulled in from
that file (same reasoning as the delete-modal fetch: this page doesn't need the rest of that file's
DataTable-filter/mobile-card machinery).

**Real `DataTable` instances now, one per table, same CDN bundle as IndexV2's
`#datatable-suppliers`** — gives genuine client-side pagination/sorting/the same footer chrome
(`.dt-info`/`.dt-paging .pagination`), CSS for that footer copied from `gl-v2-leveranciers.css`'s
own `.dt-container .dt-layout-row:last-child` block for the same "this page doesn't load that file"
reason already established for the pagination CSS elsewhere in this draft. Two things this needed
that a plain HTML table didn't:
- **Lazy, first-open initialization.** A DataTable initialized while its `.gl-v2-tab-panel` still
  carries `[hidden]` measures a 0px-wide container and ends up with broken column widths — a well-
  known DataTables pitfall. `initTabs()` now initializes each table the first time its own tab is
  actually activated (guarded so it only happens once), not on page load.
- **Explicit `data-order` on formatted cells.** Factuurdatum renders as `dd/MM/yyyy` text — sorted
  as a plain string that's alphabetically wrong (`"05/01/2026"` would sort before `"12/12/2025"`
  despite being chronologically later). Same issue for the currency-formatted amount columns
  (`"€ 1.234,56"` doesn't parse as a sortable number). Both now carry a `data-order` attribute
  (ISO date / invariant-culture decimal) so DataTables sorts on the real value, not the display text
  — the visible cell content is unchanged.
- Still not `.gl-v2-table-card` for the wrapper, even with a real `DataTable` now in play: that
  class also expects a loading-skeleton and a `.datatables-header-footer-wrapper` that only
  IndexV2's own page JS ever manages/toggles. The wrapper stays a plain `.gl-v2-card` with the
  page's own `.gl-v2-detail-table-card` (footer/row styling only, no lifecycle coupling).

#### Third correction — full-height card, no gap below pagination, length-selector hidden, mobile cards
Same session, immediate follow-up. Four more gaps between the "real DataTable" pass above and actual
IndexV2 parity:

- **No breathing room below the pagination footer.** A copy/paste of the footer CSS dropped
  IndexV2's own `.gl-v2-table-card{padding-bottom:16px}` along the way. Restored, on
  `.gl-v2-detail-table-card .gl-v2-card-body` (`padding:0 20px 16px`).
- **Card didn't fill the tab's available height** (*superseded by the fourth correction below — the
  flex-stretch fix tried here turned out to be the wrong shape of fix entirely; kept this paragraph
  only for the "what was tried and why it didn't hold up" trail*). First attempt: plain CSS flex
  instead of replicating IndexV2's own `syncTablePageLength()` (which recomputes how many rows fit
  the viewport, judged too fragile to duplicate for a secondary tab) — `flex:1` down the whole chain
  from `.gl-v2-tab-panel` through `.gl-v2-detail-table-card`/`.gl-v2-card-body`/`.dt-container`, with
  `margin-top:auto` pinning the footer to the bottom. This *looked* right but stretched a 1-2-row
  table to fill the tab regardless of how little data it had — exactly what the user's next message
  said not to do.
- **Page-length `<select>` was still there.** The `:first-child{display:none}` on the whole top
  `.dt-layout-row` *should* already cover it (that row is where DataTables' default `topStart:
  'pageLength'` lives when no `layout` override says otherwise, same slot IndexV2 explicitly
  replaces with `{buttons:[]}`), but added an explicit `.dt-length{display:none}` as a second,
  structure-independent guarantee rather than debug the exact DOM nesting blind.
- **Mobile now genuinely becomes a card list, not a scrollable table.** Rebuilt IndexV2's
  `renderMobileCards()` architecture for both tables: each `<table>` sits in a `.table-responsive-md`
  wrapper (hidden <768px, matching IndexV2's own markup — this wrapper class is server-rendered, not
  DataTables-generated), a sibling `.gl-v2-detail-mobile-list` container is populated from the
  current `tbody` rows on every DataTable `"draw"` event (so it stays in sync with sorting/paging for
  free) plus once on init and on debounced resize (breakpoint crossing without a redraw otherwise
  wouldn't trigger a rebuild). Each row's `.gl-v2-row-menu`/`.gl-v2-row-menu-trigger` is cloned
  wholesale into its card (id suffixed `-mobile` to stay unique) rather than rebuilt — the existing
  delegated `.gl-v2-row-menu-trigger` click handler picks up the clone automatically, no new wiring
  needed. `.gl-v2-row-action`/`.gl-v2-row-action-label` lost the `.gl-v2-detail-table` scoping prefix
  they had in the previous pass for this reason: a card's cloned menu lives outside any `<table>`, so
  a table-scoped selector would silently stop matching there.

Net effect: this page's CSS/JS footprint grew by a full mobile-card system on top of the previous
DataTable pass — worth noting because a much smaller, "good enough" version was tried twice before
landing here. The lesson for any future gl-v2 in-page-tab table: if it's going to be compared against
an existing primary list page, budget for matching that full page's responsive story up front (real
DataTable + desktop row-icons + tablet/mobile "···" + mobile card rebuild), not just its desktop look.

#### Fourth correction — the flex-stretch "full height" fix above was itself wrong
User, immediately after the third pass: "het aantal items getoond in de tabellen moet afhangen van
de beschikbare hoogte, indien er minder rijen dan hoogte zijn moet de tabel niet tot beneden getoond
worden" — the *number of rows shown* should depend on available height, and a short table must NOT
be stretched to fill the space when it doesn't have enough data. That's exactly the opposite of what
the "full height" bullet in the third correction shipped (`flex:1` all the way down so the card
always fills the tab, padding out with dead white space below a 1-2-row table). The two symptoms
looked similar ("card doesn't reach the bottom") but the actual IndexV2 behavior everyone was
pointing at the whole time was `syncTablePageLength()` — not a stretched card, but a card that shows
*more rows* when there's more room and stays exactly as tall as its real data when there isn't.

Reverted the flex chain back to `.gl-v2-detail-table-card { flex: none; padding-bottom: 16px }` —
content-hugging again, byte-for-byte matching IndexV2's own `.gl-v2-table-card` this time (its
footer row also carries its own `padding: 10px 0 16px`, so both paddings stack exactly as IndexV2's
do — not a mistake, checked against the source). Implemented `syncTablePageLength()` for both tables:
same measurement idea as `gl-v2-leveranciers.js`'s own version (available viewport height minus
`.gl-v2-app`/`.gl-v2-topbar`/`.gl-v2-content` chrome, minus thead/footer, divided by row height,
`Math.max(…, 3)`, capped at `recordsTotal`) but with one deliberate improvement: row height is
*measured live* off the first rendered `<tr>` (`offsetHeight`) instead of a hardcoded `ROW_HEIGHT`
constant that has to be kept in sync with the CSS by hand — this page's own table row padding never
has to be duplicated as a magic number anywhere. Mobile keeps a flat `MOBILE_PAGE_LENGTH = 15` (same
as IndexV2) rather than a height calculation — cards vary in height themselves, there's no fixed row
height to measure against there. Runs once right after each DataTable's init and again on debounced
resize, alongside the existing `renderMobileCards()` call (same timer, so a resize does one
recompute pass, not two).

### Klanten/DetailsV2 — Leveranciers/DetailsV2's pattern re-applied to `ClientFormViewModel`
"Pas alles van leveranciers/details toe op klanten/details" — same relationship as Klanten/EditV2 to
Leveranciers/EditV2 earlier: same shell (topbar badges/Bewerken/red delete icon-button, tabbar,
`.gl-v2-section-card`+`.gl-v2-detail-grid`, copyable e-mail, formatted phone numbers), re-applied to
whatever Klanten's own "Details" already shows today rather than Leveranciers' exact section set.

**Klanten's legacy Details isn't a separate read-only page at all — it's the Edit/Create form with
`ViewBag.ReadOnly = true`.** `KlantenController.Details()` builds the same `ClientFormViewModel` and
renders `Partials/_ClientForm.cshtml`/`_ClientFormFields.cshtml` with every input disabled, no
separate `ClientDetailViewModel`. Consequence for scope: no Afdelingen tab (doesn't exist for
Klanten), no Contracten/Facturen tabs (nothing analogous is shown on Klanten's Details today) — so
none of the Leveranciers/DetailsV2 DataTable/row-menu/mobile-card machinery was needed here at all.
`DetailsV2.cshtml` binds directly to `ClientFormViewModel` (no new view model), two tabs:
- **Algemene gegevens** — the same four cards as Klanten/EditV2 (Identificatie/Adres/Bereikbaarheid/
  Facturatievoorkeuren), read-only via `GlV2DetailField`/`.gl-v2-detail-grid` instead of the edit
  form's inputs/switches. Identificatie shows CompanyName+Ondernemingsnummer *or*
  Salutation+Naam depending on `IsCompany` (a plain server-side `@@if`, no client-side toggle needed
  since nothing here is editable). Adres's facturatieadres block only renders at all when
  `UseInvoiceAddress` is true — no need for the edit page's show/hide toggle machinery either.
- **Contacten** — row cards per contact, phone formatted + e-mail copyable + a small Aanlevering
  badge pair per contact (`RequiresDigitalInvoice`/`AttachUblByDefault` — `ContactInputViewModel`
  carries both). No portal invite/revoke actions: Klanten's contacts have no `PortaalStatus`/
  `LinkedUserId`/`LastLoginAt` fields at all, that whole feature is Leveranciers-only.

**Two new computed display properties on `ClientFormViewModel`** (`EnterpriseNumberDisplay` via the
shared `EnterpriseNumberFormatter`, `IssuerCompaniesDisplay` joining the selected issuer names) —
same reasoning as `SupplierDetailViewModel`'s equivalents, and safe to add to a model shared by
Create/Edit/Details since those two views never read them. `ContactInputViewModel` gained
`PhoneDisplay`/`MobileDisplay` using the same shared `PhoneNumberFormatter` Leveranciers/DetailsV2
already extracted — no new formatting logic written for this page at all, purely reuse.

**`Salutation` needed converting to text before it could reach `GlV2DetailField`** — it's a `Salutation?`
enum, not a string, so `Html.DisplayFor(m => m.Salutation, "GlV2DetailField")` would hand the
template a value of the wrong type. Resolved in the `@{ }` block instead
(`Model.Salutation?.GetDisplayName()`, the same extension already used by
`ClientFormViewModel.DisplayLabel`) and passed that local variable to `DisplayFor` — the same
closure-over-a-local-variable pattern already relied on elsewhere on Leveranciers/DetailsV2
(`department.Phone` inside a `foreach`), confirmed there to work correctly because
`ExpressionMetadataProvider` reflects on the expression's `MemberExpression`, not on whether the
lambda's own parameter was used.

**`CanDelete` didn't exist on this action's model before** — `ClientFormViewModel.CanDelete` is
declared on the shared model but `Details()` never set it, so the legacy read-only form never had a
delete affordance at all. Added a `deleteScope`/`canDelete` computation mirroring the `canEdit` one
two lines above it (same `ResolveCustomerIssuerScopeAsync(PermissionAccessType.Delete, …)` pattern
already used identically in `Index()`), wired to the same existing `PartialDeleteClientModalV2`/
`DeleteClient` endpoints IndexV2 already uses — no new delete infrastructure, just a first caller
for it from this page.

### Projecten/Index — reused project cards, one-filter toolbar (design-handoff optie 4f)
Same model/data as the legacy `Index.cshtml` (`ProjectenController.Index`/`LoadMoreProjects`/
`ProjectsByUserId` all return the `IndexV2`/`_ProjectGridItemsV2` pair when `UseGlV2Layout`, exact
same `ShowProjectsModel`/`ProjectGridRenderModel`) — only the toolbar chrome and the card partial
are new. "Project toevoegen" moves from the page header into `@@section PageActions`, same pattern
as every other `IndexV2`.

**The cards aren't new — they're the Projectleider dashboard's own cards, first pulled out for a
second caller.** `GlV2/_ProjectCardV2.cshtml` already existed for `_DashboardProjectleider.cshtml`'s
"Mijn Werven" section (same `ProjectWerfCardVM`, same functional hook classes — `.gl-werf-col`,
`data-status`, `data-search` — as the legacy `_ProjectWerfCard` it restyles). `Partials/
_ProjectGridItemsV2.cshtml` is the only new file here, and it's a near-literal copy of the legacy
`_ProjectGridItems.cshtml` with `GlV2/_ProjectCardV2` swapped in for `_ProjectWerfCard` and
`ShowArrangeBar`/`IsPinned` forced `false` (rangschikken/vastzetten stay Mijn-Werven-only). This is
also why the filter/infinite-scroll JS below needed almost no changes: the card already carries the
`.gl-werf-col`/`data-status`/`data-search` hooks the *legacy* Index page's own inline script used.

**Filters toolbar is the Leveranciers/Klanten `IndexV2` recipe, one filter field (Status) instead of
three.** Same `gl-v2-toolbar-card`/`gl-v2-filters-*`/`gl-v2-select` component family, copied and
trimmed into `gl-v2-projecten.css` rather than shared — same "no forced reuse between genuinely
separate pages" reasoning `gl-v2-klanten.css`'s own intro already documents. No `DataTable` here
(the grid is server-rendered cards, not a table), so none of the skeleton-loading/mobile-card-
cloning machinery those two pages need — `gl-v2-projecten.js` is filtering + the pre-existing
infinite-scroll ported over, not a rebuild.

**`.gl-v2-project-grid`'s container-query column count needed its own container, not the dashboard's
own `.gl-werven-section`.** That class (`container-type: inline-size`) already existed for the
dashboard's narrower "Mijn Werven" column; `IndexV2` wraps its grid in its own
`.gl-v2-projecten-section` with the same `container-type` declaration so the same grid CSS reacts to
this page's own (much wider, full-body) available width instead of reusing a class name that implies
a dashboard-column context it isn't in.

**`ProjectsByUserId` ("Eigen projecten") needed a one-line change, not a new view.** It already
rendered `View("Index", model)` — same `ShowProjectsModel`, `BatchSize = 0` (shows everything at
once, no pagination) instead of the default 30-then-batches. Swapped to the same `UseGlV2Layout ?
"IndexV2" : "Index"` ternary every other action here uses; `IndexV2` already hides its "load
more"/infinite-scroll block whenever `Model.HasMoreProjects` is false, which it always is here
(`TotalProjectCount == VisibleProjectCount` by construction), so nothing else needed to change.

**Project-card footer date, corrected on request: "opgeleverd + datum ingevuld" must say the date,
not "overschreden."** `GlV2/_ProjectCardV2.cshtml` previously treated *any* project past its
`DeliveryDate` as overdue (red "Opleverdatum overschreden") — including ones whose real, registered
status (`project.Status`, via the existing `ProjectPhase.Resolve`) is already `Opgeleverd`. A
delivery date is a planning target, not a delivery record; a project that's genuinely done shouldn't
read as "late" forever after. Added `isDelivered = ProjectPhase.Resolve(project, vg) ==
ProjectPhaseBucket.Opgeleverd`, checked before the overdue/nearing logic — a delivered project with
a date shows a plain, neutral "Opleverdatum: dd/MM/yyyy" instead. Shared partial, so this reads
correctly both here and on the Projectleider dashboard without touching that page at all.

### Leveranciers/CreateV2 en Klanten/CreateV2 — the Edit pages' Create counterparts
"Pak nu de formulieren klanten/create en leveranciers/create aan zoals je gedaan hebt met klanten/
edit en leveranciers/edit" — turned out to be the smallest of the form-page ports so far, because
both legacy `Create` actions already build and validate the exact same view model as `Edit`
(`SupplierFormViewModel`/`ClientFormViewModel`, including Departments/Contacts persistence on
Create) and the legacy shared partials (`_SupplierForm.cshtml`/`_ClientForm.cshtml`) already serve
both actions from one file, switching only the form's target action on `Model.Id.HasValue`. The
gl-v2 versions hadn't been built that way (separate `EditV2.cshtml` per entity, not a shared
partial), so `CreateV2.cshtml` is a new, separate file too — but checking `gl-v2-leveranciers-edit.js`/
`.css` and their Klanten equivalents turned up **zero Id-dependent logic anywhere in either file**:
every URL, every DOM id, every piece of state is driven by `window.glV2Supplier(Client)EditConfig`
or plain element ids, none of it keyed on which supplier/client is being edited. That meant Create
could reuse them completely unchanged rather than duplicating ~700 lines of JS and ~50 lines of CSS
a second time each.

**Renamed the four shared files to drop "-edit"** (`gl-v2-leveranciers-edit.css/.js` →
`gl-v2-leveranciers-form.css/.js`, same for Klanten) since "edit" was no longer accurate — a page
named `-edit.js` being `<script src>`'d from `CreateV2.cshtml` would read as a mistake to the next
person touching this. Renamed the two JS config globals to match
(`glV2SupplierEditConfig`→`glV2SupplierFormConfig`, `glV2ClientEditConfig`→`glV2ClientFormConfig`);
left the CSS/JS *content* untouched beyond that — no new selectors, no new functions, just updated
`<link>`/`<script src>` references in both `EditV2.cshtml` files and the two new `CreateV2.cshtml`
files, plus the handful of prose comments elsewhere that named the old filenames.

**What actually differs between EditV2 and CreateV2** (the only genuinely new content in either
`CreateV2.cshtml`):
- The `<form>` posts to `Create` instead of `Edit`, with no `id` route value (`Html.BeginForm(
  "Create", "Leveranciers"/"Klanten", FormMethod.Post, htmlAttributes)` — the 4-argument overload,
  no `routeValues` parameter needed since Create doesn't take one).
- `backUrl` has no `Details`/entity-specific fallback to fall back to (there's no entity yet) —
  falls back to `Index` instead when there's no `Referrer`.
- Everything else — the four/three section-cards, the tab structure, the row partials, the VAT-
  lookup modal, the discard-changes modal, the dirty badge, every `data-gl-v2-required`/validation
  hook — is identical markup to `EditV2.cshtml`, because it's the same model with the same
  validation rules rendering into the same DOM shape; `Model.Id` being `null` on Create needs no
  special-casing anywhere (`SupplierFormViewModel.Title`/`ClientFormViewModel.Title` already branch
  on `Id.HasValue`, `@Html.HiddenFor(m => m.Id)` already renders correctly empty).

**Controller changes, both entities, mirroring `Edit`'s existing pattern exactly**: `Create` GET now
captures `TempData["Referrer"]` before building the view model (same "why" as `Edit`: Annuleren and a
successful Opslaan should return to wherever the user opened Create from, not always `Index`);
`return View(...)` in both GET and the invalid-`ModelState` POST branch now ternary on
`ViewData["UseGlV2Layout"]` to `"CreateV2"` vs `"Create"`; the success path's
`RedirectToAction(nameof(Index))` became `!string.IsNullOrWhiteSpace(referrer) ? Redirect(referrer) :
RedirectToAction(nameof(Index))` — same referrer-first, Index-fallback shape as `Edit`'s success path
in both controllers.

#### Follow-up pass — Facturatiebedrijven as a plain dropdown, actionbar whitespace, an Activiteiten open bug, Create's breadcrumb
Four small, separately-requested fixes across the four form pages.

**Facturatiebedrijven is now a plain click-and-choose dropdown, not a search list — on all four
form pages** (`Leveranciers`/`Klanten` × `Edit`/`Create`V2). First asked for Klanten/CreateV2 alone,
then explicitly extended to the other three. New `.is-dropdown` modifier on
`.gl-v2-select-trigger-multi` (`gl-v2-shell.css`, generic): drops the "Zoek …" `<input
data-role="filter">` entirely and replaces it with a static `<span data-role="placeholder">Kies …
</span>` + a `.gl-v2-select-trigger-caret` chevron (reusing the caret's existing open/close rotation,
already generic on `.gl-v2-select-trigger.is-open`). `initMultiSelects()` in both
`gl-v2-leveranciers-form.js`/`gl-v2-klanten-form.js` needed one small, backward-compatible addition —
`renderChips()` now hides that placeholder once at least one chip exists — gated behind `if
(placeholder)`, so it's a no-op wherever the element doesn't exist. Activiteiten (Leveranciers only)
deliberately kept the search form — it has many grouped options where typing-to-filter genuinely
helps, unlike Facturatiebedrijven's short, flat list.

**Fixed while touching that code: Activiteiten "gaat niet consistent open als ik er iets in tik."**
Root cause, found by reading `initMultiSelects()` closely: the "Zoek …" input's own click handler
was `e.stopPropagation()` and *nothing else* — meaning a click landing directly on the input (rather
than the surrounding chips area of the same trigger box) never reached the trigger's own open/close
toggle at all. Which part of one visually-uniform trigger box you happened to click decided whether
anything happened — exactly "inconsistent." Fixed by giving the filter input its own `focus`/`input`
listeners that open the panel directly (idempotent — only when not already open), so clicking or
Tab-focusing into it now opens it reliably regardless of exactly where in the trigger the click
landed, for both mouse and keyboard use. Applied to both files' `initMultiSelects()` — Klanten has no
search-mode multiselect left after the dropdown change above, but the two files' copies of this
function are meant to mirror each other, so fixing only one would've been a silent, easy-to-forget
divergence the next time either file is touched.

**Every form page now keeps visible whitespace above the action bar, even scrolled to the bottom.**
`.gl-v2-supplier-edit-scroll`/`.gl-v2-client-edit-scroll` had `padding-bottom: 4px` at desktop/tablet
— the mobile `padding-bottom: 140px` right below it exists purely to clear the `position: fixed`
action bar there, not for visual breathing room, so the desktop value never got a real design pass.
Raised to `20px` in both files, unrelated to the mobile fixed-bar rule.

**Klanten/CreateV2's breadcrumb was simply never set.** Unlike `Leveranciers.Create` (which already
had a `SetCreateBreadcrumb()` helper), `KlantenController.Create` GET set no
`ViewData["BreadcrumbNode"]` at all — the breadcrumb component presumably fell back to whatever the
previous page's breadcrumb happened to be, or rendered empty. Added the same three-node chain
Leveranciers already uses (`Home → Klanten → "Nieuw klant"`), inline in the GET action rather than a
new private helper — `Leveranciers.SetCreateBreadcrumb()` exists because Leveranciers' `Create` POST
also needs to re-set it on a failed-validation redisplay; Klanten's POST re-displays the same view
without re-deriving the breadcrumb server-side in the same way, so a second call site wasn't needed
here (confirmed the POST failure path doesn't clear `ViewData` between GET and the redisplay it
triggers).

*Unrelated to any of the above*: a `dotnet build` mid-session briefly reported three real
(non-DLL-lock) errors, all in `Projecten/DetailV2.cshtml` (RZ1010 + two CS1501s) — a file untouched
by any work in this thread. An attempted one-line fix reproduced the identical error, so it was
reverted byte-for-byte back to its original state rather than risk a wrong fix to unfamiliar code; a
subsequent build came back clean with no changes on that file at all, suggesting the failure was a
transient artifact (mid-write from another process touching that untracked file) rather than a real
standing defect. Flagged here rather than silently dropped — worth a second look if it recurs.

### Projecten/Weather — year calendar (design-handoff optie 10a "Jaarkalender")
First real use of two components that existed on paper but had no caller yet: `.gl-v2-tabbar-tab.
is-disabled` and the topbar back-button (`ViewData["BackUrl"]`, documented above under Leveranciers/
EditV2). Same model/data/AJAX endpoints as the legacy `Weather.cshtml` (`ProjectenController.
Weather` returns `WeatherV2` when `UseGlV2Layout`; `GetCalendarBundle`/`AddBadWeatherDay`/
`DeleteBadWeatherDay` untouched) — only the FullCalendar `multiMonthYear` view is replaced with a
from-scratch 12-month grid that follows 10a's own explicit rules (weekends lighter not darker, a
day's whole cell fills with color instead of a letter-pill, rain is blue/wind is oker, one segmented
control instead of two loose outline buttons, totals shown three places, year nav sits next to the
totals it drives).

**Scoped down on explicit request — two things deliberately not built in this pass:**
- **Tabbar:** only "Kalender" is real/enabled. "Weerstations"/"Aanvragen"/"Rapport" render
  `.is-disabled` (uses the pre-existing-but-unused component, first real caller) rather than being
  hidden — same "don't hide, turn off" reasoning the component's own CSS comment already states,
  now actually exercised. "Weerstations" shows an honest count (`Model.WeatherStations.Count`);
  "Aanvragen"/"Rapport" show none — the mockup's "12" is a placeholder for a feature this app has no
  data model for yet, and fabricating a number there would misrepresent it as real.
- **Topbar actions:** 10a's own "Exporteren" button + ⋯ icon button are not built — no `@@section
  PageActions` at all on this page, so `_LayoutV2`'s `IsSectionDefined` guard renders nothing rather
  than an empty slot.

**Vacation days — a real app concept the mockup's legend doesn't show.** The legacy calendar also
renders company-wide vacation days (green "V" pills, non-editable, blocking clicks) via the same
`GetCalendarBundle` response's third array. 10a's legend only documents regendag/winddag/beide/
weekend/hover — dropping vacation silently would have been a real feature regression, not just a
visual simplification, so a `.is-vacation` day state (reusing the app's existing green pair,
`--gl-v2-primary-tint`/`--gl-v2-primary`, rather than inventing a third hue the mockup never
specified) and a matching legend swatch were added beyond the pixel reference. Vacation cells are
non-interactive (excluded from click/drag and from the "eligible cell" set) exactly like weekends.

**Year navigation never re-fetches.** `GetCalendarBundle` accepts a `year` query parameter but its
server-side implementation ignores it — `service.GetBadWeatherDays(weatherstationid, type)` always
returns every year for the station. Rather than "fix" that (out of scope, other callers may depend
on the current shape) or fetch-and-discard per year, the client fetches the bundle once per station
switch and keeps the full multi-year `Map`/`Set` in memory; `‹`/`›` only changes `state.year` and
re-renders the 12 month cards from what's already loaded. Cheaper, and it happens to match what the
endpoint actually does rather than pretending it's year-scoped.

**Grid breakpoints re-derived, not copied from the mockup's 1400px.** 10a's own note says "six per
row at 1400px, three on tablet, one on phone" — but 1400px there is the width of the standalone
mockup card, not this app's real `.gl-v2-body` content width (rail + gaps + insets already take a
bite out of the viewport). Kept the same three-step shape (1 → 3 → 6 columns) but moved the
thresholds to 768px/1200px so six columns only ever appear once there's genuinely enough width per
card to stay legible, rather than at the mockup's specific pixel value.

**Single click vs. drag, one shared `pointerdown`/`pointermove`/`pointerup` handler pair.** 10a's
legend is explicit: "klik zet · nog eens klikken wist · slepen over meerdere dagen zet een reeks" —
a single day toggles (add ↔ remove), a drag across several days only ever *adds* (never removes an
already-armed day mid-drag). Pointer Events drag path gated to `pointerType !== "touch"` — dragging
is a mouse/pen affordance only, so touch scrolling over the year grid is never hijacked by an
accidental multi-day selection; touch stays on the plain `click` listener below.

**First shipped version silently broke plain clicks — real report: "aanklikken lukt niet."** The
drag path calls `e.preventDefault()` in `pointerdown` (needed so text selection doesn't fight the
drag). That also suppresses the browser's trailing synthetic `click` event for mouse/pen input —
a documented Pointer Events interaction, not a bug in this code, but one that's easy to not know
about. The first version only handled the *multi-cell* drag case directly in `pointerup` and still
relied on that (now-suppressed) `click` for the plain single-cell case — so with a mouse, the
single most common interaction on the page did nothing at all. Fixed by moving the single-cell
toggle into `pointerup`/`endDrag` too, so neither path depends on `click` firing for mouse/pen;
`click` now only really does anything for touch taps (`suppressNextClick` stays as a defensive
guard in case a browser fires it anyway).

**`AddBadWeatherDay` doesn't reliably return a usable id — a second real report: "het is wel
aangepast, maar ik zie het pas na een refresh."** Pre-existing server quirk, not new to this page —
`AddBadWeatherDay` can return `0` even when the insert succeeded (the legacy FullCalendar view had
its own `probeId()` fallback for exactly this). The id is only needed later, to delete that same day
again; the day itself was already saved. First fix treated a `0` id as failure and called the full
`loadBundle()` to resync — correct, but visibly re-flashed the whole 12-month grid on what should be
an instant click, which read as "the whole calendar reloads" (also a real complaint). Final shape:
`addDay()` updates local state and re-renders immediately regardless of the returned id (optimistic,
matching `deleteDay()`'s existing instant feel) — a day with an unresolved id is marked with the
sentinel value `true` instead of a number. A small `resolveRealId()` then fetches just the bundle
(one in-flight fetch per weather type, shared via `pendingResyncs` so a fast run of clicks doesn't
each start their own) and fills in the real id **without calling `renderAll()`** — nothing visually
changes, since the color was already correct, this purely repairs the bookkeeping a later delete
needs. `toggleDay()` only has to wait on that lookup in the rare case someone clicks the same day
again before it resolved.

**Hover preview reads the armed color from one CSS custom property, not two duplicated rule sets.**
`#weer-months` carries `--weer-armed-color`, written by JS whenever the segmented control's
selection changes; both the `:hover` ring on an eligible day and the `.is-drag-preview` class JS
adds mid-drag reference the same `box-shadow: inset 0 0 0 1.5px var(--weer-armed-color)` — one color
swap point instead of `[data-armed-type="rain"]`/`[data-armed-type="wind"]` attribute-selector pairs
repeated for every place the armed color shows up.

**Segmented control gated behind the existing write permission, not shown-then-disabled.** Same
`ViewBag.CanWriteProjectWeather` (`PermissionCodes.ProjectsWeatherDelay`) the legacy page already
checked before rendering its two toggle buttons — a read-only visitor sees the tabbar, the toolbar's
station field, the year totals, and the colored grid, but no segmented control and no click/drag
wiring on the grid at all (`.gl-v2-weer-months.is-readonly`, cursor stays default, no hover ring).

**Mobile year bar: the rain/wind totals get dropped, not wrapped.** `‹ jaar ›` is the bar's only
interactive piece, and at phone width the full "Station 2026 · N regendagen · N winddagen · N
totaal · ‹ 2026 ›" line pushed the nav buttons clean off the edge of the screen (real report). Below
768px, `.gl-v2-weer-year-stat.is-rain`/`.is-wind` and the divider directly after `.is-rain` go
`display:none` (`.is-rain + .gl-v2-weer-year-divider`, so the remaining divider — between the
station label and "totaal" — doesn't end up stranded next to nothing). Both counts stay visible
elsewhere on the same screen (the segmented control's own tallies, each month card's header), so
nothing is actually lost, just not repeated a third time in a bar that has no room for it on a
phone.

### Projecten/DetailV2 — the projectdossier inner menu (design-handoff punt 9)
First gl-v2 pass over Projecten/Detail, scope deliberately narrowed by the user to exactly the inner
menu itself (punt 9, "18 items in 6 groepen, op drie breedtes") plus enough page to actually try it
in a browser — the existing KPI strip, ported through the already-generic `GlV2/_KpiStrip` component
rather than the page's own `gl-kpi2-*` cards. Everything else the legacy hub shows (attention panel,
recent clients/news/photos, mijlpalen, invoicing summary) is out of scope for this pass and still
lives only on the legacy `Detail.cshtml`; the new page's content area says so plainly instead of
silently dropping those sections. Groups/items/permission checks are a 1:1 port of the existing
`Views/Shared/DetailMenu.cshtml` sidebar (same `PermissionCodes`, same hrefs, same coordination-
project exception hiding Media/Nieuws/Contacten) — which turns out to already be "18 items in 6
groepen" for a full-rights user, exactly punt 9's own example count. Every menu item still points at
the existing legacy sub-pages (`DetailClients`, `DetailUnits`, `ProjectsIssues`, …) — those get their
own V2 pass later, same one-page-at-a-time adoption as Leveranciers/Klanten. Live counts (the mockup's
"3" badge on Punten) are not wired up — the legacy sidebar doesn't have one either, so there's nothing
to port; a real counter is a separate, later addition.

**New component: `GlV2ProjectMenuVm`/`GlV2ProjectMenuMode` (`Models/GlV2/`) +
`GlV2/_ProjectInnerMenuV2.cshtml`.** The partial builds its groups/items once (cheap, in-memory
`IPermissionService` checks) and is then called *twice* from the page with a different `Mode` —
`Outer` (desktop 9a + tablet 9b) and `Phone` (9c) — because the two shapes belong to genuinely
different parents, not just different CSS: Outer renders into a new `@section ProjectMenu` sibling
of `.gl-v2-body` (see next note), Phone renders inline in the page's own `<main>`, above its content.
No CSS reflow can move one DOM subtree between two different ancestors, so — same reasoning
`_RailPartialV2.cshtml` already uses for rail-vs-mobile-menu — the choice was call-twice-from-shared-
data rather than one giant conditional tree.

**Corrected mid-build: the menu is its own card beside `.gl-v2-body`, not content inside it.** First
version nested the whole component inside `<main>` next to a `.gl-v2-project-main` content div (one
`.gl-v2-body` card containing both). The user caught this against 9a/9b's own markup, which is
explicit: rail (72px) | menu panel (244px, its own white rounded card) | content card (its own white
rounded card) — three siblings on one flex row with a shared 12px gap, not a menu-plus-content card
pair inside the existing body shell. Fixed by adding an optional `@RenderSection("ProjectMenu",
required: false)` in `_LayoutV2.cshtml`, rendered inside `.gl-v2-project-menu-slot` right after
`_RailPartialV2` and before `.gl-v2-body` — same `IsSectionDefined`-guarded optional-slot pattern as
`PageActions`/`MobileQuickActions`, so every other gl-v2 page is untouched. Phone-mode stayed inline
in `<main>` throughout — 9c's trigger bar genuinely belongs inside the page's own content, below the
topbar, not as a sibling card floating outside it.

**Tablet (9b) has no flyout — every item already has its own visible icon.** First version mirrored
the outer rail's hover/click flyout pattern literally: one icon per *group*, opening a 252px panel
listing that group's items as text. But this component gives every *item* its own icon in the 52px
column (18 icons, not 6) — so hovering an item's own already-visible, already-labeled (tooltip) icon
to reveal a panel that lists the same items again as text is a redundant extra step the user called
out directly. Removed entirely: tablet icons are now plain `<a>` links that navigate immediately, with
only a CSS-only tooltip (`transition-delay: .4s`, no JS) showing the label on hover/focus — same
"na 400ms, altijd rechts" spec as 9d, just without a JS-driven flyout to open/close/position. Tablet
search (which only existed as a flyout panel) was dropped along with it rather than inventing a new
home for it — desktop (own search field in the panel) and phone (search in the sheet) both still have
it; punt 9's own "vanaf 12 ingangen" threshold still gates whether it renders at all.

**Both cards are always at least screen-tall, project-wide.** `.gl-v2-app` already carries
`min-height: 100vh` and defaults every flex child to `align-items: stretch`; `.gl-v2-body` normally
opts *out* of that (`align-self: flex-start`, the earlier "kaart krimpt mee" fix) unless a page sets
`ViewData["GlV2FullHeightBody"]`. First version of this page left that flag unset and gave
`.gl-v2-project-menu-slot` its own `align-self: flex-start` + `max-height` cap — both cards ended up
shorter than the viewport. Fix was to stop fighting the shell's own default rather than add anything
new: `GlV2FullHeightBody` back on for the page (so `.gl-v2-body` stretches like everything else), and
the slot's `align-self`/`max-height` overrides removed so it inherits the same default stretch
`.gl-v2-rail` already relies on — `position: sticky; top: 12px` still keeps the visible card pinned
while the page scrolls, exactly like the rail.

**Tablet spacing tightened shell-wide, one number instead of four.** User feedback: the whitespace
felt heavier than desktop needed, and the gap right of `.gl-v2-body` should match the gap left of the
rail and the gap between rail and menu — i.e. one value driving all four positions rather than values
that could drift apart. Added `@media (min-width: 768px) and (max-width: 1399.98px) { .gl-v2-app {
padding: 8px; gap: 8px; } }` to `gl-v2-shell.css` itself (down from the base 12px) — both properties
set together on the same selector so they can't go out of sync again, and shell-wide (not
page-scoped) since every gl-v2 page shares `.gl-v2-app`. The tablet icon rail's own scrollbar (visible
when 18+ icons exceed a short/landscape tablet's height) is hidden with `scrollbar-width: none` +
`::-webkit-scrollbar { display: none }` — still scrolls on touch/wheel, just without an OS scrollbar
track inside a narrow rounded card.

**Design-hook exception: the 3px left accent bar on active items is punt 9d's own spec, not an AI
default.** The `side-tab` design-quality hook flags a thick colored left border as a generic-AI tell;
here it's `design-handoff/CRM Menu Wireframes.dc.html`'s literal "actief — #D6E5CC · 3px balk #00532D
links" state, repeated by design for the desktop item, the tablet rail icon, and the phone sheet row.
Suppressed with a narrow `ignore-value side-tab "*"` scoped to `gl-v2-project-inner-menu.css` rather
than removed.

#### Follow-up pass — the "Project" entry's own content (design-handoff punt 12a)
Same page, next request: build out what the inner menu's "Project" entry actually shows, pointed at
punt 12a ("Projectdetail — de ingang 'Project' uit 9a, in onze kaartstandaard") and its own
commentary block ("WAT ER ANDERS IS DAN IN JOUW HUIDIGE SCHERM"). Replaced the placeholder
"Dossieroverzicht" card with 12a's full layout: a meta line, a 6-tile stat row, a filterable "Vraagt
actie" card, a Traject/Eenheden row, an Algemene gegevens/Voortgang & budget/Facturatie+Documenten
row, and a Foto's & media grid.

**Every section's data already existed — none of it needed a new query.** The legacy `Detail.cshtml`
turned out to already build or load everything punt 12a asks for, just presented differently: the
attention panel's `urgentItems`/`normalItems`/`attentionCategories` tuple-building (ported verbatim,
only the Boxicons→Phosphor icon names changed), `_TrajectSummaryCard.cshtml`'s exact
`IProjecttrajectService.GetByProject` query (re-injected directly on this page instead of calling the
partial, since 12a's bar-with-overdue-segment and single-next-milestone shape don't match that
partial's own list-of-three markup), `Model.Voortgang` for the budget bars/stats, `Model.RecentInvoices`/
`Model.LatestDocs`/`Model.LatestPictures` for the three right-hand cards. Reused existing generic gl-v2
components wherever the shape already matched rather than inventing parallel ones: `.gl-v2-section-card`
family for every card shell, `.gl-v2-detail-grid`/`GlV2DetailField` for Algemene gegevens (2-column
label/value, exactly what that template already does), `.gl-v2-badge` for the unit status pills. Only
the pieces with no existing gl-v2 equivalent — the 6-tile stat row with bars, the attention card's
category chips, the traject/voortgang bar shapes, the media grid — got new CSS in a new page-only file
(`gl-v2-projecten-detail.css`), plus a small `gl-v2-projecten-detail.js` porting the legacy inline
`<script>`'s two filters (attention category chips, units-table search) to gl-v2 markup 1:1.

**Two knowing, disclosed deviations from 12a, not silently dropped:**
- **Kept "Werkdagen" instead of swapping to "Weerverlet."** 12a's commentary explicitly asks for this
  swap ("In de plaats staat weerverlet, wat bij dit project wel meetelt"), but there's no project-scoped
  bad-weather-day count sitting on a field anywhere — `IProjectService.GetBadWeatherDays` returns a
  whole weather station's full history, and turning that into "days for this project" is the same
  date-range/type-filtering logic Projecten/Weather owns, not a one-line read. Rather than fabricate a
  number or half-build that logic as a side effect of a KPI tile, kept the already-correct "Werkdagen"
  this controller action already computes.
- **Project-photo-as-thumbnail (12b option A) not carried into the topbar or inner-menu header.** 12a's
  own commentary treats this as settled ("optie A uit 12b"), but "consequent doorgevoerd" there
  explicitly means topbar *and* inner-menu header *and* project list *and* search results all showing
  the same crop — a shell-level, cross-page change (a new `_LayoutV2.cshtml` topbar-thumbnail slot, at
  minimum), not something to fold into one page's content pass. The Foto's & media card at the bottom
  still shows the real photos; the topbar/inner-menu still show the plain icon.

**Facturatie's new total is labeled "Getoond," not "Gefactureerd."** 12a's mockup sums the two
invoice rows it shows into a footer total (commentary §6, "twee losse lijnen zonder som dwongen je tot
hoofdrekenen"). `Model.RecentInvoices` is capped at 5 (`Take(5)` in the controller), so on a project
with more invoices that sum would understate the true total — labeling it "Gefactureerd" would claim a
completeness the number doesn't have. Kept the sum (still answers the commentary's actual complaint,
mental math), renamed the label so it only claims what it is.

**Unit price column uses `GrossTotal`, not `Balance`, for per-row/total amounts** (Facturatie card and
the row-level invoice amount) — `Balance` is what's still outstanding, `GrossTotal` is the invoiced
amount; 12a's own mockup numbers (two rows summing exactly to the shown total) only make sense read as
gross amounts, not remaining balances. The legacy card showed `Balance` per row; this is a deliberate,
small semantic correction, not a copy of the old field choice.

### Invoices/DetailV2 — sales-invoice detail (design-handoff punt 11 "Factuurdetail")
Punt 11's own mockup covers one shared layout for both directions (11a/11b desktop, 11c the
direction-signal explainer, 11d tablet, 11e phone) — but this app's `InvoicesController` is sales-
invoices only; purchase/incoming invoices are a wholly separate feature (`Projecten/
IncommingInvoice*`, a different controller, different data shape) that this page never touches. So
every reference point here is 11a/11d/11e's **verkoop** side specifically, on explicit instruction —
the aankoop halves of those three options were read for contrast only, nothing from them was built.

**A real, unglamorous first constraint: several of 11a's fields don't exist in this data model yet.**
`InvoiceDetailVM` (built by `InvoicesController.MapDetail`) does not carry a project name, a contract
link, or a client id — the underlying `InvoiceDetailBO` *does* have `ProjectId`/`SupplierContractId`,
but `MapDetail` never reads them, and nothing in this controller resolves an id to a display name
either way. Rather than fabricate a "PROJECT" field pointing nowhere, or spend this pass adding a new
lookup query, the Documentgegevens card simply omits it (and the "Open klantfiche" link 11a shows on
the Klant card) — same discipline as Leveranciers/DetailsV2's own "needs new data plumbing, not part
of what this page already shows" list. `OctopusJournalKey`/`OctopusDocumentSequenceNr` *are* mapped
through, so "Dagboek" is real, not omitted.

**"Betalingen 0" in the tabbar has no feature behind it at all.** `PaidAmount`/`Balance` (both single
scalar fields, no per-payment ledger) are the *entire* extent of payment tracking this app exposes —
confirmed by grepping the whole controller for "Payment"/"Betaling" and finding only payment-*term*
config and project payment-*stage* ids, nothing resembling a received-payments history. So unlike
Weerverlet's "Weerstations" tab (real count, no page yet), this tab has no data to even honestly
count — it's `.is-disabled` with no count badge at all, not a fabricated "0".

**Verzendgeschiedenis is real (`EmailLogs`/`LastEmailSentAt`), but doesn't get its own tab-panel this
pass — it's a card on the one real tab, exactly like 11a's own desktop layout already draws it.**
11a's tabbar lists "Verzendgeschiedenis 2" as a tab *and* separately renders a full Verzendgeschiedenis
card inside whatever the current tab's body is — reading that literally rather than as a contradiction:
the tabbar is wayfinding for tabs that don't exist yet (same `.is-disabled` treatment as Betalingen/
Documenten/Historiek), and the card is simply part of "Factuur" tab's content, not a second working
tab-panel. One real tab this pass, matching the Weerverlet precedent, while still surfacing real data
rather than hiding it because the tab itself isn't built.

**Two direction "badges" (GEBOEKT + OPENSTAAND) don't map onto one `InvoiceStatus` enum, so they're
derived from two different real signals instead of invented as parallel status dimensions.** The
primary status chip is `Model.StatusLabel` (`InvoiceStatus`'s own 10-value Dutch vocabulary — Concept/
Genummerd/Verzonden/Deels betaald/Betaald/Vervallen/Geannuleerd/Geboekt/Bezig met genereren), mapped
onto the 5 existing generic `.gl-v2-badge` tones (same `IndexV2.cshtml`-local `StatusTone` function
style as its sibling `StatusIcon`/`DocumentType`, duplicated per that page's own established
precedent, not shared). The separate "OPENSTAAND" chip is not a status value at all — it's shown
whenever `Balance ?? (TotalInclVat - PaidAmount)` is meaningfully greater than zero, which is exactly
what the mockup's tan chip communicates, just derived rather than declared. A third, always-static
"Verkoop" chip (solid Primary fill, own `.gl-v2-invoice-direction-badge` class — none of the 5 tint-
background generic tones read as a *direction* marker) covers 11's whole "richting altijd zichtbaar"
idea for a page that, in this app, never has any other direction to show.

**Two markup blocks for the hero card, not one reflowed by CSS.** 11e's phone layout promotes the
amount to the top, large, before the parties/due-date line that leads on desktop/tablet — a genuine
content reorder, not a restyle, so `.gl-v2-invoice-hero` (desktop/tablet) and `.gl-v2-invoice-hero-
mobile` (phone, amount-first) are two separate elements, CSS-toggled by breakpoint exactly like
`GlV2/_ProjectCardV2.cshtml`'s own desktop-frame/mobile-row split already does for the same reason.
Same reasoning extended to the factuurlijnen table: below 768px it's `display:none`, replaced by
server-rendered `.gl-v2-invoice-line-card` blocks (not a JS `renderMobileCards()` pass like
Leveranciers/Klanten `IndexV2`/`DetailsV2` use) — those two pages need JS because their tables are
DataTable-driven and can re-sort/re-page after load; this table is a small, static, already-fully-
rendered list, so building the mobile cards server-side alongside the desktop `<table>` needed zero
JavaScript.

**Tried, then reverted: a second ⋯ trigger in the mobile topbar slot.** 11e's own commentary is
explicit — "rechts staat het ⋯-menu naast altijd het hamburgermenu" — so a first pass put a second
`.js-gl-v2-menu-trigger` button (same shared `#invoice-detail-menu` panel, `gl-v2-shell.js`'s generic
`initContextMenus()` already supports one panel with several triggers) in `@@section
MobileTopbarAction`, styled with the class `.gl-v2-topbar-filter-btn` on the assumption that class was
a shared, generic "circular white-on-green mobile topbar icon" component like `.gl-v2-hamburger`. It
is not — `.gl-v2-topbar-filter-btn` does not exist anywhere in `gl-v2-shell.css`; every page that uses
it (Leveranciers/Klanten/Projecten `IndexV2`) defines its own copy, `display:none`-by-default-then-
shown-under-768px included, in that page's own CSS file (same "no forced reuse between genuinely
separate pages" discipline documented elsewhere in this file). `gl-v2-invoices-detail.css` never
defined it, so the class carried no rules at all here — the button rendered as a bare, unstyled,
**always-visible** element, showing up right next to the real desktop-only ⋯ button at every
viewport width instead of only appearing under 768px. Real report: "het ⋯ menu staat tweemaal in de
topbar." Fixed by removing the second trigger/section entirely rather than adding the missing
per-page CSS — one ⋯ trigger (`@@section PageActions`, hidden below 768px like every other page's
actions), matching the generic rule instead of carving out a page-specific exception for it. On
phone, `Bewerken`/`Verzenden` stay reachable via the fixed bottom action bar; UBL export and
Verwijderen do not currently have a phone-width entry point on this page.

**Fixed bottom action bar reuses `.gl-v2-form-actionbar` (built for EditV2 forms), extended one
breakpoint further than its original job.** That component already becomes `position:fixed` below
768px; 11d wants the same fixed bar at tablet width too (768–1199.98px), which the shared component
doesn't do on its own (EditV2 forms are fine leaving it in-flow at tablet width — a detail page with
its main actions otherwise stuck in a topbar the user has scrolled away from is not). The extra
breakpoint lives entirely in this page's own CSS (`.gl-v2-invoice-actionbar`), not in `gl-v2-shell.css`
— doesn't change the component's behavior for its original callers. Hidden entirely ≥1200px, where
the topbar actions are already reachable without scrolling.

**Not a literal rebuild of 11d's "2+1" tablet card rearrangement.** The three info cards (Onze
onderneming/Klant/Documentgegevens) go 3 → 2 → 1 columns via plain breakpoints rather than 11d's
specific "tegenpartij+wij side by side, documentgegevens full-width below" arrangement — a same-width
grid reads just as clearly at this card size and needed far less page-specific CSS than reproducing
the exact asymmetric layout. Similarly, 11d's tablet "meer ▾" tab-overflow control was not built —
the tabbar's existing horizontal-scroll behavior (`overflow-x: auto`, already generic) covers five
tabs at tablet width well enough without a new dropdown component.

#### Follow-up pass — row height, field columns, table alignment, full-height body
Real feedback after first review of the three-card row and the two tables.

**Cards now stretch to the row's height, and every field-grid inside them is capped at 2 columns.**
`.gl-v2-invoice-cards` used `align-items: start`, so each of the three cards sized to its own content
— Documentgegevens (6 fields) ended up visibly taller than Onze onderneming/Klant sitting right next
to it. Switched to `align-items: stretch` (grid's own default; `start` was overriding it) so all three
always match the tallest one. Separately, Onze onderneming/Klant originally used a single always-
stacked column (`display:flex;flex-direction:column`, "beid gelijk aan het smalle 1400px-mockup-
voorbeeld") — but at this card width (⅓ of the content row, not the mockup's own ~440px-in-isolation
card) that read as unnecessarily tall next to Documentgegevens' 2-column layout. Reworked both cards
to match: the company/client name moved out of the field grid into its own prominent line
(`.gl-v2-invoice-party-name`, 14px above the grid — this is also literally how 11a's own mockup draws
it, a bare 600-weight name line before the Adres/Btw/Rekening list, not a fourth labeled field), and
the remaining three fields are Adres (`Wide = true`, spans both columns — the one field long enough to
need it) + Btw + Rekening/e-mail, which fills a 2-column grid with zero empty cells. (Naam + Adres +
Btw + Rekening as four peer fields, one wide, would always leave one gap — three narrow fields split
across two columns can't come out even once one of them doubles up.) Documentgegevens keeps its
existing 2-column override, now shared by all three cards under one selector instead of a `:not(...)`
exclusion that only the removed single-column card needed.

**Table header cells weren't lining up with the values under them — a real, reproducible bug, not a
rendering quirk.** `thead th` had `padding: 0 0 8px` (no horizontal padding at all) while `tbody td`
got its inter-column gap from a `td + td { padding-left: 14px }` sibling rule — headers sat flush at
each column's left edge, values sat 14px inset from it, so "Ontvanger"/"Onderwerp"/"Groep" never
aligned with the text below them despite occupying the correct table column (standard table layout
sizes a column to its widest cell across every row, header included — the columns themselves were
never actually misaligned, only the text position *within* each cell was, since the padding differed
between the row that draws the label and the rows that draw the values). Fixed by giving `th` and `td`
identical padding (`padding: 0 14px 0 0`, last column gets `0`) instead of asymmetric sibling rules —
same box model for every cell in a column regardless of which row it's in.

**`ViewData["GlV2FullHeightBody"]` was never set on this page.** Without it, `.gl-v2-body` shrinks to
its content's height (`align-self: flex-start`, the *default* — meant for short table pages like
`Invoices/IndexV2`) rather than filling the viewport, which reads wrong on a page built with a
sticky-feeling tabbar-at-top-plus-fixed-actionbar-at-bottom shape: a short invoice left a visibly
short card next to the full-height rail, and the tablet/phone fixed action bar could float right
under a short tab body instead of pinning to the true bottom of the screen. Same flag every other
gl-v2 page with a bottom-pinned bar already sets (documented under Layout/`.gl-v2-body` above) —
simply missed when this page was first built.

**Deliberately not built, on top of the above:** the "Nummeren" (Issue draft → numbered) action —
`IndexV2.cshtml`'s row-menu invokes it through a specific form/processing-modal combination
(`.js-issue-invoice`, `#issueInvoiceConfirmModal`, `.js-invoice-processing-form`) not confirmed closely
enough this pass to replicate correctly; safer to omit than guess at the wrong wiring for a real,
working action.

#### Follow-up pass — tablet topbar collapses to ⋯, mobile reorders/trims content
Real feedback after seeing the page at tablet and phone widths.

**Tablet (768–1023.98px) now matches 11d's own topbar exactly: only the ⋯ trigger remains.** 11d's
commentary is explicit — "de rest zit in het ⋯-menu" — so `Pdf`/`Bewerken`/`Verzenden` (each now
carrying `.gl-v2-invoice-topbar-btn`) are hidden in this range, leaving only the `.js-gl-v2-menu-
trigger` icon button. Those three actions don't disappear — they move to the fixed bottom action bar,
which now spans the *same* 768–1023.98px tablet range as phone, not just phone. Re-derived the
"desktop" boundary to 1024px while here (was an arbitrary 1200px before) to match the app's own
existing tablet convention used elsewhere (e.g. the userbox's tablet breakpoint in `gl-v2-shell.css`)
rather than a number invented for this page alone.

**Bottom action bar: `Pdf` and `Bewerken` are icon-only now, matching 11e's own bottom bar exactly**
(two bare square icon buttons, then the one primary action gets the full remaining width) — added a
`Pdf` download button there too (`.gl-v2-icon-btn`, `ph-download-simple`), which the first pass of
this bar didn't have at all. 11d's own tablet bottom bar keeps `Bewerken`'s text label (only 11e drops
it) — not reproduced as a third variant; this page's shared `.gl-v2-invoice-actionbar` treats tablet
and phone identically (icon-only) rather than building a distinct tablet-only shape for one button
label, a deliberate simplification over literal 11d fidelity here.

**Phone: badges move below the topbar, onto their own row.** 11e draws the direction/status/
outstanding chips on a separate white bar under the green topbar, not squeezed in next to the title.
`@@section PageTitleBadges` still feeds the topbar version (desktop/tablet); a second, literal copy of
the same three chips renders as plain page markup (`.gl-v2-invoice-mobile-badges`) right before the
tabbar, shown only <768px while the topbar's own badge slot (`.gl-v2-topbar-badges`) is hidden at that
width. Duplicated markup rather than one reflowed element — same reasoning as the hero card's own
two-versions split, and here forced anyway since the topbar version lives inside `_LayoutV2.cshtml`'s
shared chrome, outside this page's own DOM subtree, so CSS alone can't relocate it across that
boundary.

**Phone: card order/visibility changed on request — Factuurlijnen moves up, Onze onderneming/Klant
become collapsible, Documentgegevens/Verzendgeschiedenis disappear entirely.** Implemented via CSS
alone, no markup duplication needed this time: `.gl-v2-invoice-cards` (the 3-card grid wrapping Onze
onderneming/Klant/Documentgegevens) gets `display: contents` at this width, which un-wraps it for
layout purposes — its three children then participate directly in `.gl-v2-invoice-detail-body`'s own
flex order alongside the hero, Factuurlijnen, and Verzendgeschiedenis cards, instead of staying
grouped as one grid block. Explicit `order` values then place them: hero-mobile (1) → Factuurlijnen
(2) → Klant (3) → Onze onderneming (4); Documentgegevens and Verzendgeschiedenis get `display: none`
outright rather than an order value, since they were asked to disappear, not just move.

**First real caller for `.gl-v2-section-card.is-collapsible`.** The CSS state already existed
project-wide (chevron, `[aria-expanded]` rotation, `.is-collapsible` cursor) but — per its own
comment in `gl-v2-shell.css` — "de klik-toggle is ongewired JS," and the shared hide-on-collapse rule
targets `.gl-v2-section-grid` (the 12-column variant) as the header's next sibling, not the
`.gl-v2-detail-grid` these two cards use. Added both pieces here, scoped to this page: a
`.gl-v2-invoice-collapsible-body` wrapper (covers the party-name line *and* the field grid as one
collapsing unit — the shared rule only ever expected one sibling) with its own hide rule, and a small
generic click/keyboard (Enter/Space) toggle in `gl-v2-invoices-detail.js` that just flips
`aria-expanded`. The hide rule itself is wrapped in the phone media query, so the same markup/JS is
inert at desktop/tablet width — cards always render fully open there regardless of the `aria-expanded`
value baked into the markup (`false` for Onze onderneming, `true` for Klant — the party being invoiced
matters more at a glance than your own company's own details, which you already know).

**Factuurlijnen on phone: no description subtitle, no line description, no per-line vat amount.** All
three removed on request, phone-only (`.gl-v2-invoice-lines-desc { display: none }`, and the mobile
line-card markup itself — separate from the desktop `<table>`, so this needed no CSS trick — simply
omits `line.Text`/`line.VatAmount`). `line.GroupName` becomes the card's own title in their place
("Factuurlijn" as a fallback label when a line carries no group), so a line still reads as *something*
identifiable, not just a bare number.

#### Follow-up pass — a load-order specificity trap, a broken fixed bar, and two more real reports
Real bugs, screenshot-confirmed, after the tablet/phone pass above shipped.

**Root cause of two separate-looking bugs: `_LayoutV2.cshtml` loads `@section PageStyle` *before*
`gl-v2-shell.css`.** Both `.gl-v2-invoice-topbar-btn { display: none }` (meant to hide Pdf/Bewerken/
Verzenden on tablet) and `.gl-v2-invoice-actionbar { display: none }` (meant to hide the bottom bar on
real desktop) silently did nothing — screenshots showed all three topbar buttons still visible at
tablet width, and the bottom bar still showing up somewhere it shouldn't. Both selectors are a single
class, same specificity (0,0,1,0) as the shell's own `.gl-v2-btn { display: … }` / `.gl-v2-form-
actionbar { display: flex }` — and per the CSS cascade, equal specificity is broken by *source order*,
not by "the page's own CSS should win." Since shell.css loads second, its rule always won regardless
of which one a reader would expect to take precedence from just reading the two files. Fixed by
raising both overrides to two-class selectors (`.gl-v2-btn.gl-v2-invoice-topbar-btn`, `.gl-v2-form-
actionbar.gl-v2-invoice-actionbar`) — reliably wins now regardless of load order, the standard fix for
this exact trap. Worth remembering for any future page-CSS override of a shared shell.css class:
a single-class selector is not guaranteed to win just because it's "more specific to this page."

**The tablet `position: fixed` attempt from the previous pass was simply wrong, not just under-tested
— reverted to the shared component's own in-flow default.** Real report: "op tablet staat de actiebalk
niet goed (half verborgen en te breed)." Root cause: `left: 0; right: 0` on a fixed element spans the
literal viewport edge to edge — correct at phone width, where `.gl-v2-rail` is `display: none` and
`.gl-v2-app` drops to `padding: 0`, so the body card is *already* edge-to-edge and a fixed bar matching
it needs no offset. At tablet width the rail is still visible (72px + `.gl-v2-app`'s own 8px padding +
8px gap either side), so the same `left: 0; right: 0` ran the bar underneath/behind the rail instead of
aligned with the card above it ("te breed"), while the card's own shadow/overflow partly overlapped it
("half verborgen"). Computing a rail-aware `left` offset in CSS was considered and rejected — it would
hardcode the rail's 72px width as a magic number here, breaking silently if that ever changes upstream.
Simplest robust fix: drop the tablet-only `position: fixed` override entirely and let `.gl-v2-invoice-
actionbar` fall back to `.gl-v2-form-actionbar`'s own unmodified default (in-flow, flush to the bottom
of the scrollable card via its existing negative-margin trick) — the same shape `Leveranciers/EditV2`
etc. already rely on safely. Trade-off, stated plainly: this is no longer a *pinned-while-scrolling*
bar at tablet width the way 11d's own mockup draws it, only genuinely fixed at phone width where the
rail's absence makes that safe. Reachable at the bottom of the (typically short) invoice card either
way, just not glued to the viewport while scrolling past a very long one.

**Tablet: Documentgegevens now spans the full row, Onze onderneming/Klant sit at 50% each — real
report, matches 11d's own arrangement.** The 2-column tablet grid (auto-placement, 3 cards) previously
left Documentgegevens as a half-width third card with an empty cell beside it. Given it its own
`grid-column: 1 / -1` at this breakpoint so it deliberately spans both tracks instead of being
auto-placed into just one.

**The "badges under the topbar" phone row, added a few messages earlier this same session, was
removed again on request — no replacement.** It read as redundant next to the mobile hero card's own
direction cues (green accent bar, "Wij factureren"/"Aan" on one line). `@section PageTitleBadges`
(topbar) stays hidden at phone width as before; nothing replaces it there now — kept as a documented
dead end rather than silently reverting the "hide on phone" half of that earlier change without a
record of why the second row it fed is gone.

### Klanten/EditProjectV2 — "klant bewerken vanuit een project", a bigger/older cousin of Klanten/EditV2
"Pas mijn klanten/editproject nu ook aan zoals klanten/edit" turned out to be a materially larger job
than every earlier form-page port: `EditProject` (reached from a project's client list, not the plain
Klanten-index) binds `EditClientModel` (`Models/Klanten/ClientModel.cs`), an older view model wrapping
`ClientAccountBO`/`ClientContactBO`/`ClientGiftBO`/`ClientPoaBO`/`UnitBO` (BOCore) directly — not the
`ClientFormViewModel` that `Klanten/Edit`/`CreateV2` already use. Three sub-collections exist here that
Klanten/EditV2 has no equivalent for at all: **Eenheden** (units + their sold land/construction
values), **Mede-eigenaars** (co-owners — a full second contact-like person with their own company/
invoice-address toggles), and **Toegiften**/**Aandachtspunten** (gifts/attention-points, each a
description + Activiteiten tags). Legacy `EditProject.cshtml` was one ~710-line Bootstrap-tabs/jQuery/
select2 view with 6 tabs; `EditProjectV2.cshtml` keeps the same 6 tabs 1:1 (Algemeen, Eenheden,
Contacten, Mede-eigenaars, Toegiften, Aandachtspunten) but rebuilds every one in gl-v2 terms, reusing
whatever field-level component already existed (`GlV2Email`/`GlV2Telefoon`/`GlV2Gsm`,
`GlV2SearchSelect`, the search-style Activiteiten multiselect) and adding exactly two new generic
pieces the pilot genuinely didn't have yet.

**Two new generic `EditorTemplates`** (`Views/Shared/EditorTemplates/`, both `Views/Shared/`-level, not
page-scoped):
- **`GlV2Date`** (`@model DateOnly?`) — the pilot's first real date field. Plain HTML5 `<input
  type="date">` inside the usual `.gl-v2-field-box`/`.gl-v2-field-input` shell, no datepicker JS
  dependency added. Value/binding always ISO (`yyyy-MM-dd`, the HTML5 standard shape for this input
  type) — .NET's `DateOnly` model binder accepts that regardless of the app's fixed `nl-BE` request
  culture (confirmed via `Program.cs`'s `RequestLocalizationOptions`, no custom `DateOnly` binder found
  anywhere), so no extra binder work was needed. Used three times here (`DateSalesAgreement`,
  `DateDeedOfSale`, `StartDateConstruction`).
- **`GlV2Currency`** (`@model decimal?`) — re-skin of the existing, working `Currency.cshtml` template,
  same "don't touch working JS" discipline as the BE-number formatter elsewhere: identical
  `Currencymask` CSS class and identical `"0.00"`-InvariantCulture value formatting, so
  `currency.js`'s own `CurrencyMask.init('.Currencymask')` keeps parsing/saving these fields exactly as
  before — only the markup shell changed from Bootstrap `.input-group`/`.form-control` to
  `.gl-v2-field-box`/`.gl-v2-field-input` + a `.gl-v2-field-suffix">€</span>`. `CurrencyMask.init()`
  itself is **not** self-invoking (confirmed by reading `currency.js`) — every calling page in the app
  already has to trigger it explicitly on load, so `gl-v2-klanten-editproject.js` does the same
  (`initCurrencyFields()`, plus loading `autonumeric@4.10.5` + `currency.js` in the page's own
  `@section PageScripts`, pinned to the same CDN version `_Layout.cshtml`/`_LayoutA.cshtml` already use
  — `_LayoutV2.cshtml` loads neither globally, only Bootstrap + Phosphor icons, so every gl-v2 page that
  needs a vendor script pulls it in itself).

**Mede-eigenaars — the richest row in the whole pilot, and the first with *per-row* independent
toggle state.** `_CoOwnerRowV2.cshtml` (`@model ClientContactBO`, `Html.BeginCollectionItem("Client.
CoOwners")`) has two show/hide switches: a **company toggle** (pure UI, unbound — no such field exists
on the model — seeded checked server-side from `!string.IsNullOrWhiteSpace(Model.CompanyName) ||
!string.IsNullOrWhiteSpace(Model.VATnumber)`, same as the legacy row) revealing CompanyName/VATnumber
**editable here**, unlike the primary owner's read-only pair; and a bound **invoice-address toggle**
(`Model.InvoiceAddress`) revealing a full second address block. Klanten/EditV2's equivalent switches
are singular — one `IsCompany`/one `UseInvoiceAddress` element id each, because there's only ever one
client on that page. Co-owner rows are N-many and independently addable/removable, so a fixed-id
approach doesn't work; `gl-v2-klanten-editproject.js` instead uses `data-role`-scoped delegated
listeners on the row-list container (`change` event, `e.target.closest(".gl-v2-card")` to find which
row fired), applied both at load and to freshly-fetched rows — the same shape `wireUblPair`/
`initUblDependency` already used elsewhere in the pilot for a single dependent pair, generalized here
to N independent rows with two toggles each.

**`ClientContactBO.InvoiceAddress` is `Boolean?`, not `Boolean`** (unlike `ClientAccountBO.
InvoiceAddress`, which the page's own top-level "afwijkend facturatieadres" switch binds to) — `Html.
CheckBoxFor` doesn't support a nullable-bool expression (`CS0266`/`CS1662` at build). Fixed by hand-
writing the same checkbox-plus-hidden-fallback markup `CheckBoxFor` itself generates
(`<input type="checkbox" value="true" checked="@(...)">` + a same-named `<input type="hidden"
value="false">`), rather than reaching for `.GetValueOrDefault()` in the lambda, which would have
broken `Html.NameFor`/`IdFor`'s member-expression-based name resolution.

**Each address block carries `data-gl-v2-address-block`**, wrapping a `data-role="country-select"` +
its `GlV2SearchSelect` postcode field, so the shared search-select JS can resolve *which* country to
search within per-block (`root.closest("[data-gl-v2-address-block]")`) instead of a hardcoded BE
assumption. This page has no BE/non-BE manual-entry branch at all — the legacy page never had one here
either, it's always the same searching-postcode-lookup UX regardless of country, unlike Leveranciers/
Klanten Edit's own address blocks which do branch. Four independent address blocks exist on this page
(client main + client invoice + co-owner main + co-owner invoice, the last two repeated per row), each
wired identically via this convention.

**Mede-eigenaars tab hides itself for `OwnerType == 1` (particulier)** — ported straight from the
legacy inline script's `toggleMedeEigenaarsTab()`. `.gl-v2-tabbar-tab` sets `display: flex` itself
(`gl-v2-shell.css`), which — same cascade-specificity/ordering as the UA default `[hidden]` rule — wins
over plain `hidden`, so `gl-v2-klanten-editproject.css` adds `.gl-v2-tabbar-tab[hidden] { display: none;
}` to make the attribute actually hide the tab button (the tab *panel* needed no equivalent fix — this
page's own `.gl-v2-tab-panel[hidden] { display: none; }` was already written correctly from the start).
If the currently-active tab is the one being hidden, JS falls back to Algemeen rather than leaving a
hidden tab marked active with no visible panel.

**Server-side stayed a pure view-selection + partial-view-selection ternary, same shape as every
earlier page.** `EditProject` GET/POST branch `EditProjectV2`/`EditProject` on `ViewData[
"UseGlV2Layout"]`; the POST method's 8 separate `return View(viewmodel);` calls (one per
validation-fail/rollback branch across Client/Unit/ConstructionValue/Gifts/Poas save-and-sync logic)
all needed the same treatment — introduced one `viewName` local right after the existing `Referrer`
read, then every bare `return View(viewmodel)` became `return View(viewName, viewmodel)`. The four
`BlankContactRow`/`BlankCoOwnerRow`/`BlankGiftRow`/`BlankPoaRow` add-row endpoints got the same
ternary on their own `ViewName`, pointing at the four new `Partials/_*RowV2.cshtml` files — a natural
extension of the established pattern the plan's own text didn't spell out row-by-row but was implicit
in "every add-row endpoint this page has." No diff-and-sync save logic, no `FillInAddSelectListsEdit`
call, no validation rule changed anywhere — purely the view layer.

**Not done**: no VAT-lookup modal (the legacy page never had one here either — company info is
read-only on the primary client, so there's nothing to look up), no browser-verified confirmation that
the native `<input type="date">` round-trips correctly through the `DateOnly` binder under `nl-BE` (the
same-format reasoning above is sound but untested end-to-end), and Eenheden intentionally has no add/
remove — units are sourced elsewhere in the app, matching the legacy page's own read-only-unit-list
behavior.

### Klanten/AddClientAccountV2 + EditProjectV2's Facturatie-tab — meerdere eigenaars, een verdeelsleutel, een Voornaam-veld overal (design-handoff 23, migratie 057)
Two combined requests: rebuild `Klanten/AddClientAccount` (project-scoped client creation, until now
fully legacy) and extend `EditProjectV2` per design-handoff **23** ("Klant toevoegen — aanvulling op
12c/12d" — multiple owners with a share-key, a Facturatiewijze choice, "WO ondertekenen door", a
client-portal-invite option, a reworked unit picker), plus a standing, general request: **every client
name is Voornaam + Naam as two fields, everywhere, including the account/eigenaar-1 record** — not the
one free-text "Naam" field the mockup itself shows for every owner ("familienaam eerst, zoals op de
akte"). That second request is explicit and overrides the mockup on this one point; every other part of
23 was followed as drawn.

**Migration 057 is small — almost every mockup field already had a column.** `ClientAccount.
OwnerPercentage` (owner 1's share) and `ClientContacts.CoOwnerPercentage` already existed;
`ClientContacts.Name`/`Forename` were already split. The actual gap was `ClientAccount.Forename`
(mirroring `ClientContacts.Forename`) plus five new preference/child-table columns:
`InvoicingMode` (tinyint, default 0 = Gemeenschappelijk), `BilledToType`/`BilledToClientContactId`
(nullable — "wie staat er op de factuur"), `DefaultSigningRule` (nullable, reuses `BOCore.SigningRule`
— **no new enum**, `All`/`Any` map 1:1 onto the mockup's "Alle eigenaars"/"Eén volstaat"), and
`PortalInviteRequested` (bit, default 0), plus a new small child table `ClientAccountInvoiceRecipient`
("Verzenden naar" — kept separate from `ClientContacts` so an extra recipient, e.g. an accountant, isn't
forced into being a contact/co-owner). Every column is nullable or defaults to exactly today's implied
behavior, so an existing account (only `Name`, no preferences) keeps working and displaying unchanged
without anyone having to fill in anything new — the standing "additive-only, old data keeps working"
house rule ([[db_migration_workflow]]).

**`ClientAccountBO.DisplayName` became the one canonical place for "achternaam eerst, plus voornaam"**
(`Name` (+ " " + `Firstname` when present) or `CompanyName`) — since nearly all ~29 views/PDFs already
call `client.DisplayName`, this one change fixes rendering almost everywhere for free. Six independent
*re-implementations* of "format a client name" were found and each got Forename added **without
harmonizing their own, different precedence rules** (a deliberate, minimal-blast-radius choice):
`ChangeOrderPdfBuilder.DisplayName(ClientAccount)` (entity-level, the active signing module's PDF),
`KlantenController`'s list/breadcrumb helper (keeps its own CompanyName-before-Name rule),
`PartyLookupService`'s invoice-party search, `InvoiceCommandService.ResolvePartySnapshotAsync`'s
snapshot-name builder (now Salutation+Name+Forename, matching the `ClientContacts` branch already next
to it), and the Octopus accounting sync (`KlantenController`/`InvoicesController` — used to send
`ClientAccount.Name` into Octopus's own `Firstname` field as a workaround; now sends the real `Forename`
when present, falling back to the exact old surrogate for un-migrated accounts).

**"WO ondertekenen door" is a stored *preference*, not a rule change.** `ChangeOrderSigningSource.
BuildAsync`'s `SuggestedRule` now reads `ClientAccount.DefaultSigningRule` when set (else the existing
hardcoded `All`) — one line, because the method already only *suggests* a rule that
`SigningAdminController`'s start screen lets the user override; `SigningRuleEvaluator`/the completion
logic is untouched. Symmetrically, Facturatiewijze/BilledToType and the invoice-recipient list are
**stored and shown in a live preview card only** — `InvoiceCommandService`'s actual invoice generation
is unchanged (still one manual, undifferentiated flow); the preview card client-side-recomputes "who
gets what" for an illustrative €10.000 schijf, nothing more. And the client-portal-invite switch is
shown, clearly labelled "nog niet actief — er bestaat nog geen klantenportaal" — nothing is sent. All
three limits were chosen up front (smallest-blast-radius option each time) rather than discovered mid-
build.

**`Klanten/AddClientAccountV2.cshtml` is one scrolling page of section-cards, deliberately *not* a
tabbar** — unlike `EditProjectV2`, which edits a bigger, already-existing dossier across 6+ tabs, this
page creates an account in one pass (mockup 23a itself has no tabs). Four cards: Klantenaccount
(Verkoopdatum, WO-signing 2-radio toggle, portal-invite switch), Eigenaars (eigenaar 1 = the account's
own fields including the new Voornaam, `_CoOwnerRowV2` reused for eigenaar 2+, a verdeelsleutel bar),
Facturatie (same fields/preview recipe as `EditProjectV2`'s new tab, written inline a second time —
see below), Eenheden (the existing `AvailableUnits`/`AddSelectedUnits` mechanism, given a `_UnitRowV2`
translation of the legacy `_UnitRow` grond-/constructiewaarde card). Controller side is the same
`ViewData["UseGlV2Layout"] ? "AddClientAccountV2" : "AddClientAccount"` ternary `EditProject` already
established; the legacy view/action logic is untouched.

**`_CoOwnerRowV2.cshtml` is reused by *two* different parent pages with two different collection
prefixes** (`EditProjectV2`'s existing `"Client.CoOwners"`, this page's new `"ClientAccount.CoOwners"`)
— it already read a dynamic `collectionName` from `ViewData["CoOwnerCollectionName"]` in principle
(`BlankCoOwnerRow`'s fetch-a-blank-row endpoint set it), but the partial's own `Html.
BeginCollectionItem(...)` call had the prefix **hardcoded** to `"Client.CoOwners"` regardless — a latent
bug that would have silently broken co-owner binding on this new page, caught during research rather
than in the field. Fixed additively: the partial now reads `ViewData["CoOwnerCollectionName"] ??
"Client.CoOwners"`, so `EditProjectV2`'s existing behavior is byte-for-byte unchanged and the new page
just has to set the ViewData key before its own `foreach`/`@Html.Partial` call (which the fetch endpoint
already did for dynamically-added rows).

**No shared Razor partial for the Facturatie fields** — `RenderPartialAsync` with a different model root
loses the parent form's field-name prefix (`Client.` vs `ClientAccount.`), and nothing in this codebase
generalizes a dynamically-prefixed *single nested object* partial the way `_CoOwnerRowV2`'s
`ViewData["CoOwnerCollectionName"]` does for a *collection*. The Facturatiewijze/"Op naam
van"/ontvangers/voorbeeldkaart markup is therefore written inline, once per page — accepted page-level
duplication, consistent with this pilot's existing rule that every gl-v2 list/form page owns its own
toolbar/chrome rather than sharing it.

**Scope-limited "Op naam van: één eigenaar."** On `AddClientAccountV2` specifically, no co-owner has a
real `Id` yet (everything is being created in the same POST) and the account itself doesn't exist yet
either, so the picker only ever offers "Alle eigenaars" or "Bedrijf" (shown only once "Dit is een
bedrijf" is checked) — the specific-owner option is omitted outright rather than shown-and-broken, with
help text explaining a specific owner becomes choosable after the first save. `EditProjectV2`'s
equivalent (an existing, already-persisted account) keeps the full picker, filtered to `CoOwners.Where(c
=> c.Id > 0)` so a co-owner added in the *same* edit isn't offered either, for the same reason.

**Verdeelsleutel is new, everywhere it appears.** `ClientAccount.OwnerPercentage` existed but was a
hidden field on `EditProjectV2`; it's now a real, visible, editable input on both pages (same `name`
attribute, so binding is unchanged). A shared bar (`.gl-v2-kep-shares`, "100 % KLOPT") sums owner 1's
percentage plus every visible `CoOwnerPercentage` input, live, on every `input` event anywhere in the
form — including inside freshly fetched co-owner rows, since the listener is delegated at `document`
level rather than bound per-row — with a "Gelijk verdelen" button that splits 100 evenly (remainder to
owner 1). Both `AddClientAccount` and `EditProject` POST actions gained the same server-side 100%
check (0.01 tolerance) as a hard `ModelState` error, so a client-side-only bypass can't slip through.

**Client (buiten het project) — Voornaam consistency, kleiner werk.** `Klanten/Create(V2)`/`Edit(V2)`
(`ClientFormViewModel`, unrelated to `ClientAccountBO`-bound stack above) got the same Voornaam field
next to Naam. The invoice-side quick-create flow (`QuickCreateClientDto`, reached from the
factuur-partijzoeker) used to glue Forename+Name together into the one `Name` column
(`string.Join(" ", [Forename, Name])`) — this was, in effect, the exact "gewoon naam" problem the user
flagged, on a second entry point; it now writes `Forename`/`Name` to their own columns like every other
path.

**Not done in this pass**: no browser/RenderHarness screenshot verification against mockups
23a/23c/23d (unlike the documenten-module work earlier in this session) — verified instead by a clean
`dotnet build` of `CPMCore`/`BOCore` and a full read-through of every reused convention (`_CoOwnerRowV2`,
`GlV2SearchSelect`, the `.gl-v2-kep-*` classes, `AddSelectedUnits`) against its existing call sites;
`ServiceCore.Tests` stayed at the pre-existing baseline (85 passed / 2 pre-existing, unrelated failures
/ 87 total, no new regressions). `InvoiceCommandService` splitting a real invoice per owner, "Eén
volstaat" actually completing a signing dossier on the first signature, and an actual klantenportaal
invite mail are all explicitly future work — see the three scope-limit paragraphs above.

#### Follow-up — hoe een klantenaccount écht in elkaar zit (personen, contactgegevens, facturatie), na een tweede logische doorlichting
A second pass, prompted by "de personen die je toevoegt en hun contactgegevens lijken niet helemaal
logisch in elkaar te zitten", found the model itself is sound but was **not consistently guarded**:

- **Three person roles, one table.** `ClientAccount` *is* eigenaar 1 (no separate account entity);
  `ClientContacts` holds both **mede-eigenaars** (`IsCoOwner=true`: aandeel, type, eigen adres) and
  **contactpersonen** (`IsCoOwner=false`: aanspreekpunt, primair-contact-vlag, geen aandeel). The
  new `AddClientAccountV2` had ported only Eigenaars; the legacy page's "Contactgegevens" section
  (regular contacts) was missing. Added as its own section-card, reusing `_ProjectContactRowV2` /
  `BlankContactRow` — which had the **same hardcoded-prefix bug** `_CoOwnerRowV2` had (`"Client.
  Contacts"` baked in although `BlankContactRow` already passed `ViewData["ContactCollectionName"]`);
  fixed the same additive way, default preserved for `EditProjectV2`.
- **The real risk was the *other* stack.** The global `Klanten/Edit` (`ClientFormViewModel`) loaded
  *all* `ClientContacts` — co-owners included — into a flat contacts list that knows nothing of
  aandeel/type/adres, and `UpdateContacts` deletes every row that doesn't come back. A user editing a
  client outside a project could silently delete a mede-eigenaar (and break the verdeelsleutel) or
  flip its primair-contact flag. Fix: that stack now filters `!c.IsCoOwner` on load *and* scopes its
  delete/update sweep to non-co-owner rows. **Rule from now on: mede-eigenaars are managed only via
  the project screens (EditProjectV2/AddClientAccountV2); the global Klanten/Edit and Details never
  see them.**
- **Eigenaar 1 had no telefoon/gsm** while every co-owner/contact does — migration **058** adds
  `ClientAccount.Phone`/`Cellphone` (NVARCHAR(50), nullable, additive). Surfaced on all four edit
  pages (both stacks) and in the client list's phone column (own number first, then primary contact —
  same precedence Email already used). Consequence for signing: `SmsOtpMethod` used to send eigenaar
  1's **signature OTP to a random contact's/co-owner's phone** (the account had none) — it now uses
  the account's own `Cellphone`, falling back to the old lookup only for accounts without a number.
- **"Verzenden naar" was stored but never used.** `InvoicesController.BuildInvoiceRecipients` now
  adds the account's `InvoiceRecipients` (e-mail, or the linked contact's invoice/normal e-mail) on
  top of the existing digital-invoice logic, deduplicated. Note the behaviour change: an account
  *without* "digitale factuur" but *with* explicit recipients now gets the invoice mailed — that is
  what the field says. Both Facturatie sections also offer "Snel toevoegen" one-click suggestions
  from the e-mails already typed on the page (eigenaar 1, mede-eigenaars, contacten) so nothing is
  retyped; suggestions carry `ClientContactId` when the person already has a real Id.
- **Naam + voornaam in invoicing.** `SelectClientName` and the `CLIENTNAME` template fallback used
  `Name` only; both now append `Forename` (achternaam eerst, same as `DisplayName` and the party
  snapshot). The signer list in `ChangeOrderSigningSource` listed co-owners voornaam-first next to an
  achternaam-first eigenaar 1 — harmonised.
- **Aanspreking vs. mede-eigenaar.** "Dhr. & Mevr." (Salutation ≥ 2) now disables Voornaam
  everywhere the pair exists (both stacks, co-owner and contact rows, dynamically added rows too), and
  the Eigenaars card explains when to use a shared aanspreking versus a separate mede-eigenaar.
- **FK consistency.** The EF model said `DeleteBehavior.SetNull` for the two 057 back-references
  while the DB (after the Msg 1785 fix) is `NO ACTION`; aligned to `NoAction`, and
  `ClientService.DeleteClientContact` now nulls `BilledToClientContactId`/recipient links before
  deleting a contact, as `Delete`/the translator already did.

Audited and found fine: signing signer proposal (eigenaar 1 + co-owners only, contacts excluded),
the invoice party snapshot (`ResolvePartySnapshotAsync`, aanspreking + naam + voornaam), raw SQL (only
invoice numbering, no ClientAccount columns), the gl-v2 project client list (`DisplayName`). Legacy
views (`Invoices/Detail.cshtml`, `Projecten/Invoicing.cshtml`, `Partials/Clients.cshtml`) still
print `Client.Name` alone — untouched by the never-modify-legacy rule.

#### Follow-up — AddClientAccountV2 visueel gelijkgetrokken met 23a/23b (kaart-body, eenhedenkiezer, eenheidskaart)
Screenshot feedback after the first build: the dashed "+ Mede-eigenaar/Contact toevoegen" buttons sat
in the section-card *header* (where `.gl-v2-select-newitem-btn` is `width:100%`, so they ran to the
card edge), and the co-owner rows, verdeelsleutel bar and help text lived directly in the card, outside
`.gl-v2-section-grid`'s 18px 20px padding — so they were misaligned with the columns and "Gelijk
verdelen" stuck out. Fix: everything after (or instead of) the grid now sits in `.gl-v2-kd-card-body`
(same 20px side padding; `.is-standalone` adds top padding when there is no grid above), with the
add button as a `.gl-v2-client-row-list-header` row inside it — the exact structure EditProjectV2's
tab panels already use.

**Eenhedenkiezer (23b)** is no longer a plain `<select>` of available units: it is the
GlV2SearchSelect trigger/panel shell with the *full* project list already in the page
(`AddClientAccountModel.UnitChoices`, built by `KlantenController.BuildUnitChoices` from `Units` +
type + owner + payment group) — "Beschikbaar" options are choosable, "Niet beschikbaar" ones
(verkocht / in optie) are `aria-disabled` and show the buyer/option holder as the reason, borrowing
`_ModalAttachUnitV2`'s grouped-option look (`.gl-v2-kd-upk-*`, page-scoped copy). A unit added to
this account disappears from the list (`data-in-account`) and returns when its card is deleted;
"Eenheid toevoegen" is disabled until something is chosen; typing filters client-side (no lookup call).

**Eenheidskaart (23a)** (`_UnitRowV2`): head with type · oppervlakte and a "Beschikbaar → Verkocht"
badge, editable Grondwaarde/Constructiewaarde(n) with their "gefactureerd door …" hints, read-only
Totaal (live), Grondaandeel ("x / 1.000", uit Eenheden), Betalingsgroep (name via
`ViewData["PaymentGroupNames"]`, set in `FillInAddSelectLists`/`AddSelectedUnits` — `UnitBO` only
carries the id), and "Standaardwaarden — prijzen voorgesteld uit Eenheden · Herstellen"
(`data-default-land`/`data-default-cvs` on the card, reset through AutoNumeric when CurrencyMask is
attached). Below the cards: "Totaal account excl. btw"; in the action bar: "N eigenaars · M eenheden ·
verdeelsleutel X %", kept live by `recalcShares`/the picker. Not verified in a browser in this pass —
build-verified plus a `node --check` on the page JS.

### Foutoverzicht (design-handoff punt 24) — gedeeld component, project-wijd
Elk gl-v2-formulier krijgt hetzelfde foutoverzicht bovenaan de kaarten, in plaats van dat elke pagina
(zoals `Klanten/AddClientAccountV2` tot nu deed) haar eigen samenvatting-markup/JS uitvindt. Drie
onderdelen, samen één contract:

- **`Views/Shared/GlV2/_ErrorSummaryV2.cshtml`** — server-rendering bij een redisplay. Somt
  `ViewContext.ModelState` op (elke fout, één regel), toont/verbergt zichzelf op basis van
  `ModelState.IsValid`. Aanroep: `@await Html.PartialAsync("GlV2/_ErrorSummaryV2")`, vlak vóór de
  eerste sectiekaart in de `<form>`. Optioneel `ViewData["GlV2ErrorLocations"]`
  (`Dictionary<string,string>`, ModelState-sleutel → locatietekst als "Algemeen · Identiteit") en
  `ViewData["GlV2ErrorTabs"]` (sleutel → tab-key, voor tabbar-pagina's) — een controller-actie zet die
  net vóór elke `return View(viewName, model)` na een mislukte validatie (zie `KlantenController.
  AddClientAccountErrorLocations()` als voorbeeld).
- **`wwwroot/js/gl-v2-error-summary.js`** (`window.GlV2ErrorSummary`, geladen project-wijd vanuit
  `_LayoutV2.cshtml` ná `gl-v2-shell.js` — zelfde "doet niets tenzij aangeroepen"-discipline als
  `GlV2Toast`/`GlV2Modal`) — client-side herrendering na een geblokkeerde submit (vóórdat er iets naar
  de server ging), sticky mini-balk (24b "weggescrold — plakt bovenaan": verschijnt zodra de kaart uit
  beeld scrolt terwijl er nog fouten zijn, met vorige/volgende), en de submit-/focusout-koppeling.
  Aanroep, één keer per pagina se eigen `<pagina>.js`:
  ```js
  var errorSummary = window.GlV2ErrorSummary.init({
      form: document.getElementById("<form-id>"),
      container: document.getElementById("gl-v2-error-summary"),   // door de partial gerenderd
      validators: [myCustomValidatorFn]                             // optioneel, zie hieronder
  });
  ```
- **Gedeelde CSS** in `gl-v2/notices.css` (`.gl-v2-error-summary*`, `.gl-v2-error-sticky*`) — niet
  per-pagina herhaald. Drie visuele toestanden: **N fouten** (rode kaart, lijst, `role="alert"`),
  **1 fout** (`.is-single`: kop zonder lijst, compacter — 24b "Eén fout"), **waarschuwingen** (`.is-
  warning`: goud, `role="status"`, blokkeert niets — een pagina die dit wil, bouwt zelf een tweede
  instantie met die klasse; de gedeelde JS regelt vandaag enkel de rode/blokkerende variant).

**Het veldcontract — wat een veld (bestaand of nieuw) moet dragen om mee te doen:**
1. **Eenvoudige verplicht-check (leeg/niet-leeg)** — `data-gl-v2-required="<boodschap>"` op de
   `.gl-v2-field`-wrapper (of een voorouder ervan; `resolveFieldTarget` zoekt de dichtstbijzijnde
   `.gl-v2-field`). Dit is het ENIGE dat `gl-v2-error-summary.js` uit zichzelf kent — élk bestaand
   `GlV2*`-editortemplate (Date, Currency, Email, Telefoon, Gsm, SearchSelect, NumberUnit, Select …)
   werkt hier al mee zonder aanpassing, want ze renderen allemaal binnen zo'n `.gl-v2-field` met een
   herkenbaar invoerelement (`input`/`select`/`textarea`) erin. **Een nieuw veldtype dat later bijkomt
   moet enkel diezelfde twee dingen hebben — een `.gl-v2-field`-omhulsel met een invoerelement erin —
   om automatisch mee te doen; er is niets aan dit bestand te wijzigen.**
2. **Locatie/tab (optioneel)** — `data-gl-v2-error-location="Sectie · Kaart"` (vrije tekst, getoond als
   badge) en, enkel op een tabbar-pagina, `data-gl-v2-error-tab="<tab-key>"` (toont "ANDERE TAB" en
   laat de klik eerst die tab activeren via de `onNavigate`-callback vóór het scrollen).
3. **Groepen/rijenlijsten die geen simpele leeg-check zijn** (minstens 1 rij nodig; elk bedrag in N
   dynamische rijen > 0; een verdeelsleutel die exact 100 % moet zijn) — horen NIET in
   `data-gl-v2-required` thuis. Geef ze mee als een eigen functie in `validators: [fn, fn, …]`; elke
   fn krijgt de gedeelde `errors`-array en pusht `{ message, field, location, tab, target }` (`target`
   = het element om naartoe te scrollen). Zie `gl-v2-klanten-addclient.js`'s `validateUnits` voor het
   patroon (minstens één eenheidskaart + elk prijsveld > 0, gehergebruikt via `errorSummary.
   setFieldError`/`errorSummary.fieldLabel` — die twee helpers zijn bewust op de instantie blootgelegd
   zodat een validator dezelfde rand-om-het-veld-opmaak kan zetten zonder dit zelf te herschrijven).
4. **Server-vangnet, altijd** — de controller-actie herhaalt dezelfde regels met `ModelState.
   AddModelError("<sleutel>", "<boodschap>")` (sleutel = modelbindings-pad wanneer die bestaat —
   `"ClientAccount.Name"` — anders een vrije sleutel als `"Units"`/`"CustomError"` voor iets dat niet
   op één veld valt) vóór een `return View(viewName, model)`. Dit is het enige pad dat écht telt: JS
   kan uitstaan of falen, de server valideert onafhankelijk en de partial toont exact dezelfde kaart.

> **VERPLICHT PER FORMULIER (regel, geen suggestie).** Elk gl-v2-scherm dat invoer verzamelt en opslaat
> (aanmaken, bewerken, modal met formulier, detailscherm met een Opslaan-knop) toont fouten ENKEL via dit
> foutoverzicht: `_ErrorSummaryV2` bovenaan de scroll-wrapper van de `<form>`, `GlV2ErrorSummary.init(...)` in
> het paginascript, `data-gl-v2-required` (+ de veldfout onder het veld) op elk verplicht veld, en het
> server-vangnet met `ModelState.AddModelError`. Geen eigen foutkaart, geen toast of `notice` als vervanging
> voor een formulierfout, geen `alert()`. Een toast is enkel nog voor bevestigingen en voor waarschuwingen
> die niets blokkeren. Een server-redirect na een geweigerde opslag verliest ModelState: bewaar de fout dan in
> `TempData` en zet ze in de GET-actie terug in `ModelState` (voorbeeld: `AddFormError` + het begin van
> `ProjectenController.ChangeOrderDetailV2`).
> **Bestaande (oude) formulieren** die nog een eigen foutweergave hebben, worden bij elke wijziging aan dat
> formulier meteen omgezet naar dit contract. Wie een formulier aanraakt en dit overslaat, laat het werk niet af.
> **Verplicht-sterretje**: altijd `<span class="gl-v2-field-req" aria-hidden="true">*</span>` in het label (gedeelde
> klasse in `gl-v2/forms.css`, kleur = `--gl-v2-danger`), nooit een inline `style` met een kleur. `_SelectList`,
> `_DateField` en `_Dropzone` doen dit al; oudere pagina's met een inline kleur of een eigen klasse (`gl-v2-inh-req`,
> `gl-v2-cq-req`) zet je om zodra je ze aanraakt.
> Welke velden wél en niet verplicht zijn, staat per scherm in de serverregels; "optioneel" zet je zichtbaar in
> de hulptekst onder het veld.

**Rollout — alle gl-v2-formulieren gebruiken dit nu.** `Klanten/AddClientAccountV2` (eerste, met de
eenheden-validator), `Klanten/CreateV2`, `EditV2`, `EditProjectV2` (met een verdeelsleutel-validator),
`Leveranciers/CreateV2`, `EditV2` en `Projecten/ToevoegenV2`, `EditV2` (met de contractschijven-
validator, die de bestaande `#slicesTotalError`-regel blijft schakelen). Per pagina: de partial als
eerste kind van de scroll-wrapper in de `<form>`, en de pagina-eigen submit-/validatielogica
vervangen door één `GlV2ErrorSummary.init({ form, container, validators })`. De losse
`validateField`/`refreshTabError`-helpers zijn in die scripts blijven staan waar een schakelaar ze
tussentijds nog nodig heeft (bedrijf/particulier, eigenaarstype) — dat is geen dubbele logica, de
submit-flow zelf loopt enkel nog via het gedeelde engine. Wat het engine daarvoor extra leerde,
allemaal generiek (geen pagina-specifieke kennis): de **tab van een veld** volgt uit het omhullende
`[data-tab-panel]`, de **locatietekst** uit tabnaam + omhullende sectiekaart-titel ("Algemeen ·
Identiteit", 24a), "ANDERE TAB" verschijnt enkel voor een fout op een niet-actief tabblad, de
**tab-stippen** (`[data-role="error-dot"]`, en `[data-role="error-count"]` als een tab er een heeft)
worden na elke validatie bijgezet, een klik op een fout **activeert de tab** via de bestaande
`.gl-v2-tabbar-tab`-klik (te overschrijven met `onNavigate`), en de leeg-check kent de drie
bestaande "waarde zit in een hidden input"-conventies (meervoudige kiezer `[data-role="hidden-inputs"]`,
Projecten-id-veld `[data-role="id-hidden"]`, elke andere hidden input). Een template met een eigen,
vast foutslot draagt dat als `[data-role="field-error"]` (GlV2/_DateField — was `date-error`) of
`[data-role="help"]` (Projecten-partials); het engine hergebruikt zo'n slot i.p.v. er een tweede
span naast te zetten (anders stond "Verkoopdatum is verplicht" twee keer). Een `.gl-v2-select-trigger`
in een fout veld krijgt zijn eigen `.is-error` mee — `.gl-v2-field.is-error` alleen kleurt dat
elementtype niet.

**Actiebalk-teller en de "één fout"-toestand (24a/24b/24c/24d).** Het engine rendert zelf een rode
link als eerste kind van de `.gl-v2-form-actionbar` van het formulier — "4 fouten — naar het
overzicht" (desktop), "4 fouten" (< 1024px, het achtervoegsel valt weg) — die naar de samenvatting
scrolt; hij verschijnt bij de eerste fout, ook bij een server-redisplay (`syncServerRendered` telt dan
de door de partial gerenderde rijen), en verdwijnt zodra er geen zijn. De oude server-markup "N fouten
in het formulier / Ga naar de eerste fout" is daarom uit de zeven formulieren gehaald. Bij precies één
fout (24b) is er geen teller en geen lijst: de fout zelf is de titel — "**Naam** is verplicht. Er is
nog niets opgeslagen." — met de veldnaam als link naar het veld (`.is-single`, zowel in de partial als
client-side).

**Server-teksten, project-wijd Nederlands.** De samenvatting toont `ModelState` letterlijk, dus de
teksten moeten aan de bron kloppen: `Program.cs` had de model-binding-teksten al in het Nederlands;
nieuw is `Helpers/DutchRequiredMessageProvider` (een `IValidationMetadataProvider`, geregistreerd via
`ModelMetadataDetailsProviders`) die élke `[Required]` zonder eigen tekst — ook de impliciete die MVC
op een niet-nullable string zet — "{veld} is verplicht." geeft i.p.v. "The X field is required.".
Wie een specifiekere tekst wil, zet die gewoon in `[Required(ErrorMessage = …)]` of in
`ModelState.AddModelError` in de actie; `AddClientAccount` doet dat laatste met veldnamen als sleutel
plus `ViewData["GlV2ErrorLocations"]` — de andere acties tonen voorlopig enkel de tekst (client-side
komt de locatie er wél bij, uit de sectiekaart).

**Gerelateerde gedeelde fixes uit dezelfde ronde.** (1) Zoekende selects (alle vijf
`positionPanel`-kopieën) én de datumkiezer (`gl-v2-shell.js`) klappen naar bóven open als er onder
de trigger geen plaats is (via `bottom` i.p.v. `top`, `position:fixed`), i.p.v. buiten beeld te vallen.
(2) Datumkiezer op gsm: `initGlV2DatePicker` zette ook op < 768px inline `top/left`, wat de
bottom-sheet-CSS (`top:auto; bottom:0`) overschreef en de kalender tot onderaan het scherm uitrekte —
nu geen inline positie op gsm, en een mobiele override op `.gl-v2-datepicker-panel` (breedte auto,
eigen padding) zodat ook de 252px-desktopregel niet wint. (3) `GlV2Currency` is een gedeeld template,
dus AutoNumeric + `currency.js` laden nu vanuit `_LayoutV2.cshtml` op elke gl-v2-pagina (met een
auto-init in `gl-v2-shell.js`; `CurrencyMask.init` is idempotent) — AddClientAccountV2 miste ze en
toonde "100000.00" i.p.v. "100.000,00". (4) AddClientAccountV2: "al in dit account" is een CSS-klasse
(`is-in-account`) geworden i.p.v. een data-attribuut met null-waarde — Razor rendert dat laatste als
`data-in-account=""`, wat de JS als "aanwezig" las en élke beschikbare eenheid verborg; en na een
serverfout worden de eenheidskaarten hersteld uit de gepóste `units` (`RestorePostedUnits`), met de
ingevulde prijzen erop.

### Projecten/IncommingInvoiceDetailV2 — purchase-invoice detail (design-handoff punt 11, the AANKOOP
half)
Same pixel reference (11a/11b/11d/11e) as `Invoices/DetailV2` — but for purchase/incoming invoices,
which live entirely under `ProjectenController` (`IncommingInvoiceDetail`), a different controller and
a much thinner data model than the sales side. Reused every component/decision from `Invoices/
DetailV2` (section-cards, `.gl-v2-detail-grid`/`GlV2DetailField`, tabbar-with-disabled-tabs, the
collapsible-card mechanism, the `.gl-v2-form-actionbar` reuse, the 1024px/768px breakpoint scheme) —
only re-tinted to the mockup's blue AANKOOP palette (`#2E5F7E`/`#D7E6EF`, reversed arrow) and, more
substantially, trimmed to what this data model actually has.

**The model is real, but far thinner than 11's own mockup assumes — checked directly against
`ProjectIncommingInvoiceModel`/`IncommingInvoiceBO` and the legacy `IncommingInvoiceDetail.cshtml`
before building anything, not inferred from the pixel reference:**
- **No "AAN ONS" counterparty.** `ProjectIncommingInvoiceModel` carries `Company` (the supplier) and
  nothing resembling "our own company" — unlike `InvoiceDetailVM.Issuer` on the sales side, which is
  real. The hero card shows only the supplier; no second party, no arrow-between-two-names.
- **No due date, no outstanding balance.** `IncommingInvoiceBO` has no expiration date, paid amount,
  or balance field — the amount shown is labeled "Factuurbedrag" (the actual invoice total), never
  "Nog te betalen," which would imply payment tracking this model doesn't do.
- **No status badges.** `IncomingInvoiceStatus` (Nieuw/Te keuren/Goedgekeurd/Afgekeurd/…) exists in
  `BOCore` with a ready `Label()`/`BadgeClass()`, and the DB column (`IncommingInvoices.StatusId`) is
  real — but `IncommingInvoiceBO` has no `StatusId` property and `IncommingInvoiceTranslator` never
  maps it. Confirmed disconnected, not just unused: wiring it up would mean extending the BO and the
  translator (`ServiceCore`), a real cross-project change, not a view-layer decision — deferred, same
  "don't invent a status the data doesn't carry" discipline as everywhere else in this file.
- **No approval workflow.** No "Goedkeuring" step/approver/stage concept exists anywhere in
  `ProjectenController` — confirmed via repo-wide search, zero hits for anything resembling it. The
  mockup's "Goedkeuren" primary action and "stap 2 van 2 · wacht op …" line have nothing to bind to.
- **No PDF/UBL export, no original-document viewer.** Unlike sales `Invoices` (real `Pdf`/`Ubl`
  actions), purchase invoices have neither. A DB table for the supplier's uploaded/scanned source file
  does exist (`IncomingInvoiceAttachments` — filename, content-type, bytes, …) but nothing in the C#
  layer reads or exposes it: no BO, no translator, no controller action. Same for an `IncomingInvoice
  Enrichment`/`IncomingInvoiceWarning` pair that reads like scaffolding for an AI/OCR ingestion
  pipeline (`Azure.AI.FormRecognizer` is referenced in the csproj) — fully-shaped tables, zero code
  references outside their own definitions. None of this is built on top of; a "view document" button
  would point at nothing today.

**Net effect on the page: "Bewerken" is the only real primary action.** No Verzenden/Goedkeuren
equivalent exists, so unlike the sales page (which has a genuine secondary-vs-primary choice between
Pdf/Bewerken and Verzenden), there's only one meaningful write action here. It gets the primary button
slot both in the topbar and the bottom action bar; the ⋯ menu holds only Verwijderen (or, if the viewer
can't delete, an inert "Geen andere acties" row rather than an empty-looking menu).

**Two cards, not three or four.** No "onze onderneming" card (nothing to show — see above), so the
info row is just Leverancier + Documentgegevens, equal width, no need for the sales page's 3→2-column
tablet reshuffling or its "Documentgegevens spans the full row" override. On phone, both stay visible
(collapsible, same mechanism as sales) rather than one disappearing outright — there was no third/
fourth card here to justify actually hiding one the way Documentgegevens/Verzendgeschiedenis do on the
sales page.

**Project link is real here — unlike the sales side.** `ProjectIncommingInvoiceModel.ProjectId`/
`ProjectName` are genuinely populated (confirmed in `IncommingInvoiceDetail`, `ProjectenController.cs`)
and already used for the page's own breadcrumb chain, so unlike `Invoices/DetailV2` (which had to omit
a "Project" field for lack of a name-resolution path), this page links straight to `Projecten/Detail`.
Also: this controller action already sets `ViewData["BreadcrumbNode"]` (a working `MvcBreadcrumbNode`
chain, not the dead `ViewBag.Breadcrumbs` system most other gl-v2 pages in this file don't bother
wiring) — nothing new needed there, it carries over to the V2 view unchanged.

**New gl-v2 delete-confirm modal built from scratch, no existing one to reuse.** Unlike sales
`Invoices` (already had `ModalDeleteV2`/`_ModalDeleteInvoiceV2.cshtml`), incoming invoices only had
the legacy magnific-popup pattern (`ModalDeleteIncommingInvoice` + `_ModalDeleteIncommingInvoice.
cshtml`). Added `ModalDeleteIncommingInvoiceV2` + `Modals/_ModalDeleteIncommingInvoiceV2.cshtml`
following the sales `ModalDeleteV2` pattern exactly (same fragment-into-`.modal-content`-shell recipe).
Deliberately **kept the delete button as a plain GET link**, not upgraded to POST+antiforgery: the
underlying `DeleteIncommingInvoice` action itself has no `[HttpPost]`/`[ValidateAntiForgeryToken]`
attribute and is a real, already-shipped GET-based mutation — inventing a new POST contract for one
button in this pass would be scope creep unrelated to the gl-v2 visual work, and wouldn't be enforced
server-side anyway.

**Specificity trap avoided from the start, not fixed after the fact.** The sales page's own follow-up
pass (above) explains the bug in detail: `_LayoutV2.cshtml` loads `@section PageStyle` before `gl-v2-
shell.css`, so a single-class page override of a shared class like `.gl-v2-btn`/`.gl-v2-form-actionbar`
silently loses regardless of source order. Every override here (`.gl-v2-btn.gl-v2-incominginvoice-
topbar-btn`, `.gl-v2-form-actionbar.gl-v2-incominginvoice-actionbar`) is a two-class selector from the
first draft. Same for the bottom action bar's tablet behavior: in-flow from the start (the shared
component's own proven default), never attempted as `position: fixed` at tablet width the way the
sales page's first pass wrongly did.

#### Follow-up — the real "actionbar not at the bottom" fix belongs in `.gl-v2-form-actionbar` itself
Real report, both invoice-detail pages: at tablet width the "in-flow" bar from the pass above still
wasn't sitting at the bottom of the card — a gap of blank card showed up *below* it instead. Root
cause, once traced through `.gl-v2-content`'s own flex-column CSS: `ViewData["GlV2FullHeightBody"]`
stretches `.gl-v2-content` to the card's full height (`.gl-v2-body.is-full-height .gl-v2-content {
flex: 1; min-height: 0 }`), but neither invoice page's own content wrapper (`.gl-v2-invoice-detail-
body` / `.gl-v2-incominginvoice-detail-body`) had `flex: 1` — so none of `.gl-v2-content`'s children
grew to absorb the stretched height, and in a flex column with no growing child, leftover space
collects *after* the last child by default (the actionbar), not before it. `Leveranciers/EditV2.cshtml`
never hit this because its own form wrapper (`.gl-v2-supplier-edit-form` + `.gl-v2-supplier-edit-
scroll`, `gl-v2-leveranciers-form.css`) already sets `flex: 1; min-height: 0` on the right element —
a real, established pattern, just one both new invoice pages forgot to repeat.

Fixed centrally instead of teaching two more pages the same wrapper incantation: `.gl-v2-form-
actionbar` itself now carries `margin-top: auto` (`gl-v2-shell.css`) — the standard flexbox way to pin
an item to the end of a column container by having it consume all leftover free space above itself,
regardless of how many siblings precede it or whether any of them bothered to grow. This makes the
project-wide guarantee explicit: **any** page using `.gl-v2-form-actionbar` inside a `.gl-v2-body.is-
full-height` card gets a bottom-pinned bar automatically, whether or not its own content wrapper
remembers `flex: 1`. Confirmed inert on already-correct pages like `Leveranciers/EditV2` — with a
sibling already consuming all the free space, `margin-top: auto` has nothing left to eat and computes
to `0`, no visual change there. Doesn't interact with the `<768px` `position: fixed` override either —
that block already resets `margin: 0` explicitly for its own reasons, unrelated to this.


#### Update 13/11/2026 — IncommingInvoiceDetailV2 herbouwd naar design-handoff 42n ("Inkomende factuur bekijken")
De hierboven beschreven hero + twee infokaarten zijn vervangen door het Detail-type van 42n. De blauwe AANKOOP-tint (chip, hero, paginaicoon) is weg: het ontwerp is groen. De "dunne datamodel"-lijst hierboven blijft gelden voor wat niet bestaat.
- **Opbouw**: kopregel (leverancier · contract · lot · factuurdatum · referentie · project), `_KpiStrip` (Factuurbedrag, Te betalen, Korting contant, Nog vastgehouden), twee kolommen (`.gl-v2-iid-layout`, zijkolom 320px, onder 1100px gestapeld), kaart "Van factuur tot betaling", "Wat nog openstaat", Factuurlijnen; zijkolom Contract, Leverancier, Historiek. Titelbadges: Betaald / Vervallen en "€ x nog vast".
- **Rekenvolgorde (zoals 42c/BorgService)**: factuurbedrag, btw (contractpercentage, 0 = verlegd), extra inhouding, borg, te betalen = bedrag + btw - inhouding - borg, korting contant (op het factuurbedrag, uit het contract of de eigen velden zonder contract). Borg: `BorgInhouden == true` = bewaard bedrag; NULL = oude factuur, rekent met het contractpercentage; false = geen. Eén afrekening in de view, geen tweede rekenmotor: de bedragen volgen de Add/Edit-kaart "Te betalen", maar het detail telt de btw wel mee.
- **Balk**: breedte per aandeel van het factuurbedrag (te betalen, borg, inhouding afgehandeld, inhouding open gearceerd), bedragen in de legende.
- **Statusschips** met icoon per aftrek (nog open / vastgehouden / nog X dagen / vervallen). Per `.gl-v2-iid-chip` is-warn/is-ok/is-muted.
- **Wat nog openstaat**: Extra inhouding (knop Afhandelen via `GlnInhouding`, enkel met schrijfrecht `ProjectsPostCalculation`, partial `_InhoudingAfhandelenV2`), Borg (knop Naar borgen, VO-datum uit `BorgService.GetOverzichtAsync`), Korting contant (enkel zolang niet betaald).
- **Data die ontbreekt en dus NIET getoond wordt**: betaaldatum, betaald bedrag en bank (geen betalingsmodule, enkel `StatusId = Betaald`; een betaalde factuur toont "Betaald" zonder bedrag en zegt niets over de korting), "ontvangen via Peppol", "goedgekeurd op", de EENHEID-kolom van de factuurlijnen, historiek van invoeren/goedkeuren. Historiek = enkel afhandelingen van de extra inhouding. De tabs Betalingen, Goedkeuring en Documenten blijven uitgeschakeld.
- **Controller**: `LaadAfrekeningV2` in `ProjectenController.IncomingInvoices.cs` vult `InhoudingDetail`, `KanInhoudingAfhandelen`, `VoDatum`, `DoDatum`, `ContractBedrag` en `ContractGefactureerd` op `ProjectIncommingInvoiceModel`, enkel bij gl-v2. Geen migratie.
- **Help**: `HelpContent/projecten/een-inkomende-factuur-lezen.md` (scherm `nacalculatie-factuur`). Beelden nog te maken.
### Klanten/DetailV2 — client detail inside a project (design-handoff punt 12c "Klantdetail binnen een project")
`KlantenController.Detail(int clientId, int projectId = 0)` is the page you land on from `Projecten/
DetailClients` → a client row. 12c is explicit that it's "zelfde shell, zelfde kaartstandaard als
12a" (Projecten/DetailV2) — same rail/inner-menu/topbar/tabbar shell, the `.gl-v2-pd-*` KPI-tile/
grid/row visual language, just for a client instead of a project. Built the same way as both invoice
pages: real data traced field-by-field against `ClientAccountBO`/`ClientContactBO`/`UnitBO`/
`ChangeOrderBO`/`InvoiceListItemBO` before writing a line of the view, deviations from the mockup
documented in-file rather than fabricated (`Views/Klanten/Core/DetailV2.cshtml`'s own top comment lists
all seven).

**Two backend gaps the user explicitly authorized filling in** (unlike every prior gl-v2 page this
session, where a missing capability meant "omit and document" — see the invoice-page write-ups
above):
- `IInvoiceQueryService` was never injected into `KlantenController` — `ProjectenController` already
  had it (`_invoiceQueryService`, used for `Projecten/DetailV2`'s Facturatie card). Added the same
  field/constructor parameter here, matching that naming convention exactly, so the GEFACTUREERD/
  OPENSTAAND KPI's can call `GetByProjectAsync(projectId)` and filter the result by `ClientId` — there
  is no per-client variant of that method, so the project-wide list is fetched once and filtered
  client-side, same shape as `Projecten/DetailV2`'s own `RecentInvoices`.
- `Detail` became `async Task<ActionResult>` (was sync `ActionResult`) to allow that `await`, mirroring
  `ProjectenController.Detail`'s exact signature shape.
- The existing `GetClientChangeOrders(4, clientId)` call (still there, untouched — the legacy
  `Detail.cshtml` depends on its 4-item cap) can't drive the WIJZIGINGSOPDRACHTEN KPI or a real table:
  it's hard-capped and has no "goedgekeurd vs. in aanvraag" breakdown beyond what 4 rows can show.
  Added a second, uncapped query in the same action — `GetProjectChangeOrders(projectId)` (the exact
  method `Projecten/DetailV2` already uses for the whole project) filtered client-side to
  `ClientAccountID == clientId` — onto a new `ClientModel.ClientChangeOrders` property, separate from
  the legacy-facing `ChangeOrders`. `ClientModel.ClientInvoices` (`List<InvoiceListItemBO>`) and
  `ClientModel.IsCoordinationProject` (same flag/reason as `DetailClientsModel`'s copy — the inner
  menu needs it) were added alongside it.

**Topbar/chrome reuses the shared shell exactly as `Projecten/DetailV2` does — no new chrome was
built.** 12c's client avatar-with-initials in the topbar was *not* ported: the shared `_LayoutV2.cshtml`
topbar has exactly one icon slot (`ViewData["PageIcon"]`, a square icon-box), no separate circular-
avatar slot next to it, and adding a second, page-specific chrome element to the shared topbar is
precisely the kind of shell-wide change `Projecten/DetailV2`'s own top comment already flagged as
out of scope for a single page ("Deliberately NOT ported... project-photo-as-thumbnail... cross-page,
shell-level change... left for its own pass"). `ph-user` in the existing icon slot instead — same
discipline, same reasoning, one page later. The breadcrumb subtitle line under the title ("Projecten
/ Villa Cauxyde / Klanten / Missiaen — Berten" in the mockup) needed no new code either —
`KlantenController.Detail` already built a full `MvcBreadcrumbNode` chain (Home → Projecten →
project → Klanten → this client) long before this pass; `_LayoutV2.cshtml`'s topbar already renders
`Component.InvokeAsync("Breadcrumbs", …)` under the `<h1>` for every gl-v2 page. 12c's third mockup
detail — "nog niet opgeleverd" moves into the ⋯-menu once there would be a third topbar chip — is
real, load-bearing UI logic (its own commentary: "vanaf drie chips duwt de rij de gebruikersnaam uit
de balk") and was kept: the ⋯-menu's first row is that status line, shown only when
`Client.DeliveryDate` is null, ahead of a real "Kalender afdrukken" action
(`Klanten/CalendarToPdf`, unchanged from the legacy page).

**`_ProjectInnerMenuV2`'s "Klanten" nav item** was already fixed for this page earlier in this pass
(`Views/Shared/GlV2/_ProjectInnerMenuV2.cshtml` — `IsHere("Projecten", "DetailClients") ||
IsHere("Klanten", "Detail")`), so it stays highlighted whether you're on the client list or one
client's fiche, instead of dimming out the moment you open a client.

**Row-list/stat-tile CSS was NOT shared with `gl-v2-projecten-detail.css`.** Even though the visual
language is identical (`.gl-v2-pd-stats`/`-grid`/`-col-*`/`-rows`/`-row`), that stylesheet's own top
comment scopes it "to this one page" — the same "each page gets its own copy of a shared *pattern*,
not a shared *file*" discipline already used for the two invoice-detail pages (their CSS files don't
share either, despite being near-identical in shape). `gl-v2-klanten-detail.css` mirrors the pattern
under a `.gl-v2-kd-` prefix instead of reusing `.gl-v2-pd-*` classes from a stylesheet this page
doesn't load. `gl-v2-project-inner-menu.css`/`.js` — genuinely shared, shell-level chrome for the
`ProjectMenu` section itself — are loaded as-is, same as `Projecten/DetailV2`.

**Confirmed-missing data, omitted rather than invented** (full reasoning is in the view's own top
comment): no client/unit photo (no photo field on `ClientAccountBO`/`UnitBO`); no "opvolging
{persoon}" in the meta line (that's `Project.SalesResponsibleUserID`, project-level data this action
doesn't load — already visible on `Projecten/DetailV2` itself, not worth a duplicate service call
here); no NOTARIS field (no notary field on `ClientAccountBO` — `AKTEDATUM`/`DateDeedOfSale`, genuinely
available and already shown by the legacy page, takes its place in the grid); no per-unit FYSIEKE
VOORTGANG (only computable project-wide via `IProjectVoortgangService`, not per unit — VOORZIENE
OPLEVERING/`Model.FinalConstructionDate`, the same calculation the legacy page already made, stays);
no "vervalt {datum}" under OPENSTAAND (`InvoiceListItemBO` carries `Balance`/`GrossTotal`/`StatusName`
but no due date — the count of open invoices is shown, no fabricated date); no HOOFDCONTACT chip on
Contactpersonen (`ClientContactBO` has `IsCoOwner`, which means something else, but no "primary
contact" flag — every contact renders the same way).

### Topbar status badges (`@section PageTitleBadges`) — moved below the topbar on tablet/gsm, shell-wide
First real tablet/phone refinement of a component that only lived on desktop until now (Projecten/
DetailV2's status + "N acties vereist" chips were the first caller). On request, made generic in
`gl-v2-shell.css` rather than page-specific: at ≤1023.98px `.gl-v2-topbar-badges` gets `flex-basis:
100%` + the highest `order` (forces it onto its own wrapped line, whatever page renders it) inside
`.gl-v2-topbar` itself — `@RenderSection` can only render a section once per view, so a genuine
sibling element outside the topbar would mean duplicating the badges markup, the same constraint the
inner-menu's Outer/Phone split works around by calling its partial twice instead. First version left
it there — technically a second line, but same background/border as the topbar above it, so it still
read as "inside the topbar" rather than its own strip. Fixed by giving the wrapped line its own
background (`#F7F9F5`) and a border on both edges, full-bleed via a negative margin that cancels the
topbar's own side padding (18px tablet / 14px phone, matched to each tier's real value) — now reads
as a distinct band under the topbar regardless of what's rendered above or below it. Scoped via
`.gl-v2-topbar:has(.gl-v2-topbar-badges)` so pages without badges are completely unaffected.

### Projecten/DetailClientsV2 — the project's client list (design-handoff punt 12d)
Reused the established shell wholesale — same `GlV2/_ProjectInnerMenuV2` (Outer/Phone modes via
`@section ProjectMenu`) and topbar conventions as Projecten/DetailV2 — and asked explicitly to follow
punt 12d for the body *except* search/filters, which follow Leveranciers/IndexV2's own established
pattern instead of 12d's literal mockup fields. `ProjectenController.DetailClients` had no
`UseGlV2Layout` toggle at all yet (unlike every sibling Project-detail-tab action) — added it, plus a
new `DetailClientsModel.IsCoordinationProject` flag (one extra `GetProjectByID` call) since the inner
menu needs it on every page it renders on, not just Projecten/DetailV2.

**Filters are Status/Eenheidstype, not 12d's Status/Eenheid — real, derivable data standing in for the
mockup's own choice of dimensions.** `DataTable ext.search` custom filters (copied from
`gl-v2-leveranciers.js`'s own recipe, same as that file's header comment says about its own filters
card being a copy rather than a shared component) read `data-statuses`/`data-types` off each `<tr>`,
computed per client row from `ClientAccountBO.DateDeedOfSale`/`UnitBO.IsOption` (verkocht/optie/akte)
and `UnitBO.Type.GroupId` (Wooneenheid/Commerciële ruimte/Parkeergelegenheid/Berging) — the same status
logic `Projecten/DetailV2`'s Eenheden table already uses, and the same four type groups the legacy
`Clients.cshtml` table already buckets its columns by.

**Scope trims, disclosed rather than silently dropped** (full reasoning in the view's own header
comment): no tabs (Met openstaand/Opgeleverd/Kandidaten) and no Verkoopprijs/Openstaand columns —
`DetailClientsModel`/`ClientAccountBO`/the `GetClientAccountsByProjectIdWithUnits` query carry no
per-client outstanding-balance or prospective-client ("kandidaat") concept anywhere, and the one price
field that does exist (`UnitBO.TotalValue`) isn't reliably loaded by this specific query's
`.Include()` chain — showing it risked a silently-wrong number, not just an incomplete one. Topbar
badge reads "N klanten" rather than 12d's "N van N eenheden" (no cheap total-project-unit-count on
this model, only units actually tied to a client). Export/Excel button dropped, kept "Klantenlijst"
(print) and "Klant toevoegen" — wiring the DataTables Buttons/JSZip extension for one icon felt beyond
"reuse Leveranciers/Index's search bar."

Row actions collapsed into the existing generic `.gl-v2-menu`/`.js-gl-v2-menu-trigger` component
(Detail +, permission-gated, Verwijderen) instead of Leveranciers/IndexV2's own older
`.gl-v2-row-menu-trigger` — same reasoning as Leveranciers/DetailsV2's own topbar ⋯-menu: the generic
one already exists and needs zero page-specific CSS/JS. Row click-to-navigate and the copy-email
button aren't reimplemented either — both are already shell-wide (`initClickableRows`/
`initTableEmailActions` in `gl-v2-shell.js`) off `data-detail-url`/`.js-gl-v2-copy-email`, so the page
only needed to set the right attributes, not write handlers. Delete reuses an already-existing gl-v2
confirmation modal (`KlantenController.PartialDeleteClientModalV2` → `Modals/_DeleteClientModalV2.cshtml`)
that was sitting unused by any gl-v2 page yet.

### Inner-menu item counts — generic, not a one-off for "Klanten"
Punt 12a/12d's own convention: an item shows a small count after its label (`Klanten … 2`), but only
when that item is also the *active* one — first built as a single `GlV2ProjectMenuVm.ClientsCount`
property wired straight to the "Klanten" item, then generalized on request so any page can put a count
on any item without touching this partial again. `ClientsCount` became `ItemCounts` — a
`Dictionary<string, int>` keyed by the item's exact Dutch label ("Klanten", "Punten", …) — and every
item-building line in `GlV2/_ProjectInnerMenuV2.cshtml` now resolves its own count via one
`CountFor(label)` lookup (returns `null` — no badge — for any label a page didn't set). Rendering was
already unconditional on `item.Active && item.Count.HasValue`, so generalizing the data side was the
whole change; the visible behavior for "Klanten" today is identical to the one-off version. Styled with
the mockup's own literal `#2F6038` (not an existing token — a muted green legible on the `#D6E5CC`
active tint) on both the desktop list item and the phone sheet item; tablet's icon-only rail has no
room for a label at all, so it's skipped there, same reasoning as the tooltip/label decisions already
documented for that tier.

#### Follow-up — Klanten/DetailV2's tabbar wasn't flush against the topbar, and its "Klanten" counter was missing
Real report: the tabbar on `Klanten/DetailV2` didn't sit flush against the topbar the way every other
gl-v2 tabbar does. Root cause is `.gl-v2-tabbar`'s own CSS trick (`gl-v2-shell.css`): it cancels
`.gl-v2-content`'s top/side padding with a negative margin, which only produces a flush edge against
the topbar when the tabbar is `.gl-v2-content`'s literal first child — the rule's own comment says so
explicitly ("Hoort als flex:none-sibling direct ná de topbar"). This page renders the `ProjectMenu`
section's **Phone**-mode widget (`_ProjectInnerMenuV2`, `GlV2ProjectMenuMode.Phone`) inline in the
page body, above the content, per that partial's own doc comment — and it was placed *before* the
tabbar, so it — not the tabbar — became the actual first child, and the negative margin ended up
closing the gap between the Phone widget and the tabbar instead of between the topbar and the tabbar.
Neither `Projecten/DetailV2` (no tabbar at all) nor the two invoice-detail pages (no `ProjectMenu`
section) had ever combined both, so this ordering conflict had no precedent to copy. Fixed by moving
the tabbar to be the true first element of the page body, with the Phone-mode widget rendered right
after it instead of before — the `.gl-v2-menu` (⋯) panel div can sit anywhere regardless, since it's
always `display: none` / `position: fixed` and never occupies flow.

Two more, requested in the same pass:
- **`Klanten/EditProjectV2` didn't render the project inner menu at all.** You reach it from inside a
  project (`Klanten/DetailV2` → Bewerken, or `Projecten/DetailClients` → een klant → Bewerken) and stay
  inside that project the whole time, so it gets the same `@section ProjectMenu` (Outer) + inline
  Phone-mode call as every other page in the project shell — and the exact same tabbar-ordering fix
  above applied on arrival, since it already had its own tabbar as the page's first element. Gained
  `ProjectName`/`ProjectClientCount`/`IsCoordinationProject` on `EditClientModel` — the same three
  fields `ClientModel` carries for `Klanten/DetailV2` — populated in `FillInAddSelectListsEdit`, the
  one helper already called on every redisplay path (the initial `GET` and every `POST` validation
  failure across all six tabs), so the inner menu stays correct even when a save fails and the form
  redisplays.
- **The "Klanten" nav item's counter (see "Inner-menu item counts" above) needed a real source on both
  pages.** `Klanten/DetailV2` and `Klanten/EditProjectV2` both keep "Klanten" active while you're
  looking at one client (the `IsHere` exception added earlier this pass), so per that convention it
  should show the same count `Projecten/DetailClientsV2` shows — the project's total client count —
  but neither page had ever set `ItemCounts`, so the counter silently disappeared the moment you
  opened one client. Added `ClientModel.ProjectClientCount`/`EditClientModel.ProjectClientCount`,
  populated via `IClientService.GetClientAccountsByProjectId(projectId).Values.Count` (the lighter,
  non-units-joined sibling of the method `DetailClientsV2` itself uses) in `KlantenController.Detail`
  and `FillInAddSelectListsEdit` respectively, so "Klanten" shows the exact same number everywhere in
  the project, whether you're looking at the list or one client inside it.

### Topbar title/breadcrumb rule-2 sweep — three more offenders found
Punt 13's own text flagged this as unaudited ("worth a project-wide sweep later rather than assuming
these were the only two offenders") — asked to look at it, found three more pages where the
breadcrumb's last node repeated the title:
- **`ProjectenController.Detail`** (Projecten/DetailV2, the project hub) — breadcrumb stopped at a
  `"Detail"` node carrying `model.Project.Name`, same text as the topbar title. Already fixed by the
  time this pass looked (found mid-turn with its own comment citing "een projectbrede sweep" — someone
  had already run one), stopping at `projectenIndex` ("Projecten") instead.
- **`ProjectenController.DetailClients`** (Projecten/DetailClientsV2, punt 12d) — not caught by that
  earlier sweep, since this action had no gl-v2 branch at all until earlier this session. Breadcrumb
  leaf was a `"Klanten"` node, same text as the title. Fixed: stops at `projectDetail` (the project
  name) instead, `projectKlanten` removed.
- **`KlantenController.Detail`** (Klanten/DetailV2, punt 12c) — breadcrumb leaf carried `clientName`
  (`model.Client?.DisplayName`), near-identical to the title (`"{Salutation} {DisplayName}"`, set in
  the view). Fixed: stops at the `"Klanten"` node instead of adding a `clientName` leaf on top of it.

Only `ViewData["BreadcrumbNode"]` was touched in all three — the legacy (non-`V2`) views for `Detail`
and `DetailClients` render their own hardcoded `ViewBag.Breadcrumbs` list directly in the `.cshtml`
(confirmed by reading `Projecten/DetailClients.cshtml`), completely independent of
`BreadcrumbNode`/`SmartBreadcrumbs` — so these fixes only affect the gl-v2 branch's breadcrumb
component, zero risk to the legacy pages' own breadcrumb UI. Not chased further: `EditProject`'s own
breadcrumb-building block (same controller, a `"Klant bewerken"` leaf under a `clientName` *middle*
segment) wasn't touched — a middle segment repeating a name is what rule 3's truncation already
handles, not rule 2's target, and confirming its own leaf text doesn't duplicate its title would mean
opening a page this pass didn't otherwise touch.

### Projecten/DetailClientsV2 — follow-up: unsold units shown, mobile cards
Two more requests against the punt 12d build. **Unsold Wooneenheid/Commerciële ruimte units, shown as
their own "Nog geen klant" row** — `GetClientAccountsByProjectIdWithUnits` can't supply these by
definition (it only returns accounts that already own a unit), so a second query was added
(`IUnitService.GetUnitsWithAttachedByProjectId`, the exact same service Projecten/DetailV2's own
Eenheden table already uses) — filtered to `Type.GroupId` 1/4 with no `ClientAccountId`, stored on a
new `DetailClientsModel.AvailableUnits`. Rendered as extra `<tr>`s after the real client rows: dashed/
muted `.gl-v2-avatar.is-empty` (a person icon, not initials) instead of a name, `—` for the columns
that don't apply, and a new "Beschikbaar" option in the Status filter/its `data-statuses` value — no
row menu (there's no client to view or delete).

**Mobile (<768px) table → cards**, matching Klanten/IndexV2's own `renderMobileCards()`/
`buildMobileCard()` recipe (`gl-v2-klanten.js`) — copied and adapted rather than shared, same
per-page-copy convention as the filters card. Cards are built from the *live* `<tr>` DOM on every
`table.on("draw", …)` (plus once on load and on resize), so they automatically reflect whatever the
current search/filter state shows — including the new "Nog geen klant" rows, and skipping the
`.gl-v2-menu`/detail-link entirely for those (nothing to view or delete, so the card just omits the
"···" trigger rather than showing one that opens an empty/broken menu). Card tap-to-navigate is a
small dedicated `click` listener on `.gl-v2-dc-card[data-detail-url]` — the shell's own
`initClickableRows()` only ever matches `tr[data-detail-url]`, not an arbitrary `<div>`, so this one
needed its own handler rather than being reusable as-is.

### Projecten/DetailContractsV2, DetailContractV2, EditContractV2 — leveranciers in een project (design-handoff punt 14, "in de stijl van 12")
Three pages, one pass, following the exact instruction: match punt 14's three sub-options and reuse
punt 12's established conventions. `ProjectenController` already had four actions here — `DetailContracts`
(the list), `DetailContract` (opened via a specific `contractid`) and `DetailSupplier` (opened via a
`companyid`, no contract pre-selected), plus `EditContract`. `DetailContract` and `DetailSupplier`
already shared one legacy view (`DetailSupplier`'s own `return View("DetailContract", model)`), so
their gl-v2 replacement follows suit: one `DetailContractV2.cshtml`, wired from both actions, not two
near-identical pages forking a controller that never actually forked. (A separate `AddContract`
action — company search + brand-new contract — exists too, but nothing in this request named it, and
14c's own mockup shows a locked, already-chosen LEVERANCIER field, matching `EditContract`'s real
callers exactly: every one of them already knows the `contractid`. Left untouched, out of scope.)

**Two small, real gaps fixed centrally before building, same discipline as every prior page this
session:**
- `DetailContract`/`DetailSupplier`/`EditContract` never set `ViewBag.CanWriteProjectSuppliers`/
  `CanDeleteProjectSuppliers` — only `DetailContracts` did. The legacy `DetailContract.cshtml` reads
  both flags for its Bewerken/Verwijderen buttons, so on that one page they were always `false`;
  those buttons never actually rendered. Added the same `IPermissionService` computation `DetailContracts`
  already does to all three actions — a real, working "Bewerken" button on `DetailContractV2` is only
  possible because of this fix.
- `_ProjectInnerMenuV2`'s "Leveranciers" nav item only matched `IsHere("Projecten", "DetailContracts")`
  — same class of bug already fixed for "Klanten" earlier this session (`IsHere(..., "Detail") ||
  IsHere(..., "EditProject")`). Extended the same way: `DetailContract`/`DetailSupplier`/`EditContract`
  now keep "Leveranciers" highlighted too. No `ItemCounts["Leveranciers"]` badge on these three pages
  though (unlike "Klanten"'s matching fix) — that count comes from `DetailContractsV2`'s own grouped
  `SupplierRows` build, which isn't cheap to re-derive on a single-supplier page just for one number;
  omitted rather than re-querying the whole project's contract list to show a badge.

**`DetailContractsV2` (14a)** reuses `Projecten/DetailClientsV2`'s own DataTables + `gl-v2-select`
filter recipe (copied under a `.gl-v2-pc-` prefix, same "each list page keeps its own copy" discipline
documented there) — search box, mobile-card fallback, per-row `.gl-v2-menu`, all the same shape. 14a's
own tabbar-styled status chips (Alle/Met contract/Niet getekend/Zonder contract) became a real
`$.fn.dataTable.ext.search` filter keyed on a `data-status` attribute per row, not just decoration.
Trims, disclosed in the view's own header comment: no inline expand/collapse for a multi-contract
company (DataTables' child-row API doesn't compose with this column layout; that one row — in the
real data, only "Fluvius System Operator" — shows "N contracten" as plain text, its totals still the
real sum across all its contracts, one click from the full per-contract breakdown on
`DetailContractV2`); no WAARBORG dropdown filter (the status chips already answer the primary
question); the row-level "+ Bijbestelling" quick action isn't wired (see `EditContractV2`'s own note
below on where that lives instead).

**`DetailContractV2` (14b)** extends 14b's single-contract layout to the real range of zero/one/many
contracts per company: zero renders a real empty state with a working "Contract toevoegen" action
(`AddContract`, unchanged), more than one repeats 14b's whole card stack (KPI row, Vraagt actie,
Voorwaarden, Veiligheid & attesten, Loten & bijbestellingen) once per contract under its own heading
— not a fabricated "pick one" selector 14b never designed. "Vraagt actie" is real, computed logic
(`!ContractSigned`, `!PidAttest`, missing `SiteManagerContactId`, `GuaranteeDocumentMissing`), same
as `Projecten/DetailV2`'s own attention card. Two actions in that card and 14b's own topbar
"Herinnering sturen" have **no backend action anywhere in this codebase** — no reminder-email
endpoint exists. Rather than invent one or silently drop the button, both became a real `mailto:` to
the company's own e-mail address (same choice already made for Klanten/DetailV2's contact actions),
shown only when that address is actually on file. Facturen/Leverancier/Portaaltoegang stay
`.is-disabled` tabs with real counts — the legacy page's Facturen tab already has real, working
content (an invoice table); a natural next tab, just not this pass, same "one tab built, the rest
counted-not-built" discipline as every other gl-v2 detail page this session.

**`EditContractV2` (14c)** is this batch's biggest, most deliberate trim, spelled out in full in the
view's own header comment: the **inputs themselves keep the shared, app-wide EditorTemplates**
(`Percentage.cshtml`/`Currency.cshtml`/`CurrencyWithActions.cshtml`, resolved via the `[UIHint(...)]`
attributes already on `ContractBO`/`ContractActivityBO`) and every element id/name the legacy page's
own inline script depends on (`#ddlCompany`, `#ddlSiteManager`, `#lstGuaranteeType`,
`#chkCashDiscount`, `#lstActivities`/`#ActivityRows`, `button.deleterow`, …) — copied onto this page
unchanged, the whole script block included near-verbatim, including the shared
`Partials/_ActivityRow`/`_BijbestellingModal`/`_SiteManagerNewModal` and their AJAX endpoints
(`AddSelectedActivities`, `GetCompanys`, `GetCompanyContacts`, …). Rewriting those shared templates to
gl-v2's own field-input look is an app-wide change well beyond one page (same "left for its own pass"
reasoning already used for every other cross-cutting trim this session), and forking the AJAX
endpoints to a parallel gl-v2-only contract-save path would risk silently diverging from the working
legacy one. What genuinely did change, matching 14c's own **first** listed complaint ("labels boven
het veld i.p.v. rechts ernaast, tot 30px ertussen"): every field sits in its own `.gl-v2-field` with
the label directly above it, inside `.gl-v2-section-card`s grouped exactly like 14c's four sections
(Algemeen/Voorwaarden/Verzending & status/Veiligheid & attesten) — a real fix to the reported problem,
even though the input *inside* each field keeps its existing bootstrap look. The three boolean
checkboxes (`ContractSigned`/`SiteNotification`/`VgmCharter`/`PidAttest`) get a pill-toggle look purely
via CSS (`appearance: none` + `::before`) directly over the existing `<input type="checkbox">` the
`CheckBoxFor` helpers already render — no JS component, no id changes, so `$('#chkCashDiscount').on
('change', …)`'s existing wiring still fires exactly as before. Unlike `DetailContractV2`/
`DetailContractsV2`, "+ Bijbestelling" per lot **is** wired here (`js-add-bijbestelling` → the shared
`_BijbestellingModal`) — this page's whole purpose is editing a contract's lots, so leaving that one
action out would defeat 14c's own stated purpose ("Loten en bijbestellingen in één sectie").

### Primair contactpersoon, optioneel e-mailadres, EditProject-menuactivering
Three related requests against Klanten Edit/Create/EditProject. **E-mailadres optioneel** — already
true at the application layer before this pass (`ClientAccountBO.Email`, `ClientFormViewModel.Email`,
`ContactInputViewModel.Email` and the shared `GlV2Email` editor template never had `[Required]`/
`data-val-required`); the only real gap was the DB column, so `_migrations/044_
KlantPrimairContactEnEmailOptioneel.sql` dynamically relaxes `ClientAccounts.Email` and
`ClientContacts.Email` to nullable (reads the live column type/length from `sys.columns` instead of
guessing a hardcoded `NVARCHAR` length, same idempotent `COL_LENGTH` guard convention as every other
migration file here).

**Primair contactpersoon** — a brand-new concept (`ClientContacts.IsPrimaryContact bit`, added by the
same migration), threaded through `ClientContactBO` → `DALCore.ClientContacts` →
`ClientContactTranslator`. Each client-contact-row partial gets a star toggle button
(`.js-gl-v2-primary-contact-toggle`, a hidden `.js-gl-v2-primary-contact-input` checkbox next to it) in
its card header, next to the title — `.gl-v2-icon-btn.is-primary` is a new generic variant in
gl-v2-shell.css alongside the existing `.is-danger`/`.is-menu-open` ones. A first pass used the gold
accent tokens, but the tint was too light to read against the white star icon — reused
`.gl-v2-btn-primary`'s own solid fill instead (`--gl-v2-primary` background, white icon, same hover/
active steps) so the active row is unambiguous. Exclusivity (only one contact may be primary) is enforced twice: client-side, a
delegated click handler on the contacts container unchecks every sibling row when one is set (in both
`gl-v2-klanten-form.js` and `gl-v2-klanten-editproject.js` — two separate form stacks, see below); and
server-side, defensively, since `Html.BeginCollectionItem`'s GUID-keyed indices make it easy for stale/
duplicate posted state to slip through — `ClientAccountTranslator.NormalizePrimaryContact` (Stack B,
`EditProject` → `ClientAccountBO`) and `KlantenController.NormalizePrimaryContact` (Stack A,
`AttachContacts`/`UpdateContacts` → `ContactInputViewModel`) both keep only the first `IsPrimaryContact
= true` contact and force the rest false right before saving.

Three parallel contact-row stacks all needed the same field: `_ClientContactRowV2.cshtml`
(`ContactInputViewModel`, Klanten Edit/CreateV2), `_ProjectContactRowV2.cshtml` (`ClientContactBO`,
EditProjectV2) — both gl-v2, both got the star toggle — and `_ContactRow.cshtml` (legacy, plain
`BOCore.ClientContactBO`, legacy `EditProject.cshtml`) which got a plain Bootstrap checkbox instead
(no `gl-v2-klanten-form.js` on legacy pages, so no client-side exclusivity there — server-side
normalize is the only safety net, called out in a comment on the checkbox itself). A fourth stack, the
legacy JS-templated contact rows in `_ClientFormFields.cshtml`'s `<template id="contact-template">`
(cloned by `buildContactRow()` in `_ClientFormScripts.cshtml`, used by legacy `Edit.cshtml`/
`Create.cshtml`), got a plain checkbox in the template plus a delegated `change` listener that
unchecks siblings — no server round-trip needed there since the existing `data-name-template`/
checkbox-type handling in `buildContactRow()` already binds/re-binds the field generically.

**E-mail-kolom volgt het primaire contact** — Klanten/Index and Projecten/DetailClientsV2 both show a
client's e-mail with a 3-tier fallback: the account's own `Email` first, else the primary contact's
`Email` (`OrderByDescending(cc => cc.IsPrimaryContact).ThenBy(cc => cc.Id)`), else the first contact by
`Id`, else blank. `KlantenController.Index`'s projection query does this server-side; `Projecten/
DetailClientsV2.cshtml` computes an `effectiveEmail` local per row and uses it everywhere `client.Email`
used to appear (search string, mailto, copy button, display span) — including in the mobile card
markup, which is fine unchanged since those cards are built from the already-rendered `<tr>` DOM, not
re-read from the model.

**EditProject's menu-activering** — `Klanten/EditProjectV2` already had the inner-menu item count wired
(`ItemCounts["Klanten"] = Model.ProjectClientCount`), but neither the rail's "Projecten" item nor the
inner-menu's "Klanten" item lit up as active on this specific action, since `EditProject` lives under
the `Klanten` controller, not `Projecten`. Fixed with one extra clause on each: `_RailPartialV2.cshtml`'s
"Projecten" rail item now also activates when `IsActive("Klanten")` and the current action is `Detail`
or `EditProject`; `_ProjectInnerMenuV2.cshtml`'s "Klanten" item's active-check already covered
`IsHere("Klanten", "Detail")` from an earlier pass, extended with `IsHere("Klanten", "EditProject")`.

#### Follow-up — a shell-wide underline bug, the same tabbar-flush fix a third time, and the punt-14 pages brought up to the rest of the batch's standard
Nine real reports across all three punt-14 pages, fixed together.

**One genuinely shell-wide bug**: `.gl-v2-icon-btn` never set `text-decoration: none` — every prior
caller happened to be a `<button>`, so the missing reset was invisible until `DetailContractV2`'s
"Contract toevoegen" icon action used an `<a>`. Fixed once in `gl-v2-shell.css`, same class every
other `.gl-v2-icon-btn` link already benefits from now.

**The tabbar-flush bug (see the Klanten/DetailV2 follow-up above) hit `DetailContractsV2` too** —
same root cause, same fix: the Phone-mode `_ProjectInnerMenuV2` widget was rendered before the
tabbar instead of after it, so `.gl-v2-tabbar`'s negative-margin trick closed the wrong gap.
`DetailContractV2` had already gotten this right the first time (no separate report needed there).

**`DetailContractsV2`'s two scope trims from the first pass, built for real on request:**
- **Inline expand/collapse for a multi-contract company** (14a's own "Fluvius System Operator, 3
  contracten" example) — originally skipped as "DataTables' child-row API doesn't compose with this
  column layout." It does, via `table.row(tr).child(html).show()`: each multi-contract row now
  carries its contracts as a `data-contracts` JSON payload (server-serialized, same fields as the
  detail columns), and the chevron toggles a DataTables *child* row — which, unlike a plain injected
  `<tr>`, is deliberately excluded from the table's own pagination/sort/search count, so "10 per
  page" still means 10 real suppliers regardless of how many are expanded.
- **Rows per page fixed at 25** — replaced with `adjustPageLength()`. First attempt *guessed* the
  numbers instead of measuring them (a fixed 52px row height, a fixed 140px "remaining chrome"
  allowance) and, on a real report from a taller screen, still left the pagination controls below the
  fold — the guessed constants simply didn't hold at every zoom level/font size/screen height. Fixed
  by measuring instead of guessing: the table renders once at a modest `pageLength: 10` (DataTables
  always renders its info/pagination footer regardless of how many rows that is), then
  `adjustPageLength()` reads the *real* rendered height of one `<tr>` and of the `.dt-layout-row`
  footer straight out of the DOM, divides the real remaining viewport space by that real row height,
  and calls `table.page.len(rows).draw()` — so the count is exact for whatever font/zoom/browser
  chrome is actually in play, not a constant tuned for one screen. Re-runs on resize (debounced,
  merged into the same handler that already rebuilds the mobile card list), clamped to [3, 25] so an
  extreme window size can't collapse to an unusably short page or balloon past a sane ceiling.

**`DetailContractV2`'s two real layout bugs, both from the same design mistake**: the page wrapped
every contract's whole card stack in its own `.gl-v2-pcd-contract-block` (`display:flex;gap:14px`) to
support repeating the layout once per contract. That's architecturally different from every other
gl-v2 detail page, which lets `.gl-v2-content` itself (a flex column with `gap:16px` between its
*direct* children, `gl-v2-shell.css`) provide the spacing — and it manifested as cards sitting flush
against each other and the meta line touching the KPI tiles. Fixed by removing the wrapper entirely:
the `@@foreach` over `Model.Contracts` now emits its elements as direct siblings of `.gl-v2-content`,
inheriting the same proven 16px rhythm every other gl-v2 detail page already relies on. Multiple
contracts are told apart by a border-top + margin on the (only-rendered-when->1) contract heading,
not by a wrapper div.

**`DetailContractV2`'s topbar actions, made properly responsive** (they were desktop-only before,
`.gl-v2-btn`/`.gl-v2-icon-btn` visible at every width with Verwijderen hidden inside the ⋯-menu even
on desktop): now three explicit states, same two-class-override discipline as every other responsive
gl-v2 topbar this session (`gl-v2-pcd-topbar-btn`/`gl-v2-pcd-menu-trigger`/`gl-v2-pcd-actionbar`,
`gl-v2-projecten-contract-detail.css`) — **desktop** (≥1024px): Bewerken/Toevoegen/Verwijderen as
their own topbar buttons, Verwijderen now a standalone danger icon button rather than hidden in a
menu; **tablet** (768–1023.98px): all three collapse behind the ⋯-trigger (hidden at every other
width); **gsm** (<768px): the ⋯-trigger and the individual topbar buttons both disappear, replaced by
a genuine bottom `.gl-v2-form-actionbar` with the same three actions as icon buttons — the same
shared, `margin-top:auto`-pinned component every gl-v2 form page already uses, here on a page that
isn't a form (an icon-only actionbar is a legitimate use of the same component).

**`EditContractV2`'s "Verantwoordelijke werfleider" modal** (`Partials/_SiteManagerNewModal.cshtml`)
was still the plain, unstyled legacy Bootstrap modal. Rebuilt as `_SiteManagerNewModalV2.cshtml`
following the established `.gl-v2-modal-form` (Type 2, design-handoff modals optie 4j) contract —
same structure as `Klanten/Modals/_VatLookupModalV2.cshtml` (`.modal-header`/`.gl-v2-modal-close`,
`.gl-v2-field`/`.gl-v2-field-full` fields in the 2-col body grid, `.gl-v2-btn-text`/`-primary`
footer). The JS is functionally unchanged — same element ids (`#nwmName`/`#nwmEmail`/`#nwmPhone`/
`#nwmErrors`/`#btnCreateSiteManager`), same `AddCompanyContactQuick` AJAX call — only the markup
around it moved.

**Two small `EditContractV2` field bugs**: Betaaltermijn's required-asterisk was a sibling `<span>`
placed *after* `@@Html.LabelFor(...)`'s closing tag — `.gl-v2-field-label` is `display:flex` (a block-
level flex container), so anything after the label, not inside it, wraps to its own line. Every other
required-star on this page (and the new site-manager modal) already puts the star *inside* the
label's content; this one field didn't. Fixed by writing that one label literally (`<label>… <span
class="gl-v2-ec-required-star">*</span></label>`) instead of `LabelFor`, which has no overload for
injecting markup into its generated text.

**`EditContractV2`'s Loten & bijbestellingen card, rebuilt to match 14c's actual layout.** The first
pass duplicated every lot — once as a bare price-input row (the legacy `_ActivityRow` partial,
untouched), once again as a separate "bijbestellingen" card below repeating the same lot list with
its own add/edit/delete affordances. 14c draws ONE list: a lot's row, its bijbestellingen indented
directly beneath it, then its own "+ Bijbestelling op X" row, then the next lot — with the "Lot
toevoegen" search control at the *bottom* of the whole list, not above it. Built `_ActivityRowV2.cshtml`
(a V2 sibling of `_ActivityRow.cshtml`, used by both the page's own `@@foreach` and by
`ProjectenController.AddSelectedActivities`'s AJAX response, same dual-use as the original) that
renders a lot's row AND its bijbestellingen AND its own add-row together — collapsing what used to be
two separate sections into the single flowing list 14c actually shows. Still doesn't touch the shared
`CurrencyWithActions` editor template (same "app-wide template, out of scope" reasoning as the rest of
this page) — the price+€+delete-button stays one `input-group` unit, just given its own 240px grid
column next to a new read-only-styled lot-name box, instead of the old label-left/input-right bootstrap
row. Contractprijs's total value also grew from 13px to 20px, primary-green — 14c's own "the biggest,
boldest number on the card," which it wasn't before.

**`DetailContractsV2` gets its own Opvolging column back (desktop only), 14a point 3** — "het vinkje
voor 'getekend' zit al in de contractchip, dus de kolom houdt twee iconen: helm = werfmelding, schild
= VGM-charter." Added as the last data column before the ⋯-actions one: `ph-hard-hat` (werfmelding,
already this app's own icon for "leverancier"/contractor concerns — see the rail/inner-menu) and
`ph-shield-check` (VGM-charter, same family as the insurance-warning icons on `Projecten/DetailV2`).
"In orde" = filled `--gl-v2-primary-tint` box with a primary-green icon (`.gl-v2-pc-follow-icon.is-ok`);
"ontbreekt" = white box with a dashed hairline border and a muted icon (`.is-missing`) — deliberately
not a second grey tint, matching 14a's own complaint about the previous version of this column. For a
multi-contract supplier row, "in orde" only shows once *every* contract has the flag — same all-or-
nothing rule `AllContractsSigned` already uses for the GETEKEND chip, no separate partial state defined
by the design. Each contract in `data-contracts` now also carries `siteNotification`/`vgmCharter`
(`ContractBO.SiteNotification`/`.VgmCharter`, already the fields `DetailContractV2`'s "Veiligheid &
attesten" checklist reads) so the expanded child-rows (`buildChildRows()`,
`gl-v2-projecten-contracts.js`) show the same two icons per individual contract, not just per supplier.
Name-as-tooltip on each icon (`title="Werfmelding — in orde"`) rather than a separate legend row — the
narrower ask here was the column itself, not the full footer legend 14a also describes.

### Punt 14d — reusable field types (`GlV2NumberUnit`, `GlV2ReadOnlyValue`, `GlV2ToggleSwitch`, `GlV2DateTime`)
Design-handoff punt 14d, "Veldtypes uit 14c — elke staat, in de stijl van 8f", is the same kind of
catalogue-of-field-states page 8f already established for the app's contact/numbered fields — this
time drawn directly from what `EditContractV2` (punt 14c) needed. On request, every 14d field type
that didn't already have a GlV2 template became one, applied to `EditContractV2` as the first real
caller of all four, and documented here the same way every other `Views/Shared/EditorTemplates/GlV2*`
component already is: **enkel expliciete aanroep, nooit via impliciete DataType/UIHint-resolutie** —
the older, non-`GlV2`-prefixed `Percentage.cshtml`/`Currency.cshtml`/`CurrencyWithActions.cshtml`
keep owning that implicit `[UIHint(...)]` dispatch for every page that hasn't been converted yet, so
converting one page's fields to the new templates never silently changes another page's rendering.

**`GlV2NumberUnit`** (`EditorTemplates/GlV2NumberUnit.cshtml`, model `decimal?`) — 14d's "1 · GETAL
MET EENHEID — %, DAGEN, €". One generic template for all three units rather than three near-
identical ones — 14d itself groups them as a single field type, and the only real difference between
"BTW %", "Betaaltermijn (dagen)" and a future "Bedrag (€)" field is the fixed unit block on the right
(never inside the placeholder, 14d's own rule) plus whether the value is masked as currency-style
decimal or left as a plain integer-ish count. New shared primitive in `gl-v2-shell.css`:
`.gl-v2-field-unit` — bleeds to the box's right edge via the same negative-margin trick
`.gl-v2-field-attach-btn` already uses for its attached button, so it reads as one solid unit
regardless of which unit template renders it. States: normal, focus (`:focus-within`, already
generic), error (`ViewData.ModelMetadata`/`ModelState` — same `is-error` class every other GlV2 field
uses), disabled (`:disabled` on the input — already generic, dims both the input *and* the unit
chip), empty (`:placeholder-shown` — dims the unit chip the same way `.gl-v2-field-prefix` already
dims for GSM/telefoon fields). Required ViewData: `Unit`. Optional: `Label`, `Placeholder` (default
`"0,00"`), `Id` (override — only when existing JS expects a fixed id), `Masked` (bool, default
`true` — adds `.Currencymask` for the existing `CurrencyMask` JS; `Betaaltermijn`/`Korting contant`'s
day-count sets this `false`, matching the legacy page's own unmasked plain-integer look, "8" not
"8,00"), `Max` (optional hint text under the field, e.g. `"Maximaal 100 %"` — informational only, the
real validation stays server-/`ModelState`-driven), `Required` (bool — forces the red `*` for fields
that are visually required without an actual `[Required]` attribute, e.g. `Betaaltermijn` — `ContractBO`
never marked it required, but 14c/14d both draw the asterisk), `Bare` (bool — skips the field's own
label/wrapper, rendering only `.gl-v2-field-box`, for a number that already lives inside *another*
compound field — see Korting contant below).

**`GlV2ReadOnlyValue`** (`DisplayTemplates/GlV2ReadOnlyValue.cshtml`, model `string`) — 14d's "2 ·
ALLEEN-LEZEN VERSUS UITGESCHAKELD" (the read-only half; the disabled half needed no new component —
it's just any other GlV2 field with `disabled` on its `<input>`, already fully styled by the generic
`:has(.gl-v2-field-input:disabled)` rules every field template shares). Two different *meanings*, two
different looks, 14d's own point: UITGESCHAKELD is a field that could be edited but currently isn't;
ALLEEN-LEZEN is a field whose value will never be typed into, ever (Leverancier on `EditContractV2`,
once a contract has a company — there is no flow that lets you change a contract's supplier after the
fact). Lives in `DisplayTemplates/`, not `EditorTemplates/` — like `GlV2DetailField.cshtml` next to
it, this one only shows a value, it never binds one back, so `Html.DisplayFor(...)` is the right call,
not `Html.EditorFor(...)`. New shared primitive: `.gl-v2-field-readonly` (icon + value, tinted
background, no border — visually distinct from both a normal `.gl-v2-field-box` and a disabled one).
Optional ViewData: `Label`, `Icon` (Phosphor class, e.g. `"ph-hard-hat"`).

**`GlV2ToggleSwitch`** (`EditorTemplates/GlV2ToggleSwitch.cshtml`, model `bool`) — 14d's "5 ·
SCHAKELAAR MET UITLEG": 40×22px, the *entire row* is clickable (a real `<label>` wrapping the
checkbox, not a checkbox plus a separately-click-handled `<span>`), for yes/no *facts* ("Werfmelding
ingediend") rather than actions that do something immediately (those stay a button). Manually
reconstructs what `Html.CheckBoxFor` already generates under the hood (checkbox + a same-name hidden
`value="false"` fallback) rather than calling it, purely so both elements can carry this template's
own classes — binding behaviour is identical: an unchecked box still posts `false`. New shared
primitives in `gl-v2-shell.css`: `.gl-v2-toggle-row` (the clickable label), `.gl-v2-toggle-switch`
(the pill itself — pure CSS over a native `<input type=checkbox>`, `appearance:none` + a `::before`
thumb, no JS component), `.gl-v2-toggle-text`/`-label`/`-hint`, `.gl-v2-toggle-grid` (14d's "IN EEN
GROEP — DRIE NAAST ELKAAR": three/four switches side by side instead of stacked — same rows, the
container just gains columns). UITGESCHAKELD (14d: "Contract getekend kan pas als het contract
verstuurd is") is the same component with `Disabled = true`. Optional ViewData: `Label`, `Hint` (the
explanation line under the label, e.g. `"ingediend"`/`"ondertekend"`), `Disabled`.

`EditContractV2`'s Korting-contant toggle is the one checkbox on the page that did **not** move to
`GlV2ToggleSwitch` — it isn't a "schakelaar met uitleg" row at all, it's one switch sitting mid-
sentence inside a compound field ("[toggle] 3,00 % binnen 8 dagen"), with no label/hint block of its
own. It keeps a plain `Html.CheckBoxFor` but now carries the `.gl-v2-toggle-switch` class directly, so
it *looks* identical to every other toggle on the page without inheriting the row/label markup that
wouldn't apply here.

**`GlV2DateTime`** (`EditorTemplates/GlV2DateTime.cshtml`, model `DateTime?`) — sibling of the
already-existing `GlV2Date.cshtml` (which binds `DateOnly?`, first built for `Klanten/EditProjectV2`).
Needed because a VB.NET `Date?` property — `ContractBO.ContractSentDate` among others — binds as
`System.DateTime?`, not `DateOnly?`; calling `GlV2Date` directly on it would throw at render time
(no implicit `DateTime?` → `DateOnly?` conversion). Same approach as `GlV2Date`, deliberately *not*
14d's own hand-drawn calendar-dropdown ("6 · DATUM": month nav, day grid, today/selected states,
"Vandaag"/"Wissen" footer) — a plain HTML5 `<input type="date">` inside the existing `.gl-v2-field-box`
shell, no new datepicker dependency. (Superseded: `GlV2Date` is since converted to the same picker — see "Datumveld — één veld doorheen het project".) `GlV2Date` made that call as the pilot's first real date field
and it stood unchallenged since; building a full custom calendar widget now, for one field on one
page, would be a UI component on the scale of the invoice/contract pages themselves, not a "field
type" documentation pass. Flagged here as the one deliberate 14d state that stayed at native-input
fidelity rather than matching the mockup pixel-for-pixel — a good candidate if a future page actually
needs the richer calendar (keyboard month nav, inline validation like "Juni heeft 30 dagen").

**`GlV2SearchSelect` was already built** (an earlier pass, `EditorTemplates/GlV2SearchSelect.cshtml`)
and structurally matches 14d's "3 · KEUZELIJST MET KNOP — WERFLEIDER" states (empty/chosen/open) far
better than the existing select2 dropdown does — but its own header comment says plainly that it
ships only the closed-state shell plus an empty search panel: "het openen/zoeken/groeperen zelf is
bewust ongewired JS... een pagina die dit ECHT wil laten werken hydrateert data-lookup-url zelf." No
page has been the first to actually wire it yet. `EditContractV2`'s Werfleider field was **not**
swapped to it this pass — becoming that first caller means building real search/select/keyboard-nav
JS plus an endpoint shaped for it, a materially bigger task than adding a field-type template, and
risked breaking a picker that already works (select2 + `GetCompanyContacts`) for a component that, as
shipped, does nothing yet. Left as a clearly-identified next step rather than a silent gap.

#### Follow-up — `EditContractV2` brought fully onto the documented field-type standards, plus two more real bugs
Four more real reports, all on `EditContractV2`.

**Duplicate suffix/unit component, discovered too late.** Building `GlV2NumberUnit` for the punt-14d
pass above missed that a currency-suffix primitive already existed and was already documented —
`.gl-v2-field-suffix` (`### Tekstvelden`, "Prefix/suffix slots") and its own real caller,
`GlV2Currency.cshtml` (`@model decimal?`, first used by `Klanten/EditProjectV2`'s Eenheden tab).
`GlV2NumberUnit` had invented a parallel `.gl-v2-field-unit` instead of reusing that. Fixed by
retiring `.gl-v2-field-unit` and pointing `GlV2NumberUnit`'s markup at the existing
`.gl-v2-field-suffix` — one suffix primitive for the whole app, `GlV2NumberUnit` stays the template
that adds the `%`/`dagen` cases `GlV2Currency` doesn't cover (and the `Bare`/`Max`/`Required`
options this page's compound "Korting contant" field needed), not a second copy of the same CSS.

**Two more field types genuinely missing, both now built the same way as the punt-14d batch:**
- **`GlV2Text`** (`EditorTemplates/GlV2Text.cshtml`, `@model string`) — the plain single-line text
  field `### Tekstvelden` (design-handoff optie 4i) had already specified in full, whose only real
  caller so far was a page-local toolbar search box (`Invoices/IndexV2`), never a bound form field.
  Every other `GlV2*` text template (`GlV2Email`/`GlV2Website`/`GlV2Telefoon`/…) is really this same
  `.gl-v2-field`/`.gl-v2-field-box`/`.gl-v2-field-input` skeleton plus one specific icon/prefix;
  `GlV2Text` is the version with neither, for an ordinary field like Contractnaam or Opmerking
  verzending — both of which were still raw `Html.TextBoxFor` + bootstrap `.form-control` on this
  page, the one place on the whole page the "labels above, gl-v2 field look" conversion had missed.
- **`GlV2Select`** (`EditorTemplates/GlV2Select.cshtml`, `@model Enum`) — the Basis variant of
  `### Select / Dropdown` (design-handoff optie 4h): a closed trigger + plain option-list panel, no
  search, for a short fixed list like an enum. That component was fully specified in `DESIGN.md`
  already but, unlike `GlV2SearchSelect`, had **never shipped any working JS at all** — every real
  caller so far was a *list filter* (Leveranciers/Klanten/DetailClients' Status/Type dropdowns), each
  one copy-pasting its own small page-local `initSelect()`. Waarborg (`ContractBO.GuaranteeType`) was
  still a plain `<select>` for exactly that reason — nothing generic existed yet to bind a *model
  field* to this component. Rather than write EditContractV2's own copy of `initSelect()`, the
  open/select/keyboard logic became `initGlV2Select()` in `gl-v2-shell.js` — shell-wide, auto-wiring
  every `.gl-v2-select[data-gl-v2-select]` on any gl-v2 page, same "behavior ships with the
  component" precedent as `initContextMenus()`/`initClickableRows()`. On selecting an option it
  dispatches a real `change` event on the underlying hidden input, so the page's own existing
  `$('#id').on('change', …)` handler (Waarborg %'s enable/disable, the bankwaarborg-document row's
  show/hide) needed no logic changes — only its selector, since the hidden input's id is the same
  auto-generated `Contract_GuaranteeType` `EditorFor` already produces, not the old `<select>`'s
  explicit `id="lstGuaranteeType"`. The existing per-page filter-dropdown copies are untouched — this
  doesn't retroactively replace them, it just means a *new* filter dropdown no longer has to write
  its own copy either.
- **"Lot toevoegen" stays select2**, deliberately not swapped to `GlV2Select`/`GlV2SearchSelect` —
  it's a genuine multi-select-with-search over a potentially long activity list (both `GlV2Select`
  variants are single-value; `GlV2SearchSelect`'s search/select JS is unwired, same reasoning as
  Werfleider above). Only the select2 *chrome* was reskinned — page-scoped CSS targeting select2's
  own rendered classes (`.select2-selection`, `.select2-dropdown`, `.select2-results__option`, …) to
  match `.gl-v2-field-box`/`.gl-v2-select-panel`'s look — not a component swap, so its working
  multi-select/search/keyboard behavior is completely unaffected.

**A real icon-centering bug** in the bijbestellingen list: `.gl-v2-ec-lot-order-row i` was meant to
style only the row's own leading arrow icon, but as a bare descendant selector it also matched the
`ph-pencil-simple`/`ph-trash` icons *inside* the edit/delete buttons further along the same row,
adding a stray `margin-right:6px` that pushed them off-center in their 38×38 button box. Fixed by
giving the arrow icon its own class (`.gl-v2-ec-lot-order-icon`) and scoping the rule to that instead
of every `i` in the row.

**Icon-button severity, corrected on two of the three delete affordances on this page.** Both the
bijbestelling delete and the lot (`ContractActivityBO`) delete were `.gl-v2-icon-btn.is-danger` (the
same red used for "this object itself is gone" actions, e.g. the whole-contract delete in
`DetailContractV2`'s topbar). Removing one bijbestelling or one lot doesn't delete the contract — a
real but non-destructive, reversible-by-re-adding action, which is exactly what `.is-warning`
(`### Buttons`, "onomkeerbaar maar niet destructief") already means elsewhere in gl-v2. Added the
missing `.gl-v2-icon-btn.is-warning` variant to `gl-v2-shell.css` (the `.gl-v2-btn-warning` text
button already existed; no icon-only sibling did) and moved both buttons onto it. The lot-delete
button itself is rendered by the shared `CurrencyWithActions.cshtml` template as a bootstrap
`.btn.btn-danger.deleterow` (deliberately unmodified, see this page's own top comment) — restyled via
page-scoped CSS (`.gl-v2-ec-lot-row-price .deleterow`) to the identical `.gl-v2-icon-btn.is-warning`
look instead, so `AddContract`/`AddClient` (the template's other two callers) render unaffected.

**Contractprijs total, corrected back down.** An earlier pass enlarged it to 20px on the reasoning
that it was "the boldest number on the card" — 14c's own mockup draws it at 14px (12px for the
"Contractprijs" label beside it), one line within the card, not a KPI tile of its own. Reverted to
match the reference exactly.

### Projecten/EditV2 + ToevoegenV2 — project bewerken en aanmaken (design-handoff punt 19)
Punt 19 tekent enkel het bewerkformulier ("de zijkant zegt WAAR je bent in het dossier, de tabbar zegt WELK
DEEL van dit ene record je bewerkt"). `ProjectenController.Edit`/`Toevoegen` (GET + beide POST-herweergaves)
vertakken via de gebruikelijke `UseGlV2Layout`-ternary naar `EditV2.cshtml`/`ToevoegenV2.cshtml`; model, POST,
validatie en redirects zijn ongewijzigd — dezelfde veldnamen als de legacy `Edit.cshtml`/`_ProjectForm*`.

**Schil.** Dossiermenu links (Outer-modus `_ProjectInnerMenuV2`, "Project" is nu ook actief op `Projecten/Edit`),
`.gl-v2-tabbar` met de zeven delen uit de legacy pagina (Algemeen, Status & foto, Planning, Partners,
Documenten, SEO & website, Coördinatie — foutstipjes uit `ModelState`-prefixen, `#hash` en de eerste tab met een
fout winnen), `.gl-v2-section-card` per blok, één `.gl-v2-form-actionbar`. Alle velden blijven in één `<form>`:
wisselen van tab toont/verbergt enkel panelen, dus één Opslaan bewaart alles. Dirty-badge + "wijzigingen niet
opslaan"-modal + `beforeunload` zoals Klanten/EditProjectV2. Titel "Project bewerken" / "Nieuw project"; de
kruimel stopt bij de projectnaam (Toevoegen: bij "Projecten") zodat hij de titel niet herhaalt.

**Gedeelde partials** (`Views/Projecten/Partials/`): `_ProjectFormV2Identity` (Naam*, Projectcode, Projectbeheerder,
op Toevoegen ook Verkoopverantwoordelijke), `_ProjectFormV2Location` (Land, Gemeente*, Straat, Nr),
`_ProjectFormV2Photo` (huidige foto + sleep-/kies-zone) — Toevoegen is exact deze drie kaarten, zonder tabs.
`_ProjectFormV2SearchSelect` (+ `ProjectSearchSelectVm`) is de zoekende keuzelijst voor de drie bestaande POST-
lookups (`GetPostcodesByCountry`, `GetWheaterstations`, `GetCompanys`) en bindt naast het id ook het verborgen
weergavenaam-veld (`Project.Developer.Display`, …) dat de POST leest. Enumlijsten gebruiken `GlV2/_SelectList`,
datums `GlV2Date`, schakelaars `GlV2ToggleSwitch`. De open/zoek-logica staat in `gl-v2-projecten-form.js`
(page-lokale kopie, zelfde afspraak als de andere formulierpagina's); `select2`/`ios7-switch`/de legacy
`theme.admin.extension.js` worden op deze pagina niet meer geladen. Een gewist zoekveld schrijft "0" (niet "")
in het id-veld, zoals de legacy select2 — anders faalt de binding op een niet-nullable int.

**Bewust anders dan het mockup** (ook in de view-kop): geen "laatst opgeslagen … door" (Project bewaart geen
wijzigingsmoment); geen "Bekijk op website ↗" (geen bekende publieke project-URL); geen "+ Document toevoegen
aan de lijst" (zeven vaste velden, geen open lijst — "Opladen ↗" opent de bestaande `DetailDocs`); geen "zo verschijnt ze in de topbar (48px)" bij de foto
(het dossiermenu toont een icoon, geen projectfoto). Op tablet/gsm (<1024px) staat "Tik om …" i.p.v. "Sleep …".
**Contractschijven zijn geordend**: de volgorde is betekenisvol (schijf 1 = eerste factuur) en wordt bewaard
als `SortOrder` = positie in de lijst (`ProjectService.SaveContractSlices`). Elke rij post daarom `ContractSlices[i].Id`
mee (anders werd bij elke opslag alles verwijderd en opnieuw aangemaakt, met verlies van factuurkoppeling en
voortgang) en de namen worden na elke verplaatsing/verwijdering hernummerd. Herschikken kan met het handvat
`.gl-v2-pf-handle` (muis, HTML5-drag, enkel vanaf het handvat zodat tekst selecteren blijft werken) of met de
pijltjes omhoog/omlaag (`.move-slice-up/-down`, de enige weg op tablet/gsm waar slepen niet werkt).
Contractschijven en uurtarieven posten `type="number"` (invariant `12.5`), net als de legacy pagina — een
tekstveld met komma zou door de nl-BE-modelbinder anders gelezen worden.

**Dirty-badge.** `markDirty()` doet pas iets nadat de initialisatie klaar is (`formReady`, één tick later): Quill
vuurt bij het vullen met de opgeslagen tekst zelf een `text-change` af (bron "user") en dat toonde de badge al bij
het openen. De startinhoud gaat nu "silent" binnen en de badge komt enkel bij een echt afwijkende inhoud.

**Tablet (768–1023,98px)** — `.gl-v2-project-form …`-regels: de schakelaars van Coördinatie in twee kolommen over
de volle breedte; Gepubliceerd naast Totale grondaandelen (elk 6 kolommen); dossiernummer werfmelding op 12;
Planning met beide opleveringsdatums naast elkaar en het weerstation eronder (`order`); documententabel met
smallere Verplicht/Aangeleverd zodat "Document" de ruimte krijgt.

**Regel voor page-CSS die de shell moet overschrijven.** `_LayoutV2.cshtml` laadt `@section PageStyle` (regel 65)
VÓÓR `gl-v2-shell.css` (regel 70): bij gelijke specificiteit wint dus de shell. Een page-regel die een shell-regel
moet overschrijven staat daarom onder een extra klasse (`.gl-v2-project-form …`, `.gl-v2 …`). Dit bleek een echte
bug op `Projecten/DetailPhotosV2` (de quick-actions-balk bleef op tablet zichtbaar) en is daar gecorrigeerd.

### Datumveld — één veld doorheen het project (`GlV2Date` / `GlV2DateTime` → `GlV2/_DateField`)
Elke datum in gl-v2 is hetzelfde veld: het van 14d "6 · DATUM" — een gewone tekstinvoer `dd/mm/jjjj` (vrij typen,
live-masker, validatie bij verlaten met meldingen als "Juni heeft 30 dagen") met een optionele kalender-dropdown
(`.gl-v2-datepicker-panel`: maandnavigatie, MA–ZO, vandaag/geselecteerd, "Vandaag"/"Wissen"). De gebonden waarde
staat in een verborgen `yyyy-MM-dd`-input (`data-role="date-value"`, zelfde schaduw-input-patroon als `GlV2Select`)
en vuurt een bubbelend `change` bij elke keuze, dus dirty-tracking en modelbinding werken zonder extra code.

- **Gebruik altijd** `@Html.EditorFor(m => m.X, "GlV2Date")` voor `DateOnly?` of `"GlV2DateTime"` voor `DateTime?`
  (VB `Date?`), optioneel `new { Label = "…" }`. Beide templates bouwen een `GlV2DateFieldVm` en renderen de ene
  partial `Views/Shared/GlV2/_DateField.cshtml`; het uiterlijk/gedrag staat dus op één plek, JS =
  `initGlV2DatePicker()` in `gl-v2-shell.js` (shell-breed, wired op `[data-gl-v2-datepicker]`).
- **Nooit** een eigen `<input type="date">` of losse datepicker in een gl-v2-pagina. Een extra hulpregel onder het veld
  is `.gl-v2-field-help` (bv. "leeg laten = berekend uit …").
- Historie: `GlV2Date` was eerst een native `<input type="date">` (Klanten/EditProjectV2); die versie is vervangen zodat
  Klanten, Projecten/EditV2 (werfmelding, aanvang, oplevering, definitief) en EditContractV2 exact dezelfde datumkiezer
  tonen. Een nieuwe pagina met een datum hoeft dus niets te ontwerpen — enkel de template aanroepen.

### Tijdveld, personen kiezen, tekstveld met suggesties, grote titel (nov. 2026, design-handoff `CRM Nieuwe afspraak`) — project-wijd
Eerste gebruik: het formulier Nieuwe afspraak van Mijn taken. Elk component heeft één partial, één JS-bestand en staat in `_LayoutV2`; schrijf geen eigen versie.

- **Tijdveld** — `Views/Shared/GlV2/_TimeField.cshtml` (+ `GlV2TimeFieldVm`: `Name`, `Id`, `Label`, `Value` "HH:mm", `StepMinutes` 15, `ListFrom` 07:00, `ListTo` 20:00), `wwwroot/js/gl-v2-time.js` (`window.GlV2Time`), `wwwroot/css/gl-v2/time.css`. Naast het datumveld: zelfde veldkader, het uur staat in de monospace. Je **tikt** het uur (9, 930, 9:30, 9u30, 09.30 → 09:30; bij Enter, Tab of weggaan) of kiest uit de lijst (`.gl-v2-select-panel`, position:fixed; bij het openen scrollt hij naar de gekozen tijd). ↑/↓ verschuift met één stap, Esc sluit en herstelt, een ongeldig uur geeft "Geef een uur in, zoals 09:30." en laat de vorige waarde staan. De gebonden waarde staat in een verborgen "HH:mm"-input (`data-role="time-value"`) die een bubbelend `change` vuurt. API: `GlV2Time.byId("id")` (de wrapper `id_picker`), `getMinutes(root)`, `setValue(root, "HH:mm"|minuten|null, silent?)`, `setItems(root, [{minutes, note, busy}])` (vervangt de lijst; `note` rechts, `busy` kleurt oker; `[]`/null = standaardlijst), `setNote(root, tekst)` (tekst in het vak zelf, bv. de duur). Gebruik het voor élk uur in gl-v2; geen `<input type="time">`.
- **Datumveld, uitbreiding** — `GlV2DateFieldVm.QuickDates` toont in de kalender de snelknoppen Vandaag / Morgen / Volgende ma (de voettekst houdt dan enkel Wissen); `DimPast` maakt dagen vóór vandaag grijs (ze blijven kiesbaar). `GlV2DatePicker.setValue("id", "yyyy-MM-dd")` zet of wist de datum vanuit pagina-JS (vuurt `change`). Beide staan standaard uit; bestaande velden veranderen niet.
- **Keuzelijst met zoekveld, uitbreiding** — een item met `group` (statische `OptionsJson` of serverlijst) krijgt een kopje (`.gl-v2-combo-group`) zodra de groep wisselt, enkel zonder zoekterm (een zoekresultaat is één platte lijst).
- **Personen kiezen** — `Views/Shared/GlV2/_PersonPicker.cshtml` (+ `GlV2PersonPickerVm`: `Name`, `Id`, `LookupUrl`, `ContextSelector`, `Placeholder`, `PlaceholderMore`, `EmptyText`), `wwwroot/js/gl-v2-people.js` (`window.GlV2People`), `wwwroot/css/gl-v2/pickers.css`. Gekozen mensen staan als chips met initialen **in** het invoervak; je zoekt of tikt in datzelfde vak. De lijst (POST `{term, context}` → `[{id (= e-mailadres), text, sub, group}]`, 250 ms debounce, ook zonder zoekterm) toont de kopjes van de server in die volgorde; Enter kiest de gemarkeerde rij of voegt een volledig getypt e-mailadres toe, Backspace in een leeg vak haalt de laatste chip weg, `,`/`;` bevestigt een adres, Esc sluit. `ContextSelector` verwijst naar een veld waarvan de waarde als `context` meegaat (bv. het gekozen project); na een wijziging daarvan `GlV2People.refresh(root)`. Verborgen input = e-mailadressen, komma-gescheiden; events `change` en `gl-v2:people-change {items}`. API: `get`, `set`, `clear`, `refresh`. Serverkant: `OutlookAfspraakService.ZoekDeelnemersAsync` (collega's altijd bovenaan).
- **Tekstveld met suggesties** — `Views/Shared/GlV2/_SuggestField.cshtml` (+ `GlV2SuggestVm`), `wwwroot/js/gl-v2-suggest.js` (`window.GlV2Suggest`), zelfde `pickers.css`. Je typt vrij, de lijst (POST `{term}` → `[{text, sub, tag}]`) stelt voor en een keuze vult het veld met "naam — adres"; er is geen "onbekend". `GlV2Suggest.setEnabled(root, false)` maakt er een gewoon tekstveld van. Gebruikt voor de plaats bij "Ander adres" (`MijnTaken/PlaatsZoek`).
- **Grote titel** — `<div class="gl-v2-field-box is-title"><input class="gl-v2-field-input" aria-label="Titel" …></div>` (forms-extra.css): geen kader, een onderlijn die bij focus groen wordt, 18px. Zonder label, de placeholder zegt wat er hoort; voor een scherm waar de titel de hoofdzaak is.
- **Pillgroottes** — `.gl-v2-pill.is-sm` (30px, snelkeuzes boven een veld) en `.is-xs` (26px, duur- en stapknoppen), naast de standaard 34px; actief = `.is-active`.

### Icons
Phosphor Regular (`ph ph-*`), not the mockup's hand-drawn custom SVG paths — the mockup's icon
path data isn't recoverable from the static export (live template bindings), and Phosphor is
already loaded app-wide and the documented forward direction for the current system too. Every
gl-v2 icon should be a real Phosphor Regular glyph confirmed to exist, same discipline the current
system's own Icons section documents for its Boxicons→Phosphor migration.

## Gegevens laden met skeleton (vaste aanpak, project-wijd)

Voorkeur van Niels (15/12/2026): liever meteen het raamwerk met skeletons zien en de gegevens zien binnenkomen dan wachten op de hele pagina. Dat geldt dus als standaard voor elke pagina met gegevens uit de database, niet pas boven een tijdsdrempel.

- **De pagina geeft meteen het raamwerk terug** (topbar, tabs, filterband, kaarten) met skeletons op de plek van de gegevens. Zware gegevens halen we niet in de pagina-actie op.
- **Een apart stuk laadt via `data-gl-v2-lazy`**: `<div data-gl-v2-lazy="@Url.Action(...)" aria-busy="true">` met een skeleton erin (`.gl-v2-skeleton-box`). `wwwroot/js/gl-v2-lazy.js` haalt de HTML op en vervangt het skeleton; daarna vuurt het event `gl-v2:lazy-loaded` op het element (voor scripts die iets moeten opstarten). Is het stuk een extra en mislukt het laden of is het antwoord leeg, dan verdwijnt het skeleton.
- **De server geeft enkel de HTML van dat stuk terug** (een partial), dezelfde Razor-markup als de rest van de pagina. Geen tweede weergave in JavaScript.
- **Het skeleton heeft dezelfde afmetingen als de inhoud**, zodat de pagina niet verspringt (zelfde regel als bij foto's).
- **Meten voor je kiest wat apart laadt**: DevTools → Netwerk → Timing toont `app` en `db` (Server-Timing); `RequestTiming.Mark("naam", ms)` zet er eigen onderdelen bij. Zet het stuk dat het meeste kost als eerste apart.
- Eerste voorbeeld: de planningskaart op `Projecten/Detail` (`PlanningKaartV2` + `_PlanningKaartV2.cshtml`).
- **Puntenlijst (`ProjectsIssues/Index`)**: het raamwerk (topbar, tabs, gsm-zoekband) komt meteen met skeleton-rijen; `IndexInhoudV2` levert de rest (`Partials/_PuntenInhoudV2.cshtml`: KPI's, filters, tabel, selectiebalk, modals). Met `data-gl-v2-lazy-required` komt er bij een fout een melding met "Probeer opnieuw" i.p.v. dat het skeleton verdwijnt. De scripts die de rijen en filters lezen staan in een `<template id="pt-late-scripts">` en starten pas na het event `gl-v2:lazy-loaded` (volgorde blijft behouden); de tab- en doorstuurtellers komen uit `#pt-lazy-meta`.
- **Nog te doen:** andere zware lijsten naar hetzelfde patroon (op basis van Server-Timing).

## Foto's en documenten — laden en uploaden (vaste aanpak, project-wijd)

Eén aanpak voor het hele project, zodat het niet per pagina anders traag of anders kapot gaat. Bestaande code is nog niet overal zo (zie "Nog te doen").

### Laden van foto's

1. **Skeleton tijdens het laden: vanzelf.** `js/gl-v2-img-skeleton.js` (geladen in `_LayoutV2`) geeft elke `<img>` binnen `.gl-v2` die nog niet geladen is `.is-img-loading` (rustige shimmer, `css/gl-v2/skeleton.css`), daarna `.is-img-in` (fade van .25s). Ook voor afbeeldingen die later in de pagina komen (kaartlijsten, panelen, galerijen) en bij een gewijzigde `src`. Doe er niets per pagina voor; bouw **geen** eigen laadkleur of spinner voor foto's.
2. **Elke foto staat in een vast kader.** Gebruik `<span class="gl-v2-photo is-4x3"><img src="…" alt="…" loading="lazy"></span>` (`css/gl-v2/skeleton.css`): het kader heeft altijd een vaste verhouding (`is-square` 1:1, standaard 4:3, `is-3x2`, `is-wide` 16:9, `is-portrait` 3:4), de foto vult het met `object-fit: cover` en de skeleton-kleur staat al op het kader. Zo verspringt de pagina niet en heeft het skeleton altijd een maat, ook als de afbeelding nog niet bestaat. Een miniatuur met vaste pixelmaat (bv. 52 px) zet zijn maat op het kader. Een losse `<img>` zonder kader is een uitzondering; die krijgt hooguit het noodminimum `.is-img-min` (96 px).
3. **`loading="lazy"` en `decoding="async"`** op elke foto die niet in het eerste scherm staat (lijsten, galerijen, kaarten). Alleen de foto's bovenaan zonder `lazy`.
4. **Vraag de kleinste maat die past.** De fotopijplijn maakt bij upload WebP-varianten op `pictures/w320`, `w640`, `w960`, `w1280`, `w1920` en `w2560` (hoogte volgt, nooit vergroot). Een miniatuur vraagt `w320` of `w640`, een detailfoto `w960`/`w1280`, enkel de volledig scherm-weergave `w1920`+; gebruik `srcset` met `sizes` waar de breedte varieert. **Foto's van vóór 15/10/2026 hebben deze mappen niet**: val terug op de oorspronkelijke URL (`pictures/<naam>`).
5. **Foto's zijn publiek** (`IAssetStorageClient.GetSignedUrl("pictures", …)` geeft direct `<Storage>/pictures/<naam>`, zonder aanroep). Een foto-URL mag dus rechtstreeks in de HTML staan en blijft stabiel, zodat de browser hem bewaart.

### Laden van documenten en plannen

1. **Geen Storage-aanroep per rij waar het kan vermeden worden.** `GetSignedAssetUrlByFileName` / `IAssetStorageClient.GetSignedUrl` voor map `docs` en `plans` doet **per bestand een netwerkaanroep naar Storage** (synchroon, `.GetAwaiter().GetResult()`). Een lijst van 40 documenten wacht dan 40 keer op Storage voor de pagina verschijnt. In een lijst zet je dus **geen** getekende URL per rij: geef een link naar een eigen actie die het bestand levert (zoals `ProjectsIssues/PlanContent`), of teken pas op het moment van klikken/openen.
2. **Bestanden die de app zelf doorgeeft (proxy)** volgen het patroon van `PlanContent`: één gedeelde `HttpClient` (geen `new HttpClient()` per aanvraag), het bestand in `IMemoryCache` (max. 60 MB per bestand, 10 min sliding), `Cache-Control: private, max-age=3600` met een `ETag` op de bestandsnaam en `enableRangeProcessing: true`. Dat mag omdat een nieuwe versie altijd een nieuwe bestandsnaam krijgt. Wijzigt een bestand onder dezelfde naam, geef het dan een andere naam of laat de cache niet toe.
3. **Grote pdf's** (plannen) tekent `gl-v2-punt-planviewer.js` met pdf.js: eerst een basisbeeld, bij sterk inzoomen alleen het zichtbare stuk scherp. Laad een pdf nooit volledig als `<img>`/`<iframe>` in een lijst; toon een miniatuur (`thumb_<naam>.jpg` via `GenerateDocThumbnailViaStorageAsync`) en open de pdf pas bij een klik.
4. **Eén aanvraag per bestand.** Haal een document of foto niet op voor je het nodig hebt (geen voorafgaand ophalen van alle bijlagen van een lijst).

### Uploaden

1. **Altijd `Views/Shared/GlV2/_Dropzone.cshtml`** (`window.GlV2Dropzone`, zie "Dropzone" hieronder): geen eigen `<input type=file>`, geen oude `~/lib/dropzone`. Tijdens het uploaden toont de zone voortgang (`gl-v2:dropzone-progress`) en `aria-busy`.
2. **Foto's** gaan als origineel via `IAssetStorageClient.UploadPhotoAsync` naar Storage. De app verkleint, converteert of comprimeert zelf niets: Storage maakt de master-jpeg en de WebP-breedtes. Grenzen: origineel max. 50 MB en max. 10.000 px lange zijde. Een foto die niet verwerkt kan worden geeft de foutmelding van Storage terug; toon die aan de gebruiker.
3. **Documenten en plannen** gaan via `UploadAssetToStorageAsync(file, "<map>")` (`docs`, `plans`). Een nieuwe versie krijgt altijd een nieuwe bestandsnaam.
4. **Toon meteen iets** na het kiezen of uploaden: de nieuwe foto verschijnt met zijn skeleton tot hij geladen is, een document met zijn bestandsnaam en grootte. Laat de gebruiker niet naar een lege pagina kijken.
5. **Verwijderen ruimt ook Storage op** (`DeletePhotoAsync` voor foto's, `DeleteStorageFileAsync` voor documenten/plannen), anders blijven er verweesde bestanden staan. Elke verwijderknop toont eerst de bevestigingsmodal.

### Nog te doen (zodat de regels overal gelden)

- De overige plaatsen met `new HttpClient()` voor bestanden omzetten naar een gedeelde client en dezelfde cache (`BlogBeheer`, `VacatureBeheer`, `ContractorPortal`, `Projecten/Media`, `ChangeOrderSign`).
- **Projectpagina's nagelopen (15/12/2026):** alle foto's in `Views/Projecten/*V2` en in de punten-JS (`gl-v2-punt-*.js`, `gl-v2-punten-tablet.js`) staan al in een kader met vaste maat of `aspect-ratio` (`.web-photo-opt`, `.gl-v2-wm-photo`, `.gl-v2-pd-photo`, `.gl-v2-m-tile`, `.gl-v2-dp-card-thumb`, `.gl-v2-dp-hero-media`, `.gl-v2-pt-photo`, `.gl-v2-qp-thumb`, `.gl-v2-co-quote-preview`, `.gl-v2-pf-photo-preview`, …). Het skeleton werkt daar dus al zonder aanpassing. Nieuwe foto's gebruiken `.gl-v2-photo`. Ook de andere modules zijn nagelopen: alleen Instellingen (blog-/vacatureposter kreeg `aspect-ratio: 16/9`), Help (schermafbeeldingen in de stappen hebben een wisselende maat en vallen terug op het noodminimum), het profiel (avatar) en de projectkaart hebben foto's; de rest zijn logo's en voorbeelden die niet nodig een skeleton krijgen. Het script slaat `data:`/`blob:`-URL's, de vaste merkbeelden in `/img/` en elke `<img data-no-skeleton>` bewust over.
- Een kleine helper voor de breedtevariant en `srcset` van een foto, zodat pagina's niet zelf `pictures/w640/…` samenstellen.
- Foto's van vóór 15/10/2026 eenmalig laten verwerken zodat ook zij de breedtemappen krijgen.

## Do's and Don'ts

### Do:
- **Do** laat elke lijst met filters, zoekveld of DataTable zijn toestand onthouden (filters, zoekterm, sortering, pagina) via
  `GlV2TableState` (zie "Tabelstatus onthouden — VERPLICHT voor elke lijst met filters"). Een pagina die dit nog niet doet, krijgt het
  zodra ze aangeraakt wordt.
- **Do** keep every new gl-v2 CSS selector scoped under `.gl-v2` — no bare-element rules, so this
  pilot can never leak onto a page that hasn't opted in.
- **Do** use Phosphor Regular icon classes, confirmed rendering, not hand-drawn SVGs.
- **Do** reserve the serif face for names (page titles, panel headings), never for controls.
- **Do** give click handlers on a hover-openable trigger idempotent "ensure open" behavior, not a
  toggle — see the Flyout panel's Named Rule above.
- **Do** treat a dashed-border placeholder as an honest, disclosed "not wired up yet" signal (an
  unstyled icon button, say) rather than building a fake interactive control with nothing behind
  it — but if it's not actually dashed/marked as a placeholder, don't ship a dead control at all;
  suppress it instead (see the mobile search stub, Mobile Topbar) until it has something to do.

- **Do** make every breadcrumb item that is not the current page a link — including the last one when the
  trail stops above the page (see the Clickable-Crumb Rule under the topbar rule).

### Don't:
- **Don't** nest a `position:fixed` overlay (flyout, mobile menu, backdrop) inside anything with
  `position:sticky` — render it as a sibling instead (see Flyout panel).
- **Don't** rely on the `[hidden]` attribute alone to hide something that also has an explicit
  `display` value in CSS — a plain class selector at equal specificity beats the browser's
  `[hidden]{display:none}` default; guard with `.thing[hidden]{display:none}` explicitly.
- **Don't** override a shared `gl-v2-shell.css` component class (e.g. `.gl-v2-icon-btn`) from a
  page's own CSS with a single-class selector at the same specificity, expecting a `display: none`
  to win — `gl-v2-shell.css` always loads LAST (after every page-specific stylesheet), so on a
  cascade tie the shell's rule wins regardless of the page's own media query. Combine classes for
  extra specificity instead (`.gl-v2-icon-btn.gl-v2-xx-topbar-menu-trigger`), never assume a
  page-CSS override "just wins" without checking. Hit this on the desktop ⋯-menu trigger staying
  visible on `DetailClientsV2`/`DetailContractsV2`/`DetailCoordinatieV2`/`DetailUnitsV2` despite an
  already-correct `@media (min-width: 1024px) { display: none }` rule.
- **Don't** wrap `@@section` in an `@@if` in a Razor view — Razor doesn't support conditionally
  registering a section; put the `@@if` inside the section body instead.
- **Don't** give two elements the same `id` just because they do the same thing in two
  presentations (e.g. a desktop topbar button and its mobile quick-action twin) — duplicate ids
  are invalid HTML and `$('#id')`-based JS only ever reaches the first match. Share a class
  instead and target that.
- **Don't** duplicate the current system's Rust/Ochre/Taupe severity tokens or invent a fourth
  status color here — no gl-v2 screen has needed status colors yet; resolve this when one does,
  don't guess ahead of a real need.
- **Don't** set a mobile text input's font below 16px — iOS Safari auto-zooms the whole page on
  focus below that size, which can look like an unrelated layout bug (an oversized field, other
  chrome pushed off-screen) rather than what it actually is. Hit this on the mobile menu's search
  input at 13px.
- **Don't** size a full-screen `position:fixed` overlay with `inset:0` alone and assume that's
  the visible viewport — pair it with `height:100dvh` too. Plain `inset:0` can resolve against the
  browser's large viewport (address bar hidden) rather than what's actually visible with the
  address bar shown, pushing fixed content (the mobile menu footer, in this case) below the fold.
  `dvh` is a pure progressive enhancement — unsupported browsers just ignore the line.
- **Don't** assume a Bootstrap `.modal` just works once its own JS/CSS loads on a page that also
  has its own very-high-z-index chrome (a floating rail, a sticky topbar). Bootstrap's `.modal`
  sits at `z-index:1055` by default — any gl-v2 element ranked above that (the rail/topbar's
  99996–99999 tier) renders visually on top of/through it. Check every new gl-v2 page against the
  highest z-index already in play, don't assume 1055 is "high enough" just because it looks that
  way in isolation.

## Follow-up — four more real bugs from live testing: an unsaved lot's bijbestelling gap, a broken
## multi-select, and the site-manager modal rendering behind the rail

Same `Projecten/EditContractV2` (14c) and its `_ActivityRowV2`/`_SiteManagerNewModalV2` partials,
found by the user testing the live page after the previous "Punt 14d field types" pass shipped.
Four independent bugs, all fixed in the same pass.

**1. A freshly-added (unsaved) lot silently couldn't get a bijbestelling, with zero explanation.**
`_ActivityRowV2.cshtml`'s bijbestelling section (existing orders + the "+ Bijbestelling op X"
trigger) was gated behind `@@if (Model.ContractActivityId > 0)` with no `else` — correct in spirit
(`AddContractAdditionalOrder` needs a real, saved `ContractActivityId` to hang the order off; a lot
added this session via `#btnAddActivities`'s AJAX call to `AddSelectedActivities` doesn't have one
yet), but with nothing rendered at all for that case it just looked broken — silently impossible,
no clue why. The legacy page it replaces DID carry this same explanation, just at the wrong
granularity: one `<p>` for the whole card ("Sla het contract eerst op") shown only when the whole
*contract* was unsaved (`Contract.Id == 0`), which `_ActivityRowV2` kept as-is but which doesn't
cover this case (the contract itself can be very much saved; it's the *lot* that's new). Fixed with
a new `else if` branch — `.gl-v2-ec-lot-unsaved-hint` — rendered per-lot, in the same indented
"hangs under this lot" visual language as a bijbestelling row/the add-trigger (border-left, same
padding), pointing at the concrete fix ("Opslaan en verder"), which already exists on this page for
exactly this reason. `Opslaan en verder` round-trips the whole form including the newly-added lot
and gets it a real id, after which the normal bijbestelling UI takes over on the next render — no
backend change needed, this was purely a missing UI affordance.

**2. "Lot toevoegen" replaced select2 entirely — the select2-CSS-skin from the previous pass was
the wrong fix, not just an imperfect one.** The user's report ("a weird box inside the textbox")
pointed at `Leveranciers/EditV2.cshtml`'s own Activiteiten field as "the fully correct component"
for this — and they were right: `.gl-v2-select-trigger-multi`/`.gl-v2-select-chip`/
`.gl-v2-select-option.is-multi` (design-handoff optie 4h's multi-select variant) already existed as
a *working*, JS-wired component (`initMultiSelects()` in `gl-v2-leveranciers-form.js`/
`gl-v2-klanten-form.js`/`gl-v2-klanten-editproject.js` — three separate page-local copies, the
established "recipe copied per page" convention for this particular piece, unlike the single-select
Basis variant which got a shared `initGlV2Select()` this session). Skinning select2's own chrome to
*look* like this component was always going to fight select2's own JS-computed dropdown
positioning — that's what produced the "rare box" (the results panel is absolutely positioned by
select2 itself, not by the gl-v2 panel-positioning code the skin borrowed its radius/shadow from).
The real fix: drop select2 for this field entirely and reuse the actual component, following the
same page-local-copy convention as its three existing callers — a fourth copy of the panel-
open/close/position infra (`gl-v2-projecten-editcontract.js`, new page-JS file; the whole inline
`<script>` that used to live in `EditContractV2.cshtml` moved here, `window.glV2EditContractConfig`
now carries the endpoint URLs since a `.js` file can't use `@@Url.Action`). One real difference from
Leveranciers' Activiteiten field: "Lot toevoegen" was never form-bound (no `name`/hidden inputs
posted with the form) — clicking "Toevoegen" always fired one AJAX call per picked item straight to
`AddSelectedActivities` and then cleared itself, so the new picker keeps that behavior: its hidden
inputs are a *staging area* only, read via a small `lotPicker.selected()`/`.markAdded(id)`/
`.restore(id)` API rather than posted. Already-on-the-contract activities render as real
`.gl-v2-select-option` buttons with `hidden` from the start (not omitted) so `.restore(id)` —
called from `button.deleterow`'s handler, when a lot row gets removed client-side — can just
un-hide them instead of having to fabricate a new option node.

Fixing this surfaced a second, more consequential bug in the *shared* multi-select component
itself, not just this page: `.gl-v2-select-option { display:flex; ... }` beats the browser's
`[hidden]{display:none}` default at equal specificity (the exact "Don't" listed above) — meaning
the search-filter code (`opt.hidden = term.length > 0 && text.indexOf(term) === -1`, present in
this component since it first shipped) never actually hid anything on *any* of its callers
(Leveranciers/Klanten's Activiteiten fields, `GlV2SearchSelect`'s results list). Typing into any of
those search boxes filtered nothing — every row stayed visible regardless of the query. Fixed once,
shared: `.gl-v2-select-option[hidden] { display: none; }` in `gl-v2-shell.css`, benefiting every
existing and future caller, not just this page's new one.

**3. `Contract_ContractSentDate` ("Verstuurd op") wasn't just unstyled — it was never going to
match 14d #6, because 14d #6 isn't a native date picker.** The previous pass's `GlV2DateTime`
shipped a plain `<input type="date">` as a deliberate scope trim (documented at the time as "no new
datepicker JS dependency"). Design-handoff 14d #6 reads "dd/mm/jjjj · tikken mag altijd, de
kalender is een hulp" — typing is *always* allowed, the calendar dropdown is an optional aid, not
the only way in — which a native picker structurally can't do (it owns its own UI, no free-text dd/
mm/yyyy typing in that exact shape across browsers) and doesn't remotely resemble 14d #6's actual
calendar-dropdown mockup anyway. The user explicitly rejected the shortcut. Rebuilt for real:
`GlV2DateTime.cshtml` is now a plain `<input type="text">` (`.gl-v2-field-box`, same trigger look as
every other text field — no new "picker chrome", its empty/focus/error states are the ones that
component family already has) paired with a **hidden** `yyyy-MM-dd` input carrying the actual bound
value (same "shadow hidden input" shape as `GlV2Select` — free typing in the visible field can never
corrupt the format the model binder expects), plus a `.gl-v2-select-panel` variant
(`.gl-v2-datepicker-panel`, fixed 252px width rather than following the trigger's own width like
the Basis/search variants) holding a real month-grid calendar: prev/next month nav, MA–ZO weekday
header, a 7-column day grid built from `firstWeekday`/`daysInMonth` (leading/trailing days from the
neighboring months render `.is-outside`, muted), `.is-today` (inset ring) and `.is-selected`
(filled) states matching 14d #6's own two example days, and a "Vandaag"/"Wissen" footer (select
today / clear the field). Typing is live-masked (digits only, slashes auto-inserted at 2/4 chars) and
validated on blur via a real JS-`Date` round-trip check (`d <= daysInMonth(y,m)`), surfacing the
exact 14d #6 error phrasing style ("Juni heeft 30 dagen") rather than a generic "invalid date"
message. Shipped as a new shell-wide `initGlV2DatePicker()` in `gl-v2-shell.js` (this is a generic
`EditorTemplate`, not a page-specific control — same "shared primitive, shared JS" call as
`initGlV2Select()`, unlike the multi-select above which follows the per-page-copy precedent
instead) with its own `closeAll()`/`[data-gl-v2-dp-owned]` marker, deliberately independent from
`initGlV2Select()`'s: the trigger here is a bare `.gl-v2-field-box`, not a `.gl-v2-select-trigger`,
so that function's own `closeAll()` wouldn't recognize it. `GlV2Date.cshtml` (the pre-existing
`DateOnly?` sibling, native `<input type="date">`, built for `Klanten/EditProjectV2`) is
deliberately **not** touched by this — only `GlV2DateTime` was reported broken, and swapping
`GlV2Date` too would be an unrequested, unreviewed change to a page outside this bug-fix pass.

**4. The werfleider ("+") modal rendered its content inline, overlapping the page, instead of as a
centered overlay with a backdrop — a real, previously-undiscovered z-index bug affecting every
gl-v2 Bootstrap modal, not just this one.** Bootstrap's `.modal` ships `z-index:var(--bs-modal-
zindex)` at its own default of **1055** — far below `.gl-v2-rail`/the sticky topbar's elements,
which this pilot deliberately ranks at **99996–99999** (a "ranked by number" tier documented
earlier in this file, needed so rail-flyouts/the mobile menu/toasts stack correctly against each
other). A gl-v2 Bootstrap modal was therefore opening *correctly* in every functional sense (JS,
backdrop, focus-trap, Esc) but rendering **underneath** the floating rail and topbar, which stayed
fully visible and interactive on top of it — reading exactly like "the modal doesn't work,
everything just overlaps." Not unique to the werfleider modal or to `EditContractV2`: every
`.gl-v2-modal-confirm`/`.gl-v2-modal-form`/`.gl-v2-modal-search` on every gl-v2 page had this same
latent bug, just easy to miss on pages where a centered dialog happens not to intersect the rail's
260px-wide left column or the topbar's ~64px top strip. Fixed once, shared, in `gl-v2-shell.css`:
`--bs-modal-zindex: 100001` scoped to the three gl-v2 modal classes (a plain inheritable CSS custom
property Bootstrap's own rule already reads — no specificity fight needed, unlike overriding
`z-index` directly would require). The backdrop (`.modal-backdrop`, appended by Bootstrap's JS as a
sibling of `<body>`, outside `.gl-v2` entirely) got `z-index: 100000` too — this is **not** the same
category of change as the "never restyle `.modal-backdrop`" rule stated earlier in this file (that
rule is about *visual* restyling risking bleeding onto legacy pages' own modals; a bare stacking-
order number carries no such risk — nothing on any non-gl-v2 page sits anywhere near 99999, so
lifting the backdrop's z-index changes nothing observable there). Left untouched: the backdrop's
own color/opacity, exactly as the existing rule requires.

Also made `_SiteManagerNewModalV2.cshtml`'s own JS more defensive while investigating this:
`new bootstrap.Modal(el)` (eager, parse-time) became `bootstrap.Modal.getOrCreateInstance(el)`
(lazy, called at click-time) — matching the already-proven pattern in the shared
`Partials/_BijbestellingModal.cshtml`. Not the actual root cause (that was the z-index issue above),
but a real defensive improvement in its own right: it removes any dependency on `bootstrap.bundle.
min.js` having already executed by the time this particular inline `<script>` runs, which the eager
form silently assumed.

## Follow-up — the werfleider modal's REAL root cause (z-index was only half the story), plus a
## missing "niet-opgeslagen wijzigingen"-prompt on Annuleren/de terugknop

**The z-index fix above was real and necessary, but not sufficient — the user's very next report
("ik krijg een overlay en een body maar geen achtergrond van mijn modal") pointed at a second,
bigger bug the z-index fix had just made visible rather than fixed.** `_SiteManagerNewModalV2.cshtml`
was being called from inside `EditContractV2.cshtml`'s `@@section PageScripts`, not from the page
body. `_LayoutV2.cshtml` closes its own `<div class="gl-v2 …">` wrapper — the ONE element every
`--gl-v2-*` custom property is actually defined on (`gl-v2-tokens.css`: `.gl-v2 { --gl-v2-surface:
#fff; …}`, deliberately scoped there and not on `:root`, so nothing outside the pilot can ever read
these tokens) — well before `@@RenderSection("PageScripts", required: false)` renders. A modal
placed inside that section therefore renders as a **sibling of `<body>`, entirely outside `.gl-v2`**:
every `var(--gl-v2-…)` inside it resolves to nothing (an invalid reference → the property's initial
value — `transparent` for `background`), which is exactly "an overlay and a body but no background":
the backdrop is Bootstrap's own unscoped `rgba(0,0,0,.5)` (works fine, doesn't need any gl-v2 token),
the modal-body TEXT still renders (color falls back to black/inherit, still legible-ish), but
`.gl-v2-modal-form .modal-content`'s `background: var(--gl-v2-surface)` — along with its shadow,
radius-adjacent chrome, everything else in that rule block that leans on a `--gl-v2-*` token —
silently does nothing. The z-index fix from the previous entry was real (Bootstrap's default 1055
really was losing to the rail/topbar's 99996–99999 tier) but only explains *why the modal rendered
behind the page chrome*; it says nothing about *why the dialog itself looked unstyled* once lifted
above that chrome — two independent bugs stacked on the same element, the first one visually masking
the second until it was fixed. `Klanten/Modals/_VatLookupModalV2.cshtml` was never actually a proven
"this pattern works" reference for this specific failure mode — it happened to dodge it by luck: its
own caller (`Klanten/EditV2.cshtml`) includes it *before* `@@section PageScripts`, not inside it.

**Fix: moved the partial's call site in `EditContractV2.cshtml`** from inside `@@section PageScripts`
to the page body, right after the form closes (next to `Partials/_BijbestellingModal`, which was
already correctly placed there) — now a real descendant of `.gl-v2`, tokens resolve, background
shows. The partial's own inline `<script>` (element lookups + the `AddCompanyContactQuick` AJAX
flow) depended on running *after* `jquery.min.js`, which is why it used to need to live inside
`PageScripts` (loaded near the end of `<body>`, after jQuery) — moving the markup earlier in the DOM
would otherwise have broken that script, since it now sits *before* jQuery's own `<script>` tag in
source order. Fixed the same way `Partials/_BijbestellingModal.cshtml` already solves this exact
problem: wrapped the whole thing in `document.addEventListener('DOMContentLoaded', …)`, which fires
only once every script on the page (jQuery included) has already run, regardless of where in the DOM
the listening script itself physically sits. **Checked project-wide for the same mis-placement**
(any `.gl-v2-modal-*`/gl-v2-styled partial called from inside a `@@section PageScripts` block) —
`_SiteManagerNewModalV2` was the only one; not a systemic pattern, just a one-off copy-paste from
wherever the legacy `_SiteManagerNewModal.cshtml` used to sit (legacy modals don't care about `.gl-v2`
scoping at all, so that placement was harmless there).

**Separately, the user asked for the "niet-opgeslagen wijzigingen" (unsaved-changes) prompt on
Annuleren/the topbar back-button, pointing at `Klanten/EditProjectV2.cshtml` as the reference.**
`EditContractV2.cshtml` already had the `#gl-v2-ec-dirty-badge` badge in its markup (`@@section
PageActions`) from the original punt-14c build, but nothing had ever wired it up — same gap on
Annuleren (`#gl-v2-ec-cancel-link`) and the layout-wide `#gl-v2-topbar-back-link`, both plain links
that just navigated away unconditionally. Brought over verbatim, not reinvented: `markDirty()`/
`isFormDirty()`/`initDirtyBadge()`/`initDiscardChangesModal()` from `gl-v2-klanten-editproject.js`,
now in `gl-v2-projecten-editcontract.js`, plus a new `#gl-v2-ec-discard-changes-modal` (Type 1
`.gl-v2-modal-confirm`, `is-warning`) copied from `Klanten/EditProjectV2.cshtml`'s own markup,
placed in the body next to the other two modals (same `.gl-v2`-scoping requirement as above).
`initDirtyBadge()`'s form-level `input`/`change` listener is deliberately the **last** thing wired
up, inside the final `$(document).ready(...)` block — the existing `.trigger("change")` calls
earlier in the file (Waarborg-type/Korting-contant, purely to sync dependent-field visibility on
load) register their own ready-callback *before* that one, so by jQuery's registration-order
guarantee they fire first, before `initDirtyBadge()`'s listener even exists to catch them as a false
"you changed something" on page load — same reasoning `gl-v2-klanten-editproject.js` already
follows (`initDirtyBadge()` listed last in its own init-call sequence). The generic listener already
catches most of the page for free — the new `GlV2Select`/`GlV2DateTime` hidden inputs both dispatch a
real bubbling `change` event on commit — but a few custom widgets don't naturally bubble a change
(`#ddlCompany`'s select2 pick/clear only sets `.val()` programmatically; the lot-picker's AJAX-add/
remove flow; a newly-created werfleider selecting itself into `#ddlSiteManager`), so those call
`markDirty()` explicitly, matching how `gl-v2-klanten-editproject.js`'s own `initMultiSelects()`/
`initSearchSelects()` do the same for their own non-native controls. The werfleider modal's success
handler lives in a separate script scope (its own partial, its own IIFE) — exposed via
`window.glV2EditContractMarkDirty` so it can call in without merging the two files.

## Follow-up — EditContractV2 field-width restructure + a reusable short-title pattern

Four small, concrete layout asks from live testing, all on `Projecten/EditContractV2.cshtml`.

**Algemeen card: Contractnaam/Leverancier/Werfleider now stack full-width (`.gl-v2-ec-col-12` each)**
instead of sharing one row (`col-5`/`col-3`/`col-4`) — a deliberate user call, not a mockup mismatch
this time (14c's own reference sheet actually shows them stacked too; the side-by-side layout was
this page's own earlier choice, now corrected to match).

**Voorwaarden card regrouped into three explicit rows** instead of one grid that happened to pack
three fields per row by column-math coincidence: BTW + Betaaltermijn (`col-6`/`col-6`, was `col-3`/
`col-3` sharing a row with Korting contant), Korting contant alone (`col-12`, was `col-6`), Waarborg
type + Waarborg % (`col-6`/`col-6`, was `col-6`/`col-3` — the `%` field only used half its old row).

**`ContractSentDate` ("Verstuurd op") gets an explicit `.gl-v2-ec-sentdate-col` class + its own
`<768px` rule (`grid-column: 1 / -1`)**, forcing it onto its own full row on phone specifically
(desktop/tablet keep it `col-6` next to Opmerking verzending). The page's shared mobile rule
(`.gl-v2-ec-col-6 { grid-column: 1 }` once `.gl-v2-ec-fields` drops to one column) already produces
the same visual result on its own, but this makes the intent explicit and independently verifiable
for this one field rather than relying on a side effect of the generic column system.

**New reusable pattern: `ViewData["TitleMobile"]`, `_LayoutV2.cshtml`.** The topbar `<h1>` can now
carry an optional shorter title for `<768px` — EditContractV2 sets `"Contract bewerken — {leverancier}"`
for desktop/tablet but just `"Contract bewerken"` on a phone, where the full string was crowding the
topbar. Same shape as the pre-existing `.gl-v2-userbox-name-full`/`-short` split (two `<span>`s, CSS
toggles which one shows) rather than two separate `<h1>` elements — one real heading stays in the
document outline either way. Fully backward-compatible: `ViewData["TitleMobile"]` defaults to the
regular title when a page doesn't set it, so every other existing gl-v2 page renders identically to
before, char-for-char (the `<h1>` falls back to plain `@@pageTitle` text with neither span in the
DOM at all, not just an unused hidden span).

**Checked but left unchanged: `.gl-v2-pcd-meta` (`Projecten/DetailContractV2.cshtml`), reported as
"too big vs. the mockup."** Re-verified against design-handoff 14b's own markup byte-for-byte
(`font:450 11.5px 'IBM Plex Sans',sans-serif;color:#5a6b58`) — an exact match for the shipped rule
(`font: 450 11.5px var(--gl-v2-font-sans); color: var(--gl-v2-muted)`), and identical to the same
"meta line under the title" convention on both sibling pages that already use it
(`.gl-v2-pd-meta` on `Projecten/DetailV2`, `.gl-v2-kd-meta` on `Klanten/DetailV2` — both also
`450 11.5px`). No conflicting rule, no scoping bug, no responsive override touches it. Left as-is
rather than shrinking a value that's already correct and consistent three-for-three — flagged back
to the user instead of guessed at, since changing it without finding an actual defect would just
introduce the inconsistency it's trying to avoid.

### Projecten/DetailUnitsV2 — de eenhedenlijst van een project (design-handoff punt 16a én 16d, koppeldialoog 16c)
Eén pagina voor twee mockups. 16d's eigen regel 1 — "Het projecttype bepaalt de kolommen, niet de
gebruiker" — is hier letterlijk de implementatie: `DetailUnitsV2Vm.HasBasisakte` (waar
`ProjectBO.TotalLandShare > 0`, óf er al aandelen aan eenheden hangen) kiest tussen de 16a-variant
(kolom BASISAKTE, vierde KPI "BASISAKTE n / totaal", de waarschuwing van 16a §4) en de 16d-variant
(diezelfde kolom wordt KOPER met de compromisdatum, vierde KPI wordt GRONDOPPERVLAKTE, de
waarschuwing wordt een neutrale projectregel). Er is dus geen schakelaar en geen tweede view: het
project beslist. De vlag valt ook terug op "er zijn al aandelen verdeeld" en niet enkel op het
projecttotaal, zodat een project waar iemand het totaal nog niet invulde maar de aandelen wél al
verdeelde niet plots als "losse loten" leest.

**De lijst is een boom, en dáárom is dit de eerste gl-v2-lijstpagina zonder DataTable.** 16a §1 is de
kern van het hele punt: een berging hangt onder haar hoofdeenheid, ingesprongen, met een
verbindingslijn — in de legacy lijst (`Partials/Units.cshtml`, plat via `GetUnitsByProjectId`, met een
plus-icoontje dat naar een `data-target` verwees dat nergens gerenderd werd) zag je niet dát Berging B1
bij Lot 1 hoorde. De boom komt van `IUnitService.GetUnitsWithAttachedByProjectId`, exact dezelfde
dienst die de Eenheden-tabel op `Projecten/DetailV2` en de "Nog geen klant"-rijen op
`Projecten/DetailClientsV2` al gebruiken. Een sorteer-/pagineerplugin die rijen los van elkaar
herschikt zou die ouder-kindrelatie stil breken (en de groepskoppen + totaalregel struikelen sowieso
over DataTables' eis van gelijke celaantallen per rij, want die gebruiken `colspan`). Zoeken, de chips
en het in-/uitklappen van een groep zijn daarom eigen filter-JS over de rijen — hetzelfde recept als
`#gl-v2-pd-units-filter` op `Projecten/DetailV2`, niet het DataTables-recept van IndexV2/DetailClientsV2.
Paginering valt daarmee weg; 16a §7 rekent daar zelf al op ("Paginering valt weg onder 50 eenheden").

De boom wordt bewust één niveau diep gerenderd, ook al ondersteunt de dienst drie niveaus: die vlakt
kleinkinderen zelf al af in dezelfde `AttachedUnits`-lijst van de hoofdeenheid. Een berging die aan een
parking hangt die aan Lot 1 hangt, staat dus ingesprongen onder Lot 1 met "gekoppeld aan Lot 1" — wat
ook precies is wat je wil weten (ze wordt mét Lot 1 verkocht), en het houdt de prijsoptelling van het
lot in één som i.p.v. per niveau. Ontkoppelen blijft correct: dat wist `AttachedUnitId`, dat bij zo'n
kleinkind nog steeds naar zijn echte ouder wijst, niet naar het lot.

**Filterregel in een boom, expliciet vastgelegd:** een gekoppelde eenheid is zichtbaar wanneer ze zélf
aan de filters voldoet; een hoofdeenheid is zichtbaar wanneer ze zélf voldoet óf wanneer een van haar
gekoppelde eenheden zichtbaar blijft. Zonder die tweede helft zou filteren op "Bergingen" ingesprongen
rijen tonen zonder de eenheid waaraan ze hangen — precies de verwarring die 16a §1 wegneemt.

**Filters zijn chips met tellers, niet het Filters-paneel van DetailClientsV2.** Die pagina koos
bewust Leveranciers/IndexV2's zoek-en-filterpaneel boven 12d's eigen mockupvelden, op expliciete
vraag; hier vraagt het mockup zelf chips (Alles / Woningen / Bergingen / Parkings · Beschikbaar /
Verkocht), en de tellers erop zijn echte, afleidbare data die het grootste deel van de vraag "wat
staat hier eigenlijk?" al beantwoorden. Een chip met nul eenheden blijft staan maar wordt niet
klikbaar (`.is-empty`): een verdwijnende chip laat de rij op elk project anders ogen, en "Bergingen 0"
is zelf ook informatie.

**Prijzen komen uit een tweede lezing, niet uit de boom — en dat is geen dubbel werk maar een
correctheidskwestie.** `GetUnitsWithAttachedByProjectId` include't `UnitConstructionValue` enkel voor
de hoofdeenheden, niet voor de genestte gekoppelde eenheden: elke berging/parking zou daar dus € 0
bouwwaarde tonen. De prijs per eenheid komt daarom van `GetUnitsById(ids)` (die de bouwwaarderegels
voor élke opgevraagde eenheid wél laadt), met dezelfde prijsdefinitie als `Projecten/DetailV2` al
gebruikt: verkocht = grondwaarde verkocht + som van de `ValueSold`-regels, anders grondwaarde + de
regels zonder afwerkingsoptie, met de goedkoopste/duurste afwerkingsoptie als de "vanaf … / afgewerkt
…"-regels. Het legacy `Units.ConstructionValue`-veld (één bedrag) wordt bewust *niet* gelezen: het
huidige eenheidsformulier werkt dat niet meer bij, dus het zou een stil verkeerd getal zijn in plaats
van een onvolledig getal. Status en koper komen wél uit de boom (die heeft `ClientAccount` mee) plus
dezelfde omgekeerde eenheid→klant-lookup als DetailV2, want een kant-en-klare eenheid→klant-join
bestaat niet. Eén terugval toegevoegd die DetailV2 niet had: een verkochte eenheid zonder ingevulde
verkoopbedragen toont haar vraagprijs i.p.v. € 0 — nul leest als een fout, niet als "nog niet
ingevuld".

**Losse nevenruimtes staan per type samengevat, en de aparte koppelregel is weg.** 16a zet onder elk
lot een regel "Berging of parking koppelen aan …" en toont losse bergingen/parkings als één lange lijst
onder "Los te koop". Allebei maakten de tabel onnodig lang: de koppelregel deed exact wat "Eenheid
koppelen" in het ⋯-menu van de rij al doet (dus dubbel), en twintig losse bergingen onder elkaar zeggen
niets wat "20 bergingen · 96 m² · € 180.000" niet ook zegt. Daarom: geen koppelregel meer (koppelen enkel
via het ⋯-menu, zelfde `.js-gl-v2-du-attach`-actie), en de losse nevenruimtes vormen per type een eigen
groep — "Losse bergingen" en "Losse parkings" — met een samenvatting (aantal, oppervlakte, waarde; bij
verkochte losse eenheden ook "n beschikbaar · m verkocht") in de groepskop
(`DetailUnitsV2Group.Summary`), dicht tot je ze opent (`CollapsedByDefault`). Een eenheid die al aan een lot
gekoppeld is, hoort niet meer bij die groepen: de dienst geeft enkel eenheden zonder `AttachedUnitId` als
hoofdrij terug, gekoppelde staan alleen nog ingesprongen onder hun lot. Zodra er gezocht of gefilterd
wordt, gaan de dichte groepen vanzelf open (anders zou zoeken op een losse berging "geen resultaat"
tonen), tenzij je zelf op de kop klikte — een expliciete klik wint altijd. Op gsm is het groepslabel
van zo'n groep dezelfde toggle (`.gl-v2-du-card-group-label.is-toggle`, 44px-raakvlak).

**Koppelen werd een actie naast de oude (16a §2, zonder de koppelregel hierboven).** Het legacy
koppelicoon (derde icoon in een rij van drie, `ModalAddUnitLink` → `AddUnitLink`) maakte een
samengestelde KOPPELING-pseudo-eenheid aan (`Units.IsLink`, naam = "Lot 1 - Berging B1", aandeel =
som van de leden) waarna de leden uit de lijst verdwenen — een ander mechanisme dan de
`Units.AttachedUnitId` waarop 16a's boom rust. Deze pagina koppelt via dat tweede mechanisme, met
`AttachUnitV2`/`DetachUnitV2`/`ModalAttachUnitV2` als eigen acties náást de legacy `AddUnitLink`, die
ongemoeid blijft voor de legacy pagina — zelfde `*V2`-naast-het-origineel-conventie als
`PartialDeleteClientModalV2`/`_ModalDeleteContractV2`. `Ontkoppelen` is er meteen bij gebouwd: zonder
dat is koppelen een eenrichtingsdeur. Beide zijn POST met antiforgery-token (het wijzigt data) via één
verborgen formulier in de pagina, geen GET-link die een prefetch zou kunnen uitvoeren.

**Bestaande KOPPELING-eenheden blijven zichtbaar, met een markering** (`.gl-v2-du-legacy-tag`).
Ze stil weglaten zou eenheden doen verdwijnen uit projecten die het oude mechanisme al gebruikten; ze
tonen als gewone eenheid zou verzwijgen waaróm ze zo heten. Ze kunnen niet als koppeldoel of
koppelbron dienen — `TranslateBOToEntity` herschrijft de naam van zo'n eenheid uit haar leden, dus
erdoorheen koppelen zou de naam onder je handen veranderen.

#### De twee koppelmechanismen op `Units` — wat ze zijn, waar ze botsen, en wat uitfaseren zou vragen
Deze pagina bouwt op het ene mechanisme en laat het andere ongemoeid. Omdat dat een bewuste keuze is met
gevolgen, staat de hele analyse hier — met een read-only inventarisscript ernaast
(`_migrations/testdata/INVENTARIS_Koppelingen_ReadOnly.sql`) dat de nulmeting in de echte database doet.

**A — `Units.AttachedUnitId`: "hangt onder".** Eén nullabele FK op de eenheid zelf, naar een andere
eenheid. De berging behoudt haar eigen rij, naam, prijs, aandeel, status en klant; ze hangt alleen
onder een lot. Gezet door de dropdown "Gekoppelde eenheid" op `Projecten/AddUnit`/`EditUnit` en door de
koppeldialoog van punt 16c. Gelezen door `GetUnitsWithAttachedByProjectId`, dat als hoofdeenheid
beschouwt wat `AttachedUnit == null && LinkedUnit == null` heeft en de afhankelijke eenheden tot drie
niveaus diep genest meegeeft. Dat is de query waar `Projecten/DetailV2`, `Projecten/DetailClientsV2` en
`Projecten/DetailUnitsV2` allemaal op staan.

**B — `Units.IsLink` + `Units.LinkedUnitId`: "samengestelde verkoopeenheid".** Hier komt er een EXTRA
`Units`-rij bij met `IsLink = 1`; de leden krijgen `LinkedUnitId` naar die rij. Bij elke save herschrijft
`UnitTranslator.TranslateBOToEntity` die pseudo-rij: `Name` wordt de namen van de leden met " - " ertussen,
`Landshare` de SOM van de leden, en `TypeId`/`LevelId` worden overgenomen van het eerste lid. Daarnaast
draagt de pseudo-rij haar eigen `LandValue`/`ConstructionValue` — dat zijn de twee lege bedragvelden die
16c zelf aanwijst als het probleem met die dialoog. Aangemaakt door `ProjectenController.AddUnitLink`
(POST uit `Modals/_ModalAddLink.cshtml`, geopend door het koppelicoon op de legacy `Partials/Units.cshtml`).

**Vier plekken waar ze vandaag al botsen — los van deze pagina.**
1. **De legacy lijst telt dubbel, de gl-v2-lijst niet.** `GetUnitsByProjectId` (legacy) geeft zowel de
   pseudo-rij als haar leden terug: drie regels voor twee eenheden, en de footer van
   `Partials/Units.cshtml` sommeert de kolom "Verdeling Basisakte" over álle regels — dus het aandeel van
   de leden wordt daar geteld én nog eens via de som op de pseudo-rij.
   `GetUnitsWithAttachedByProjectId` (gl-v2) sluit de leden uit en houdt alleen de pseudo-rij, dus daar
   telt het aandeel exact één keer. Beide zijn intern consistent; ze spreken elkaar tegen.
2. **Prijzen idem.** De pseudo-rij heeft eigen bedragen náást die van haar leden. Welk bedrag in een
   projecttotaal landt, hangt af van welke query de pagina gebruikt.
3. **Een verkocht lid is onzichtbaar in gl-v2.** `ClientAccountId` kan op zowel de pseudo-rij als op een
   lid staan. `GetClientAccountsByProjectIdWithUnits` geeft alle eenheden van een klant terug, ook leden —
   terwijl de eenhedenboom die leden uitsluit. Een klantpagina kan dus een eenheid tonen die op
   `DetailUnitsV2` (en op `DetailV2`) nergens staat.
4. **De oude dialoog kan de twee mechanismen over elkaar heen leggen.** Zijn keuzelijst
   (`GetUnitsByProjectIdForSelect(projectId, unitTypeId)`) filtert alléén op eenheidstype — niet op
   `AttachedUnitId`, niet op `LinkedUnitId`, niet op `IsLink`. Je kan dus een berging die al onder Lot 1
   hangt tot lid van een KOPPELING maken (haar prijs wordt dan twee keer geteld: één keer in de prijs van
   Lot 1, één keer in de eigen bedragen van de pseudo-rij), en zelfs een pseudo-rij tot lid van een
   andere pseudo-rij, want die erft het `TypeId` van haar eerste lid en duikt zo in diezelfde keuzelijst
   op. Blok 4 en 5 van het inventarisscript zoeken precies die twee gevallen.

**Wat deze pagina daaraan verandert: niets aan de data, alles aan wat ze nog kan aanmaken.** De
koppeldialoog van 16c biedt enkel nevenruimtes aan die in de boom op het hoogste niveau staan — dus met
`AttachedUnitId` én `LinkedUnitId` leeg — en weigert `IsLink`-rijen als bron én als doel. Ze kán geval 4
dus niet veroorzaken. De legacy pagina blijft haar eigen dialoog houden en kan dat wél; zolang beide
pagina's naast elkaar bestaan, blijft dat de enige open deur.

**Uitfaseren van B zou dit vragen, in deze orde.**
1. **Nulmeting** met het inventarisscript. Geeft blok 1 nul rijen, dan is er niets te migreren en
   volstaat stap 2 alleen.
2. **De ingang dichtzetten**: het koppelicoon + `ModalAddUnitLink`/`AddUnitLink` uit de legacy pagina
   halen (of z'n keuzelijst filteren op `AttachedUnitId IS NULL AND LinkedUnitId IS NULL AND IsLink = 0`,
   wat geval 4 en 5 meteen onmogelijk maakt zonder de functie weg te nemen). Dit is de goedkoopste stap
   en al op zichzelf de moeite.
3. **Migreren per KOPPELING** — en dit is het deel dat handwerk blijft, niet één UPDATE:
   - *Welke eenheid wordt de hoofdeenheid?* Als de groep één wooneenheid (`GroupId` 1) of commerciële
     ruimte (4) bevat, is dat de natuurlijke ouder en krijgen de andere leden haar id in
     `AttachedUnitId`. Bestaat de groep uit alleen nevenruimtes, dan is er geen ouder en moet iemand
     beslissen wat de koppeling eigenlijk betekende. Blok 2 van het script laat per koppeling zien welk
     geval het is.
   - *De eigen bedragen van de pseudo-rij.* Staat daar een grond-/bouwwaarde op die niet ook al bij de
     leden staat, dan verdwijnt die bij het verwijderen. Blok 1 telt hoeveel koppelingen dat betreft.
   - *Het aandeel.* De pseudo-rij draagt de som; na migratie dragen de leden hun eigen aandeel weer.
     Klopt die som niet met wat de leden samen hebben, dan is de basisakte-verdeling van dat project
     onbetrouwbaar en moet ze herbekeken worden — het nieuwe scherm `Projecten/Landshares` is daar dan
     de plek voor.
   - *De klant.* Hangt `ClientAccountId` op de pseudo-rij, dan moet die naar de hoofdeenheid; anders
     verliest de klant zijn eenheid.
   - *Alle andere verwijzingen.* `UnitService.DeleteUnit` maakt zelf al `AttachedUnitId` en
     `LinkedUnitId` van kinderen los, maar veertien andere tabellen verwijzen ook naar een eenheid
     (factuurlijnen, mijlpalen, dossiers, taken, punten, media, nutsaansluitingen, bouwwaarderegels,
     ruimtes, uitvoeringsplannen, budgetverkooplijnen, contactaanvragen …). Hangt daar iets aan een
     pseudo-rij, dan is verwijderen geen optie zonder die verwijzingen eerst te verleggen. Blok 6 van
     het script telt dat per koppeling.
4. **Pas daarna** `IsLink`/`LinkedUnitId` uit de code halen (de `HandleLinkedUnits`-tak en de
   naam-/aandeel-herschrijving in `UnitTranslator`, de `LinkedUnit`-filters in `UnitService`).

**Aanbeveling:** stap 1 en 2 nu, stap 3 en 4 alleen als de nulmeting laat zien dat het de moeite is. Stap
2 alleen haalt al de enige manier weg waarop nieuwe conflicten kunnen ontstaan; de bestaande
KOPPELING-rijen blijven dan gewoon leesbaar staan, met hun markering op de nieuwe pagina.

##### Nulmeting op de testdatabase (`db_ab5fbb_testdb`, 2026-09-25) — en de fix die eruit volgde
Het inventarisscript is uitgevoerd. De uitkomst draait de verwachting om: er is **geen enkel
data-conflict**, en het oude mechanisme blijkt niet verwaarloosd maar *bewust en consequent* gebruikt —
terwijl de LEGACY pagina er een verkeerd totaal van maakt en de nieuwe het juiste toont.

**Wat er staat.** 394 eenheden, waarvan 11 KOPPELING-rijen met 22 leden (3 projecten: Zuidleie 7,
De Vlaschaard 2, Muelenaers 2) en 40 eenheden die onder een lot hangen — waarvan 7 de
KOPPELING-rijen zelf zijn en 33 gewone eenheden. Alle 11 koppelingen zijn **paren
parkeerplaatsen/garages met één klant erop**; die klant staat uitsluitend op de pseudo-rij, nooit op
een lid. 7 van de 11 pseudo-rijen hangen zelf met `AttachedUnitId` onder een **appartement** — de twee
mechanismen worden dus al gecombineerd, en precies zoals het hoort: het parkeerpaar wordt samen met dat
appartement verkocht. Eén echte eenheid hangt onder een pseudo-rij die zelf onder een lot hangt (drie
niveaus diep; de 3-diepe walk van `GetUnitsWithAttachedByProjectId` pakt dat mee).

**Geen van de vier conflictgevallen komt voor.** Nul eenheden met zowel `AttachedUnitId` als
`LinkedUnitId`, nul geneste koppelingen, nul wees-`IsLink`-rijen, nul `LinkedUnitId` naar een
niet-`IsLink`-rij. De eerder beschreven risico's waren dus reëel maar nog niet gerealiseerd.

**De echte vondst: het aandeeltotaal op de legacy pagina is verkeerd, dat op de gl-v2-pagina juist.**
Per project, aandelen versus het projecttotaal uit de basisakte:

| Project | Projecttotaal | Legacy lijst (alle rijen) | gl-v2 (zonder leden) |
|---|---|---|---|
| Muelenaers | 10.000 | 10.132 | **10.000** |
| Zuidleie | 9.000 | 9.280 | **9.000** |
| De Vlaschaard | 10.000 | 10.126 | **10.000** |

De basisakte is in alle drie projecten dus volledig en correct verdeeld. De legacy footer telt het
aandeel van elk lid er nog eens bovenop het aandeel van de pseudo-rij (die per definitie de som van
haar leden draagt), en toonde daardoor altijd een te hoog totaal. `DetailUnitsV2` telt elk aandeel
exact één keer en meldt "volledig verdeeld" — dat is niet een gelukkig toeval van de nieuwe query maar
het bewijs dat de pseudo-rij de bedoelde drager van het aandeel is, en dat de boomlezing dus de juiste
is. Ook nuttig: de terugval in `UnitPriceV2` (verkochte eenheid zonder verkoopbedragen toont haar
vraagprijs) doet echt werk — koppeling "18 - 19" heeft al haar `ValueSold`-bedragen op 0 staan en zou
anders als € 0 in de lijst komen.

**Dat de bedragen op pseudo-rij en leden niet altijd optellen, is geen fout maar informatie.** Bij 3
van de 11 koppelingen staan de bedragen alléén op de pseudo-rij (de leden hebben geen grond-/bouwwaarde);
bij de andere 8 hebben de leden hun eigen bedragen én verschilt de som van die van de pseudo-rij (bv.
2 × € 16.000 aan de leden tegenover € 25.000 op het paar). Dat leest als een pakketprijs voor het paar,
en het is de pseudo-rij die de lijst toont — dus het bedrag dat er staat, is het bedrag waarvoor het
paar verkocht is.

**Stap 2 uitgevoerd: de deur naar nieuwe conflicten is dicht.** Nieuwe, gefilterde
`IUnitService.GetUnitsForLinkSelect(projectId, unitTypeId, excludeUnitId)` — de kandidatenlijst van de
legacy koppeldialoog laat alleen eenheden over die nog aan niets vasthangen (`AttachedUnitId IS NULL`,
`LinkedUnitId IS NULL`, `IsLink = 0`), plus dezelfde controle in de `AddUnitLink`-POST voor een oud
tabblad. Bewust een *nieuwe* methode en niet een filter op `GetUnitsByProjectIdForSelect`: die tweede
wordt ook gebruikt om de leden van een BESTAANDE koppeling te laden, en daar moeten eenheden mét een
`LinkedUnitId` juist wél in de lijst blijven staan. Effect op de echte data: waar de dialoog vroeger
bv. 37 ondergrondse parkeerplaatsen aanbood, blijven er 10 vrije over; twee combinaties die volledig
vastzitten (project 49 "Bovengrondse garage", project 50 "Bovengrondse parkeerplaats") tonen nu
"Niets om te koppelen" i.p.v. een keuze die dubbel tellen zou opleveren.

**Beide schrijvers van `AttachedUnitId` zijn nu afgedicht, niet alleen de dialoog.** De filter op de
keuzelijst sluit de ene richting (een al vasthangende eenheid tot lid van een koppeling maken); de
andere richting loopt via de dropdown "Gekoppelde eenheid" op `EditUnit`. Die lijst hield leden van een
koppeling al buiten de OUDER-keuze (`GetUnitsByProjectIdForSelectAttachedUnit` filtert op
`LinkedUnit == null`), maar belette niet dat de eenheid die je daar bewerkt zélf een lid is — dan zou ze
via beide mechanismen vasthangen. De `EditUnit`-POST weigert die combinatie nu met een expliciete
melding. Bewust geen `ModelState`-fout: die legacy view toont geen ValidationSummary en herbouwt haar
keuzelijsten niet bij een ongeldige POST, dus dat zou als een stille, half lege pagina landen; een
omleiding naar de GET geeft een schoon formulier mét uitleg, ten koste van de andere wijzigingen uit die
ene POST. Wat NIET geblokkeerd wordt: een KOPPELING-rij die zelf onder een lot hangt — dat is geen fout
maar precies wat 7 van de 11 bestaande koppelingen doen (het parkeerpaar wordt samen met dat
appartement verkocht).

**Wat hierna nog kan mislopen.** De oude VB-toepassing (`CPM/`) heeft zijn eigen, ongefilterde
`ModalAddUnitLink` en zou dezelfde deur openzetten, maar die toepassing wordt niet meer gebruikt
(bevestigd 25/09/2026); `Views/Projecten/Partials/Units.cshtml` met zijn te hoge aandeelfooter hoort bij
de oude layout en verdwijnt met de gl-v2-uitrol. Blijft over: bestaande inconsistenties tussen de
bedragen op een pseudo-rij en die op haar leden, waar geen enkele validatie iets van zegt — dat is een
inhoudelijke beoordeling, geen structurele fout. Het inventarisscript blijft de hercontrole.

**Sluitstuk: vier check-constraints op `dbo.Units` (`_migrations/046_UnitsKoppelmechanismenCheck.sql`).**
De twee afdichtingen hierboven zijn applicatieregels; deze migratie maakt er een databaseregel van, zodat
ook een rechtstreekse `UPDATE` of een toekomstig scherm de combinatie niet meer kan maken:
`CK_Units_NietBeideKoppelmechanismen` (niet `AttachedUnitId` én `LinkedUnitId` tegelijk),
`CK_Units_KoppelingNietGenest` (een `IsLink`-rij kan zelf geen lid zijn), en twee vangnetten tegen een
eenheid die naar zichzelf verwijst — een zelfverwijzing zou de 3-diepe boomwalk van
`GetUnitsWithAttachedByProjectId` in een cirkel duwen. **Bewust niet geblokkeerd:** een KOPPELING-rij die
zélf onder een lot hangt (`IsLink = 1` mét `AttachedUnitId`). Dat is geen fout maar het normale gebruik —
7 van de 11 bestaande koppelingen zijn een parkeerpaar dat samen met een appartement verkocht wordt.

Het script controleert per constraint eerst of de doeldatabase overtredingen bevat en slaat er dan één
over met een `PRINT` in plaats van halverwege stuk te vallen; het is idempotent via
`sys.check_constraints` en draagt onderaan zijn eigen rollback-regels. Toegepast op
`db_ab5fbb_testdb` (25/09/2026): alle vier toegevoegd, `is_disabled = 0` én `is_not_trusted = 0` — dus
ook gevalideerd tegen de bestaande 394 rijen. Een negatieve test (verboden combinatie schrijven binnen
een transactie die teruggedraaid wordt) werd door `CK_Units_NietBeideKoppelmechanismen` geweigerd, dus
de regel bijt echt. **Nog uit te voeren op de live database**, handmatig via SSMS zoals DEPLOY.md
voorschrijft.

Eén gevolg om te kennen: wordt een constraint tóch geraakt, dan komt dat als een `SqlException` naar
boven, niet als een nette melding. Beide UI-paden zijn hierboven al afgedicht, dus dat zou betekenen dat
er een derde schrijver bestaat die we niet kennen — precies het signaal dat je dan wil.

**Onderweg gezien, bewust NIET aangeraakt:** de aangeklikte eenheid wordt zelf géén lid van de
koppeling. `_ModalAddLink.cshtml` post geen hidden field voor `SelectedUnit.Id`, dus dat is 0 bij de
POST en `HandleLinkedUnits` negeert die — de koppeling bestaat enkel uit wat in de dropdown gekozen is,
terwijl de titel ("Eenheden koppelen aan …") iets anders suggereert. Dat klopt met de data (11 paren van
telkens 2 gekozen eenheden). Het hidden field toevoegen zou veranderen wát een koppeling bevat (van 2
naar 3 leden in het bestaande gebruikspatroon), dus dat is een aparte beslissing, geen bijkomstigheid
van deze filter.

**Migreren is voorlopig niet nodig, en drie harde redenen maken het bovendien duur.**
1. **Er is geen natuurlijke hoofdeenheid.** Alle 11 koppelingen bestaan uit twéé nevenruimtes
   (parkeerplaatsen, garages, carports; `GroupId` 3), dus in geen enkele groep zit een wooneenheid om
   de leden onder te hangen — precies het geval dat de migratieroute hierboven als handwerk aanmerkt.
2. **De klant hangt altijd op de pseudo-rij**, nooit op een lid. Die rij verwijderen zonder de klant
   eerst te verleggen kost 11 klanten hun eenheid.
3. **Er hangen factuurlijnen aan** (blok 6): 9 van de 11 pseudo-rijen zijn het doel van
   `InvoicesDetails.UnitId` — koppeling "7 & 8" alleen al 20 lijnen, de overige acht 1 tot 6 elk, samen
   57 factuurlijnen. `UnitService.DeleteUnit` maakt wel `AttachedUnitId`/`LinkedUnitId` los, maar niet
   dit; verwijderen zou dus op de FK stuklopen of gefactureerde historiek losmaken. Alle andere
   verwijzingen (afwerkingsopties, ruimtes, uitvoeringsplannen, mijlpalen, dossiers, taken, punten,
   media, nutssleutels/-aansluitingen, budgetverkooplijnen, contactaanvragen) staan op 0; elke
   koppeling heeft verder precies één bouwwaarderegel.

Met de deur nu dicht en de gl-v2-lijst die het juiste totaal toont, is uitfaseren geen dringende schuld
meer: de bestaande rijen blijven leesbaar staan, met hun markering. Wat wél openstaat: **de
aandeel-footer van de legacy `Partials/Units.cshtml`** telt nog altijd te veel. Zolang die pagina
bestaat, blijft dat een verkeerd getal op het scherm.

##### Nog een vondst uit dezelfde meting: "ondergronds/bovengronds" zit in het eenheidstype
De `UnitTypes` van deze projecten heten letterlijk "Ondergrondse berging", "Bovengrondse
parkeerplaats", "Ondergrondse garage", "Bovengrondse garage", "Ondergrondse parkeerplaats" en
"Carport". Het onderscheid dat hierboven in `Units.LevelId`/`ProjectLevels` gezocht werd, bestaat dus
wél — maar in het TYPE, niet in een verdiepingsveld. `DetailUnitsV2` toont dat al als tweede regel in
de TYPE-kolom, dus die informatie staat er. De "Ondergronds"-nuance op de VERDIEPING-kolom blijft
staan als aanvulling (welke kelderverdieping), niet als vervanging.

**Koppeldialoog = 16c, met één eerlijkheidsaanpassing.** 16c's eigen kritiek op de legacy dialoog
("begon met twee lege bedragvelden zonder te weten waarvoor") bepaalt de volgorde: eerst de keuzelijst,
gegroepeerd in "los te koop" (kiesbaar) en "al gekoppeld" (zichtbaar, niet kiesbaar, met "bij Lot 1"),
dan de bedragen die uit die keuze volgen, dan onderaan meteen de nieuwe prijs van het lot. **GRONDWAARDE
is bewerkbaar** (`Units.LandValue`, één echt veld dat 1-op-1 meegaat); **BOUWWAARDE is alleen-lezen**
(`.gl-v2-field-readonly`, het bestaande veldtype uit punt 14d) hoewel het mockup daar een invoerveld
zet: een bouwwaarde bestaat uit losse `UnitConstructionValue`-regels per betalingsgroep/afwerkingsoptie,
dus één bedrag laten typen zou die regels stil laten afwijken van het totaal dat de lijst toont. Het
mockup-zoekveld boven de keuzelijst is weggelaten — bij de aantallen waar dit over gaat (de
nevenruimtes van één project) is de volledige lijst korter dan de zoekbalk nuttig maakt. Opmaak komt
van de gedeelde modal-familie TYPE 2 "Formulier" (`.gl-v2-modal-form`), inclusief
`modal-fullscreen-md-down` — en de modal-shell staat in de pagina-body, niet in `@section PageScripts`,
om exact de reden die `_SiteManagerNewModalV2.cshtml` documenteert (daar resolven alle `--gl-v2-*`
tokens naar niets).

**Twee generieke uitbreidingen, geen pagina-specifieke trucs:**
- **`GlV2KpiItemVm.Hint`** — een optionele derde regel onder het cijfer, de "2 hoofdeenheden · 3
  bergingen en parkings"-voetjes die 16a/16d bij élke KPI zetten. `_KpiStrip` zet `.has-hint` op de
  kaart wanneer er een hint is; die variant krijgt een echte derde grid-rij en een `min-height` i.p.v.
  de vaste hoogte van de basiskaart (die heeft per breakpoint twee auto-rijen in een vaste hoogte, dus
  een derde regel zou daar geperst worden). Kaarten zonder hint blijven letterlijk ongewijzigd, dus
  geen enkele bestaande pagina verschuift. In de "ruime" desktopvorm (≤4 items) is `.gl-v2-kpi-text`
  al een echte flexkolom, dus daar is de hint gewoon het derde kind.
- **`.gl-v2-badge.is-info` + `--gl-v2-info`/`--gl-v2-info-tint`** — de vierde statustint, en de eerste
  die gl-v2 écht nodig had. De Don't-regel hieronder ("Don't duplicate the current system's Rust/Ochre/
  Taupe severity tokens or invent a fourth status color here") zegt: oplossen wanneer een scherm het
  nodig heeft, niet vooruit gokken. Dat scherm is er nu — 16a onderscheidt "LOS TE KOOP" (een berging
  of parking zonder lot én zonder koper) van "MET LOT 1" en "BESCHIKBAAR", die beide neutraal-grijs
  zijn. Waarden letterlijk uit het mockup (`#E4EDF2`/`#2E5F7E`), zoals eerder ook met `#2F6038` voor de
  menuteller. Het is een informatietint, geen ernstniveau: niets eraan is beter of slechter dan groen
  of oker. De Don't-regel hierboven is daarmee opgelost, niet geschonden — laat ze staan als de
  drempel voor een eventuele vijfde.

**Exporteren: één knop met een menu (16a §5), beide helften echt server-side.** De legacy pagina had
twee naamloze groene icoonknoppen (Excel/PDF), beide client-side via DataTables Buttons + pdfmake.
Client-side kón hier niet blijven — er is geen DataTable meer om een export op te hangen — dus beide
helften werden een echte actie. Excel is `ProjectenController.ExportUnitsExcel` (ClosedXML, zelfde
recept als `ExportInvoicesExcel`), die de boom uitschrijft met de juiste tiende kolom per variant
(Aandeel basisakte óf Koper). PDF is `PrintUnitList` → `Documents/UnitListDocument.cs`, het derde
document op de gedeelde `GroupLnPdfDocument`-basis (na de aannemers- en de klantenlijst): A4 liggend,
huisstijlkop met logo, een PROJECTFICHE, en dan de eenhedentabel met bandrij per groep, ingesprongen
gekoppelde eenheden (`└` i.p.v. een kleurvlak — een PDF heeft geen hover) en dezelfde totaalregel als
het scherm. Ook hier schakelt `HasBasisakte` de voorlaatste kolom tussen AANDEEL en KOPER, zodat print
en scherm nooit een andere kolommenset laten zien. De `@media print`-regels blijven staan als vangnet
voor wie de pagina gewoon met Ctrl+P uitprint; ze zijn niet meer de exportroute.

**"Aandelen verdelen" (16a §4) kreeg een eigen scherm: `Projecten/Landshares` → `LandsharesV2.cshtml`.**
De waarschuwing zelf volgt de handoff ("Nul is geen totaal, het is een ontbrekende taak", plus een
tweede variant voor "de aandelen kloppen niet met het projecttotaal"), maar de handoff zegt niet waar
de knop heen gaat — er bestond geen scherm dat aandelen in één keer verdeelt, en een aandeel per keer
op het eenheidsformulier invullen is precies het werk dat een lijst-met-totaal kan overnemen. Het
scherm **deelt zijn view-model met de eenhedenlijst** (`DetailUnitsV2Vm`, via dezelfde
`BuildDetailUnitsV2Vm`): dezelfde boom, dezelfde volgorde, dezelfde totalen — de som kan hier dus nooit
iets anders zeggen dan de lijst waar je net vandaan kwam. Verder:
- **Eén tabel, dus geen sectienavigatie** (punt 8b's linkerkolom heeft niets te navigeren met één
  sectie), maar wél de vaste actiebalk `.gl-v2-form-actionbar` van de EditV2-pagina's, met de
  lopende stand als statusregel links ("Nog 122 aandelen te verdelen" / "De verdeling klopt").
- **"Verdelen op oppervlakte"** is de eigenlijke reden dat het scherm bestaat: naar rato van
  `Surface`, afgerond op hele aandelen, met de afrondingsrest naar de grootste eenheid zodat de som
  exact op het projecttotaal landt. De knop verschijnt alleen wanneer er oppervlaktes én een
  projecttotaal zijn — anders zou ze altijd nul opleveren.
- **Leeg ≠ 0.** Een leeg veld is "nog geen aandeel toegekend", 0 is "bewust geen aandeel". De POST
  bewaart dat onderscheid (`null` vs `0m`), want de lijst leest het verschil: pas bij een som van 0
  toont ze de "niet verdeeld"-waarschuwing.
- **Het projecttotaal is hier alleen-lezen**, met een link naar `Projecten/Edit`. `TotalLandShare`
  hoort bij het project, niet bij de eenheden; op twee plaatsen bewerkbaar maken levert twee schermen
  op die elkaars waarde kunnen overschrijven.
- **Nieuwe, smalle service-methode: `IUnitService.UpdateUnitLandshares(projectId, dict)`.** Bewust
  géén lus van `InsertUpdateUnit`: dat leest per eenheid een volledige `UnitBO` in en schrijft élk veld
  terug (met alle nevenschade-risico's die de `PaymentGroup`-fix hieronder illustreert) en zou voor 40
  eenheden 80 queries kosten. Deze schrijft alleen `Units.Landshare`, in één `SaveChanges`, en negeert
  id's die niet bij het meegegeven project horen.
- **Het scherm bestaat alleen in gl-v2** (DESIGN.md's eigen regel voor nieuw werk), dus zonder de
  preview-cookie zou `_ViewStart` `_Layout` kiezen en de pagina volledig ongestyled renderen. De actie
  stuurt in dat geval terug naar de eenhedenlijst i.p.v. een kapot scherm te tonen.
- Het inner menu houdt **"Eenheden" actief** op dit scherm — zelfde `IsHere`-uitzondering als "Klanten"
  al had voor `Klanten/Detail`/`Klanten/EditProject`.

**Gevonden en gefixt onderweg: `GetUnitById` laadde `Units.PaymentGroup` niet.** `UnitTranslator`
zet `_entity.PaymentGroupId = null` zodra `bo.PaymentGroupId` leeg is, dus élke aanroeper die een
eenheid via `GetUnitById` inleest, iets wijzigt en met `InsertUpdateUnit` terugschrijft wiste stil de
koppeling met de betalingsgroep (`PaymentGroupLink`/`LinkPaymentGroupToUnit`). `EditUnit` ontsnapte
daaraan enkel doordat zijn formulier `Unit.PaymentGroupId` als hidden field meepost — de koppeldialoog
van 16c zou er wél over gestruikeld zijn. Eén `.Include(m => m.PaymentGroup)` erbij, en de klasse van
fouten verdwijnt voor alle huidige en toekomstige aanroepers.

**Verdiepingslabel: `Units.LevelId`/`ProjectLevels` is dode data, dus de kolom leest uit
`Units.Level`.** Er bestaat een `ProjectLevels`-tabel (een vrije verdiepingslijst per project, met
`GetLevelsByProjectId`/`InsertUpdateLevel` in de service en de facade) en `Units.LevelId` verwijst
ernaar — maar geen enkel scherm vult of leest dat veld, en de enige schrijfregel in de hele codebase
kopieert het van een lid naar een KOPPELING-eenheid. De kolom VERDIEPING leest daarom het numerieke
`Units.Level`, dat het eenheidsformulier wél bijhoudt. Eén nuance toegevoegd op vraag: bij een
nevenruimte (berging/parking) leest een negatief niveau als **"Ondergronds"** i.p.v. "Kelder -1" — dat
is het woord waarmee een berging of staanplaats in de praktijk beschreven wordt, terwijl "Kelder n" bij
een wooneenheid wél juist is. Verder valt er niets uit de data te halen: "buiten" of "bovengronds"
staat nergens als veld en zit vandaag in de naam van het eenheidstype (`UnitTypes`), die deze pagina al
als tweede regel in de TYPE-kolom toont.

**Mobiele kaarten server-side, niet uit de tabelrijen gekloond.** DetailClientsV2 en Klanten/IndexV2
bouwen hun kaarten in JS op elke DataTables-`draw`; zonder DataTable is er hier geen draw-event om op
te hangen, en de boomrelatie (welke kaart hangt onder welke) is in Razor al bekend. Dezelfde
`data-*`-attributen op kaart en rij, dus één filterpas bedient beide. `.gl-v2-du-card[hidden]` krijgt
een expliciete `display:none !important` — de kaart heeft zelf `display:flex`, dat wint anders van het
`[hidden]`-attribuut (zie de Don't-regel daarover).

**Kruimelpad:** stopt bij de projectnaam i.p.v. nog een "Eenheden"-knoop toe te voegen die de
paginatitel herhaalt (punt 13, regel 2 — zelfde fix als DetailClients). Enkel in de gl-v2-tak: anders
dan bij DetailClients rendert de legacy `DetailUnits.cshtml` géén eigen `ViewBag.Breadcrumbs` (dat blok
staat er uitgecommentarieerd) en leest dus hetzelfde `BreadcrumbNode`, dus die houdt zijn eigen laatste
knoop.

**Verwijderen hergebruikt de legacy modal niet.** `Modals/_ModalDeleteUnit.cshtml` is een volledige
legacy `.card` met eigen koptekst en knoppen, geen gl-v2 `modal-body`/`modal-footer`, en er valt niets
te laden dat de rij zelf niet al weet — dus één statische bevestiging in de pagina die per rij zijn
naam en doel-URL krijgt, i.p.v. een AJAX-fragment of een modal per eenheid. De verwijderactie zelf
(`ProjectenController.DeleteUnit`) blijft ongewijzigd.

### Elektronisch ondertekenen — fase 0, het fundament (docs/archive/ONDERTEKENEN_VOORSTEL.md)
Geen scherm nog (dat is fase 1/2), wel alles waar de schermen straks op staan. Het ontwerpdocument
zelf is `docs/archive/ONDERTEKENEN_VOORSTEL.md` in de root; hier enkel wat voor het ontwerpsysteem telt.

**Een publieke layout, `_LayoutPublic.cshtml` + `gl-v2-public.css`.** Eerste pagina's in CPM zonder
ingelogde gebruiker die niet op `Layout = null` draaien (zoals `ContractorInvite/ResendInviteResult`
tot nu toe). Dezelfde taal als de shell — sage-getinte pagina, één zwevende witte kaart met de
kaartschaduw, primair groen, 8/12/16-radius, één serif-titel — maar **zonder** rail, topbar, userbox
en flyouts (er is geen gebruiker), en **zonder één externe bron**: geen Google Fonts, geen
Phosphor/Boxicons-CDN, geen Bootstrap. Reden is technisch, niet esthetisch: de eerste URL van een
ondertekenaar bevat een geheim token, en een `Referer` naar een CDN zou dat token lekken; de
Content-Security-Policy op `/ondertekenen` en `/verifieer` laat daarom enkel `'self'` toe
(`SigningSecurityHeadersMiddleware`). Gevolg voor de typografie: **Avenir** (de PDF-huisstijl, lokaal
in `wwwroot/fonts`) vervangt hier IBM Plex Sans; de serif-titel valt terug op Georgia. Dat is een
bewuste, gedocumenteerde uitzondering op de Plex/Playfair-regel van de shell, beperkt tot deze twee
publieke paden. De tokens staan als letterlijke kopie in `gl-v2-public.css` (geen import van
`gl-v2-tokens.css`: dat bestand hangt alles onder `.gl-v2`, en de publieke body draagt die klasse
wél — maar de shell-CSS die erop volgt hoort hier niet te laden).

**Mobiele iconen/knoppen** op die pagina's zullen inline-SVG zijn (fase 2), om dezelfde CSP-reden.
Invoervelden staan er op 16px (iOS-zoomregel uit de Don'ts).

**Testmodus is een productbeslissing, geen debugvlag.** `Signing:TestRecipientOverride` stuurt álle
signing-mails (uitnodiging, herinnering, verificatiecode, bevestiging) naar één adres met de echte
ontvanger in het onderwerp, zodat de hele flow op de testomgeving doorlopen kan worden zonder dat
een klant iets ziet. `Features:EnableSigning` houdt de module donker tot ze aangezet wordt; aan =
de configuratie (HMAC-sleutel, publieke URL) wordt bij het opstarten gevalideerd en de app weigert
te starten zonder — fail closed, geen ingebakken fallback zoals `ResendInviteUrlBuilder` die wel had.

**Bewaarregel voor documenten (beslist 27/09/2026):** enkel dossiers die effectief ondertekend werden
houden hun PDF-bytes. Verloopt, weigert of annuleert een dossier, dan verwijdert de service meteen
de bytes én de spiegelkopie in de Storage API; naam, grootte en SHA-256 blijven, zodat de audit trail
leesbaar blijft. In SQL is het bewijs (één transactie met het dossier, mee in de back-up); de
Storage API is de spiegel.

**Append-only in de database, niet enkel in de code.** `SigningEvent` heeft een `INSTEAD OF
UPDATE, DELETE`-trigger die alles weigert behalve het nullen van `Ip`/`UserAgent` (de retentiescrub),
plus een hash-ketting per dossier waarin de ruwe IP/user-agent niet zitten maar hun hashes wél —
zodat die scrub de ketting niet breekt. Getest op testdb met drie losse transacties (UPDATE geweigerd,
DELETE geweigerd, scrub toegelaten), allemaal teruggedraaid.

**Storage-client.** `IAssetStorageClient`/`AssetStorageClient` vervangt de privé, gedupliceerde
Storage-API-helpers in `ProjectenController` en `ProjectIssuesController`; die delegeren nu. Zelfde
endpoints, zelfde gedrag (incl. de publieke `pictures`-map), maar één `HttpClient` via DI in plaats
van `new HttpClient()` per aanroep.

**Rate limiting bestaat nu in CPM** (`AddRateLimiter`, .NET 8), met uitsluitend benoemde policies
(`signing-open`, `signing-otp-request`, `signing-otp-verify`, `signing-sign`, `signing-verify-page`)
per client-IP — geen enkele bestaande route krijgt een limiet zolang ze geen `[EnableRateLimiting]`
draagt. Let op achter een reverse proxy: zonder `UseForwardedHeaders` is het "client-IP" de proxy;
dat is een uitrolkwestie voor fase 2.

### Elektronisch ondertekenen — fase 1: de interne schermen (SigningAdmin/Start, /Dossier, /Index) en de QuestPDF-wijzigingsopdracht
Drie nieuwe gl-v2-pagina's zonder legacy tegenhanger, plus een klantdocument op de gedeelde PDF-basis.
Voortgang en fasering: `docs/voortgang/ONDERTEKENEN_VOORTGANG.md`; ontwerp: `docs/archive/ONDERTEKENEN_VOORSTEL.md`.

**Layout geforceerd, niet via de preview-cookie.** `SigningAdminController.OnActionExecuting` zet
`ViewData["UseGlV2Layout"] = true` voor elke actie. Anders dan Projecten/Landshares (dat zonder
cookie terugstuurt naar de legacy lijst) is hier geen legacy pagina om naar terug te vallen, en de
module moet er voor élke gebruiker hetzelfde uitzien zodra `Features:EnableSigning` aanstaat. Vlag
uit = 404 op elke actie, en het menu-item verschijnt niet.

**Eén nieuw item in het projectdossier-inner-menu: "Ondertekeningen" (ph-signature), groep
Financieel, direct onder Wijzigingsopdrachten.** Gedragen door de eigen permissiecode `Signing` én
de feature-vlag (`@inject IOptions<FeatureFlagsOptions>` in `GlV2/_ProjectInnerMenuV2.cshtml` — de
eerste keer dat de partial iets anders dan permissies raadpleegt; bewust, omdat een item tonen dat
naar een 404 leidt erger is dan één injectie meer). De teller ("Ondertekeningen · N") volgt de
generieke `ItemCounts`-conventie.

**`@section` in een `@if` bestaat niet in Razor — daarom `ViewData["GlV2NoProjectMenu"]`.** De drie
pagina's tonen het inner menu enkel wanneer het dossier bij een project hoort (SigningAdmin/Index
zonder projectId toont alles over projecten heen). De sectie `ProjectMenu` wordt dus altijd
gedefinieerd, met de `@if` erbinnen, en de pagina zet die vlag wanneer ze leeg blijft; `_LayoutV2`
roept dan `IgnoreSection("ProjectMenu")` aan i.p.v. een lege `.gl-v2-project-menu-slot`-kolom te
laten staan. Elke andere pagina die het menu voorwaardelijk wil, gebruikt dezelfde vlag.

**Start** (formulierpagina, `GlV2FullHeightBody` + `.gl-v2-form-actionbar`, zoals Leveranciers/
EditV2): drie sectiekaarten — Document (detail-grid met titel/nummer/bedragen en "Bekijk de pdf",
die het pakket opnieuw opbouwt zonder iets te bewaren), Ondertekenaars (rijen met toggle "tekent
mee", naam, e-mail, hoedanigheid; het voorstel komt van de bron, extra rijen via een `<template>`,
hernummering van `Parties[i].*` in `gl-v2-signing.js`), Ondertekening (regel ALL/ANY/ORDERED,
"geldig tot", en read-only wat het beleid bepaalt: verificatiemethode en akkoordtekst — die zijn
bewust níét per dossier instelbaar). Een ondertekenaar zonder e-mail blijft in het voorstel staan
met `.is-error` op het veld: stil weglaten zou een mede-eigenaar doen verdwijnen. Testmodus krijgt
een `TESTMODUS`-badge naast de titel én een `.gl-v2-sg-notice.is-warning` bovenaan.

**Dossier** (detailpagina, sectiekaarten + `.gl-v2-detail-grid` zoals Leveranciers/DetailsV2):
overzicht, ondertekenaarstabel met per rij een ⋯-menu (herinnering / nieuwe link — enkel zolang de
service dat toelaat: dossier Open en partij Invited/Opened/Verified), documentenlijst met SHA-256
(afgekort, volledig in de tooltip), en de audit trail als tijdlijn (nieuwste bovenaan, rood puntje
voor afwijkingen, `details`-uitklap voor de event-data, hash rechts). Annuleren is een TYPE 2-modal
(4j) met verplichte reden — die komt letterlijk in de audit trail, dus geen TYPE 1-bevestiging
zonder invoer. Downloads lopen altijd via de service (hash-controle + `DocumentDownloaded`-event),
nooit rechtstreeks uit de tabel.

**Index**: tabbar als statusfilter (Alle / Ter ondertekening / Ondertekend / Gesloten, client-side
op `data-status`), klikbare rijen (`data-detail-url`, generiek in gl-v2-shell.js), zelfde
tablet-inklap (`.gl-v2-sg-col-collapsible`) als de contractenlijst.

**Alle labels op één plek: `Models/Signing/SigningLabels`.** Nederlandse teksten en badge-klassen
voor case-/partijstatus, regel, verificatiemethode, documentsoort en de ~40 eventtypes. De legacy
lijst Wijzigingsopdrachten gebruikt dezelfde klasse, zodat "Ter ondertekening" overal hetzelfde woord
is. Badge-tonen: Open = `is-attention`, Ondertekend = `is-positive`, Geweigerd/Verlopen =
`is-blocked`, Geannuleerd = `is-inactive`, Draft = `is-neutral`.

**De legacy lijst Wijzigingsopdrachten kreeg een minimale ingang, geen restyling.** Per rij: de
status toont het dossier ("Ter ondertekening (elektronisch)" / "Akkoord (elektronisch ondertekend)")
met een link naar het dossier, het actie-icoon `fa-file-signature` start of opent het dossier, en
een vergrendelde wijzigingsopdracht (dossier Draft/Open) toont een slotje i.p.v. het
bewerk-icoon — de server weigert bewerken/verwijderen sowieso (`ActiveSigningCaseAsync` in
`ProjectenController`), de knop verbergen is enkel de beleefde versie daarvan. Deze pagina blijft
legacy tot ze aan de beurt is in de gl-v2-migratie.

**De wijzigingsopdracht-PDF is nu QuestPDF (`Documents/ChangeOrderDocument`), niet meer
Rotativa.** Een getrouwe overzetting van `ChangeOrderPDF.cshtml` (dezelfde velden, dezelfde
prijsformule, hetzelfde papieren akkoordblok Voorwaarden/Datum/Handtekening) op
`GroupLnPdfDocument`, dat daarvoor twee kleine openingen kreeg: `PageSize` (virtual, hier staand
A4) en `FooterNote` (virtual; de werf-lijsten houden "Vertrouwelijk", het klantdocument toont zijn
referentie WO-{id}). Redenen: de signingmodule heeft een `byte[]` nodig zonder MVC-context of
wkhtmltopdf; het ondertekende document en het auditrapport (fase 2) worden ook QuestPDF; en de
klant moet op papier en digitaal exact hetzelfde stuk zien — daarom rendert ook de legacy actie
`ProjectenController.ChangeOrderPDF` nu via `ChangeOrderPdfBuilder`. De oude Razor-view staat er
nog als referentie en wordt nergens meer gerenderd. Nog visueel na te kijken in de browser (de
rooktest rendert wel, maar is niet bekeken).

## Projecten/UnitFormV2 — eenheid toevoegen én bewerken (design-handoff 16b + 16c)

`ProjectenController.AddUnit` en `.EditUnit` sturen in de gl-v2-lay-out door naar **één** view,
`Views/Projecten/Units/UnitFormV2.cshtml` — 16c's eigen regel: *"Nieuw gebruikt exact het formulier van 16b:
zelfde secties, zelfde volgorde, lege velden met voorbeeld-placeholders."* Wat verschilt (titel "Nieuwe
eenheid", knoppen "Eenheid aanmaken" + "Opslaan en nog een", de kopieerkaart bovenaan) hangt aan
`UnitFormV2Vm.IsNew`, niet aan een tweede pagina. De controllerlogica staat in een eigen
`ProjectenController.UnitFormV2.cs` (de klasse is daarvoor `partial` geworden — de 12k-regels-file
groeit niet verder); de legacy acties hebben enkel een `UseGlV2Layout`-doorschakeling gekregen en blijven
verder ongewijzigd (legacy POST's/views werken dus nog voor wie de oude lay-out gebruikt). Een
KOPPELING-pseudo-eenheid (`Units.IsLink`) houdt haar legacy formulier: `UnitFormV2Get` geeft dan `null`.

**Eén POST bewaart alles (`SaveUnitV2`) — dat is de echte structuurwijziging t.o.v. legacy.** Op de
legacy pagina belandden afwerkingsopties al bij het klikken via AJAX in de database
(`AddFinishingOption`/`RenameFinishingOption`/`RemoveFinishingOption`) — onmogelijk voor een eenheid
die nog niet bestaat, en strijdig met een "niet-opgeslagen wijzigingen"-badge. Nu staat alles in het
formulier en wordt bij "Opslaan" gesynchroniseerd (`SyncUnitFinishingOptionsV2`/`SyncUnitRoomsV2`/
`SyncUnitExecutionPlansV2`): een gepost id dat niet bij deze eenheid hoort wordt als nieuw behandeld; wat
er niet meer gepost wordt, wordt verwijderd (ook ruimtes, wat legacy nooit deed: een uit het formulier
gehaalde ruimte bleef daar in de database staan). Bouwwaarderegels **zonder** afwerkingsoptie (oudere
"basis"-invoer; de lijst telt ze nog apart mee, `UnitPriceV2`) worden nooit verwijderd — het formulier
toont ze niet als blok, dus het mag ze ook niet wissen; een korte melding onder Bedragen zegt dat ze
bestaan. De eenheid zelf wordt **over de bestaande BO heen** bijgewerkt (enkel de velden die dit
formulier bezit), zodat klant/verkochte bedragen/koppeling/betalingsgroep nooit stil gewist worden door
een verborgen veld dat hier niet staat. Bij een fout ná het aanmaken (afwerkingen/ruimtes/plannen) gaat de
gebruiker naar de bewerkpagina van de nieuwe eenheid, niet terug naar "nieuw" — daar zou een tweede POST
een dubbele eenheid maken.

**Rijen zonder AJAX: `<template>` + expliciete veldnamen.** Afwerkingsblok, bouwwaarderegel en ruimte
zijn partials (`_UnitOptionV2`, `_UnitCvRowV2`, `_UnitRoomRowV2`) met gegenereerde namen
(`FinishingOptions[key].ConstructionValues[key].Value`) i.p.v. `Html.BeginCollectionItem` — dezelfde
markup rendert server-side voor echte rijen én één keer in een `<template>` met de sleutels
`__OPT__/__CV__/__CV0__/__ROOM__`, die `gl-v2-projecten-unitform.js` per kloon vervangt. Elke collectie
draagt zijn eigen `….index`-hidden zodat willekeurige sleutels binden. Geen `BlankRoomRow`-achtige
roundtrips meer, en het werkt identiek voor een nog niet bestaande eenheid.

**Layout.** Links een klevende sectielijst (8b, "meescrollende sectielijst") die per sectie een live
badge toont (gekoppelde eenheden, `€ 975k`, aantal ruimtes, aantal documenten) en via een
`IntersectionObserver` de actieve sectie volgt; onder 1024px wordt dat een horizontale klevende balk.
Zes `.gl-v2-section-card`'s met het gedeelde 12-koloms `.gl-v2-section-grid`. Bedragen: links de
grondwaarde + afwerkingsblokken, rechts een **vaste prijsberekening** (`.gl-v2-unit-price`,
`position: sticky`) die live rekent op elke bedragwijziging (grond + bouw per afwerking, de
standaardafwerking als hoofdregel, overige afwerkingen eronder, + gekoppelde eenheden, totaal). De
scrollmodel: **het document scrolt**, niet een wrapper binnenin — `.gl-v2-app` heeft enkel `min-height:100vh`, dus een
intern `overflow-y:auto` scrolde nooit en liet de sticky sectielijst nergens aan kleven (eerste versie, door de gebruiker
gemeld: "het secties menu schuift niet mee"). Bovendien is `.gl-v2-body` `overflow:hidden` in de shell, en dat maakt van
de kaart een scrollcontainer die nooit scrolt: **elke `position:sticky` binnen `.gl-v2-body` is daardoor stuk** (dat
geldt ook voor toekomstige pagina's). Op deze pagina is `.gl-v2-body.is-full-height` daarom `overflow:clip` (zelfde
afknipping/afronding, maar geen scrollcontainer; drie-klassen-selector wegens de PageStyle-volgorde). Zo blijven de
sectielijst (nu met kaartachtergrond) en de actiebalk (`position:sticky; bottom:0`, ≥768px) in beeld. Onder 1024px
vervangt de **standaard `.gl-v2-tabbar`** (eerste kind van `.gl-v2-content`, klevend) de sectielijst; ≥1024px is die
tabbar verborgen. Ook rechtgezet na gebruikersfeedback: Bedragen en Indeling hebben dezelfde `max-width:1420px` als het
veldraster van Algemene info; het lege eenheidsblokje bij "Aandeel basisakte" (`GlV2NumberUnit` rendert het blok niet
meer zonder `Unit`, en het toont nu `/ N` zodra het project een aandelentotaal heeft) — dat was het "onzichtbare icoon";
Naam is `col-5` zoals Straat; `ph-cabinet` (Indeling) bestaat niet in Phosphor 2.1.2 → `ph-layout`. Alle andere iconen
van dit formulier zijn tegen de echte icoonlijst gecontroleerd. Niet in een browser gezien: de sticky-werking en de
tabbar-weergave.

**Bewust anders dan het mockup.**
- **Straat/Nr/Grondwaarde dragen geen "\*"**: `Units` kent ze niet als verplicht en bergingen/parkings
  hebben geen adres of eigen grondwaarde — een verplichting zou bestaande eenheden blokkeren bij hun
  volgende bewaring. Echt verplicht zijn naam, type en subtype (dat zijn precies de "3 verplichte
  velden" uit 16c's eigen actiebalk); de statusregel telt ze live en de validatie loopt op de knopklik
  (niet op het submit-event: AutoNumeric's `unformatOnSubmit` zou na een geblokkeerde submit de
  bedragvelden ongeformatteerd achterlaten).
- **Geen postcode-veld en geen "laatst opgeslagen 12:04 door …"**: `Units` heeft geen postcode-kolom en
  er wordt geen wijzigingsmoment bijgehouden. Het verkoopplan toont ook geen bestandsgrootte/datum;
  onder de leesbare naam ("Verkoopplan Lot 1.pdf") staat de opgeslagen bestandsnaam als "origineel".
- **Enter bewaart niet.** In dit lange formulier zou Enter in een tekstveld de éérste submitknop kiezen
  (dat is "Opslaan en naar …"); bewaren gaat enkel via de knoppen onderaan.
- **Verdieping is een keuzelijst** (Kelder … Verdieping 15), zoals het mockup laat zien, geen
  getalveld — de opgeslagen waarde blijft het bestaande `Units.Level` (int).
- **Kopiëren van een bestaande eenheid (16c)** herlaadt het formulier met `AddUnit?copyFrom=…` (type,
  grond-/bouwwaarden, oppervlaktes en indeling overgenomen met id's op 0; naam, verdieping, aandeel,
  adres, kadaster, EAN en watermeter blijven leeg) i.p.v. client-side te vullen: zo gaat de gekopieerde
  data door exact dezelfde renderroute als een bestaande eenheid.
- **"Opslaan en naar Lot 2"** = de eenheid die alfanumeriek volgt op de huidige in het project
  (`AlphanumComparator`, dezelfde volgorde als de lijst); `returnUrl` reist mee zodat de keten niet de
  vorige bewerkpagina als "terug" onthoudt.
- **Gekoppelde eenheden beheer je in het formulier (16b §5)**: "Ontkoppelen"/"Eenheid koppelen"
  hergebruiken `DetachUnitV2`/`AttachUnitV2` + de 16c-dialoog (`ModalAttachUnitV2`), die er nu een
  `returnUrl` bij hebben (lokale url, standaard nog steeds de lijst) zodat je terug op het formulier
  belandt. Ze herladen de pagina, dus met openstaande wijzigingen tonen ze eerst een toast "Sla je
  wijzigingen eerst op" i.p.v. ze stil weg te gooien.

**Nieuwe/uitgebreide gedeelde bouwstenen** (bedoeld voor hergebruik, niet pagina-specifiek):
- `Views/Shared/GlV2/_SelectList.cshtml` + `GlV2SelectListVm` — de **Basis**-keuzelijst (4h) voor een lijst
  die niet uit een enum komt (`GlV2Select` dekt enkel enums): expliciete `Name`/`Value`/`Items`,
  placeholder-staat, optionele lege optie ("Geen — dit is een hoofdeenheid"), groepskoppen
  (`.gl-v2-select-group-header`, 8f·3), niet-kiesbare opties, `Bare`-modus voor een tabelcel, extra
  `data-*` op de wrapper. Zelfde markup als `GlV2Select`, dus dezelfde JS.
- `gl-v2-shell.js`: `initGlV2Select(scope)` is nu **herhaalbaar** (`window.GlV2Select.init(scope)`,
  bedraadt enkel nog niet bedrade instanties via `data-gl-v2-wired`; de document-brede luisteraars staan
  er één keer) en delegeert de optieklik op het paneel; `window.GlV2Select.setItems(wrap, items, value,
  emptyText)` vervangt de opties van een afhankelijke keuzelijst (type → subtype) zonder herbedrading.
  Ook rechtgezet: **scrollen binnen een open lijst sloot die** (de `scroll`-luisteraar met capture-vlag
  ving ook het scrollen van het paneel zelf) — onzichtbaar bij korte lijsten, breekbaar voor de lange
  lijst van hoofdeenheden.
- `GlV2Text`: nieuwe ViewData `Required` (rode "\*" zonder `[Required]` op het model), `Help`
  (hinttekst onder het veld) en `Mono` (cijfer-/codevelden: kadaster, EAN — `.gl-v2-field-input.is-mono`,
  8f "monospace"). `GlV2Currency`: `Required` en `Help`. `.gl-v2-col-2` toegevoegd aan de kolomhelpers.
- Bestaand hergebruikt: `GlV2NumberUnit` (aandeel `/ 1.000` met live "nog X te verdelen", m²),
  `GlV2ReadOnlyValue` (status), `.gl-v2-modal-confirm` (niet-opgeslagen wijzigingen, afwerking
  verwijderen), `.gl-v2-icon-btn.is-warning` (rij-verwijderknoppen, zelfde ernstniveau als bij
  bijbestellingen), `.gl-v2-form-actionbar`. Het "niet-opgeslagen wijzigingen"-recept (badge +
  Annuleren/topbar-terug onderscheppen) is overgenomen uit `Klanten/EditProjectV2`; de modals staan in de
  body, niet in `@section PageScripts` (zie de EditContractV2-follow-up: daarbuiten hangen geen
  `--gl-v2-*`-tokens).

**Niet gecontroleerd in een browser.** Gebouwd en gecompileerd (Razor + C# zonder fouten) en de JS is
syntactisch gecontroleerd, maar de pagina is niet doorlopen in een draaiende app (de site vereist
Entra-aanmelding + database). Eerste dingen om na te lopen: de scrollspy/sticky sectielijst binnen de
interne scroller, het opslaan met een nieuw afwerkingsblok + nieuwe ruimte, en de koppeldialoog vanuit het
formulier.

### Constructieprijs: één rekenregel, gelijk aan de publieke site (`ServiceCore.Helpers.UnitPricing`)

Domeinregel (bevestigd): een eenheid heeft **altijd een grondwaarde** en **één of meerdere constructieprijzen**;
**afwerkingen zijn optioneel** — verkoop je dezelfde woning afgewerkt of casco (of anders), dan is elke afwerking
een **volledig alternatief** met haar eigen constructieprijzen. Constructieprijzen buiten én binnen afwerkingen
bestaan niet naast elkaar. WWWCOPRO (`Projects/Detail.vbhtml`, de vanaf-prijs in `BlogController.vb`,
`Service/ProjectService.vb`) rekende al zo; CPMCore niet:
- **Zonder afwerkingen:** grond + alle constructieprijzen samen.
- **Met afwerkingen:** grond + de constructieprijzen van die ene afwerking; **vanaf** = de goedkoopste, "afgewerkt" =
  de duurste. Regels zonder afwerking tellen dan niet mee (zoals op de publieke site).

Vóór deze pas had CPMCore drie afwijkende varianten: de eenhedenlijst (`UnitPriceV2`: grond + regels zonder
afwerking, "vanaf/afgewerkt" uit de kleinste/grootste *losse regel*), de koppeldialoog (enkel regels zonder afwerking,
dus € 0 bij een eenheid met afwerkingen) en de projecttotalen `ProjectService.GetProjectSalesData`
(`ValueForSale`/`StartingPrice` telden ALLE regels op, dus alle afwerkingen samen). Nu rekenen ze allemaal via
`UnitPricing.Compute(...)` (unit tests: `ServiceCore.Tests/UnitPricingTests.cs`): de lijst (Price/From = goedkoopste
afwerking, Finished = duurste), de koppeldialoog (bouwwaarde = Price − grond), de eenheidsrijen op Projecten/Detail(V2)
(`Vraagprijs` = enkel grond bij afwerkingen, `Afwerkingen` = naam + **totaal** per afwerking i.p.v. één losse regel —
de views tellen `Vraagprijs + Cost` op en bleven ongewijzigd) en `ValueForSale`/`StartingPrice`. Verkochte eenheden
blijven op `ValueSold` rekenen. 

**Standaardafwerking:** waardecijfers rekenen met de afwerking die als standaard (`IsDefault`) is aangeduid — zo
rekenen ook de budgetten — en vallen zonder aangeduide standaard terug op de goedkoopste
(`UnitPricing.Result.Standard`). `ValueForSale` en `Price` in de eenhedenlijst (dat voor totalen/kaarten dient)
gebruiken die; "vanaf" blijft de goedkoopste afwerking en "afgewerkt" de duurste. `StartingPrice` blijft de
goedkoopste (het is een vanaf-prijs). De legacy layout (`EditUnit` met `EnsureDefaultFinishingOption`) blijft
bewust ongemoeid: die gaat binnenkort uit werking.


**Gevolg voor het eenheidsformulier:** een eenheid **zonder** afwerkingen toont haar constructieprijzen los onder de
grondwaarde ("BOUWWAARDE") — ook een nieuwe eenheid begint zo, niet meer met een verplichte "Afgewerkt"-afwerking (dat
zou elke nieuwe eenheid voor de publieke site een eenheid "met opties" maken). Posten: `BaseConstructionValues[…]`.
"Afwerking toevoegen" verhuist die regels naar de eerste afwerking (name-attributen worden herschreven, ids blijven,
dus geen dataverlies); verwijder je de laatste afwerking, dan gaan de regels terug naar de basis. `EditUnit` (V2)
roept `EnsureDefaultFinishingOption` niet meer aan. **Let op:** de legacy `EditUnit` doet dat nog wel — een eenheid
zonder afwerkingen die daar geopend wordt, krijgt alsnog een "Standaard"-afwerking.

### Projecten/DetailCoordinatieV2 — coördinatie: schijven, regie of beide (design-handoff punt 18, 18a/18b)
`ProjectenController.DetailCoordinatie` vertakt via de gebruikelijke `UseGlV2Layout`-ternary naar
`DetailCoordinatieV2.cshtml` (+ partials `_CoordinatieV2Schijven/Regie/Facturen/Settings/Modals`); de legacy view blijft
staan en deelt met de V2 enkel `BuildCoordinatieModel`. Model: `ProjectCoordinatieModel.GlV2` (`DetailCoordinatieV2Vm`),
alle bedragen **excl. btw** (zoals het mockup: "€ 25.812,50 excl. btw"). Code staat in de partial
`ProjectenController.CoordinatieV2.cs`, zoals het eenheidsformulier.

**Eén pagina, het contracttype bepaalt de kaarten (18a §1).** Chip in de topbar (`SCHIJVEN` / `REGIE` / `SCHIJVEN + REGIE`).
Tabs (`.gl-v2-tabbar`: Overzicht · Schijven n · Regie u · Facturen n) bestaan enkel bij beide types en schakelen kaarten
aan/uit (hash `#regie` enz. bewaart de tab over een herlaad); bij één type is er geen tabbar en geen Facturen-lijst (18b:
"Geen tabs"). De tabbar is het letterlijke eerste kind van de pagina, het Phone-menu komt erna (zie de Klanten/DetailV2-fix
hierboven). KPI's via de gedeelde `_KpiStrip`, 4 kaarten bij beide types / schijven, 3 bij enkel regie; "Voortgang" en
"Openstaand" (die in de oude pagina samenvielen) zijn weg.

**Schijven (18a §3).** Status i.p.v. een lege kolom Factuur: `GEFACTUREERD` (badge + factuurnummer als link, niet meer aan te
vinken) of `TE FACTUREREN`. Het mockup kent ook `NOG NIET BEREIKT`; dat is bewust niet gebouwd — het zou een koppeling tussen
schijf en bouwfase vragen die nergens bestaat, en een open schijf blijft dus altijd aanvinkbaar. De verloopbalk
(`.gl-v2-co-seg`: gefactureerd · geselecteerd · nog te factureren) rekent in % van de som van de schijven (minstens 100), zodat
een totaal ≠ 100 % zichtbaar is i.p.v. verdoezeld. Schijven bewerk je **op de kaart** (Schijf toevoegen, ⋯ → Bewerken /
Verwijderen, TYPE 2/TYPE 1-modals), niet in de instellingen: een gefactureerde schijf kan niet gewijzigd of verwijderd worden
(uitgeschakelde menu-items, §7) en de server dwingt dat ook af.

**Regie (18a §4/§5/§7).** Invoerrij met labels boven de velden (`_SelectList`, `_DateField`, uren met eenheid, verplaatsing,
omschrijving) en het tarief eronder als live regel. **Verplaatsing = schakelaar + km + potlood**: aan = de standaardafstand
heen en terug (2 × `ProjectDistanceKm`), uit = geen, potlood = een afwijkende afstand voor die ene prestatie
(`travelKm` wordt dan het ingevulde getal); een gouden stip (`.gl-v2-co-dot.is-custom`) in de tabel verraadt afwijkende km's.
Oudere rijen zijn met de opgeronde afstand opgeslagen (`Math.Ceiling`) en tellen dus ook als standaard. "Factureren t/m"
(chips Vandaag · Einde vorige maand + datumveld) selecteert alle open prestaties tot die datum. De vijf recentste open
prestaties staan open, de rest achter "Toon n oudere prestaties"; gefactureerde prestaties zitten per factuur ingeklapt.
Na een toevoeging/verwijdering herlaadt de pagina (tab + toast via `sessionStorage`): KPI's, tab-tellers en totalen kloppen dan
vanzelf zonder dat de JS ze allemaal apart moet bijhouden.

**Uurtarieven zijn ten allen tijde aan te passen voor wat nog niet gefactureerd is** (bewust anders dan het mockup, dat ingevoerde
prestaties hun oude tarief laat houden). Een open prestatie rekent altijd met het *actuele* projecttarief van de medewerker;
het tarief wordt pas bij het factureren vastgelegd in `ProjectRegieUur.HourlyRateInvoiced` (migratie 050, met backfill van wat al
gefactureerd was). Gefactureerde prestaties tonen dat vastgelegde tarief, dus een tariefwijziging raakt nooit een reeds
gefactureerd bedrag — waar de oude pagina beide live opzocht. Toegang: "Uurtarieven" in de Regie-kaart opent het instellingenpaneel
op de tarieven. Later kan hier een indexeringsvoorstel voor lonen bovenop (het tarief per medewerker blijft één waarde per project).

**Eén donkere selectiebalk (18a §6, `.gl-v2-co-selbar`).** `position: sticky` onderaan de pagina, `--gl-v2-ink` als achtergrond;
telt aangevinkte schijven en de door de periode geselecteerde regie op en maakt er via `MakeCoordInvoice` **één** conceptfactuur
van (schijflijnen, één lijn per medewerker, één km-lijn, prestatiebijlage). Op gsm zweeft de balk boven de vaste groene
actiebalk (`--gl-v2-qa-bar-h`). `MakeCoordInvoice` factureert enkel wat nog niet gefactureerd is (de oude schijfactie deed
die controle niet). Zonder coördinatiebedrijf of bouwheer toont de pagina de reden (`InvoiceBlockedReason`) i.p.v. stil niets
te doen.

**Instellingen als zijpaneel (18b, `.gl-v2-co-drawer`) — het eerste zijpaneel van gl-v2.** Rechts, 440px, volledig scherm op
gsm; eigen backdrop, Escape, focusval en terugkeer van de focus. Bevat: contracttype (drie keuzekaarten, radio's), coördinatiebedrijf
(`_SelectList`), contractbedrag (enkel bij schijven), uurtarief per medewerker (goud + "aangepast · terug naar € 85,00" wanneer
het afwijkt van het standaardtarief van het facturatiebedrijf, `GetIssuerCompanyDefaults`), medewerker toevoegen uit de vaste
lijst, km-vergoeding, de verplaatsing (VAN/NAAR, read-only) en de factuurreferentie. Opslaan is een gewoon formulier naar
`SaveCoordinatieInstellingenV2` en raakt de schijven niet aan; het bestaande bedrag blijft staan als het veld verborgen was
(`UpsertCoordinationContract(overwritePrice: false)`) en de afstand wordt enkel herberekend bij een ander coördinatiebedrijf of
zolang er geen is (niet bij elke opslag: dat is een externe routeaanvraag). Niet gebouwd omdat er geen veld voor bestaat:
regiebudget/plafond en de keuze "heen en terug / enkel".

**De bug "schijven staan niet als gefactureerd" (project 68, factuur 1033) en de fix.** Oorzaak: `CoordinatieInstellingen` (POST)
gaf per schijf enkel Omschrijving en Percentage aan `SaveContractSlices` door, zonder Id. Die service behandelt een schijf zonder Id
als nieuw en verwijdert alle bestaande — elke opslag van de instellingen (bv. om een tarief aan te passen) zette dus alle
schijven zonder `InvoiceId` terug. Fixes: (1) de Id wordt nu meegegeven; (2) `SaveContractSlices` verwijdert een gefactureerde
schijf nooit meer, wat er ook gepost wordt; (3) het nieuwe paneel raakt de schijven niet aan; (4) `_migrations/051_HerstelSchijfFactuurkoppeling_Project68.sql`
zet de koppeling voor project 68 terug via de factuurtekst `Projectcoördinatie – <omschrijving> (<%>)`. Daarnaast zegt de pagina
zelf wanneer er facturen van het coördinatiebedrijf op het project staan die aan geen enkele schijf hangen (melding op de
Schijven-kaart; `NIET GEKOPPELD` in Facturen) en biedt ⋯ → **Factuur koppelen** / *Koppeling verwijderen* een handmatige uitweg.

**Export.** Eén Excel-bestand (`ExportCoordinatieExcel`, ClosedXML) met een blad per gebruikt contracttype, i.p.v. de client-side
DataTables-export die enkel de schijventabel meenam. Geen pdf (de legacy pagina had er enkel een voor de schijventabel).

**Mobiel (<768px).** Zelfde markup, andere weergave: elke tabelrij wordt een kaart (`data-label` geeft een kleine kop), zodat er
geen tweede, gekloonde lijst hoeft te bestaan die met filters en selectie mee zou moeten. Modals TYPE 2 zijn volledig scherm
(`modal-fullscreen-md-down`), TYPE 1 blijft een sheet.

## Projecten/DetailDocsV2 — documenten van een project (design-handoff 17a t/m 17e)

**Soort document (nov. 2026).** De oude kolom `ProjectDocs.Type` (`BOCore.ProjectDocType`: Attest, Gaskeuring, Bouwvergunning, ...) is nooit weggeweest, maar had in V2 geen plek meer. Nu: `DocumentRules.DocTypeOptions`/`DocTypeName`; `DocRow`/`DocDetail` dragen `DocType` + `DocTypeName`; de lijst toont de soortnaam als eerste deel van de grijze regel onder de naam (`gl-v2-dd-doc-sub`), het paneel een regel "Soort" onder Gegevens, het zoeken vindt ook op soort. Het bewerkvenster (`gl-v2-dd-ed-type`) en het uploadvenster (`gl-v2-dd-up-type`, enkel bij een nieuw document) hebben de keuzelijst "Soort document" (`docType`). **Publieke site:** WWWCOPRO leest `Type = 1` (Verkoopsdocument) zonder klant, dus type 1 is niet kiesbaar bij upload en bij bewerken enkel voor een goedgekeurd, ongekoppeld document in de map Verkoop (`DocumentRules.CanBeSalesType`, server-side); een bestaand type 1 blijft staan. Een formulier zonder `docType` laat het type ongewijzigd (`""` = geen soort).

`ProjectenController.DetailDocs` schakelt in de gl-v2-lay-out door naar `Views/Projecten/Docs/DetailDocsV2.cshtml`
(actielogica in de partial `ProjectenController.DocsV2.cs`, de legacy pagina/acties blijven onaangeroerd). **Eén
pagina voor vijf mockups**: 17a (mappen, koppelingen, revisies, delen in één scherm), 17b (uploaden als revisie,
dezelfde kaart op elke detailpagina, wat de klant ziet), 17c (keuringen per eenheid), 17d (contracten per klant
met ondertekening), 17e (offertes per leverancier). Wat verandert is niet de pagina maar de **kolomset en de
groepering van de gekozen map** (`DocumentFolders.ViewKind`: `default | keuringen | contracten | offertes`) —
17c's eigen regel 2: "kolommen wisselen met de map".

### Het model — "één document, veel plaatsen" (17a §1-§5)
Migratie `_migrations/049_DocumentenModel.sql` (handmatig uit te voeren, strikt additief, idempotent), entiteiten
in `DALCore/Models/Documenten.cs` + `cpmRunningContext.Documenten.cs`, logica in `ServiceCore/Documents/`
(`DocumentService` = lezen + `.Write.cs`, `DocumentRules` = pure regels, getest in
`ServiceCore.Tests/DocumentServiceTests.cs` op EF-InMemory):

| Tabel | Rol |
|---|---|
| `ProjectDocs` (uitgebreid) | **Het document.** Blijft de bron voor de publieke site. Kreeg `FolderId, DocumentNumber, AuthoredBy, Status, ExpiresOn, ShareAllBuyers, Perceel, RelatedDocumentId, CurrentRevisionId` + audit. |
| `DocumentFolders` | Vaste mappen per bedrijf (Plannen, Verkoop, Contracten, Offertes & bestellingen, Keuringen & attesten, Verzekeringen, Correspondentie, Overige) + `ViewKind`. |
| `DocumentRevisions` | Bestandsversies (A, B, C …). Enkel de **huidige goedgekeurde** is zichtbaar in de portalen; `UploadedByKind` (intern/klant/leverancier/extern) is er al voor de portalen. |
| `DocumentLinks` | 0-n koppelingen naar **eenheid, klant of leverancier** (check-constraint: precies één) mét `SharedInPortal` per koppeling — 17a §4 "zichtbaarheid is per doelgroep én per koppeling". Nooit kopieën: het compromis van Lot 1 is één bestand bij project, Lot 1 én Fam. Vermeulen. |
| `DocumentSignatures` | Ondertekening per partij (initialen, geopend/getekend, `Method` itsme/manueel). |
| `DocumentRequests` | Verwachte/aangevraagde documenten **zonder bestand** ("Ontbreekt", "Aangevraagd", "Niet vereist") — 17a §5 en 17c. |
| `DocumentTemplates` | Sjabloon per projecttype (nieuwbouw: EPC, elektriciteit, PID, gas, EPB-startverklaring) waaruit `GenerateExpected` per **hoofdeenheid** de verwachte documenten aanmaakt (idempotent via unieke index). |

Status van een document (`DocumentStatus`): concept → ter goedkeuring → goedgekeurd → getekend; daarnaast
ter ondertekening, en voor offertes ingediend / gegund / niet gegund. Vervaldatum geeft de afgeleide toestanden
"vervalt dd/MM" (≤ 90 dagen) en "vervallen".

### Wat de publieke site (WWWCOPRO) mag blijven zien — de belangrijkste veiligheidsregel
`WWWCOPRO` leest `ProjectDocs where ClientAccountId is null and Type = 1 (Verkoop)`. Daarom houdt
`DocumentService.SyncLegacyColumns` de oude kolommen bewust in sync:
- `ClientAccountId` = de eerste klantkoppeling → **een klantdocument belandt nooit op de website**;
- `Type = 1` wordt enkel gezet voor een **goedgekeurd, niet-gekoppeld** document in de map Verkoop
  (`DocumentRules.LegacyTypeAfterChange`); een concept of ter-goedkeuring-revisie lekt dus niet;
- een nieuwe revisie vervangt `Filename` pas als ze **goedgekeurd** is: de website blijft de huidige versie tonen;
- verliest een oud klantdocument zijn laatste klantkoppeling, dan gaat `Type` op null (anders zou het als brochure
  op de site verschijnen);
- documenten die de oude pagina of een import zonder map/revisie aanmaakte, krijgen bij het openen van het overzicht
  alsnog een map en revisie A (`EnsureLegacyRows`), inclusief een klantkoppeling als `ClientAccountId` gevuld was.
De oude kolommen `Filename`, `ClientAccountId`, `Type` blijven dus geldig; niets werd hernoemd of verwijderd.

### Pagina (17a)
- **Map-rail** (212px, sticky) met vaste mappen + de **slimme lijsten** "Ter goedkeuring", "Vervalt binnen 90 d",
  "Ontbreekt" en "Gedeeld in portaal" — 17a: "ze tellen mee, je sleept er niets in". Mappen/lijsten zijn gewone links
  (server-side filter, tellers kloppen altijd); zoeken, de koppelchips (Alles/Project/Eenheden/Klanten/
  Leveranciers), "Zichtbaar voor" en de eenheid-/perceelkeuze filteren client-side op `data-*` van de rijen.
- Tabel volgens de lijststandaard (zelfde chroom als `Projecten/DetailUnitsV2`): groepskoppen inklapbaar,
  rijklik opent het paneel, ⋯-menu per rij. Zichtbaarheid = drie vakjes (intern altijd · klantportaal ·
  leveranciersportaal, gestippeld = niet gedeeld) + legende. Een verwacht document is een stippellijn-rij.
- **Detailpaneel** rechts (372px inline ≥1200px; daaronder een zijblad zoals 15b, op gsm volledig scherm). Het is een
  server-gerenderd fragment (`DocumentPanelV2`/`DocumentRequestPanelV2`): gegevens, gekoppeld aan (chips met ✕ +
  "Koppelen"), revisies (goedkeuren/afwijzen), ondertekening (17d), prijsvergelijking (17e), gedeeld met
  (per doelgroep en per leverancierskoppeling een schakelaar). Met open paneel verdwijnen de secundaire kolommen
  (`.gl-v2-dd-col-secondary`) zodat de lijst niet horizontaal scrolt.
- **Mobiel/tablet:** de rail wordt een horizontale chipstrook; op tablet blijven Document · Status · acties over
  (`.gl-v2-dd-col-collapsible`, zelfde recept als de eenhedenlijst).

### Uploaden als revisie (17b)
De dialoog vraagt eerst **"Wat is dit?" — nieuw document of nieuwe revisie van …** (een bestaand document óf een
"ontbreekt"-document). Bij een revisie worden nummer, koppelingen en delen overgenomen en toont de dialoog enkel
datum, vervaldatum, opmerking en status. Bij een verwacht document (`requestId`) worden map, eenheid, leverancier
en vervaldatum (`ExpiryYears`) uit de aanvraag genomen en wordt de aanvraag "ontvangen". **Koppelen stelt voor wat
logisch volgt**: koppel je Lot 1, dan vraagt het of de koper (Fam. Vermeulen) ook gekoppeld moet worden. Een
document van een klant/leverancier (`UploaderKind` ≠ intern) komt binnen als **"ter goedkeuring"** en wordt pas na
goedkeuring huidig — behalve offertes, die tellen meteen (17e §2, "v2 van 2").

### Keuringen (17c), contracten (17d), offertes (17e)
- **Keuringen**: groepen per eenheid (koper eronder) met dekkingsbalk "2 / 4"; kolommen verantwoordelijke · vervalt ·
  zichtbaar. Verwachte documenten komen uit het sjabloon (`Genereer verwachte documenten`); "Document aanvragen"
  stuurt een e-mail (`IEmailSender`) en zet het op "Aangevraagd"; "Herinnering sturen" idem.
- **Contracten**: groepen per klant met de eenheid als kolom; ondertekening vervangt revisie (initialen, gevuld =
  getekend, gouden stippellijn = wacht, "1 / 3 getekend"). Een getekend document — of eentje met een geplaatste
  handtekening — is **bevroren**: `DocumentService.Upload` weigert dan een nieuwe revisie. Zijn alle partijen
  getekend en hangt het document aan precies één eenheid en één klant, dan gaat de eenheid van "optie" naar
  "verkocht" (`ApplySignedEffects`; nooit als de eenheid aan een andere klant hangt).
- **Offertes**: groepen per leverancier, perceel- en bedragkolom, twee offertes voor hetzelfde perceel worden in het
  paneel vergeleken, **Gunnen** zet de andere ingediende offertes van dat perceel op "niet gegund".

### Herbruikbare kaart (17b "één kaart, overal") en portaalmodel
`Partials/_DocumentsCardV2` (+ `DocumentCardV2`, `DocumentService.GetCard`) is dezelfde kaart voor project,
eenheid, klant en leverancier: tabs **Rechtstreeks** / **Ook via project** (op een klant: via zijn eenheden; op een
eenheid: projectdocumenten in Verkoop/Keuringen en documenten van de koper), bij leveranciers met projectkolom.
`DocumentService.GetPortalDocuments` is de leesmodel-kant van de latere portalen (klant: "mijn woning" / "het
project"; leverancier: gedeelde documenten met revisieletter + open aanvragen om te uploaden) — enkel de
**huidige goedgekeurde** revisie van **gedeelde** documenten. De portalen zelf zijn niet gebouwd.

### Rechten
Alle actienamen bevatten "Document": `PermissionResolver` koppelt ze aan `ProjectsDocuments` (GET = lezen,
POST = schrijven, "Delete"/"Remove" = verwijderen) zonder extra attributen.

### Bewuste afwijkingen van het mockup (en wat er niet is)
- **Geen itsme-koppeling:** een handtekening wordt handmatig geregistreerd ("Getekend"-knop, `Method = manueel`);
  `DocumentSignatures.Method = 'itsme'` en de kolommen zijn er klaar voor.
- **Geen bestelbon-PDF:** "Gunnen" maakt een verwacht document "Bestelbon …" in dezelfde map; het genereren van de
  PDF ontbreekt.
- **"Vergelijken" (v1 ↔ v2) is geen bestandsvergelijking:** bij offertes toont het paneel de bedragen en het verschil
  per revisie; voor andere documenten is er geen vergelijkknop.
- **Herinneringen per e-mail gebeuren op klik**, niet automatisch "30 dagen voor de deadline, dan wekelijks": de
  velden (`ReminderDaysBefore`, `LastReminderDate`) liggen klaar voor een latere achtergrondtaak.
- Kolomsets per map zijn vast per `ViewKind` (17c: "instelbaar door een beheerder" is niet gebouwd).
- Verwijderen haalt de bestanden **niet** uit de storage (zoals de legacy pagina).
- De legacy modal `_ModalAddDoc`/`Docs` blijft enkel voor de oude lay-out.

### Projecten/ChangeOrderSignV2 en de publieke ondertekenpagina (sept 2026)
Aanvulling op "Projecten/DetailDocsV2": een wijzigingsopdracht digitaal laten ondertekenen zonder klantportaal.
- **Intern** (`ProjectenController.ChangeOrderSign.cs`, `Views/Projecten/ChangeOrders/ChangeOrderSignV2.cshtml`, gl-v2, kaarten zoals het eenheidsformulier):
  samenvatting van de opdracht (bedragen incl. btw uit `ChangeOrderBO.Totaal` + btw-percentage van het project), lijst ondertekenaars met
  status (wacht/geopend/getekend, referentie) en "Link opnieuw sturen" (nieuwe token, de vorige vervalt), en het verzendformulier
  (naam + e-mail per ondertekenaar, meerdere mogelijk). Zodra iemand getekend heeft, kan de groep niet meer gewijzigd worden.
  Ingang: icoon "Digitaal ter ondertekening sturen" in `Klanten/Partials/ChangeOrders`; de pagina forceert de gl-v2-lay-out.
- **Publiek** (`SigningController`, `Views/Ondertekenen/Signing/*`): bewust GEEN BaseController en geen gl-v2-shell — eigen, lichte pagina die op elk toestel
  werkt. Token in het pad (`/ondertekenen/{token}`), `no-store`/`noindex`/`no-referrer`, het PDF loopt via onze server (same-origin iframe).
  Stappen: lezen → code aanvragen (mail) → code + volledige naam + aangevinkte akkoordtekst → ondertekenen. Foutmeldingen zijn algemeen
  (geen onderscheid tussen onbekende en verlopen token buiten "verlopen").
- **Beveiliging**: token = 32 willekeurige bytes, enkel SHA-256 bewaard; code 6 cijfers per token gezouten gehasht, 10 min geldig, max. 5 pogingen,
  max. 5 codes per uur; link standaard 30 dagen geldig (na tekenen 90 dagen om het ondertekende PDF op te halen); vaste-tijd-vergelijking.
- **Bewijs**: naam, tijdstip, IP (+ eerste X-Forwarded-For), user-agent, exacte akkoordtekst, SHA-256 van het verstuurde PDF, referentie WO-…; het
  ondertekende PDF (`ChangeOrderPDF.cshtml` met handtekeningblok) komt als nieuwe huidige revisie; het document is bevroren; `ChangeOrder.DateAgreement`
  wordt gezet. Een wijzigingsopdracht wijzigt nooit de verkoopstatus van een eenheid (`ApplySignedEffects` slaat `ChangeOrderId`-documenten over).
- **Juridisch niveau**: eenvoudige elektronische handtekening (methode `email-otp`); zie docs/archive/JURIDISCH_ELEKTRONISCH_ONDERTEKENEN.md. itsme = later via een aanbieder.

## Telefoon-/gsm-voorvoegsel + validatie op telefoon/gsm/e-mail — project-wijd (sept 2026)
Elk `GlV2Telefoon`-/`GlV2Gsm`-veld toonde een vast, niet-bewerkbaar `+32`-label: geen andere landcode
mogelijk, en het label werd nergens opgeslagen (de DB kende enkel de cijfers). Gevraagd: een
bewerkbaar voorvoegsel dat mee opgeslagen wordt, plus "voor zover mogelijk" geldigheidscontrole op
telefoon/gsm/e-mail, altijd zichtbaar, volgens dezelfde regels als het Foutoverzicht (punt 24)
hierboven.

### Opslagformaat — geen migratie
Het voorvoegsel komt niet in een eigen kolom (dat had een nieuwe kolom per telefoon-/gsm-veld
betekend, verspreid over `ClientAccount`, `ClientContacts`, de Leveranciers-viewmodellen — een grote,
onnodige blast radius). In plaats daarvan wordt het onderdeel van dezelfde bestaande NVARCHAR-tekst:
`"+32 495123456"` i.p.v. enkel `"495123456"`. Eén gedeelde plek kent dat formaat:
`BOCore.BO.Validators.GlV2PhonePrefixes` (`Split`/`Combine`/`IsValid`, plus de landcodelijst zelf —
10 landen, digit-bereik per land, "voor zover mogelijk"-benadering, geen volwaardige
libphonenumber-validatie). Een bestaand record zonder `+` (elk record van vóór deze feature) leest
als `+32` + de volledige waarde — ongewijzigd gedrag, niets hoeft gemigreerd te worden.

### `GlV2Telefoon.cshtml`/`GlV2Gsm.cshtml` — drie velden, één post
Het editortemplate rendert nu drie elementen in de veldbox: een echte `<select>` met de landcodes
(`data-role="phone-prefix"`), een zichtbaar nummerveld (`data-role="phone-number"`, enkel het
cijferdeel) en een verborgen input die de eigenlijke naam/waarde draagt (`data-role="phone-value"`,
dit is wat effectief post't). `initGlV2PhoneFields()` (nieuw, `gl-v2-shell.js`, shell-breed geladen
dus elke pagina krijgt dit gratis) voegt bij elke wijziging prefix+nummer samen in de verborgen
input en werkt de `tel:`/`sms:`-actielink bij. Voor een NA het laden dynamisch toegevoegde rij (bv.
"+ Mede-eigenaar toevoegen") roept de pagina zelf `window.GlV2Phone.init(rowEl)` aan — zelfde
conventie als `window.GlV2Select.init(scope)` — gedaan in `gl-v2-klanten-editproject.js`,
`gl-v2-klanten-addclient.js`, `gl-v2-klanten-form.js` en `gl-v2-leveranciers-form.js` op elke plek
die een contact-/mede-eigenaar-/afdelingsrij toevoegt.

### Validatie — twee onafhankelijke, best-effort kopieën
- **Server**: `[GlV2Phone]` (`BOCore.BO.Validators.GlV2PhoneAttribute`, gebruikt
  `GlV2PhonePrefixes.IsValid`) op `ClientAccountBO.Phone/Cellphone`, `ClientContactBO.Phone/Cellphone`,
  `ClientFormViewModel.Phone/Cellphone`, `ContactInputViewModel.Phone/Mobile` (Klanten) en
  `SupplierFormViewModel`/`DepartmentInputViewModel`/`ContactInputViewModel.Phone/Mobile`
  (Leveranciers). `[EmailAddress]`/`<EmailAddress>` op elk e-mailveld dat dit nog niet had
  (`ClientAccountBO.Email/InvoiceEmail`, `ClientContactBO.Phone`-buren waren al gedekt). Een bare
  attribuut zonder eigen `ErrorMessage` krijgt de gedeelde Nederlandse boodschap via
  `DutchRequiredMessageProvider` (CPMCore) — dat bestand deed dit al voor `[Required]`, nu ook voor
  `EmailAddressAttribute`; `GlV2PhoneAttribute` draagt zijn eigen standaardboodschap al in de
  constructor (geen aparte provider-regel nodig). Leeg = geldig voor beide — verplicht-zijn blijft
  een losse regel.
- **Client**: `data-gl-v2-format="email"`/`"phone"` + `data-gl-v2-format-message="…"` op het
  `.gl-v2-field`-element (elk GlV2Email/GlV2Telefoon/GlV2Gsm-template zet dit zelf). Nieuw in
  `gl-v2-error-summary.js`: `collectFieldErrors()` (vervangt het vroegere
  `collectRequiredFieldErrors()`) checkt per veld eerst verplicht/leeg, en — enkel als het veld niet
  leeg is — het format via `FORMAT_CHECKERS.email`/`.phone` (eigen digit-bereiktabel, moet
  handmatig in sync blijven met `GlV2PhonePrefixes.All`: geen gedeelde bron mogelijk over de
  C#/VB ↔ JS-grens heen). Altijd getoond zodra een waarde ingevuld maar ongeldig is, ook voor een
  niet-verplicht veld — exact de vraag ("dit moet altijd worden weergegeven").

### Bewuste keuzes / wat dit niet doet
- Geen volwaardige internationale telefoonvalidatie (geen libphonenumber-afhankelijkheid) — een
  digit-telbereik per land is "voor zover mogelijk", een geldig nummer met een ongebruikelijke
  lengte kan in theorie onterecht afgekeurd worden.
- De landcodelijst (10 landen) is niet uitputtend; een onbekend `+`-voorvoegsel (niet in de lijst)
  krijgt een ruime algemene marge (6-15 cijfers) i.p.v. afgekeurd te worden.
- Enkel de pagina's die `GlV2Telefoon`/`GlV2Gsm`/`GlV2Email` gebruiken zijn aangepast (Klanten
  Create/Edit/AddClientAccount/EditProject + hun mede-eigenaar-/contact-/projectcontact-rijen,
  Leveranciers Create/Edit + hun contact-/afdelingsrijen) — niet elke `Email`/`Phone`-property in de
  hele oplossing (bv. gebruikersbeheer, facturatie-partijzoeker, contractor-uitnodigingen blijven
  buiten deze ronde).

## Follow-up — native e-mailvalidatie blokkeerde het foutoverzicht, Documenten-vakhoogte écht opgelost, activiteiten-chips, automatische facturatiebedrijven-koppeling, Nieuws uit het projectmenu (sept 2026)

### `novalidate` ontbrak op de Klanten-/Leveranciers-/EditContractV2-formulieren
Na het bouwen van de telefoon-/gsm-/e-mailvalidatie hierboven bleek op `AddClientAccountV2` dat een
ongeldig e-mailadres NIET de eigen foutensamenvatting (punt 24) toonde, maar de kale, browser-eigen
tooltip ("Gebruik een '@' in het e-mailadres..."). Oorzaak: `GlV2Email.cshtml` gebruikt
`type="email"`, en zonder `novalidate` op het `<form>`-element voert de browser zijn EIGEN
constraint-validatie uit vóór het `submit`-event ooit afgaat — bij een ongeldige waarde annuleert de
browser de submit en toont zijn eigen tooltip, waardoor `gl-v2-error-summary.js`'s eigen
`submit`-listener (en dus de hele punt-24-kaart) nooit aan de beurt komt. `Projecten/EditV2`,
`ToevoegenV2` en `UnitFormV2` hadden dit destijds al correct (`novalidate = "novalidate"` op hun
`Html.BeginForm`), maar de latere Klanten-/Leveranciers-gl-v2-formulieren (gebouwd vóór de
telefoon/e-mail-ronde, dus zonder een `type="email"`/`type="tel"`-veld om dit zichtbaar te maken)
hadden het nooit gekregen. Nu overal toegevoegd: `AddClientAccountV2`, `Klanten/CreateV2`,
`Klanten/EditV2`, `Klanten/EditProjectV2`, `Leveranciers/CreateV2`, `Leveranciers/EditV2`,
`Projecten/EditContractV2` (die laatste was ook nog vergeten, los van deze ronde). Regel voor élk
nieuw gl-v2-formulier voortaan: als het `Html.BeginForm(...)` gebruikt, hoort er `novalidate =
"novalidate"` bij — de punt-24-foutensamenvatting is de ENIGE validatie-UI die een gebruiker mag
zien, nooit de browser se eigen.

### Documenten-vak (`Projecten/UnitFormV2`) — de eerdere min-height-poging loste het niet écht op
De vorige fix (een `min-height: 68px` op `.gl-v2-unit-drop`) bleek onvoldoende, met een verse
`AddUnit`-pagina als bewijs (screenshot): een min-height trekt enkel de KORTERE kant op tot een
vloer, maar duwt de LANGERE kant niet mee gelijk zodra die kant zelf al meer dan die vloer nodig
heeft. Het uitvoeringsplan-vak se tekst ("Sleep plannen hierheen of klik — per plan een naam") wrapt
op de `gl-v2-col-6`-breedte eerder dan het verkoopplan-vak se kortere tekst, en bleef daardoor hoger
— de vloerwaarde deed daar niets aan. Echte fix: `#gl-v2-sec-docs .gl-v2-col-6` wordt een flex-kolom,
`.gl-v2-unit-doc` en `.gl-v2-unit-drop` krijgen `flex: 1` — de kolom erft zo de stretch-hoogte die
CSS Grid haar toch al geeft (`.gl-v2-section-grid` se standaard `align-items: stretch`, ongewijzigd),
en het sleepvak vult vervolgens precies de resterende ruimte. Welke kant ook meer inhoud nodig heeft,
de ANDERE kant se sleepvak groeit mee tot exact dezelfde hoogte — de min-height blijft erbij als
ondergrens voor het geval beide kanten kort zijn, maar is niet langer de enige regel. Scoped tot
`#gl-v2-sec-docs` (niet globaal op `.gl-v2-col-6`, dat zou elke andere 2-koloms-lay-out in de app
breken).

### Leveranciers/EditV2 — activiteiten-chips
`.gl-v2-select-chips` (de chiphouder in de meervoudige zoekende kiezer) had zelf geen flex-opzet — de
chips (elk een los `<span class="gl-v2-select-chip">`, JS-gegenereerd zonder tussenruimte) stroomden
er als kale inline-elementen in en zaten daardoor zowel binnen een rij als tussen rijen tegen elkaar
aan. Nu zelf `display:flex; flex-wrap:wrap; gap:6px` — geldt project-wijd voor elke chip-kiezer
(Activiteiten op Leveranciers, Facturatiebedrijven op Leveranciers/Klanten), niet enkel deze ene
plek. De overbodige toelichtende tekst onder het Activiteiten-veld ("chips in plaats van een leeg
zoekveld...") is verwijderd.

### Klant toevoegen vanuit een project — automatische facturatiebedrijf-koppeling
Een klant aangemaakt via `Klanten/AddClientAccount` (project-scoped, geen eigen
"Facturatiebedrijven"-keuzeveld zoals de globale Create/Edit-flow) kreeg NOOIT een
`ClientAccountIssuerCompany`-rij en verscheen daardoor nergens bij "Facturatiebedrijven" op
Klanten/Detail. `KlantenController.AddClientAccount` (POST) koppelt de nieuwe klant nu automatisch
aan de twee facturatiebedrijven die op het PROJECT zelf staan ingesteld (`ProjectBO.
IssuerCompanyIdLandOwner` "Facturatiebedrijf grondeigenaar" / `IssuerCompanyIdBuilder`
"Facturatiebedrijf aannemer"), via de nieuwe `LinkProjectIssuerCompanies`-hulpmethode — grond en
constructie, als ze bestaan; ontbreekt er één (of allebei), dan gebeurt er simpelweg niets voor dat
facturatiebedrijf (geen fout).

### Projectmenu — "Nieuws" verwijderd
`Views/Shared/GlV2/_ProjectInnerMenuV2.cshtml`: het menu-item "Nieuws" (en de nu ongebruikte
`canSeeNews`/`showNews`-variabelen) zijn verwijderd uit het gl-v2-projectmenu, op uitdrukkelijk
verzoek. `Projecten/DetailNews` en de bijhorende permissie (`PermissionCodes.ProjectsNews`) blijven
ongewijzigd bestaan — enkel de ingang via dit menu is weg; de legacy `DetailMenu.cshtml` (niet-gl-v2)
is niet aangeraakt.

### Topbar ⋯-menu bleef zichtbaar op desktop — CSS-laadvolgorde, niet de media query
`Projecten/DetailClientsV2`, `DetailContractsV2` (Klanten/Leveranciers binnen een project),
`DetailCoordinatieV2` en `DetailUnitsV2` volgen allemaal hetzelfde recept: op desktop staan de
volwaardige topbar-knoppen zichtbaar en verhuizen ze pas op tablet-breedte naar een ⋯-menu, dus de
⋯-trigger zelf hoort op desktop (`@media (min-width: 1024px)`) verborgen te zijn — de regel
(`.gl-v2-xx-topbar-menu-trigger { display: none; }`) stond er ook al. Toch bleef de knop zichtbaar op
echte desktopbreedtes. Oorzaak: de knop draagt ook de gedeelde basisklasse `.gl-v2-icon-btn`
(`display: inline-flex`, `gl-v2-shell.css`), en `gl-v2-shell.css` laadt NÁ elke pagina-eigen CSS (een
vaste laadvolgorde — zie de memory-notitie hierover). Bij twee regels met EXACT dezelfde
specificiteit (allebei één klasse-selector) wint bij een cascade-gelijkspel de LAATST geladen regel
— dus shell.css se `inline-flex` won het altijd van de pagina se eigen `display: none`, media query of
niet. Fix: de vier regels dragen nu `.gl-v2-icon-btn.gl-v2-xx-topbar-menu-trigger` (twee klassen
i.p.v. één) — hogere specificiteit wint sowieso, ongeacht laadvolgorde. Zelfde soort bug als de
eerder gedocumenteerde `[hidden]`-attributen die expliciete guards nodig hadden: gl-v2-shell.css se
generieke componentregels zijn nooit "zwak" enkel omdat ze eerder in het bestand staan — een
pagina-override op gelijke specificiteit is altijd een gok, extra specificiteit is de regel.

## Meldingskaders (design-handoff punt 25, `design-handoff/CRM Meldingskaders.dc.html`) — project-wijd component

Info/succes/waarschuwing/fout in drie formaten, vertrekkend van het kader in 17d (Klanten/DetailV2's
"Belangrijkste informatie"-kaart). **Niet hetzelfde component als het Foutoverzicht (punt 24)**: dat
is altijd een fout, altijd bovenaan een FORMULIER, enkel na een mislukte submit. Meldingskaders zijn
generiek — vier ernstniveaus, los inzetbaar op eender welke pagina, buiten elke formulier-context om.
CSS: `gl-v2-shell.css` (component + tokens in `gl-v2-tokens.css`, beide dus al shell-breed geladen op
élke gl-v2-pagina — geen aparte `<link>` nodig). JS: `gl-v2-shell.js`, één gedelegeerde click-listener
die een sluitknop laat werken — verder is dit component puur markup + CSS, niets init'en.

### Contract — drie klassen samen: `.gl-v2-notice` + formaat + type
```html
<div class="gl-v2-notice gl-v2-notice-compact is-info"> ... </div>
```
- **Type** (verplicht, exact één): `is-info` (standaard als er geen type-klasse staat) · `is-success`
  · `is-warning` · `is-danger`. Zet vier lokale custom properties
  (`--gl-v2-notice-bg/-line/-icon/-ink`) op basis van de vier tokenparen in `gl-v2-tokens.css`
  (`--gl-v2-notice-{info,success,warning,danger}-{bg,line,icon,ink}`, kleuren letterlijk uit het
  mockup). **Eigen tokenset, geen hergebruik** van `--gl-v2-warning(-tint)`/`--gl-v2-danger(-tint)`/
  `--gl-v2-info(-tint)` elders in `gl-v2-tokens.css`: die dekken maar 2 van de 4 waarden die een
  meldingskader nodig heeft, en `--gl-v2-info(-tint)` is bovendien een ANDERE kleur (blauw, voor de
  "Los te koop"-statustint uit 16a) dan wat 25 letterlijk als "Info" toont (neutraal grijsgroen) —
  hergebruik van die naam zou hier verwarrend zijn geweest.
- **Formaat** (verplicht, exact één): `gl-v2-notice-compact` (25a) · `gl-v2-notice-expanded` (25b) ·
  `gl-v2-notice-bar` (25c).
- **Icoon**: Phosphor-klasse per type, zelf te kiezen op de aanroepende pagina (het component
  dwingt geen icoon af) — gebruik de icoonvorm die 25d voorschrijft, nooit dezelfde vorm voor twee
  types: `ph-info` (info, cirkel-i) · `ph-check-circle` (succes, vinkje) · `ph-warning` (waarschuwing,
  driehoek) · `ph-x-circle` (fout, cirkel+kruis).

### 25a — Compact: icoon + één zin, in kaarten en zijpanelen
```html
<div class="gl-v2-notice gl-v2-notice-compact is-info">
    <i class="ph ph-info" aria-hidden="true"></i>
    <span>Wijzigingen aan de facturatiewijze gelden enkel voor nieuwe facturen.</span>
</div>
```

### 25b — Uitgebreid: titel, uitleg en actie, bovenaan een formulier of tab · sluitbaar
`.gl-v2-notice-actions`/`.gl-v2-notice-action(-secondary)`/`.gl-v2-notice-close` zijn stuk voor stuk
optioneel — een kaart zonder actie of zonder sluitknop laat die elementen gewoon weg.
```html
<div class="gl-v2-notice gl-v2-notice-expanded is-info">
    <span class="gl-v2-notice-expanded-icon"><i class="ph ph-info" aria-hidden="true"></i></span>
    <div class="gl-v2-notice-body">
        <span class="gl-v2-notice-title">Goed om te weten</span>
        <span class="gl-v2-notice-text">Wijzigingen aan de facturatiewijze gelden enkel voor nieuwe
            facturen. Bestaande schijven blijven op naam van de huidige eigenaar.</span>
        <div class="gl-v2-notice-actions">
            <button type="button" class="gl-v2-notice-action">Meer info</button>
            <button type="button" class="gl-v2-notice-action gl-v2-notice-action-secondary">Begrepen</button>
        </div>
    </div>
    <button type="button" class="gl-v2-notice-close" aria-label="Sluiten"><i class="ph ph-x" aria-hidden="true"></i></button>
</div>
```

### 25c — Paginabalk: over de volle breedte, voor iets dat de hele pagina raakt
Geen eigen kaart/radius/schaduw (in tegenstelling tot de andere twee formaten) — hoort in de
paginastroom, direct na de topbar en vóór `.gl-v2-content`, niet in een los kaartje.
```html
<div class="gl-v2-notice gl-v2-notice-bar is-warning">
    <i class="ph ph-warning" aria-hidden="true"></i>
    <span class="gl-v2-notice-bar-title">Optie vervalt binnenkort</span>
    <span class="gl-v2-notice-bar-text">Octopus-token verloopt over 2 dagen — vernieuw om de
        synchronisatie niet te onderbreken.</span>
    <a href="#" class="gl-v2-notice-bar-action">Herinnering sturen</a>
</div>
```

### 25d — Kleuren en regels
- Kleur nooit alleen: elk type heeft een eigen icoonvorm (cirkel-i, vinkje, driehoek, kruis) — nooit
  enkel op achtergrondkleur vertrouwen om het type te onderscheiden.
- Compact in kaarten en zijpanelen, uitgebreid bovenaan een formulier/tab, paginabalk enkel als het
  de hele pagina raakt — niet een formaat kiezen omdat het toevallig past.
- **Fout en waarschuwing blijven staan tot het opgelost is** (geen `.gl-v2-notice-close` toevoegen);
  **info en succes mogen sluitbaar zijn** (`.gl-v2-notice-close` toevoegen, werkt automatisch via
  `gl-v2-shell.js`). Dit is een MARKUP-regel — het component zelf dwingt niets af, een pagina die
  toch een sluitknop op `is-danger` zet, krijgt gewoon een werkende sluitknop.
- Een melding ná een actie (bv. "Opgeslagen") hoort in een toast (`window.GlV2Toast.show(...)`),
  nooit in een meldingskader — een meldingskader is voor een blijvende toestand/context, niet een
  bevestiging van iets dat al voorbij is.

### `--gl-v2-info` was blauw, is nu grijs — op uitdrukkelijk verzoek
`--gl-v2-info`/`--gl-v2-info-tint` (de "Los te koop"-statustint, 16a/16d) was oorspronkelijk blauw
(`#2E5F7E`/`#E4EDF2`, letterlijk uit dát mockup overgenomen) — een andere kleur dan wat punt 25
letterlijk als "Info" toont (neutraal grijsgroen). Op uitdrukkelijk verzoek is dit rechtgetrokken:
`--gl-v2-info`/`--gl-v2-info-tint` zijn nu dezelfde grijze waarden als
`--gl-v2-notice-info-icon`/`-bg` (die er nu ook naar VERWIJZEN, `var(--gl-v2-info)`/
`var(--gl-v2-info-tint)`, niet langer een eigen letterlijke kopie) — blauw hoort nergens meer als
"info"-kleur in gl-v2 thuis, grijs is de ene, consistente info-kleur overal. De "Los te koop"-badge
en elke andere plek die `--gl-v2-info(-tint)` gebruikt (`.gl-v2-badge.is-info`,
`.gl-v2-dd-notice.is-info`, `.gl-v2-dd-tag.is-company`, …) erven dit automatisch mee, geen losse
wijziging per plek nodig. **Bewust ONGEMOEID gelaten**: het blauw van `gl-v2-incomming-invoice-
detail.css`/`gl-v2-weerverlet.css`/`gl-v2-projecten-detail.css` (`#2E5F7E` als letterlijke hex, geen
token) — dat is geen "info"-kleur maar een bewust ANDER, apart palet (het AANKOOP-facturenpalet
resp. de regendata-kleur in de weerkalender), expliciet in hun eigen bestand gedocumenteerd als
"niet gl-v2-tokens"/"blauw i.p.v. groen om te onderscheiden" — dat onderscheid zou juist verdwijnen
als dit ook grijs werd.

### Betalingsschijven herwerkt naar 68a/68b/68c (25/11/2026)

`Projecten/Invoicing/PaymentStagesV2.cshtml` (+ `gl-v2-projecten-paymentstages.css/.js`, namespace `gl-v2-ps-*`): (1) de groepen als **tabs** (`.gl-v2-ps-tabs`: naam, btw, aantal eenheden, gouden "n te markeren") met **+ Betalingsgroep** erbij (niet meer in de topbar); (2) de kop op één regel (btw · eenheden waarvan verkocht · schijven · totaal met vinkje) met **Sjabloon toepassen** (link naar `PaymentGroupEditV2?sjabloon=1`, opent daar meteen de modal) en **Groep bewerken** in `.gl-v2-card-acts`; (3) een matrix zonder horizontaal scrollen: `.gl-v2-ps-mx` met eenheidskolommen van 36 px (`--ps-col`), kolomkoppen = de eenheidsnaam, gegroepeerd per **bouwlaag** (`ProjectLevels`) of, zonder bouwlagen, per **soort** (`Units.Type`), scheidingslijn bij elke groepswissel; (4) niet verkochte eenheden = grijze, gearceerde kolomkop en gearceerde cellen (`.gl-v2-ps-na`), de legende noemt welke het zijn; (5) de **planning** onder elke schijf (taak + einddatum uit `IPlanningService.Laad`, alle plannings van het project, hoogstens 12; `SchijfPlanningInfo` in de controller). Een schijf is `IsDue` als haar taak afgevinkt is of haar einddatum voorbij is: gouden rij, gouden bolletjes (`.is-due`) en een gouden knop **Markeren (n)**; boven de matrix het gouden kader **Vraagt actie** met **Alle n markeren voor m eenheden…** (bevestiging via `GlV2Bevestig`, daarna per schijf `MarkStageReached` met vandaag als datum); (6) de **stand** per schijf rechts ("0 / 12 gefactureerd · n bereikt") en de legende bovenaan. De modal "Schijf bereikt aanduiden" (21h) is ongewijzigd. **Sjabloon toepassen (68c)** op `PaymentGroupEditV2` (`#gl-v2-pg-sjabloon-modal`, `.gl-v2-pg-sj-*`): `modal-xl`, links keuzekaarten (`.gl-v2-radio-cards` met "3 schijven", `SchijfSjabloonKeuze.AantalSchijven`) en het gebouw (Kelder en Dak als `.gl-v2-segmented.is-sm`, bouwlagen als stapper; zegt dat de antwoorden niets veranderen als het sjabloon er niet van afhangt), rechts het **Voorstel** als tabel met per schijf "gelijk / was x % / nieuw", een kader **Hetzelfde als nu**, de slot-uitleg en in de voet "Vervangt n schijven door m · geldt voor N eenheden". Niet overgenomen: "kelder uit het project" en "bouwlagen uit de planning" als vaste, niet aanpasbare antwoorden (het project kent die gegevens niet; ze blijven aanpasbaar) en de klik op een kolomkop om één eenheid te markeren.

### Eerste echte toepassing: `Projecten/PaymentStagesV2`'s "Schijf bereikt aanduiden"-modal
`_ModalMarkStageReachedV2.cshtml` had een eigen, bespoke `.gl-v2-ps-notice`-kader (icoon + wisselende
tekst via JS: "Kies minstens één eenheid." / "N posten komen in Facturatie…") — vervangen door
`.gl-v2-notice .gl-v2-notice-compact.is-info` (25a). De JS (`gl-v2-projecten-paymentstages.js` se
`updateConfirm()`) wijzigt enkel `#gl-v2-ps-mark-info-text` se `textContent`, geen kleur-/statuswissel
— zuiver informatief, dus altijd `is-info`, nooit een andere type-klasse nodig. De oude
`.gl-v2-ps-notice(-icon/-desc)`-CSS is verwijderd; enkel de modal-eigen `margin-top` bleef over
(`#gl-v2-ps-mark-info { margin-top: 14px; }`) — de gedeelde component neemt zelf geen buitenmarge
aan (past zich aan waar 'm ook staat), dus dat blijft een pagina-eigen regel.

## Instellingen/IndexV2 — het overzicht (design-handoff punt 24a, `CRM Instellingen.dc.html`)

24a: *"Overzicht — groepen als index links, kaarten in een vast raster van drie, de hele kaart is
klikbaar · typ in de zoekbalk."* `InstellingenController.Index` schakelt door naar `IndexV2.cshtml`
op dezelfde `ViewData["UseGlV2Layout"]`-ternary als elke andere pagina; de legacy `Index.cshtml`
(die haar `canXxx`-permissievlaggen rechtstreeks in de view berekent via `@inject IPermissionService`)
blijft ongewijzigd bestaan voor wie de oude lay-out gebruikt.

### Waarom een echt view-model, en niet de view zelf laten rekenen zoals de legacy pagina
`InstellingenIndexV2Vm`/`SettingsGroupVm`/`SettingsItemVm`/`SettingsChipVm` (nieuw,
`Models/Instellingen/`) — de controller bouwt de kaartenlijst nu zelf op, want één kaart
(Marktdata-status) toont een LIVE status (24a: "Status die je anders moet gaan zoeken ... staat op
de kaart zelf"), en die service-aanroep (`IMarketDataStatusService.GetStatusAsync`) hoort niet in
een Razor-view thuis. `Index()` werd daarvoor `async`; de vijf groepen/veertien kaarten zijn
één-op-één overgenomen uit de legacy pagina (zelfde permissiecodes, zelfde titels/omschrijvingen,
zelfde bestemmings-URL's), enkel de twee "tweede ingangen" (Gebruikers &amp; rollen → "Rollen",
Activiteiten → "Groepen") zijn nu `SettingsChipVm`-rijen i.p.v. een los tweede knopje.

### Drie bewuste afwijkingen van het mockup zelf (24a se eigen "WAT VERANDERT TEGENOVER NU")
- **De hele kaart is de klik**, geen apart "Open beheer"-knopje meer. `data-detail-url` op de kaart
  — gedeeld met `initClickableRows()` (`gl-v2-shell.js`), die daarvoor verbreed is van enkel
  `tr[data-detail-url]` naar eender welk element met dat attribuut (zelfde uitsluitingsregel: een
  klik op een geneste `a`/`button`/`input`/`select`/`textarea`/`label` — hier de chips — navigeert
  niet mee). Geen aparte JS voor deze pagina nodig.
- **Altijd een raster van drie** op de referentiebreedte (Website had vroeger vijf naast elkaar, de
  rest drie) — bewust WEL nog 2-koloms/1-koloms op tablet/gsm, zoals elke andere gl-v2-lijstpagina
  al doet; "nooit vijf" is de regel uit 24a, niet "ook op een telefoon geforceerd drie".
- **Live status op de kaart**: enkel Marktdata-status toont vandaag een statuslabel (succes/mislukt
  + laatste-crawldatum, kleurtaal gedeeld met Meldingskaders se type-klassen, punt 25) — de enige
  kaart met een goedkope, al bestaande databron ervoor. "Mijn bedrijven" se Octopus-token (het
  ANDERE voorbeeld uit 24a se eigen tekst) is bewust NIET gebouwd: dat vergt een aggregatie over
  meerdere facturatiebedrijven die niet impliciet uit deze ronde volgde — een aparte beslissing als
  het ooit gevraagd wordt.

### "ONDERDELEN"-navigatie en zoeken
De linkerkolom is client-side scroll-naar-sectie (`gl-v2-instellingen.js`: klik → `scrollIntoView`
+ `history.replaceState`; een `IntersectionObserver` houdt de actieve link bij tijdens scrollen) —
geen server-side filter, 24a's "groepen als index links" is navigatie binnen deze ene pagina. Zoeken
doorzoekt de volledige teksinhoud van elke kaart (titel + omschrijving + chip-labels, via
`textContent`) en verbergt niet-matchende kaarten én lege groepen; bij een niet-lege zoekopdracht
zonder enige match verschijnt dezelfde "Geen instelling gevonden voor …"-tekst als het mockup.

## Instellingen/IssuerCompaniesV2 — "Mijn bedrijven" (design-handoff punt 24b)

24b: *"de stap tussen overzicht en bewerken, koppeling en standaarden per bedrijf in één oogopslag."*
Eén tabelkaart (`gl-v2-instellingen-issuercompanies.css`), kolomverhoudingen letterlijk uit het
mockup (BEDRIJF/BTW-NUMMER/STANDAARDREKENING/SJABLOON/OCTOPUS/STATUS + chevron). De hele rij is de
link (`data-detail-url`, gedeeld met `initClickableRows()` — zie DESIGN.md's eigen `Don't`-regel
hierboven over die functie). STANDAARDREKENING en OCTOPUS staan niet op de bestaande
`IssuerCompanyVM` (de legacy lijst toont ze niet): `InstellingenController.IssuerCompanies()` bouwt
ze in de gl-v2-tak apart op — een `_bank.ListByIssuerAsync`-opzoekje per bedrijf voor de
standaardrekening (`IssuerBankAccountBO.IsDefault`), en de Octopus-status rechtstreeks uit de al
geladen `IssuerCompanyBO` (`OctopusDossierNumber`/`OctopusAuthenticateTokenValidUntil`, geen token
opnieuw aanvragen). Dit is een N+1-opzoekje per rij, bewust aanvaard: "onze eigen" facturatie-
vennootschappen zijn een handvol rijen, geen leverancierslijst. STATUS toont "EXTERN" i.p.v.
"ACTIEF"/"INACTIEF" zodra `IsExternalCoordinationDefault` staat (24b se eigen voetnoot: "Extern" =
standaard voor coördinatiecontracten zonder eigen facturatiebedrijf, er kan er maar één zo
gemarkeerd zijn) — dezelfde voetnoot staat letterlijk onder de tabel.

## Instellingen/IssuerCompaniesEditV2 — "Bedrijf bewerken" (design-handoff punt 24c) — enkel tab "Algemeen"

24c: *"veertien kaarten verdeeld over zes tabs, labels boven het veld, actiebalk vast · klik de
tabs."* De zes tabs volgens 24c se eigen "INDELING"-samenvatting: **Algemeen** (Identiteit · Logo ·
Contact & adres), **Facturatie** (standaarden + nummerreeksen + betaaltermijnen + EPC-QR + Peppol),
**Bankrekeningen**, **Boekhouding** (Octopus in 3 stappen + boekjaren + btw-codes + veldkoppeling),
**Lay-out & e-mail** (sjabloon/kleuren/footer/e-mail naast een live PDF-voorbeeld) en
**Uurtarieven**.

### Update 07/10/2026 — alle zes tabs zijn nu gl-v2 (de scope-beperking hieronder is opgeheven)
Facturatie, Bankrekeningen, Boekhouding, Lay-out & e-mail en Uurtarieven staan als partials (`Views/Instellingen/Partials/_Ice*V2.cshtml`) in dezelfde form als Algemeen; `wwwroot/js/gl-v2-instellingen-issuercompany-edit.js`
doet tabs (onthouden via `?tab=`, ook na een bankrekening-/reeks-/Octopus-actie), wijzigingen per tab ("2 wijzigingen in Algemeen · 1 in Facturatie" + stip op de tab + dirty-badge voor de verlaat-bewaking), de lijst+modal-beheer van
betaaltermijnen en uurtarieven (client-side → verborgen `PaymentTerms[i].*`/`UserRates[i].*`), het Peppol-voorstel (`0208:` + ondernemingsnummer), het EPC-QR-voorbeeld (qrcodejs), kleuren, schema-validatie van de sjabloon-JSON
(Ajv, achter "Geavanceerd"), de e-maileditor met veld-chips (`{{Invoice.PublicId}}` ↔ chip; opslag blijft tekst met `{{…}}`) en het live PDF-voorbeeld via de bestaande preview-actie met de laatste factuur van het bedrijf.
Nummerreeksen en bankrekeningen: modal naar de bestaande `SeriesCreate/-Edit`, `BankAccountCreate/-Edit`; verwijderen/standaard maken via een bevestigingsmodal; Octopus-knoppen blijven `formaction`-posts op de hoofd-form.
**Belangrijk:** de POST schrijft elk veld van `IssuerCompanyVM`, dus de view post nu ook alles wat niet zichtbaar is als verborgen veld (`AddressLine2`, `PeppolEnabled`, Octopus-tokens/-json) — de eerste ronde (enkel Algemeen) zou die anders gewist hebben.
Bewuste afwijkingen van het mockup: geen "Geldig vanaf" bij uurtarieven (geen veld in het model), "Dossier synchroniseren"/"Relaties ophalen" pas actief mét gekoppeld dossier.

### (Historisch) Scope-beperking van de eerste ronde
Enkel **Algemeen** is hier volledig herwerkt naar gl-v2 — de overige vijf tabs zijn elk zelf al een
kleine, functionerende CRUD-toepassing binnen de bestaande 638-regels-`_IssuerCompanyForm.cshtml`
(Octopus-wizard met live tokenstatus, bankrekeningenbeheer met een "···"-menu, nummerreeksen,
verkoop-btw-codes uit Octopus, een rich-text e-maileditor met veld-chips, een live factuurvoorbeeld
dat meeverandert met elke wijziging). Een betrouwbare, geteste gl-v2-versie van al die interactie in
één ronde overzetten kon niet zonder een reëel risico op iets te laten vallen of stuk te maken.
**Wat er WEL staat**: alle zes tabs zijn zichtbaar in de tabbar (24c se eigen "klik de tabs"), maar
de vijf uitgestelde tabs tonen elk een Meldingskader (punt 25, `is-info`, uitgebreid-formaat) dat
uitlegt wat de tab beheert en linkt naar de bestaande, volledig werkende klassieke bewerkpagina —
niets is dus onbereikbaar, enkel nog niet in het nieuwe uiterlijk. **Wat er niet in deze ronde
zit**: de eigenlijke gl-v2-herbouw van die vijf tabs — een aparte, even grote vervolgronde per tab
(elke tab is op zichzelf al de schaal van een DetailCoordinatieV2 of een Documenten-module).

### `?classic=true` — een pagina-eigen overstemming van de globale gl-v2-cookie
De link in elke uitgestelde tab moet écht de klassieke Bootstrap-pagina tonen, niet gewoon dezelfde
gl-v2-pagina herladen (de globale `gl_v2_preview`-cookie staat immers nog aan). `IssuerCompaniesEdit`
(GET) kreeg daarom een `classic`-queryparameter die, indien `true`, `ViewData["UseGlV2Layout"]`
expliciet op `false` zet — dit gebeurt in de actie zelf, dus NÁ `BaseController.OnActionExecuting`
(die de cookie leest en de waarde op `true` zet vóór de actie loopt), en wint dus terecht. Eerste
plek in de app met zo'n per-request-overstemming; als een andere pagina dit patroon ooit nodig heeft,
hier hergebruiken i.p.v. een nieuwe variant verzinnen.

### Wat ongewijzigd bleef
De POST-actie (`IssuerCompaniesEdit`, ~340 regels bestaande verwerking) is niet aangeraakt — enkel
welke GET-view rendert, verschilt per lay-out. Alle bestaande `ViewBag`-opbouw (legal forms,
betaaltermijnen, bankrekeningen, factuurreeksen, Octopus-boekjaren/btw-codes, custom-field-mappings)
wordt onveranderd meegegeven aan `IssuerCompaniesEditV2`, ook al gebruikt tab "Algemeen" er zelf maar
één van (`CompanyLegalForms`) — zodat een latere ronde die de overige tabs herbouwt, niets aan de
controller moet wijzigen, enkel aan de view.

## Mobiele zoekervaring (iPhone/Safari, Chrome iOS) — één centrale module, alle zoekvelden

Vijf klachten op touch: (1) iOS zoomt de pagina in bij een tik op een veld, (2) het toetsenbord bedekt de
resultaten, (3) de vaste actiebalk blijft boven het toetsenbord hangen, (4) de grote paginaheader duwt het veld
naar beneden, (5) iOS toont invulbalk/woordsuggesties. Alles zit op ÉÉN plek: `GlV2MobileSearch` onderaan
`gl-v2-shell.js` + één blok onderaan `gl-v2-shell.css`, enkel achter `((pointer: coarse) and (max-width:
1023.98px)), (max-width: 767.98px)`. Desktop is getest ongewijzigd (veld blijft `type=text`, niets vastgezet).

- **A Geen zoom**: elk `input`/`select`/`textarea` (behalve checkbox/radio/bestand/knoppen) is op touch
  `font-size:16px !important` (de `!important` is bewust: een hoger-specifieke paginaregel mag dit nooit
  onderbieden). Viewport: `width=device-width, initial-scale=1, viewport-fit=cover, interactive-widget=
  resizes-content`, bewust zonder `maximum-scale`/`user-scalable=no`.
- **B Attributen**: elk zoekveld krijgt `type=search inputmode=search enterkeyhint=search autocomplete=off
  autocorrect=off autocapitalize=off spellcheck=false`, ook velden die pagina-JS later aanmaakt
  (MutationObserver). Het native kruisje van `type=search` is verborgen (de app heeft eigen wisknoppen).
- **C Zoekmodus**: bij focus `body.is-searching` → CSS verbergt `.gl-v2-topbar`, `.gl-v2-form-actionbar`,
  `.gl-v2-mobile-quickactions`, `.gl-v2-filters-toggle`; veld bovenaan; `scrollIntoView` na 300 ms.
  Veld vastzetten is `position:fixed` + spacer, niet `sticky`: `.gl-v2-body` heeft `overflow:hidden` en de
  zoekbalk-kaart heeft een te kleine containing block.
- **D Resultaten boven het toetsenbord**: maat uit `visualViewport` (resize+scroll) via `--gl-v2-vv-top/-h`;
  fallback `50dvh`. Vier soorten veld: `page` (zoekbalk op lijstpagina), `panel` (postcode-/eenhedenkiezer: het
  bottom-sheet-paneel wordt bovenaan vastgezet), `trigger` (meervoudige kiezer: paneel onder de trigger),
  `modal` (resultatenlijst in de zoekmodal). Velden in een al vaste laag (mobiel menu) krijgen enkel B.
- **E Annuleer/Enter**: knop ≥44×44 px naast het veld (leegmaken + blur + modus uit; bij paneel ook sluiten).
  Enter/"Zoek" blur't het veld (toetsenbord dicht), waarde en resultaten blijven.
- Opt-in voor nieuwe velden: `data-gl-v2-search` op de input, en `data-gl-v2-search-results` op een
  resultatenlijst die binnen het zichtbare gebied moet blijven.

Velden die erbij horen: de `.gl-v2-toolbar-search`-velden (Klanten/Leveranciers/Projecten/Invoices IndexV2,
Projecten DetailClients/Contracts/Photos V2, Instellingen IndexV2), `#gl-v2-pd-units-filter`, `#gl-v2-co2-search`,
`#gl-v2-dd-search`, `#gl-v2-du-search`, `#gl-v2-dp-search`, het zoekveld in elk `GlV2SearchSelect`/
`_ProjectFormV2SearchSelect`-paneel (5 JS-kopieën), de chip-filtervelden (`.gl-v2-select-trigger-multi-input`),
de eenhedenkiezer, `.gl-v2-modal-search-input` (zoekmodals), en de menuzoekers (`#gl-v2-mobile-search`,
`.js-gl-v2-pm-search`). Niet inbegrepen: het e-mail-typeahead "Verzenden naar" (`#gl-v2-kep-recipient-add`).

### Echte oorzaak van "op gsm gaat gemeente/postcode niet open" (eerdere fix was onvolledig)
Een zoekende keuzelijst opent bij focus (mousedown) en toont op <768px meteen een schermvullende backdrop; de
mouseup landt daarop, dus gaat de `click` naar `<body>` en het "klik erbuiten sluit"-luisteraar van elke pagina
sluit het paneel dat net opende. Gereproduceerd zonder mijn module; opgelost met één capture-fase-vangnet in
`GlV2MobileSearch` (click binnen 450 ms na een focus in een keuzelijst, zonder doel erin, wordt geslikt).
Idem: een resize die enkel de hoogte wijzigt tijdens zoekmodus (Android-Chrome met resizes-content) wordt in de
capture-fase tegengehouden zodat paginascripts hun panelen niet sluiten.

### Testen
Playwright (Chromium, iPhone 390×844, touch) tegen de ECHTE views (gerenderd met de echte `_LayoutV2`, zonder
login) en de echte css/js: Klanten/IndexV2, Instellingen/IndexV2, Klanten/CreateV2. Gesimuleerd toetsenbord via
een nep-`visualViewport`. Niet automatisch te testen: het echte iOS-toetsenbord (zie opleveringsnotitie).

## Wijzigingsopdracht — scherm per stap (design-handoff punt 28/29) en badge `.is-solid`

### Badge `.is-solid`
`.gl-v2-badge.is-solid` (vol groen, witte tekst) is de eindtoestand van een verloop ("BETAALD", design-handoff
28g/29a) — het enige label dat niet op een tint staat. Niet gebruiken voor gewoon "positief" (`.is-positive`).

### Wijzigingsopdracht — scherm per stap (design-handoff punt 28/29)
`Projecten/ChangeOrderDetailV2` is één scherm voor elke stap; `ProjectenController.BuildScreenState` leidt
uit status + ondertekendossier + facturen af wat het toont (`Model.Phase`), de view beslist zelf niets.
Vaste opbouw: stappenplan (lijn · sm) → melding (`.gl-v2-notice-expanded`, punt 25b) → kaarten Opdracht /
Regels / Facturatieplan (bewerkbaar in concept, anders leesweergave met slotje `.gl-v2-co-lock` in de
kaartkop) → zijkolom Ondertekening / Facturen / Bron / Historiek → `.gl-v2-form-actionbar` met contexttekst
links en de knoppen van die stap rechts. Statuspillen staan in `@section PageTitleBadges`.
Een offerte krijgt tussen Regels en (het ontbrekende) Facturatieplan de kaart **Bijlagen**
(`#gl-v2-co-attachments`, `.gl-v2-co-attach-*`): AJAX opladen/verwijderen, tabel `ChangeOrderAttachment`
(migratie 131), mee als mailbijlage bij `ChangeOrderQuoteSendV2`. Het contract (`ContractActivityId`) is
optioneel; het project staat los in `ChangeOrder.ProjectId`, en `Projecten/DetailV2` toont "… zonder contract"
in de lijst "Vraagt actie" zolang het ontbreekt.

Twee valkuilen die hier opnieuw opdoken (pagina-CSS laadt vóór `gl-v2-shell.css`):
- een eigen raster op een `.gl-v2-card-body` moet met dubbele klasse (`.gl-v2-card-body.gl-v2-co-form-grid`),
  anders wint de flex-kolom van de shell en staan alle velden onder elkaar;
- een invoerveld is altijd `.gl-v2-field-box` > `.gl-v2-field-input` (textarea: `+ .gl-v2-field-box-textarea`),
  ook in een tabelcel — een losse `.gl-v2-field-input` heeft geen kader. Compacter maken in een tabel gebeurt
  op de box (`.gl-v2-co-table .gl-v2-field-box { height: 34px }`), niet op de input.

### Offerte/WO die meeschaalt — design-handoff punt 28r (10/11/2026)
`Projecten/ChangeOrderDetailV2` kijkt naar de breedte van zijn EIGEN kolom (CSS container queries), niet naar het toestel:
zo klopt het ook bij een half scherm of een ingezoomde browser. Geen horizontale scroll meer. Containers:
`co` = `.gl-v2-co-scroll` (hele inhoud), `com` = `.gl-v2-co-main` (hoofdkolom), `co-rows` = de kaart Regels
(`.gl-v2-co-rows-scroll`; het facturatieplan en QuoteIntakeV2 houden de oude container `co-table`, kaartje onder 760px).
Een container query kan het element zelf niet stylen (alleen nakomelingen): wat de container zelf moet doen staat dus in de
basisregel of in een media query.

| Wat | Drempel | Vorm |
|---|---|---|
| Zijkolom (Verzending/Ondertekening, Bron, Historiek) | `co` ≥ 1360px | rechts, 320px, `position: sticky`; daaronder onder het formulier als rij kaarten (`repeat(auto-fit, minmax(260px, 1fr))`) |
| Velden van Opdracht (`.is-4`) | `com` ≤ 900px / ≤ 560px | 2 per rij / 1 per rij (QuoteIntake: 2-koloms raster zonder `.is-4` blijft op schermbreedte) |
| Offerte leverancier | `com` ≤ 900 / 640 / 460px | velden 3 → 2 kolommen; voorbeeld boven de velden; velden 1 kolom |
| Stappenplan | `co` ≤ 759px | 7 labels (`.gl-v2-co-steps-full`) wordt het balkje "Offerte · concept · volgende: Opgemaakt" + 7 streepjes (`.gl-v2-co-steps-compact`, eigen markup, geen `_Steps`-variant Balk) |
| Regels | `co-rows` > 1080px | tabel met kolomkop, `table-layout: fixed` met vaste kolombreedtes (som ± 884px + omschrijving) |
| | 640–1080px | twee lijnen per regel: omschrijving + totaal + verwijderen boven, de getallen met een klein label eronder (`grid-template-areas` op de `<tr>`) |
| | < 640px | een kaartje per regel (greep weg, totaal onderaan met rand) |

**Regels = nog steeds een `<table>`.** Elke cel draagt een gebiedsnaam (`co-c-g/om/me/ee/aa/pl/co/pk/bt/to/d`, ook op de `<th>`) en een
`data-label` (het kleine label in de 2-lijnen- en kaartvorm); `_ChangeOrderDetailRowV2.cshtml` zet ze, ook voor de AJAX-rij. De tabel krijgt
`.gl-v2-co-rows`; enkel de bewerkbare tabel heeft vaste kolombreedtes. Slepen, rekenen en "+ Regel" werken zonder aanpassing omdat de DOM gelijk blijft.
Keuzelijsten in de regels zijn 34px (`.gl-v2-select-trigger`), anders staan de labels scheef naast de 34px-invoervelden.
Totalen (`tfoot`) staan onder 1080px rechts in een blok van max. 380px.

**Voetbalk op één lijn** (`.gl-v2-co-actionbar`, per VENSTERbreedte want de balk staat buiten de kolom): ≥ 1440 alles · ≤ 1439 geen uitlegzin
(`.gl-v2-co-hint`) · ≤ 1279 "Omzetten naar wijzigingsopdracht" verhuist naar het menu ⋯ en "op 09/11/2026" valt weg · ≤ 1023 ook Annuleren weg,
"Verzenden" i.p.v. "Verzenden per mail" (`.gl-v2-co-lg`/`.gl-v2-co-sm`) en enkel het waarschuwingsicoon. **Verwijderen staat altijd in ⋯**
(`#gl-v2-co-more-menu`, `.gl-v2-menu` + `js-gl-v2-menu-trigger`, gesloten via `window.GlV2Menu.closeAll()` bij een keuze; het bevestigingsvenster blijft verplicht, zie
"Verwijderen toont altijd eerst de modal"). De waarschuwing "Klant heeft geen e-mailadres" staat in de balk (afgeleid uit `Model.Recipients`, toon `is-rood`).
<768px blijft de balk position:fixed en twee lijnen (shell).

**Vaste balk en zijkolom.** De shell geeft de kaart geen vaste hoogte (`.gl-v2-app` heeft `min-height`), dus de PAGINA scrolt en de balk stond onderaan het document.
`.gl-v2-co-scroll` is daarom geen scroller meer (`overflow` weg), `.gl-v2-body.is-full-height:has(.gl-v2-co-form)` krijgt `overflow: clip` (sticky werkt niet binnen
`overflow: hidden`) en de balk is `position: sticky; bottom: 0` vanaf 768px. Dezelfde sticky houdt de zijkolom in beeld.

**Topbalk:** de chip MEERWERK/MINWERK (`.gl-v2-co-hide-md`) verdwijnt ≤ 1279; Voorbeeld-PDF wordt een icoonknop ≤ 1023 (`.gl-v2-co-pdf-btn`, label `.gl-v2-co-pdf-label`).
Titel afkappen met … en de naam bij de avatar doet de shell al. **Niet aangepast (shell, geldt voor alle projectpagina's):** het dossiermenu schakelt op 1400px naar iconen (52px)
en op 768px naar de telefoonvorm; het ontwerp zegt 1440px, 56px en weg onder 1024px met ☰. En de shell verplaatst badges ≤ 1023 naar een eigen strook onder de topbalk (28r houdt de statuspil in de titel).

**Niet in de browser getest met de nieuwe Razor-view** (de draaiende app had de oude markup): de CSS-stappen, de regels in drie vormen, de sticky balk en de zijkolom zijn wel
bekeken op 1920/1366/1024/768 door de nieuwe klassen met een script op de oude pagina te zetten; de ⋯-menu-werking, de compacte stappenbalk uit de echte view en de leesweergave
(vergrendelde fasen, 8 kolommen) moeten nog nagekeken worden.

### Meerdere leveranciers in één offerte/WO — design-handoff punt 28t en 28u (11/11/2026)
De leverancier hoort niet meer bij het document maar bij een **groep regels**. Eén document, één totaal voor de klant, één handtekening; de klant ziet enkel de
groepstitel (tussenkop) en de prijs klant — **nooit** leveranciersnaam, kost of commissie (harde regel, ook op de PDF). Eén leverancier = één groep, zoals vroeger.

**Data (migratie 140_ChangeOrderLeveranciersgroepen.sql, moet gedraaid zijn):** tabel `ChangeOrderGroup` (leverancier `SupplierCompanyId`, `Title`, `ContractActivityId`,
bron `QuoteSupplierReference/QuoteSourcePath/QuoteSourceFileName`, `InvoicedByUs`, `SortOrder`) en `ChangeOrderDetail.GroupId`. Bestaande documenten kregen één groep met hun
leverancier, bron en facturatie van vandaag. De oude kolommen op `ChangeOrder` (`ContractActivityId`, `QuoteSource*`, `Invoiceable`) **spiegelen de eerste groep**
(`MirrorFirstGroup`, `Invoiceable` = minstens één groep via ons) zodat lijst, nummering, ondertekening, facturatie en de legacy-schermen ongewijzigd blijven werken.
"Via ons gefactureerd" per groep zet `ChangeOrderDetail.Invoicable = false` op de regels van een groep die zelf factureert.

**Scherm:** kaart Opdracht toont "Leveranciers" enkel als samenvatting (chips `.gl-v2-co-supplier-chip` met aantal regels, door `renderSupplierChips()` bijgehouden); kiezen doe
je per groep. De kaart Regels (`Regels per leverancier`) bevat `#gl-v2-co-groups` met per leverancier `Partials/_ChangeOrderGroupV2.cshtml` (`.gl-v2-co-group`): kop met avatar
(initialen), naam, "Op de offerte" (titel), Contract (keuzelijst van de contracten van díe leverancier in dit project; goud `.is-no-contract` + waarschuwingsregel zonder contract),
bron (link of "Offerte koppelen of inlezen" → `QuoteIntakeV2?groupid=`) en de schakelaar "Via ons gefactureerd / Factureert zelf"; daaronder de gewone `.gl-v2-co-rows`-tabel en
subtotaal. Onderaan één totaal voor de klant en intern de **kostprijs per leverancier** + de commissie samen (`.js-co-cost-line`).
"Leverancier toevoegen" (28u) opent onder de laatste groep meteen het zoekvak (geen modal): `GlV2/_GlV2Combo` met `ChangeOrderDetailV2SupplierLookup` (eerst leveranciers met een
contract in het project, dan de andere; groepskopjes); kiezen haalt via `ChangeOrderDetailV2AddGroup` een nieuwe groep op (titel = activiteit, contract automatisch gekoppeld bij
precies één contract, via ons, één lege regel). Een leverancier die al een groep heeft wordt geweigerd met een melding. Een lege groep verdwijnt met de prullenbak (met bevestiging
als er al regels in staan). Regels verplaats je door de greep naar een andere groep te slepen, of met pijl omhoog/omlaag (loopt over de groepsgrens).

**Formulier:** `groups[i].*` (key, id, supplierCompanyId, title, contractActivityId, quoteSupplierReference, quoteSourcePath, quoteSourceFileName, invoicedByUs) naast `rows[i].*`; elke regel
draagt `rows[i].groupKey`. JS nummert beide reeksen aaneensluitend (`renumberGroups`/`renumberRows`). Zonder `groups` (QuoteIntakeV2/20c) werkt `ChangeOrderDetailV2Save` op één groep
(`ApplyLegacyGroupAsync`); bij meerdere groepen vervangt 20c enkel de regels van de groep uit `groupId`.

**Facturatieplan:** factureert geen enkele groep via ons (`InvoicedByUs` overal uit), dan is de kaart `#gl-v2-co-plan-card` verborgen (server: `hidden`; JS `syncPlanVisibility()` bij de schakelaar) en bewaart
`ChangeOrderDetailV2Save` geen termijnen (`SyncTerms` met een lege lijst); de 100 %-controle bij verzenden vervalt dan. Staat minstens één groep via ons, dan geldt het plan.

**Verzenden waarschuwt, blokkeert niet** bij een groep zonder contract (toast); een groep zonder regels blokkeert wel. Het project toont "… zonder contract" zodra minstens één groep geen
contract heeft. Omzetten (offerte → WO), kopie en nieuwe versie nemen de groepen mee (`CopyGroups`). De PDF (`ChangeOrderDocumentV2`) toont bij meer dan één groep de groepstitel als
tussenkop (`TabelRegel.Groep`) met een subtotaal eronder; zonder titel "Deel n".

**Responsive (container `cog` = `.gl-v2-co-groups`, zoals 28r):** > 900px kop op twee lijnen (leverancier, titel, contract, bron en verwijderen boven; de schakelaar eronder); ≤ 900px breekt de
kop: leverancier en verwijderen boven, de velden onder elkaar; ≤ 560px minder zijmarge. De tabel in elke groep volgt de drie vormen van 28r (container `co-rows` per groep).

**Minwerk (design-handoff 28v, migratie 141):** een regel is meerwerk (+) of minwerk (−); de knop `.gl-v2-co-sign` vóór de omschrijving wisselt. Het scherm toont aantal en prijs positief
(`ChangeOrderDetailRowV2.IsMinwerk`, `Sign`, `PriceKlant`), prijs klant en totaal met min (`.is-minwerk`, danger-kleur). Opgeslagen blijft een minwerk een regel met **negatieve prijs**, positief aantal en
**commissie 0 %** (aan kostprijs, veld vergrendeld), zodat alle bestaande sommen kloppen. Bestaande bedragen met een min: negatief aantal wisselt samen met de prijs van teken (migratie 141, product
blijft gelijk); negatieve prijs = al een minwerk. De commissie van bestaande regels blijft staan tot het concept opnieuw wordt opgeslagen. Staat het netto totaal onder nul, dan staat er "Terug te
betalen aan de klant" (bedrag zonder min). Regels uit de offerte (`PriceLocked`) houden hun teken en de knop is er uitgeschakeld. **Schadevergoeding op minwerk (rest van 28v: %, snelknoppen, "Gaat naar",
afrekening, creditpost in Facturatie, standaard-% in Instellingen):** onder een minwerk opent "+ Schadevergoeding op dit minwerk" een eigen tabelrij (`.gl-v2-co-sv-tr`, gouden `.gl-v2-co-sv-row` zoals in het ontwerp, direct na de regel; JS (`dmgRow()`) verhuist, verwijdert en hernummert ze mee): %, snelknoppen 10/20/25, "Gaat naar"
Bouwheer/Leverancier, bedrag). Opslag (migratie 142): `ChangeOrderDetail.Price` blijft het **eindbedrag voor de klant** (-waarde x (1 - %)), zodat PDF, portaal, facturatie en btw (op het eindbedrag) niets hoeven te weten;
`ValuePrice` (waarde), `DamagePercentage` en `DamageGoesTo` (1 bouwheer, 2 leverancier) staan ernaast. Het scherm toont de waarde, de vergoeding als "+ bedrag", de groep telt de klantsubtotalen na vergoeding en intern
de kostprijs = wat de leverancier crediteert (`SupplierCost`: bouwheer = volle waarde, leverancier = enkel wat de klant terugkrijgt). `#gl-v2-co-settle` = "Afrekening van het minwerk" (waarde, vergoeding, klant krijgt terug, leverancier
crediteert, resultaat bouwheer). Het standaard-% staat in `ChangeOrderSettings` (één rij) en wordt ingesteld op Instellingen › Facturatie › Minwerk (`InstellingenController.Minwerk`, tegel "Minwerk"); het is globaal, niet per project.
Open: creditpost in Facturatie bij een netto negatief document (het label "Terug te betalen aan de klant" staat er wel) en de nacalculatie (de vergoeding die bij de bouwheer blijft als opbrengst).
**Valkuil:** de knopklasse van +/− is `.gl-v2-co-pm`; `.gl-v2-co-sign` hoort bij de kaart Ondertekening (een naamsbotsing brak die kaart).

### Offertes & wijzigingen (lijst) — filter Status offertes (11/11/2026)
Offertes volgen een eigen filter, "Status offertes" (`#quote-status-filter`, knoppen `data-qstatus` concept/verzonden/verlopen/omgezet met aantal, meerdere tegelijk): standaard alles behalve omgezet. De filter
"Status wijzigingsopdrachten" (Open/Alles) geldt enkel nog voor wijzigingsopdrachten. De rij draagt `data-co2-qstatus` (`ChangeOrderRowV2.QuoteStatusKey`); een afwijking van de standaard toont een chip "Offertes: …".

**Niet gedaan / nog open:** nacalculatie per groep (elke groep als Meerwerk klant op het contract van zijn eigen leverancier, 42c) en het "⋯ › Verplaatsen naar …"-menu op de regel
(slepen en pijltjes werken wel); "nieuwe leverancier aanmaken in een zijpaneel" is een link naar Leveranciers › Nieuw (nieuw tabblad). **Niet in de browser getest**; de migratie moet eerst draaien.

## PWA — CPM op het beginscherm (iPhone Safari/Chrome iOS, Android Chrome)

Bestanden (alles in `CPMCore`): `wwwroot/manifest.json`, `wwwroot/icons/` (180, 192, 512, 512-maskable; gemaakt uit het
aangeleverde logo van 2362x2362 px, bijgesneden op het beeldmerk, op effen wit), `wwwroot/sw.js`, `wwwroot/offline.html`, `wwwroot/js/pwa.js`, `wwwroot/css/gl-v2-pwa.css`,
`Views/Shared/_PwaHead.cshtml` (opgenomen in `_LayoutV2` en `_Layout`), `Views/Shared/_PwaInstallBanner.cshtml`
(op Home/Index). Themakleur/achtergrond = `--gl-v2-primary` = `#00532D` (niet `#00502F`).

- **Service worker** (`/sw.js`, scope `/`): navigaties network-first, enkel bij een netwerkfout `offline.html`; pagina's
  en alles wat geen statisch bestand is worden NOOIT gecacheerd (geen POST, AJAX, ingelogde data). Statische assets
  zelfde origin cache-first met versie in de cachenaam (`cpm-static-v2`); css/js enkel cache-first mét `?v=`-hash
  (asp-append-version), anders zou een deploy op een oude kopie blijven hangen. Nieuwe release van de SW: `VERSION`
  ophogen; `skipWaiting` + `clients.claim` + opruimen bij `activate`.
- **Banner**: enkel `(pointer: coarse) and (max-width: 768px)`, niet in standalone, 30 dagen rust na wegklikken
  (localStorage in try/catch). Android: `beforeinstallprompt` → knop Installeren. iOS: uitleg met deel-icoon.
- **Standalone**: alles achter `@media (display-mode: standalone)`: topbar-padding en -hoogte met
  `env(safe-area-inset-top)`, menuheader idem. Terugpijl (`pwa.js`) enkel in standalone + mobiel, enkel waar de pagina
  geen eigen `.gl-v2-topbar-back` heeft en niet op het dashboard: `history.back()`, anders `/`.
- Desktop: met/zonder PWA-bestanden byte-voor-byte dezelfde screenshots op 1440x900 (3 pagina's).
- Niet gewijzigd: pull-to-refresh/`overscroll-behavior` (overleg nodig), sessieduur, auth.

### Follow-up (okt. 2026) — de standalone-topbar-fix werkte enkel op het dashboard, plus een vastgeprikte terug-/menuknop
Gemeld: op de PWA (beginscherm-app) stond de topbar enkel op Home/Index écht onder de notch/dynamic
island vandaan; op elke andere pagina liep ze er gewoon achter, enkel de "essentiële" iconen nog
zichtbaar. Oorzaak: `gl-v2-pwa.css` se eigen `.gl-v2 .gl-v2-topbar { padding-top: env(safe-area-
inset-top) }` (zie hierboven) en `gl-v2-shell.css` se `.gl-v2-topbar:has(.gl-v2-topbar-badges) {
padding-top: 10px }` (voor `@section PageTitleBadges`, ≤1023.98px) hebben EXACT dezelfde
specificiteit (twee klasse-equivalenten) — bij een gelijkspel wint de later geladen stylesheet, en
`_PwaHead` (dus `gl-v2-pwa.css`) laadt vóór `gl-v2-tokens.css`/`gl-v2-shell.css` in `_LayoutV2.cshtml`.
De aanname in de eerste regel van dit bestand ("draagt `.gl-v2` voor specificiteit boven de shell-
regels, ongeacht laadvolgorde") klopte dus NIET voor deze ene botsing — enkel voor regels zonder een
even-specifieke tegenhanger in shell.css. Elke pagina ZONDER badges (zoals het dashboard) miste die
tegenhanger, dus zag enkel de juiste inset-padding. Opgelost met een extra, specifiekere regel
(`.gl-v2 .gl-v2-topbar:has(.gl-v2-topbar-badges) { padding-top: calc(10px + env(...)) }`, drie
klasse-equivalenten) die wint ongeacht laadvolgorde — zie "Vóór je nieuwe pagina-CSS schrijft" bovenaan
dit bestand, dezelfde les: een bestaande regel die "zou moeten werken" alsnog expliciet controleren
op een botsing met een even-specifieke latere regel.

**Vastgeprikte terug-/menuknop op gsm.** De topbar zelf is geen `position:sticky`/`fixed` (scrollt
gewoon mee met de pagina — geen aparte scrollcontainer, zie `.gl-v2-content` se eigen gedrag), dus
`.gl-v2-hamburger`/`.gl-v2-topbar-back` verdwenen tot nu toe uit beeld zodra je voorbij de topbar
scrolde. Twee nieuwe elementen (`.gl-v2-topbar-pin-back`/`.gl-v2-topbar-pin-hamburger`,
`_LayoutV2.cshtml`, net ná `</header>`) zijn visuele duplicaten — gevulde groene cirkels met hetzelfde
icoon, `position: fixed`, `top: calc(env(safe-area-inset-top) + 10px)` — die onzichtbaar
(`opacity:0;pointer-events:none`) blijven tot `gl-v2-shell.js` se `initGlV2TopbarPin()` (een
`IntersectionObserver` op `.gl-v2-topbar`, exact hetzelfde patroon als de "weggescrold"-foutenbalk
van `gl-v2-error-summary.js`) meldt dat de echte topbar volledig uit beeld is — dan krijgen ze
`.is-visible` en faden ze in. `aria-hidden="true"` + `tabindex="-1"`: de échte, toegankelijke knoppen
blijven die in de topbar zelf; dit is een zuiver visuele sneltoets voor aanraakgebruikers tijdens het
scrollen, geen tweede manier om via toetsenbord/schermlezer bij dezelfde actie te komen. De geprikte
terugknop is een gewone `<a href>`; de geprikte hamburger stuurt zijn klik door naar de echte knop
(`#gl-v2-hamburger-btn`) i.p.v. het open/dicht-gedrag te dupliceren.

## Stappenplan (design-handoff punt 27, `design-handoff/CRM Stappenplan.dc.html` + `Stappenplan.dc.html`) — project-wijd component

27: *"Stappenplan als één component — de stappenbalken uit 20d, 22d en 22h, en de budgetflow. Vier
weergaven en zeven statussen, met fouten en aandachtspunten per stap."* Zelfde discipline als
Meldingskaders (punt 25) hierboven: één gedeeld component in `gl-v2/notices.css` (geen aparte
`<link>`), een herbruikbare partial, en hier de volledige contract-/variant-uitleg zodat een
volgende gl-v2-pagina het meteen kan gebruiken in plaats van opnieuw een eigen stappenbalk te
verzinnen (zoals Projecten/DetailContractsV2 se tabbar of de losse voortgangsbalken elders al deden,
vóór dit component bestond).

**Bestanden**: `Views/Shared/GlV2/_Steps.cshtml` (de partial), `CPMCore/Models/GlV2/GlV2StepsVm.cs`
(model + enums), `CPMCore/Models/GlV2/GlV2StepsResolver.cs` (de afleiding — status/cijfer/badge/
klikbaarheid per stap, letterlijke overname van de referentiecomponent se `renderVals()`), CSS in
`wwwroot/css/gl-v2/steps.css`, JS-aansluitpunt in `gl-v2-shell.js` (`initGlV2Steps`).
Render via:
```razor
@await Html.PartialAsync("GlV2/_Steps", new GlV2StepsVm {
    Id = "wo-verloop",
    Variant = GlV2StepsVariant.Lijn,
    Current = 3,
    Steps = new() {
        new() { Label = "Offerte", Sub = "02/09 · Niels" },
        new() { Label = "Opgemaakt", Sub = "04/09 · Niels" },
        new() { Label = "Verzonden", Sub = "05/09 · naar klant" },
        new() { Label = "Ondertekenen", State = GlV2StepState.Wacht, Sub = "1 van 2 getekend" },
        new() { Label = "Uitvoering" }, new() { Label = "Gefactureerd" }, new() { Label = "Betaald" },
    },
})
```

### Contract (27f "Statussen en opties")
| Eigenschap | Betekenis |
|---|---|
| `Steps` | Lijst `GlV2StepItemVm { Label, State?, Errors?, Warnings?, Sub?, Href? }`. Zonder `State` (= `Auto`) wordt de status afgeleid uit `Current`. |
| `State` | `Auto` · `Done` · `Current` · `Todo` · `Wacht` · `Warning` · `Error` · `Uit` — zie "Statussen" hieronder. |
| `Errors` / `Warnings` | Aantal op een stap. Toont een badge en kleurt de stap (enkel wanneer `State` op `Auto` staat én de stap niet de huidige is — zie hieronder). |
| `Current` | Index (vanaf 0) van de huidige stap. |
| `Variant` | `Lijn` (27c) · `Chips` (27b) · `Balk` (27d) · `Verticaal` (27e/27g). |
| `Size` | `Md` (desktop, standaard) · `Sm` (in kaarten/zijpanelen/tablet). |
| `Clickable` | Uit = louter weergave, geen enkele stap is een link of knop (27c se status van een wijzigingsopdracht: tonen, niet navigeren). |
| `GlV2StepItemVm.Href` | Doel-URL voor die stap — CPMCore is een MVC-app zonder client-side routing, dus "naar een stap springen" is hier gewoon navigeren. |
| `EmitStepEvents` | Laat een stap zonder `Href` toch als knop renderen die het `gl-v2-steps:step`-event afvuurt (zie "Klikken" hieronder) — enkel aanzetten als de pagina er ook naar luistert. |
| `LockAhead` | Stappen verder dan de eerstvolgende open stap zijn niet klikbaar, ook met een `Href`. |
| `StatusLabel` / `StatusTone` | Enkel bij `Balk`: statuspil links van de balk (`Ok`/`Wacht`/`Error`), bv. "VERZONDEN"/"CONCEPT"/"DEFINITIEF" — los van de status van de individuele stappen. |
| `Numbers` | Cijfers in de bollen tonen (standaard) of enkel de statusvorm (vinkje/!/–). |
| `ShowSub` | Subtekst onder elke stap tonen (27c/27e) of weglaten voor een compactere rij. |

### Statussen (27f)
`Done` (groene bol, vinkje), `Current` (groene bol, vetgedrukt label, lichte ring), `Todo` (witte bol
met rand, gedempt label), `Wacht` (goudkleurige bol — "in afwachting", bv. "1 van 2 getekend"),
`Warning` (okerkleurige bol, "!", een aandachtspunt dat de stap niet blokkeert), `Error` (rode bol,
"!", telt mee in 27d se "N stappen met fouten"), `Uit` (gestippelde bol, "–", doorstreept label — niet
van toepassing voor dit traject, bv. een geweigerde wijzigingsopdracht waarvan "Uitvoering"/
"Gefactureerd"/"Betaald" nooit meer aan de beurt komen).

- **Elke status heeft een eigen vorm** (vinkje, cijfer, "!", "–"), niet enkel een kleur — zelfde
  discipline als Meldingskaders se iconen.
- **Fout staat boven alles.** Draagt de HUIDIGE stap zelf `Errors`, dan kleurt ze vol rood —
  ongeacht haar onderliggende status, zelfs `Wacht`/`Warning`. Draagt ze enkel `Warnings`, dan komt
  er enkel een extra oker ring bij; de kleur zelf verandert niet. Een niet-huidige stap met
  `Errors`/`Warnings` (en `State = Auto`) wordt automatisch `Error`/`Warning`.
- **Klikken kan altijd terug** (een afgewerkte stap blijft een link), **vooruit enkel** als
  `LockAhead` uit staat, of naar de eerstvolgende nog niet afgewerkte stap.
- Op dossierniveau (27d se "2 stappen met fouten") telt een stap met zowel fouten als
  aandachtspunten enkel als fout — geen dubbeltelling.

### Lijn (27c) — horizontaal, met datum/wie onder elke stap
Het verloop van een wijzigingsopdracht of ander traject: bol+verbindingslijn op één rij, label
(+badge) en subtekst eronder. `ShowSub = false` geeft een compactere rij zonder de datum/wie-regel.
```razor
new GlV2StepsVm { Variant = GlV2StepsVariant.Lijn, Current = 3, Clickable = false, Steps = new() {
    new() { Label = "Offerte", Sub = "02/09 · Niels" },
    new() { Label = "Ondertekenen", State = GlV2StepState.Wacht, Sub = "1 van 2 getekend" },
    new() { Label = "Uitvoering" },
} }
```
Een geweigerde ondertekening (27c se tweede voorbeeld) zet die ene stap op `Error` met de reden als
`Sub`, en de erna volgende stappen op `Uit` — ze komen nooit meer aan de beurt in dit dossier.

### Chips (27b) — compacte pillen in een kopbalk
Voor een budgetflow of ander traject met veel stappen in weinig hoogte: ronde bol + label + badge in
een pil, korte lijntjes ertussen. Geen subtekst (de pil is daar te smal voor).
```razor
new GlV2StepsVm { Variant = GlV2StepsVariant.Chips, Current = 4, Steps = budgetStappen }
```

### Balk (27d) — smalle statusbalk voor gsm of een kaart
Te weinig breedte voor bollen-met-labels: een optionele statuspil + "Stap 4 van 9 · Dak & Afbraak" +
een foutenindicator, met dunne segmenten eronder in plaats van cirkels.
```razor
new GlV2StepsVm {
    Variant = GlV2StepsVariant.Balk, Current = 3, StatusLabel = "VERZONDEN", StatusTone = GlV2StepsStatusTone.Wacht,
    Steps = woStappen,
}
```

### Verticaal (27e/27g) — zijpaneel of tablet, met uitleg per stap
Bol+verbindingslijn links, label/badge/subtekst rechts — voor een zijpaneel (bv. naast een
budgetformulier) of een tablet-indeling (zie "Een wizard op tablet" hieronder). De badge toont hier
de VOLLEDIGE tekst ("2 fouten"), niet enkel het aantal: op deze breedte is er ruimte genoeg.
```razor
new GlV2StepsVm { Variant = GlV2StepsVariant.Verticaal, Size = GlV2StepsSize.Sm, Current = 4, Steps = budgetStappenMetUitleg }
```

### Klikken — een link wanneer mogelijk, nooit een knop die niets doet
CPMCore is een server-gerenderde MVC-app: "naar stap 3 springen" is hier gewoon navigeren naar een
URL, geen client-side state-wissel. Daarom is `GlV2StepItemVm.Href` de normale manier om een stap
klikbaar te maken. Een stap zonder `Href` rendert enkel als knop (i.p.v. louter weergave) wanneer de
pagina dat expliciet aanvraagt via `GlV2StepsVm.EmitStepEvents` — anders zou een pagina die per
ongeluk geen `Href` meegaf een stap krijgen die er klikbaar uitziet maar niets doet. Zo een knop
draagt `data-gl-v2-steps-step="{index}"` en vuurt bij een klik het `gl-v2-steps:step`-event af op de
`.gl-v2-steps`-wrapper (`gl-v2-shell.js`, `initGlV2Steps`) — een toekomstige in-paginawizard
luistert daarop:
```js
document.getElementById("wo-verloop").addEventListener("gl-v2-steps:step", function (e) {
    // e.detail.index
});
```
Vandaag heeft geen enkele pagina dit nodig (elke stap is ofwel louter weergave, ofwel een echte
`Href`) — dit is enkel het aansluitpunt, al klaar om te gebruiken. Een vergrendelde stap (`Uit`, of
voorbij `LockAhead`) rendert als `<span aria-disabled="true">`, nooit als dode link/knop. De
decoratieve bol is `aria-hidden` — de zichtbare labeltekst en `aria-current="step"` op de huidige
stap dragen de betekenis voor schermlezers.

### 27a — de "Interactief"-demo is gereedschap van het mockup, geen eigenschap van het component
27a toont het stappenplan met knoppen om LIVE van weergave te wisselen en validatie/`lockAhead`
aan/uit te zetten — dat is het ontwerphulpmiddel se eigen voorbeeldscherm om de vier weergaven en
zeven statussen in één oogopslag te vergelijken, niet een functie die het geleverde component zelf
moet hebben. Een echte gl-v2-pagina kiest zijn `Variant`/opties één keer via `GlV2StepsVm`, zoals
elke andere gl-v2-component (vergelijk Meldingskaders, dat ook geen live type-wisselaar heeft).

### Een wizard op tablet (27g/27h) — samenstelpatroon, nog geen gebouwde pagina
27g (tablet liggend) en 27h (tablet staand) tonen hoe een VOLLEDIGE budgetwizard-pagina dit
component zou gebruiken: 27g als een vast zijpaneel (`Verticaal`, `Size = Sm`) naast de inhoud, 27h
— te smal voor een vast paneel — als een `Balk` bovenaan die bij een tik een schuifpaneel
(`Verticaal`) opent. Dit zijn **samenstelpatronen voor een toekomstige gl-v2-budgetpagina**, geen
geleverde schermen in deze ronde: Budget (`BudgetParams`/`BudgetVerkoop`/`BudgetResultaat`/
`BudgetVergelijken`) is nog volledig legacy, dus er is vandaag geen gl-v2-wizardpagina om dit
component in te zetten. Zodra Budget aan de beurt is in de gl-v2-migratie, is dit de aanbevolen
opbouw: `Verticaal` als vast paneel ≥1024px, dezelfde `Verticaal`-lijst in een schuifpaneel
(`position:absolute` overlay, zelfde recept als de project-inner-menu-sheet op gsm) onder die
breedte, geopend door op een `Balk`-kopbalk te tikken.

### Loginsessie (okt. 2026, `Program.cs`, cookie-instellingen)
- Medewerkers (`cpm:user-type` = internal): blijvende cookie (`IsPersistent`), 14 dagen glijdend, **absolute grens 30 dagen** sinds het inloggen
  (`IssuedUtc`, gecontroleerd in `OnValidatePrincipal`). Portaalgasten (aannemer/klant): sessiecookie zoals voorheen.
- `OnValidatePrincipal` controleert `Users.IsActive` (2 min gecachet per gebruiker): een gedeactiveerde gebruiker verliest binnen enkele minuten toegang.
- Cookie: `Secure` altijd (in Development `SameAsRequest`), `SameSite=Lax` (niet Strict: de terugkeer van Microsoft/Google is cross-site), `HttpOnly`.
- Niet gewijzigd: de Microsoft-sessie zelf en `Prompt = select_account`. Bestaande ingelogde gebruikers houden hun oude sessiecookie tot ze opnieuw inloggen.

## Betalingsgroep bewerken / Nieuwe betalingsgroep (design-handoff punt 26a–d, okt. 2026)
Vervangt in gl-v2 het legacy `PaymentStagesAddUpdate`-scherm (de legacy actie stuurt in gl-v2 door; voor de oude layout blijft hij ongewijzigd).
- **26a** — modal "Nieuwe betalingsgroep" (`_NewPaymentGroupShellV2` + AJAX-inhoud `_ModalNewPaymentGroupV2`, actie `NewPaymentGroupModal`). Vertrek van een bestaande groep (dit project eerst, dan andere projecten; zoekveld; voorbeeld met schijven en totaal) of "Leeg" (één schijf "Bij de voorlopige oplevering", 100 %). Naam standaard "<groep> (kopie)", btw-type uit de bron als dat type voor dit project bestaat. Enkel naam, btw en schijven worden gekopieerd. **"Kopiëren en bewerken" is een GET** naar de bewerkpagina: er wordt niets bewaard tot "Betalingsgroep opslaan", zodat annuleren geen wees-groep achterlaat.
- **26b/26c** — `PaymentGroupEditV2` (+ `SavePaymentGroupV2`). Kaart Groep (naam, btw, eenheden-chips met "+ eenheid") en kaart Betalingsschijven (sleephandvat, vinkje, nummer, omschrijving, percentage, dupliceren/verwijderen per rij; selectiebalk met Dupliceren/Verwijderen/Selectie opheffen; "Schijf toevoegen", "Schijven overnemen uit andere groep"). Totaalbolletje rood bij ≠ 100 %, groen bij 100 %; de actiebalk meldt wat er nog ontbreekt en blokkeert opslaan. Op <768px worden rijen kaarten met grote knoppen (≥44px), zonder sleephandvat/selectie, en blijft de totaal-kop vastgepind (daarvoor staat `overflow: clip` op de full-height-body en de kaart — `hidden` zou het scrollvak voor `sticky` worden).
- **26d** — dupliceren per rij zet de kopie direct eronder (gemarkeerd tot je ze aanpast); meerdere geselecteerde rijen worden als blok na de laatste geselecteerde gekopieerd. "Dupliceer groep" (alleen bestaande groep) opent 26a met die groep gekozen. Nieuwe en overgenomen schijven komen vóór de eindafrekening (tenzij die vastligt). De laatste rij draagt de EINDAFREKENING-badge.
- **Schijfvolgorde = Id-volgorde** (geen volgorde-kolom; PaymentStagesV2, de "bereikt"-modal en facturatie sorteren allemaal op Id). Slepen/dupliceren herschikt daarom door de inhoud van NIET-vaste schijven over de bestaande vrije Id-slots te verdelen (`AssignStageSlots`); extra schijven worden achteraan ingevoegd. Vaste schijven houden hun Id. Geen migratie nodig.
- **Vast** = gefactureerd (`InvoicesDetails` LineType "Stages"), per eenheid bereikt (`UnitPaymentStageReached`) of trigger van een wijzigingsopdracht-betaalschijf (`ChangeOrderPaymentTerm.TriggerStageId`): niet verwijderen, niet verplaatsen, percentage niet verlagen. Een nieuwe schijf kan niet vóór een vaste schijf als er geen vrij slot is — de server meldt dat expliciet.
- **Server herhaalt elke regel** (`SavePaymentGroupV2`): naam, btw-type (uit de btw-types van de factureerder van het project), ≥1 schijf, omschrijving en 0 < % ≤ 100 per schijf, totaal exact 100 %, vaste schijven. Fouten komen in het gedeelde foutoverzicht (punt 24).
- **Eenheden**: koppeling = `UnitConstructionValue.PaymentGroupId` (wat PaymentStagesV2 leest) plus `Units.PaymentGroupId`; een eenheid zonder constructiewaarde krijgt een lege rij. Een eenheid met een factuurregel in de groep blijft vast gekoppeld (slotje, geen ×). Een eenheid die al in een andere groep zit, verhuist bij opslaan.
- `PaymentStagesV2` toont voortaan ook groepen zonder eenheden (anders is een nieuwe groep onvindbaar); de knop "Betalingsgroep" opent 26a, "Groep bewerken" gaat naar de nieuwe pagina.
- Niet gedaan: "Standaard wet Breyne Sjabloon" uit de mockup (er bestaat geen sjabloonbron — het verschijnt vanzelf zodra het als betalingsgroep bestaat); touch-slepen (gsm gebruikt dupliceren/verwijderen, zoals 26c); pijltjestoetsen op het handvat verplaatsen een rij als toetsenbordalternatief.

## Nummering offertes & wijzigingsopdrachten (okt. 2026, migratie 070)
- Publiek nummer = `OF-2026-014` (offerte) / `WO-2026-006` (wijzigingsopdracht); vanaf versie 2 met suffix: `OF-2026-014-v2`. Teller **per project, per jaar, per type**; het interne Id verschijnt nergens meer. Verwijderde nummers worden niet hergebruikt (teller = max + 1).
- "Nieuwe versie" (`SourceKind = 2`) erft jaar + teller van de eerste versie en krijgt `VersionNo + 1` (`RootChangeOrderId` = eerste versie). Een kopie (`SourceKind = 1`) en een omzetting offerte → WO (`SourceKind = 3`) krijgen een eigen nieuw nummer.
- Toegekend in `cpmRunningContext.SaveChanges` (`DALCore/ChangeOrderNumbering`), dus voor élke plek die een ChangeOrder aanmaakt. `ChangeOrder.PublicNumber` formatteert; controllers gebruiken `CoNo(...)` voor verwijzingen op Id. PDF, ondertekendossier, mail, lijst, detail en facturatie tonen hetzelfde nummer. Migratie 070 nummert bestaande rijen achteraf (op Id-volgorde) en moet **vóór deploy** gedraaid zijn.
- Nog niet omgezet: de oude factuur-selectietabel (`Views/Invoices/Partials/_ChangeOrderLinesTable.cshtml`, eigen code `WO-{jaar}-{id:D5}`) en reeds bestaande ondertekendossiers (houden hun oude `DocumentNumber`).

## Projecten/AddContractV2 — "Contract toevoegen" (okt. 2026)
Zelfde pagina en bouwstenen als `EditContractV2` (14c/14d; zelfde CSS `gl-v2-projecten-editcontract.css`, zelfde JS `gl-v2-projecten-editcontract.js`, `window.glV2EditContractConfig.isAdd = true` schakelt het toevoeg-gedrag in). `AddContract` GET/POST kiest `AddContractV2` in de gl-v2-ervaring; de legacy view blijft ongewijzigd.
- **Leverancier**: zoekveld (`#ddlCompany`, select2) tenzij de pagina met `?companyid=` opent (vanuit een leverancier) — dan staat hij vast zoals bij bewerken. Een andere leverancier kiezen vervangt de lotenlijst (bevestiging als er al loten staan); de lotenkiezer blijft uitgeschakeld zonder leverancier.
- **Foutoverzicht (punt 24)**: `_ErrorSummaryV2` bovenaan de scroll-wrapper; leverancier via `data-gl-v2-required` + locatie, "minstens één lot" als eigen validator in `GlV2ErrorSummary.init`; de server herhaalt beide (`Contract.Company.ID`, `Activities`) met `ModelState.AddModelError` + `GlV2ErrorLocations`.
- **Kruimelpad (One-Line Topbar Rule + Clickable-Crumb Rule)**: stopt bij "Leveranciers" met `BreadcrumbLastIsLink = true`, zodat "Toevoegen" de titel niet herhaalt. Alleen in de gl-v2-tak.
- Twee opslagknoppen: "Contract toevoegen" en "Opslaan en nog een toevoegen" (`saveAction=addAnother`). Bijbestellingen pas na opslaan (het lot bestaat nog niet).
- `PopulateAddContractLookups` vult nu ook de leveranciersactiviteiten en werfleiders, zodat de lotenkiezer ook na een mislukte POST (Add én Edit) gevuld blijft.
- `EditContractV2` draait nu ook op het Foutoverzicht (punt 24): dezelfde partial, dezelfde `GlV2ErrorSummary.init` (verplichte velden via `data-gl-v2-required`, "minstens één lot" als validator) en dezelfde server-regel in `EditContract` POST. De verouderde zin "zelfde formulier voor een nieuw contract" is weg (toevoegen heeft een eigen pagina).

## Keuzelijst met zoekveld en knop — design-handoff punt 34 (okt. 2026) — project-wijd component
Bron: `design-handoff/CRM Keuzelijst met invoervak.dc.html` (34a live, 34b alle staten, 34c wat verandert, 34d lijst open). **Vervangt**
de blauwe select2-zoeklijst én de oudere zoekende dropdown (trigger + tweede invoervak in het paneel, 8f punt 3); combineert die met de
keuzelijst-met-knop (14d punt 3). Voortaan het ENIGE keuzelijst-met-zoeken-component: je tikt in het veld zelf, geen tweede invoervak.

**Onderdelen**
- `Views/Shared/GlV2/_GlV2Combo.cshtml` (+ `Models/GlV2/GlV2ComboVm`) — de markup (volledige gesloten staat). Binnen een `.gl-v2-field` met
  `<label for="<id>_input">`. De bestaande wrappers `EditorTemplates/GlV2SearchSelect` en `Projecten/Partials/_ProjectFormV2SearchSelect` gebruiken het
  bewust NIET (zie "Toegepast" hieronder).
- `wwwroot/js/gl-v2-combo.js` (`window.GlV2Combo`, geladen project-wijd in `_LayoutV2`) — bedraadt elke `[data-gl-v2-combo]` vanzelf, ook rijen die later
  in de DOM komen (MutationObserver). Pagina-JS hoeft niets aan te roepen. De vijf pagina-kopieën van `wireSearchSelect` slaan een combo over
  (`data-gl-v2-combo`-guard) en blijven enkel als dode code voor het oude markup staan.
- `wwwroot/css/gl-v2/combo.css` — alles onder `.gl-v2 .gl-v2-combo…` (twee klassen diep, wint dus op gelijkspel van shell/forms), `[hidden]`-guards.

**Opmaak (34b/34d)**: veld 40px, rand 1px `rgba(44,59,42,.14)`, radius 8px; focus/open 1,5px primair + ring `0 0 0 3px rgba(0,83,45,.10)`; icoon voorin (wordt een
vergrootglas tijdens het typen), × wist (alleen met een waarde), ˅ opent (draait open), spinner tijdens een server-zoekopdracht. "Nieuw" plakt aan het veld
(rand `#7A9E6E`, tekst `#2F6038`, radius `0 8 8 0`); zonder knop krijgt het veld rondom radius 8px ("ZONDER KNOP"). Paneel: 4px onder het veld, radius 10px, rijen
40px (48px op gsm), actieve rij `--gl-v2-bg`, gekozen rij een vinkje (+ primair initialenvlak), zoekterm vet en groen (`#E2ECDA`), tweede regel (btw-nummer,
gemeente) onder de naam, kop "3 GEVONDEN"/"ALLE BEDRIJVEN · n" met "↑↓ kiezen · Enter", onderaan `"…" aanmaken als nieuw <entiteit>`.
Staten: leeg, gekozen (tweede regel als hulptekst onder het veld), typen, zoeken bezig, verplicht-leeg (rood, 1,5px), onbekende tekst (`.is-unknown`, rood, "Niet
gevonden — kies uit de lijst of klik Nieuw"), alleen-lezen (`.is-readonly`), uitgeschakeld (`.is-disabled`).

**Gedrag**: focus/klik opent; typen filtert (statisch, lokaal op naam + tweede regel) of zoekt op de server (250 ms debounce, `data-min-chars`, POST `{term, countryId}` →
`[{id,text,sub|extra}]`); ↑↓ lopen, Enter kiest (en dient het formulier nooit in), Esc sluit en herstelt, **Tab kiest het uitdrukkelijk gekozen (of enige) resultaat en gaat
door naar het volgende veld**; tekst zonder keuze bij blur = onbekend (id gewist); × wist en opent de lijst. Het veld houdt de focus na een keuze (mousedown in het paneel is
onderdrukt). Tot 7 opties blijft de gewone `GlV2Select`-lijst; vanaf 8 dit veld (34c).

**Contract** (data-attributen op `.gl-v2-combo`): `data-lookup-url` of `data-options` (JSON `[{id,text,sub}]`), `data-min-chars`, `data-country-source` (CSS-selector; of
`[data-gl-v2-address-block]` + `[data-role=country-select]`), `data-allow-new` + `data-new-entity`, `data-avatar="initials"`, `data-list-label`, `data-empty-value` (`""` of `"0"`),
`data-icon`. Events (bubbelen): `change` + `input` op de verborgen id, `gl-v2:combo-select {id,text,item}`, `gl-v2:postal-selected` (zelfde detail, voor de bestaande
adrespagina's), `gl-v2:combo-new {term}` (de pagina opent het zijpaneel "Nieuw …" met die naam). API: `GlV2Combo.setValue(root,id,text,sub)`, `.setOptions`, `.setDisabled`, `.init(scope)`.
Foutoverzicht (punt 24): `data-gl-v2-required` op de omhullende `.gl-v2-field` werkt ongewijzigd (de engine leest de verborgen id); `.is-error` op de `.gl-v2-field` kleurt het veld.

**Gsm**: invoer 16px (iOS-zoomregel), veld 44px. Het veld is een zoekveld voor `GlV2MobileSearch` (`.gl-v2-combo-input`, kind `trigger`): tijdens het typen staat het veld
bovenaan en hangt het paneel eronder, boven het toetsenbord (`.gl-v2-combo-panel.is-keyboard-anchored`); de Annuleer-knop sluit het paneel via de gedeelde backdrop.

**Toegepast**: `Projecten/AddContractV2` + `EditContractV2` (leverancier — vervangt select2, zonder Nieuw-knop want er is geen bedrijfs-aanmaakflow in deze pagina). **Bewust NIET omgezet (beslissing Niels, okt. 2026)**: alle postcode-/gemeentevelden en het weerstation — `EditorTemplates/GlV2SearchSelect` en `Projecten/Partials/_ProjectFormV2SearchSelect` behouden hun bestaande trigger-met-paneel-opmaak (en dus ook de bedrijfsvelden die die partial gebruikt). Het combo-component is voor die plekken beschikbaar maar wordt er niet automatisch ingezet; een pagina die het wil, rendert `GlV2/_GlV2Combo` zelf. Ook niet omgezet: de meervoudige kiezers (chips), de eenhedenkiezer op AddClientAccount, de werfleider-keuzelijst, `GlV2Select`-enumlijsten (≤ 7 opties) en de select2-filters op `Leveranciers/IndexV2` en `Units/UnitFormV2`.

## Verlaat-bewaking — "Wijzigingen niet opslaan?" bij élke link (okt. 2026)
`wwwroot/js/gl-v2-leave-guard.js` (project-wijd, geladen in `_LayoutV2`) toont de eigen bevestigingsmodal i.p.v. de browserdialoog zodra een link de pagina verlaat terwijl er
niet-opgeslagen wijzigingen zijn — dus ook via zijmenu/rail, kruimelpad, projectmenu en flyouts, niet enkel via "Annuleren"/terugpijl. Geen pagina-JS nodig: een pagina doet mee via de
bestaande conventie — dirty-badge (id eindigt op `dirty-badge`, zichtbaar bij wijzigingen) + modal (`.modal`, id bevat `discard` en eindigt op `-modal`) met bevestigingslink (`<a>`, id
`discard…-confirm`). De bevestigingslink krijgt de aangeklikte bestemming als `href`; bevestigen verbergt de badges zodat er geen browserwaarschuwing volgt. Genegeerd: `target=_blank`,
downloads, `#`/`javascript:`-links, `data-bs-toggle`-links en links binnen een modal; een pagina zonder eigen modal valt terug op de browser. Dekt alle pagina's met een dirty-badge
(Projecten Toevoegen/Edit, Klanten, Leveranciers, EditContract, UnitForm, Aandelen basisakte, Betalingsgroep). De browserdialoog blijft enkel over voor tabblad sluiten/vernieuwen.

## PWA — downloads vanuit het browservenster (okt. 2026)
Staat de app geïnstalleerd (ook op desktop), dan vangt Chrome/Edge een klik op een link binnen de scope (`/`) en opent die in het app-venster: de download of PDF verschijnt daar, niet in het browservenster waar je klikte.
Een manifest-instelling om dat uit te zetten is er niet (stabiel). Oplossing in `wwwroot/js/pwa.js`: in een gewoon browservenster (niet standalone) loopt een klik op een downloadlink via `fetch` + blob — geen navigatie, dus niets om te vangen.
- **Welke links**: `data-gl-v2-download`, `download`, of een pad met `Export…`, `Download…`, `Print…` (de `Print…List`-acties leveren een PDF), `…Pdf…`, `…Excel…`, `…Csv…`, `…Xlsx…`, `…Zip…`, `GuaranteeDoc`. Een nieuwe downloadlink met een andere naam krijgt `data-gl-v2-download`.
- **Wat er met het antwoord gebeurt**: bijlage (`Content-Disposition: attachment`) → bewaard onder de bestandsnaam van de server; PDF/afbeelding inline → blob in een nieuw tabblad; HTML (een echte afdrukpagina) → gewone navigatie, dus die kan in het app-venster blijven openen; fout → de gewone link.
- In het app-venster zelf (standalone) werkt de gewone link zoals voorheen.

## PDF-documenten (gl-v2) — design-handoff punt 35/36, `CRM Documentlayout.dc.html`
Projectwijde QuestPDF-opmaak voor élk document (factuur, offerte/wijzigingsopdracht,
klantenlijst, aannemerslijst, prijslijst, budget): groene band boven/onder (6mm, `#00532D`),
18mm zijmarge, Playfair Display enkel voor de documenttitel, IBM Plex Sans voor al de rest,
volledige kop op pagina 1 / compacte kop op vervolgpagina's, voet met adres · contact ·
rechtsvorm+btw+IBAN · "pagina x/y". Code in `CPMCore/Documents/GlV2/`; volledig logboek
(architectuur, bewuste afwijkingen van het ontwerp, open punten) in
`docs/voortgang/DOCUMENTLAYOUT_VOORTGANG.md`.

**Enkel gl-v2** (`ViewData["UseGlV2Layout"]`, dezelfde `gl_v2_preview`-cookie als overal): wie niet
in gl-v2 zit, ziet de bestaande PDF-opmaak, ongewijzigd. **Raakt `ServiceCore/Invoicing/Pdf/` niet**
— de JSON-gebaseerde LayoutA/B/HE-facturatiepipeline (per `IssuerCompanyBO.TemplateKey`
instelbaar, gebruikt door zowel BCO als Group LN) is en blijft een apart systeem.

**Bedrijfsgegevens op het document** (logo, naam, adres, btw, IBAN) komen altijd van het echte
facturatiebedrijf van het project (`IssuerCompanyBO`, dezelfde tabel als de facturatie), nooit
hardcoded: eerst `Project.IssuerCompanyIdBuilder` (het facturatiebedrijf-aannemingen — de
hoofdregel voor offerte/wijzigingsopdracht), bij een coördinatieproject anders
`Project.CoordinationIssuerCompanyId`, anders het als "externe standaard" gemarkeerde
facturatiebedrijf — dezelfde regel als `ProjectenController.Coordinatie.EnsureSupplierIssuerLink`.
Een `appsettings`-fallback (`GlV2PdfCompanyOptions`) bestaat enkel voor het geval geen van de drie
iets oplevert (zou niet mogen voorkomen); die velden staan bewust leeg tot iemand ze invult — een
PDF naar een klant toont nooit een verzonnen btw-nummer of rekeningnummer.

**Eerste document (okt. 2026): offerte** (`ChangeOrderDocumentV2`, punt 35d), achter dezelfde actie
als de legacy-PDF (`ProjectenController.ChangeOrders.ChangeOrderPDF`). De wijzigingsopdracht
(`IsQuote == false`) deelt dezelfde klasse maar wordt bewust niet meer actief gevolgd tot de offerte
af is — die heeft volgens het ontwerp een eigen opbouw (facturatieplan, handtekenvak per
mede-eigenaar). Visueel vergeleken met het echte design-handoff-voorbeeld: kop toont enkel het logo
(groter dan het ontwerp, geen bedrijfsnaam ernaast), metadata-blok (`GlV2PdfComponents.MetaAdres`)
zonder rand of titel — label/waarde links, klant + adres rechts —, voet in twee regels per kolom,
Voorwaarden/Voor akkoord als twee kolommen naast elkaar. Volledig logboek + bekende afwijkingen
(geen postnummer/groepscodes in de tabel, één handtekenvak i.p.v. per mede-eigenaar, geen RPR-
vermelding) in docs/voortgang/DOCUMENTLAYOUT_VOORTGANG.md — inclusief een werkende manier om het document visueel
te testen zonder in te loggen, en de volledige broncode van dat testprogramma om het op een andere
pc opnieuw aan te maken.

**Open punt, nog niet gebouwd** (docs/voortgang/DOCUMENTLAYOUT_VOORTGANG.md "Open punt"): voor een
coördinatieproject zou `InvoiceableByBouwheer` (`ChangeOrderDetailV2`) eigenlijk nooit aan mogen
staan — het coördinatiebedrijf is dan zelf geen bouwheer — en mogelijk hoort er een vermelding op
het document als het facturatiebedrijf niet de aannemingsfirma zelf is. Wacht op een gerichte
beslissing (exacte tekst/gedrag) vóór dit op `ChangeOrderDetailV2` gebouwd wordt.


## Publieke ondertekenpagina — design-handoff punt 36 (okt. 2026)

`Views/Ondertekenen/Document.cshtml` volgt `design-handoff/CRM Ondertekenen portaal.dc.html` (36a–36d), stijl in `gl-v2-public.css`
(`.gl-v2-sign-*`), gedrag in `wwwroot/js/gl-v2-tekenen.js`. Toestanden via `data-state` op `.gl-v2-sign`: **todo** (36a: akkoordkader,
"Akkoord en ondertekenen", "Weigeren"), **processing** (36b: banner + vijf stappen, document dimt en klapt in tot een strook van 180px),
**waiting** / **done** (36c: banner, stappen, bij done "Download ondertekende PDF" + "Echtheid controleren"), **error** (36d: rode stap +
"Opnieuw proberen"/"Contact opnemen"), **declined** en **closed**. Bewuste afwijkingen van de handoff: geen itsme (verificatie blijft e-mail/sms-code +
handtekeningvak, de knop heet "Akkoord en ondertekenen"); stappen 3–5 (verzegelen, ondertekeningsblad, bevestiging) staan pas op "klaar" als de
laatste eigenaar getekend heeft — bij "waiting" blijven ze open; tijdstippen enkel waar de server ze kent; de eenheid in de ondertitel komt via `ISigningDocumentSource.GetUnitLabelAsync` → `SigningSessionView.UnitLabel`; secundaire tekst gebruikt `--gl-v2-muted` (#5a6b58) i.p.v. #7a8a78 voor contrast ≥ 4.5:1. Lettertypes: lokaal IBM Plex Sans en
Playfair Display (dezelfde bestanden als de PDF) — de CSP laat enkel 'self' toe.

**Beweging (één geschreven moment: het verzegelen).** Na "Ondertekenen" schuift het tekenvak weg (180ms), de stappen lopen na elkaar af
(minstens 520ms per stap, nooit langer dan de echte serverantwoorden): stip vult zich + vinkje tekent zich (stroke-dashoffset), de lijn naar de volgende stap
loopt dicht (scaleY, 420ms, exponentiële ease-out), de actieve stap pulseert zacht. Daarna herlaadt de pagina naar de server-toestand en speelt dezelfde
stappen daar één keer snel in (sessionStorage-vlag `glSignArrived`). Overige beweging is feedback: kleurovergang van de chip (300ms), indrukken van knoppen.
`prefers-reduced-motion`: geen beweging en kortere pauzes; kleur- en statuswissels blijven. Enkel de wrapper rond de PDF verandert van hoogte, de iframe niet.


## Publieke verificatiepagina — design-handoff punt 37 (okt. 2026)

`Views/Ondertekenen/Verifieer/Index.cshtml` (+ `NotFound.cshtml`) volgt 37a–37c van `CRM Ondertekenen portaal.dc.html`, op hetzelfde raamwerk als de
ondertekenpagina (`.gl-v2-sign` kop/chip/banner/kaarten + `.gl-v2-ver-*` in `gl-v2-public.css`). Rechtsboven "Echtheidscontrole" met slotje. Toestanden via
`data-state`: **done** (Voltooid: "Ondertekend · geldig", groene banner), **todo** (Ter ondertekening: neutrale banner, ondertekenaars met "Wacht"),
**declined** (Geweigerd/Verlopen/Geannuleerd: rode banner, "Niet ondertekend"), **closed** (In voorbereiding), en `NotFound` voor een onbekend id. Secties:
Ondertekenaars (naam + hoedanigheid, tijdstip, methode, status), Digitale vingerafdrukken (origineel en, indien voltooid, de ondertekende PDF + de uitleg
waarom ze verschillen), Controleer je eigen bestand. De bestandscontrole (`wwwroot/js/gl-v2-verifieer.js`) rekent de SHA-256 in de browser (Web Crypto, enkel via
https), vergelijkt met beide waarden en toont 37b (komt overeen met waarde 1 of 2) of 37c (komt niet overeen); het bestand verlaat het toestel niet. Beweging: de
uitslag stijgt in en de berekende vingerafdruk onthult zich van links naar rechts (clip-path); `prefers-reduced-motion` schakelt dit uit.
Afwijkingen: methode = e-mailcode/sms-code (geen itsme); geen paginatelling bij de vingerafdrukken (de service kent ze niet); de pagina toont nu namen van de
ondertekenaars (in het ontwerp), terwijl `PublicVerificationView` er eerder bewust geen toonde — de link bevat een onraadbaar GUID, maar wie hem heeft ziet dus de namen.

**Naam in de kop van de publieke pagina's (okt. 2026):** het Group LN-logo blijft staan, de naam ernaast is die van het uitgevende facturatiebedrijf
(zelfde bron als de wijzigingsopdracht-PDF: `ChangeOrderIssuerResolver`, via `ISigningDocumentSource.GetIssuerNameAsync` →
`SigningSessionView`/`PublicVerificationView.IssuerName`; `_LayoutPublic` leest `ViewData["PublicBrand"]`, zonder bedrijf valt het terug op "Group LN").
(Een eerdere versie toonde het bedrijfslogo als data-URI zonder naam; die is teruggedraaid op verzoek.)


## Projecten/Traject en Dossiers — design-handoff punt 30–33 (okt. 2026)

Bron `design-handoff/CRM Traject en dossiers.dc.html`; voortgang en keuzes in `docs/voortgang/TRAJECT_VOORTGANG.md`. Beide pagina's volgen het patroon van Project bewerken (punt 19) en de
wijzigingsopdrachten (28): `GlV2FullHeightBody`, dossiermenu (`ProjectMenu` + Phone), `.gl-v2-tabbar` met **kerncijfers rechts** (`.gl-v2-tr-stats`/`.gl-v2-tr-chip`, verborgen op gsm),
geen KPI-strip, topbar-acties (`PageActions`) met een `MobileQuickActions`-twin op gsm.

**Hergebruikte componenten (geen eigen varianten):** `GlV2/_Steps` (Chips voor de fases, Lijn voor de nutsstappen, Verticaal voor de status naast het formulier), meldingskaders 25b
(`gl-v2-notice-expanded` met `.gl-v2-notice-bar-action` als tekstlink rechts — zo tekent het mockup "Naar dossier"), `GlV2/_SelectList`, `GlV2/_GlV2Combo` (netbeheerder),
`GlV2/_DateField`, `GlV2/_ModalConfirm`, `.gl-v2-menu` ("+ Nieuw", ···, kolommen), modals type 2 (`gl-v2-modal-form`) en `gl-v2-section-card`/`gl-v2-form-actionbar` voor het
nutsformulier. `GlV2DatePicker.init()` is nu idempotent (`data-gl-v2-dp-wired`) omdat modals/popovers AJAX-inhoud krijgen.

**Eigen klassen** (`gl-v2-projecten-traject.css`: `gl-v2-tr-*`; `gl-v2-projecten-dossiers.css`: `gl-v2-dos-*`; beide laden vóór `gl-v2-shell.css` → `.gl-v2` extra in de selector waar een
shell-regel overstemd wordt, en elke `[hidden]` heeft een guard):
- **Bolletje** (`.gl-v2-tr-dot`): elke status een eigen *vorm*, niet enkel een kleur — vinkje (bereikt), uitroepteken (te laat), leeg (nog te doen), streepje gestippeld (n.v.t.), klok
  (bezig), verbod (geblokkeerd).
- **Fase** (`.gl-v2-tr-fase`): afgerond/gepland ingeklapt, actieve fase groen omrand, een fase met een te late mijlpaal staat open; badge "Gepland · 1 te laat".
- **Segmentknoppen** (`.gl-v2-tr-seg`, `.gl-v2-tr-radioseg`) voor filters en korte keuzes; **selectiebalk** (`.gl-v2-tr-selbar`, donker, onderaan) voor bulkacties.
- **Matrix** (`.gl-v2-tr-matrix` eenheid × mijlpaal, `.gl-v2-dos-matrix` eenheid × nutstype): cel = bolletje/status + datum + regel; lege cel = gestippelde "Aanvragen"-knop; popover op de cel
  (`.gl-v2-tr-pop`, bottom sheet op gsm). Op gsm wordt de nutsmatrix een kaart per eenheid (kolomkop uit `data-label`).
- **Voortgangssegmenten** (`.gl-v2-dos-seg`): dunne balkjes, groen = gedaan, rood = dossier te laat; nuts = 6 stappen, ander dossier = checklist of 4 (status).
- **Werkstroom** (`.gl-v2-dos-flow`): stap-bol + datumveld per rij; de status rechts volgt uit de datums en wordt live herrenderd (`gl-v2-projecten-dossiers-form.js`).
- **Checklist** (`.gl-v2-dos-chk`): eigen vierkant aanvinkvakje (geen browserdefault), eigen items verwijderbaar, "+ Item toevoegen".

**Regels:** de status van een nutsdossier zet je nooit zelf (behalve Geannuleerd) — ze volgt uit de laatst ingevulde datum (`NutsChecklistSpiegel.BerekenStatus`/`DossierWeergave`);
het mijlpaalformulier is één formulier voor toevoegen én bewerken; "Sync met sjabloon" toont eerst wat verandert (nieuw/gewijzigd/niet meer in sjabloon) en past enkel het aangevinkte toe,
bereikte mijlpalen nooit; documenten van een dossier zijn gewone documenten in het documentencentrum (map "Overige", nooit gekoppeld aan eenheid/klant, dus nooit zichtbaar voor kopers
of op de website) die via `ProjectDossierDocument` aan het dossier hangen. Formulierscherm volgt de verlaat-bewaking (dirty-badge + `gl-v2-discard-changes-modal`).

### Update 07/10/2026 — IssuerCompaniesEditV2 aanpassingen
- Facturatie: Peppol-blok verborgen zodra een Octopus-dossier gekoppeld is (waarden blijven als hidden inputs meegepost).
- Bank: statusfilter (Alle/Actief/Standaard/Afgesloten) via het standaard filters-component; "Rekening afgesloten" in de modal zet Geldig tot = vandaag (status afgeleid uit ValidTo <= vandaag, server forceert IsDefault=false).
- Boekhouding: Octopus-card volle breedte, stappen als kolommen; stap 2/3 `inert` + gedimd zolang het token ontbreekt/verlopen is. Daaronder 2 kolommen: Boekjaren + Veldkoppeling | Verkoop-btw-codes.
- Lay-out & e-mail: preview-kaart even hoog als de linkerkolom; "Reset naar standaard" = `gl-v2-btn-warning`.

### Update 08/10/2026 — Eén "niet-opgeslagen wijzigingen"-vraag
- Een formulierpagina toont enkel de eigen modal "Wijzigingen niet opslaan?" (gl-v2-leave-guard.js); de standaard browserdialoog ("Site verlaten?") mag er nooit náást verschijnen.
- Een `beforeunload`-handler op een pagina blijft alleen voor sluiten/herladen/adresbalk; hij moet stilvallen zodra de dirty-badge verborgen is (de leave-guard verbergt die na bevestiging) en vóór elke eigen submit/redirect worden verwijderd.

## Instellingen/Prijsreferenties verkoop en Referentieprojecten — design-handoff punt 38 (08/10/2026)
Twee beheerpagina's van de budgetwizard, opgebouwd uit bestaande componenten (tabbar en sectiekaart 8e, velden 19/4i,
zoekveld 34, meldingskaders 25, actiebalk 8e·5). `InstellingenController.Budget.cs` vertakt via de gebruikelijke
`UseGlV2Layout`-ternary naar `BudgetPrijsReferentiesV2`, `BudgetReferentieProjectenV2` en (enkel gl-v2) de controlestap
`BudgetReferentieImportControleV2`. Page-CSS: `gl-v2-instellingen-budgetreferenties.css` (klassen `.gl-v2-bref-*`; de
shell-overrides staan onder `.gl-v2-bref …`, laadvolgorderegel). Migratie 077 (archiveren, niet-gematchte regels, CreatedBy).

**38a/38b Prijsreferenties.** `.gl-v2-tabbar` Bouw/Grond met `.gl-v2-tabbar-count`; per tab een sectiekaart "… toevoegen"
(raster `110px · 1.6fr · 160px · 150px · 1.2fr · 1.1fr · auto`: code met vaste prefix "B-"/"G-" achter een
`.gl-v2-field-divider`, prijs met eenheidblok `€/m²`, `GlV2/_DateField`, `GlV2/_SelectList` voor het optionele project) en een
sectiekaart met de lijst: toolbar (zoekveld, projectfilter als bare `_SelectList`, `.gl-v2-toggle-switch` "Enkel ouder dan 12
maanden", "sorteer: datum ↓"), rasterrijen `80px · 1.4fr · 160px · 140px · 1fr · 1fr · 120px · 64px`, actualiteit als
`.gl-v2-badge` (`is-positive` Actueel · `is-attention` Ouder dan 12 m. · `is-inactive` Gearchiveerd), rij-acties volgens het
Facturen-recept (`.gl-v2-row-action` 26×26 bare; `-primary` = bewerken, `-danger` = verwijderen, archiveren/herstellen
neutraal; elk met een visueel verborgen `.gl-v2-row-action-label`). De tabelkop volgt ook het Facturen-recept (wit,
primair-groen 11px, hairline) en niet het mockup-tintje `#F7F9F5` — dat was niet te onderscheiden van de paginakleur.
Alle velden in deze rasters krijgen `width:100%; min-width:0` (een `<input>` heeft een intrinsieke breedte van ±20 tekens
en duwde het datumveld anders over "Bron" heen). **Bewerken per rij** = de weergaverij wisselt met een verborgen formulierrij eronder (zelfde raster,
velden zonder label, ✓/✕ rechts) — geen modal. Lege staat na filter met "wis de filter "…"". Infokader (25a compact) onderaan.
Codes tonen als `B-01`/`G-07` (`BudgetPrijsReferentieBO.CodeLabel`); export als .xlsx. Het codeveld stelt de eerstvolgende
vrije code voor. Filteren/zoeken is client-side; na een POST opent de tab van het bewerkte type (TempData).

**38c Referentieprojecten.** Geen tabbar. Twee sectiekaarten in `.gl-v2-bref-cards`: *Uit Excel inladen* (sjabloonknop in de
kaartkop, uploadvak `.gl-v2-bref-drop` in de taal van de foto-dropzone van Projecten/EditV2, knop "Inladen en controleren") en
*Uit een project van de app* (projectkeuze als `GlV2/_GlV2Combo` met statische `OptionsJson` — punt 34, zoeken in de lijst zelf —
→ `BudgetReferentieProjectPreview` vult vier alleen-lezen tegels: eenheden, GBA, facturen of contracten, status; "Snapshot
maken" pas actief als er bedragen zijn; GBA en eenheden zijn optioneel zelf in te vullen voor een project zonder budget/units).
Lijst met zoekveld, raster `1.6fr · 100 · 100 · 70 · 80 · 120 · 100 · 80 · 100 · 110 · 64px`, bron als badge (Snapshot
`is-positive` / Excel `is-neutral`), tweede regel onder de naam ("Excel · Niels, 02/10/2026" of in warning-kleur "3 activiteiten
niet gematcht"), kolom "Index S / I" = factor peildatum → vandaag. Uitklappen per rij toont de bedragen per activiteit met
match-badge. Infokader: zonder GBA geen €/m².

**38d Controle na Excel-import.** Eigen pagina (`ViewData["GlV2FullHeightBody"]`, `BackUrl`), `<form>` als flexkolom met
scrollend lichaam en `.gl-v2-form-actionbar` onderaan (links de staat "n regels nog te koppelen — opslaan mag…", rechts
Annuleren / Opslaan als referentie). Volgorde: `.gl-v2-notice-expanded is-warning` (of `is-success` als alles matcht), vier
KPI-tegels (`.gl-v2-bref-kpi`: regels, gematcht "28 · 25 op id, 3 op naam", totaal, GBA), sectiekaart "Regels — niet-gematcht
bovenaan" met raster `90px · 1fr · 1fr · 120px · 150px`; een niet-gematchte rij (tint `#FBF6EA`) heeft een bare `_SelectList`
gegroepeerd per lot; kiezen maakt de badge "Manueel" en telt live af. Gematchte rijen: de eerste drie, de rest achter
"+ n gematchte regels tonen". Geen serverstaat tussen de twee stappen: elke regel reist als `Rijen[i].…`-hidden fields;
bedragen nl-BE geformatteerd (komma), zoals de gl-v2-velden; `FlexibleDecimalModelBinder` leest zowel "2150,5" als "2150.5" juist en rondt af op 2 decimalen.

**Bewust anders dan het mockup.** Geen "Niels" bij Excel-import vóór migratie 077 (CreatedBy pas vanaf nu gevuld); de
projectkeuzelijst toont alle projecten met de status als tweede regel i.p.v. enkel afgewerkte (een snapshot van een lopend
project is zinvol als vergelijking, de hint waarschuwt); sorteren is vast (datum ↓), geen sorteerkeuze.

## Budgetflow — design-handoff punt 39 (08/10/2026)
Overzicht (39a) en de negen stappen (39b–39j) van de budgetwizard in gl-v2. `ProjectenController.Budget.cs` vertakt per GET via
`GebruikGlV2` naar `Budget…V2.cshtml`; alles wat enkel gl-v2 nodig heeft staat in `ProjectenController.BudgetV2.cs`
(`PrepareWizardV2`, statusacties, autosave stap 7, reductiefactoren, "Maak actief"). Page-CSS `gl-v2-budget.css`
(klassen `.gl-v2-bw-*`, shell-overrides onder `.gl-v2-bw …`, laadvolgorderegel), JS `gl-v2-budget.js` (gedeeld),
`gl-v2-budget-elementen.js` (stap 4/5), `gl-v2-budget-verkoop.js` (stap 8). Migratie 078.

**Chrome van elke stap.** `BudgetWizardChromeVm` (`ViewData["Chrome"]`) voedt drie partials in `Views/Projecten/Budget/V2/`:
`_BwStappen` (punt 27b chips, edge-to-edge onder de topbar met een goudkleurige voortgangslijn `::after` die van
`--bw-from` naar `--bw-to` animeert; onder 1024px de balk "Stap 4 van 9 · Dak & afbraak" met uitklappaneel 27h), `_BwTopbar`
(badge "Budget v2 · Concept" in `PageTitleBadges`, schakelaar "Toon berekeningen" = `body.bw-show-calc`, onthouden in
localStorage) en `_BwActiebalk` (`.gl-v2-form-actionbar`: links "‹ Vorige" + opslagstatus `.gl-v2-bw-status[data-state]`
met stip — saved/dirty/saving/error/locked —, rechts "Volgende ›" of "Opslaan & volgende"). De body is `GlV2FullHeightBody`:
`.gl-v2-bw` is een flexkolom (stappen · scrollend `.gl-v2-bw-scroll` · actiebalk).

**Bewegingstaal (impeccable animate, operate-modus).** Eén focaal moment: de paginawissel. Klik op Volgende/Vorige/een chip →
eerst opslaan (`GlV2Budget.register({save})`), dan `.is-leaving` (inhoud glijdt 12px weg in de reisrichting, 180 ms), richting
en voortgang gaan via sessionStorage mee; de nieuwe pagina zet `html[data-bw-dir]` vóór de eerste paint en laat de kinderen van
`.gl-v2-bw-scroll` gestaffeld (40 ms) uit die richting binnenkomen; de voortgangslijn loopt door van de vorige naar de nieuwe
stap. Een laadindicator (shimmer op de stappenbalk) pas na 400 ms. Al het andere is routine en snel: statusstip 150 ms,
rij-opslag met `tr.is-saving` (tint) → `is-saved` flits, uitklapregels 200 ms. `prefers-reduced-motion` zet alles op fade.

**Velden en tabellen.** Numeriek veld = partial `_BwNum` (`BwNumVm`): `.gl-v2-field-box` met optioneel `.gl-v2-field-prefix` (€)
en `.gl-v2-field-unit` (m², %, €/m²), waarde nl-BE, `inputmode="decimal"`, autosave op change. Tabellen `.gl-v2-bw-table`
(kop volgens het Facturen-recept, `.is-num` tabulair rechts, `.is-strong`, `.is-muted`, `.is-neg`, groepkoppen als `th` over de
volle breedte, totaalrij in `--gl-v2-primary-tint`), invoervelden in cellen als bare `.gl-v2-field-box`, rij-acties volgens het
rij-actierecept, toevoegrij `.gl-v2-bw-addrow` onderaan. KPI-tegels `.gl-v2-bw-tiles` (`auto-fit minmax(150px)`,
`.is-pos/.is-neg/.is-warn` kleuren enkel de waarde). Lay-out met zijkolom: `.gl-v2-bw-cols` (formulier + 320px aside met de
live berekening, onder 1200px eronder). Uitklapbare berekening: `.gl-v2-bw-calc` (enkel zichtbaar met `body.bw-show-calc`).

**Per stap.** 39b Gegevens: twee kaarten (project/indexen met index-kiezer in een modal; aantallen) + aside met de live
samenstelling. 39c Oppervlaktes: tabel met kolomgroepen (data-group), per rij "gereduceerd" live, kaart *Reductiefactoren VMSW*
(13 factoren, per versie aanpasbaar, "Herstel standaard"). 39d Sanitair: tabel + totalen. 39e Gevels: tabbar gevels/ramen/
balustrades/leien, per tab `_BwElementTabel` (lengte · hoogte · opp, dupliceren/verwijderen). 39f Dak & afbraak: typekeuze als
tegels `[data-dak-type]`, secties per type, veluxen. 39g Activiteiten: tabel per lot met basis/alternatief/nacalc-referentie/
verschil/correctie, referentieprojecten kiezen in de kaartkop, eigen opslaan-knop (`#bw-act-save`, JSON). 39h Parameters: vier
kaarten met %-velden (procentpunten in de UI, fracties in de DB), waarschuwing "decennale 0 %" als wegklikbaar meldkader (25a).
39i Verkoop: rij per eenheid zoals het mockup (naam · info · gereduceerd · min. · vraagprijs · marge · bron-badge) met een
uitklapbare €/m²-regel (`_BwVerkoopDetail`: grond/bouw-prijscode of manueel, extra forfait, ruil), "Doorzetten naar units".
39j Resultaat: meldkader met de open fouten/waarschuwingen per stap (link "Naar stap n"), zes tegels, kostenoverzicht met
groepkoppen, per eenheid, bouwkost t.o.v. nacalc (twee balken, goud = nacalc), andere versies; actiebalk Kopie als nieuwe versie ·
Afronden · Afronden & definitief maken (uit zolang er fouten zijn). Topbar: Versies vergelijken, PDF, Excel.

**39a Overzicht** (`BudgetIndexV2`, buitenmenu-modus): intro, kaart *Definitief budget* (naam, totaal, vastgezet op/door, drie
tegels Gecontracteerd/Gefactureerd/Verwacht verschil **als placeholder "—" tot de koppeling met contracten en facturen**),
daaronder `.bw-ix-kaarten` (auto-fill 460px) met per budget een sectiekaart: kop met naam, eenheden, laatst gewijzigd, badge
"Actief budget" of knop "Maak actief"; tabel versie · naam · datum · status (`is-attention` Huidig · concept stap x van 9,
`is-inactive` concept, `is-neutral` Afgerond, `is-positive` Definitief) · totaal · Open; voet "Nieuwe versie op basis van de
huidige" (modal met naam/notitie). Topbar: "Nieuw budget" (modal: naam, omschrijving, "Starten als" = leeg of kopie van een
versie — gegroepeerd per project · budget). Klikbare rijen (`data-detail-url`).

**Vergrendeling.** Definitieve versie: `.gl-v2-bw.is-locked` + meldingsbalk 25c "Definitief budget — vastgezet op … door … ·
alleen-lezen" met "Niet-definitief maken"; JS zet alle velden uit behalve `[data-bw-keep]`, verbergt `[data-bw-edit]`; server-
side blokkeert `BudgetVersieVergrendeldFilter` elke POST die een versieId draagt.

**Schermen (impeccable adapt).** ≥1200: zoals het mockup. 1024–1199: aside onder het formulier, tegels 3 per rij.
<1024: chips → balk + paneel, kolomgroepen scrollen horizontaal (`.gl-v2-bw-table-wrap`), kaarten één kolom.
<768: tegels 2 per rij, actiebalk twee regels (status boven de knoppen), modals schermvullend (`modal-fullscreen-md-down`),
knoppen volle breedte. Coarse pointer: rij-acties en toggles 40–44px.

**Bewust anders dan het mockup.** De KPI's gecontracteerd/gefactureerd zijn placeholders (koppeling volgt); de tabelkoppen
volgen het Facturen-recept en niet het tintje uit het mockup (zelfde reden als punt 38); "Afgerond" blijft bewerkbaar, enkel
"Definitief" is alleen-lezen (keuze Niels); reductiefactoren zijn per versie aanpasbaar (keuze Niels).

### Update 22/10/2026 — Leveranciers (toevoegen en bewerken): de btw-controleknop staat bij het ondernemingsnummer
Voor een Belgische onderneming is het ondernemingsnummer het leidende nummer (de server eist het en vult het btw-nummer ermee aan; `ValidateVatInputsAsync`). De knop **Controleren** staat daarom bij het Ondernemingsnummer en niet meer bij het Btw-nummer.
`EditorTemplates/GlV2OndernemingsNummer.cshtml` toont de knop (`.gl-v2-field-attached`, `data-gl-v2-btw-check-url`) zodra `CheckUrl` wordt meegegeven, met een optionele `HelpText`; `GlV2BtwNummer.cshtml` heeft een extra `HideCheck` (veld zonder knop). `Leveranciers/Core/CreateV2` en `EditV2`: Ondernemingsnummer `gl-v2-col-4` met knop, Btw-nummer `gl-v2-col-3` zonder knop (hint "meestal hetzelfde nummer"). In `gl-v2-leveranciers-form.js` controleert de knop het ondernemingsnummer; is dat leeg en staat er wel een btw-nummer, dan wordt dat btw-nummer gecontroleerd en in het ondernemingsnummer overgenomen. Klanten (`GlV2BtwNummer` op het ondernemingsnummer) en Verkoopfacturatie-bedrijven zijn niet gewijzigd. **Naamvoorstel na de opzoeking** (gedeeld script `wwwroot/js/gl-v2-bedrijfsnaam.js`, `window.GlV2Bedrijfsnaam`, geladen in `_LayoutV2` en `_Layout`): `splits` haalt de vennootschapsvorm vooraan weg (BVBA, BV, NV, CVBA, VOF, GCV, SRL, VZW … ook met punten, en "Comm. V.") en zet de naam in kleine letters met een hoofdletter per woord ("BVBA JANSSENS BOUW" → "Janssens Bouw"); `kiesVorm` zet de keuzelijst Bedrijfsvorm op de gevonden vorm. SE blijft in de naam staan ("SE Elektro"). Een naam die enkel uit een vorm bestaat blijft ongemoeid. Toegepast in: leveranciersformulier (venster "Gegevens overnemen"), het snelformulier Nieuwe leverancier op een nieuw contract (`Projecten/Contracts/AddContract`: knop Controleren nu bij het Ondernemingsnummer, het btw-nummer is een gewoon veld; de keuzelijst Bedrijfsvorm toont nu "Naam (AFK)") en het snelformulier Nieuwe klant/leverancier in de factuureditor (`Klanten/Partials/_QuickCreateModal`: nieuwe knop Controleren bij het ondernemingsnummer, vult de bedrijfsnaam aan).

### Update 22/10/2026 — Stap 8 Verkoop volgens design-handoff 39o
`BudgetVerkoopV2.cshtml` (herschreven), `V2/_BwVerkoopDetail.cshtml`, `gl-v2-budget-verkoop.js` en CSS `bw-vp-*` onderaan `gl-v2-budget.css`. Zelfde rekenregels en bewaring als 39i (`VerkoopLijnRekenregel` in JS én C#, `SaveBudgetVerkoop`, autosave, `DoorzettenVerkoopNaarUnits`); enkel de weergave is vereenvoudigd.
- **Samenvattingsbalk** (`.bw-vp-kpis`): kostprijs incl. grond · min. verkoopwaarde (marge) · vraagprijzen (live, verschil met het minimum) · marktwaarde · vak "N eenheden onder minimum" (goud, enkel bij een overtreding); daaronder de marktregel (`.bw-vp-markt`). De tegels Grondwaarde en Bouwwaarde zijn vervallen (staan bij Marges op stap 7).
- **Prijscodes als chips** (`.bw-vp-code`, groen `.is-gebruik`; ·P = projectcode met × om te verwijderen), **Code toevoegen** (modal `bw-vp-code-modal`, enkel een projectcode) en **Beheren** (link naar Instellingen › Prijsreferenties; de algemene codes beheer je daar).
- **Tabel per eenheid** (`.bw-vp-tabel`): selectievakje · eenheid met oppervlaktes · grondcode · bouwcode (keuzelijst, of in Eigen-modus het chipje `.bw-vp-chip` + bedragveld) · min. prijs + kost · markt + verschil · vraagprijs met bron (`VOORSTEL`/`MARKT`/`CODE`/`EIGEN`) en vinkje of waarschuwing. Een lege zijde begint met de keuzelijst ("Kies code").
- **Open rij** (`.bw-vp-blokken`): Grond · Bouw (segment Code | Eigen; bij Eigen €/m² ⇄ bedrag, "vul €/m² óf het bedrag in"), Uitzonderingen (Grondruil; het forfait verschijnt bij ruil of een bestaand forfait), Vraagprijs volgt (segment Voorstel | Markt | Eigen + uitleg + de gekoppelde Unit). Zone 2 van de grond heeft een eigen €/m².
- **Verliesvrij wisselen**: `wisselModus`/`rijSnap` onthouden de verlaten kant (code, eigen €/m² en bedrag, zone 2) en Vraagprijs volgt › Eigen zet de eigen stand van de hele rij terug.
- **Bulkbalk** (`.bw-vp-bulk`, groen): Grondcode, Bouwcode, Vraagprijs = voorstel/markt, "past alleen de selectie aan", × om te wissen. "Alles: vraagprijs = voorstel" staat in de kaartkop.
- **Onder het minimum** = waarschuwing in GOUD (keuze Niels 22/10/2026, niet rood zoals het mockup): goud veld en rij, balk onder de rij met **Op minimum zetten** en **Zo laten**. Zo laten bewaart via Negeren (`BudgetWaarschuwingBevestigen`); de code van de melding is nu `onder-minimum-<eenheidsnaam>` zodat ze per eenheid te negeren is.
- **Bewust anders dan het mockup**: Unit koppelen (nodig voor Doorzetten) staat onderaan Vraagprijs volgt; geen extra afronding op de voorgestelde vraagprijs (het mockup rondt 689.162 af naar 694.685; ons voorstel = het minimum); de balk toont geen aparte grond-/bouwwaardetegels.

### Update 21/10/2026 — Parameters: financieringskaart
De kaart Financiering stond in `gl-v2-bw-grid--5`: elk paar (percentage + looptijd) kreeg ±177px, waardoor de velden ±83px werden (looptijd 0px breed, percentage afgeknipt tot "1,"). Nu `bw-par-fin` (drie paren naast elkaar, twee onder 1100px, één onder 640px).

### Update 21/10/2026 — Stap 6 correctie met reden volgens 39g
Bij een correctie ≠ 100 % krijgt het veld de goudtint (`.is-gecorrigeerd`: rand 1,5px `#C9A96E`, vulling `#FBF6EA`), de formulestrook krijgt `× [CORRECTIE 115 %] = € …` (gouden chip `.bw-fm-chip.is-goud`) en onder de activiteit staat een redenrij (`tr.bw-act-reden-rij` in `_BwActiviteitRij.cshtml`): zolang er geen reden is een invoerveld (`.bw-reden-editor`: groene focusrand, pil "Correctie +30 %", placeholder, hint), daarna een goudkader (`.bw-reden-kader`: `#F6EEDC`, rand `#E6D3A8`, linkerband `#C9A96E`, witte badge, tekst, meta "naam · datum · zichtbaar in het interne budget", potloodknop). Enter of de focus verlaten zet het veld om in het kader; het potlood opent het veld weer. Bij 100 % verdwijnt alles en wordt de reden niet bewaard. **Waarschuwingsstaat (meldingen 39k / veldregel 14d):** de melding "Correctie ≠ 100 % zonder reden" zet het redenveld op `.is-warning` (rand 1,5px `#C9A96E`, ring `rgba(201,169,110,.16)`, hulptekst `#8A6A32` met waarschuwingsicoon) zodra het veld niet in focus is en leeg blijft; tijdens het typen geldt de groene focusstaat uit 39g. Een genegeerde waarschuwing (`data-genegeerd`) toont de gewone staat. De tekst komt uit `BudgetControleService` (nu "reden" i.p.v. "opmerking"). Auteur en tijdstip: `BudgetActivityLijnen.OmschrijvingDoor/OmschrijvingOp` (migratie `108_BudgetActivityLijnRedenAuteur.sql`; enkel bijgewerkt als de tekst wijzigt; mee gekopieerd met de stap Opmerkingen). De reden staat in de interne PDF (`↳ Correctie +15 %: reden` onder de activiteit, `BudgetActiviteitRij.Reden`), niet in de bankversie. Een correctie van 0 % wordt niet meer als "geen correctie" gelezen.

### Update 21/10/2026 — Stap 6 correctie en reden, financiering zonder marge, Breyne en straight loan
**Correctie (stap 6).** In `_BwActiviteitRij.cshtml` stond het redenveld (`.act-opm`) niet meer in de markup terwijl het script (`BudgetActivityLijnenV2.cshtml`) er nog naar verwees; het staat nu terug onder de activiteitnaam (`.bw-act-opm`, zichtbaar bij correctie ≠ 100 % of als er al een reden is; max. 200 tekens, bewaard als opmerking van de lijn). Het correctieveld selecteert alles bij focus, leeg of ongeldig = 100 % (bij het verlaten), toont tot 4 decimalen. De factor werd bewaard als decimal(4,2): 95,5 % werd 96 % — migratie `107_BudgetActivityLijnCorrectiefactorPrecisie.sql` maakt er decimal(9,4) van (context `HasColumnType("decimal(9, 4)")`).
**Financiering zonder marge.** `VerkoopVoorstelService.Waarden(…, grondFinanciering, bouwFinanciering)`: waarde = kost + (kost − financiering) × marge, met commissie/overige zoals voorheen. Straight loan grond hoort bij de grond, Wet Breyne en straight loan gebouw bij de bouw (ook in de publiciteitsberekening in `BudgetBerekeningService`).
**Straight loan gebouw** rekent met de helft van de looptijd (geleidelijke opname), omschrijving "(N mnd, helft)". **Wet Breyne** = (bouwkost + erelonen en studies) × 1,1 × percentage × maanden/12; erelonen en studies = de percentageposten op de bouwkost behalve decennale/ABR (zoals de groep in PDF en vergelijking), basisbedrag toont dat bedrag × 1,1. Unit tests aangepast (`VerkoopVoorstelServiceTests`, nieuwe test `Financiering_krijgt_geen_marge`).

### Update 16/10/2026 — Tegels Gecontracteerd / Gefactureerd / Verwacht verschil (kaart Definitief budget, 39a)
De drie placeholders zijn gevuld door `VulBudgetIndexV2Async` > `BerekenKoppelingAsync` (`BudgetIndexModel.Koppeling` = `BudgetKoppelingVm`). Enkel activiteiten: begroot = de lijnen van het definitieve budget (`GetLotGroepenAsync`, TotaalAlternatief); gecontracteerd = `ContractActivity` EffectivePrice (contract + bijbestellingen), gefactureerd = ontvangen facturen van type Contract, Meerwerk en Geen contract (niet Meerwerk voor klant), dezelfde sommen als de pagina Nacalculatie. Verwachte eindkost per activiteit = max(gecontracteerd, gefactureerd), of het budget zolang beide 0 zijn; verwacht verschil = begroot − verwachte eindkost (positief = onder budget, negatief = oker/rood `.is-over`). De tegels zijn links (`a.bw-ix-kpi`) naar `Projecten/Recalculation`. Bij een fout in de berekening blijft de placeholder met "niet te berekenen" staan (gelogd). Geen migratie.

### Update 16/10/2026 — Excel-export via dezelfde opmaakpagina als de PDF
De knop Excel in de topbar van stap 9 opent nu `BudgetExcelOpmaken` (zelfde view `BudgetPdfOpmakenV2` en JS `gl-v2-budget-pdf.js`, `Model.Excel = true`, eigen stappen en teksten). De pagina post naar `BudgetExcelMaken`, die het bestand bouwt (`BouwBudgetExcelAsync`, gedeeld met `DownloadBudgetExcel`), bewaart in Documenten › Budgetten (`BewaarBudgetBestandAsync`, nu ook voor PDF) en het bestand meteen laat downloaden; klaarpagina met **Download Excel** en **Terug naar stap 9**. Een serverfout komt als tekst terug (status 500, gelogd) en staat als "Technische melding" op de foutpagina — daarmee wordt een stille mislukking zichtbaar.

### Update 14/10/2026 — Budget of versie verwijderen, keuzelijsten in de modals
**Verwijderen (overzicht 39a).** Bij elke versie die niet definitief is staat een prullenbak (`.bw-ix-versie-del`), enkel voor wie `HasDelete(ProjectsDetail)` heeft. De modal is een TYPE 1 bevestiging in de danger-variant
(`.gl-v2-modal-confirm` > `.modal-content.is-danger`, rode `.gl-v2-modal-icon`, `.gl-v2-btn-danger`), zoals factuur verwijderen. Titel en tekst volgen de situatie: een versie van een budget met meer versies ("Versie verwijderen?"), of de enige versie
("Budget verwijderen?", met de zin dat andere budgetten ongewijzigd blijven). Actie `BudgetVersieDelete` (de naam bevat "Delete", dus de permissiefilter vraagt het verwijderrecht): nooit een definitieve versie, de laatste versie neemt het budget mee,
actief budget en huidige versie gaan over op een ander; kindrijen verdwijnen via de cascade in de database.
**Keuzelijsten in de modals.** Basis en Vergelijken op (modal 39m) zijn nu `GlV2/_SelectList` (Bare, label als `.bw-mod-lbl`); de basislijst volgt de aangevinkte versies via `GlV2Select.setItems`. Geen native `<select>` meer in de budgetmodals.
**Nieuw-budgetmodal.** De keuzelijsten en vinkjes van "Kopie van een bestaand budget" staan buiten het `<label>` van de radio (`.bw-start` is een `div`, `.bw-start-kop` het label): in een label activeert een klik op een keuzelijst de radio, waarna de globale sluit-handler de lijst meteen weer sloot.
**Excel.** `BudgetExcelService.GenereerBudgetExcel(…, VerkoopResultaat)`: kostenoverzicht toont verkoopwaarde, verkoopkosten (grond incl. btw, bouw, overige), netto opbrengst en resultaat met marge op kostprijs (zelfde cijfers als stap 9); tabblad Oppervlaktes heeft grondopp. zone 1, zone 2 en totaal. Formule `opp_grondopp` telt beide grondzones.
**Kopie.** Zonder "Dak & afbraak" gaat het aantal veluxen (staat in de gegevens) niet mee. Activiteitenlijnen zonder voorstel (hoeveelheid 0) en zonder handmatige prijs worden op 0 gezet i.p.v. de gekopieerde prijs te behouden (`BudgetActivityService`).

### Update 14/10/2026 — Budget-PDF opmaken op een volle pagina (44d intern, 44e bank, 44f klaar)
PDF intern en PDF bank uit het topbar-menu van stap 9 (`bw-res-pdf-menu`) openen nu `ProjectenController.BudgetPdfOpmaken(versieId, intern)` (view `Budget/BudgetPdfOpmakenV2.cshtml`, model `BudgetPdfOpmakenModel`,
JS `gl-v2-budget-pdf.js`). Een volle pagina in het contentvlak, geen overlay, zoals het werfverslag (44a–c); de stijl is `.gl-v2-vsprep` uit `gl-v2-projecten-verslagen.css` (hergebruikt, geen nieuwe CSS).
Geen migratie.

**Verloop.** De pagina toont kicker, titel, balk, hoofdstukkenlijst en voettekst met wisselende zinnen, en vraagt zelf `DownloadBudgetPdfV2` op (fetch). Die geeft de headers `X-Pagina-Aantal` en `X-Bestandsnaam`.
Klaar: de PDF opent als blob in een nieuw tabblad en de pagina toont het vinkje met bestandsnaam, aantal pagina's, **Download PDF** en **Terug naar stap 9** (44f). Bij een fout: melding met **Opnieuw proberen**.
Intern (44d): vijf hoofdstukken. Bank (44e): hetzelfde, maar "Financiering, onvoorzien, publiciteit" staat grijs en doorgestreept met "niet opgenomen" en valt op de klaar-pagina weg.

**Bewust anders dan het mockup.** (1) De hoofdstukken lopen tijdgestuurd (elke 2,2 s één verder, het laatste blijft actief tot de PDF binnen is); de server meldt geen voortgang. (2) Het aantal pagina's staat enkel op de klaar-pagina,
niet in de ondertitel tijdens het opmaken. (3) Het bewaren in *Documenten › Budgetten* is wel gebouwd: de pagina doet een POST naar `BudgetPdfMaken`, die de PDF rendert, in de opslag zet (`UploadAssetToStorageAsync`, map "docs") en via `DocsSvc.Upload` een document aanmaakt (map `budgetten`, status Goedgekeurd, geen koppelingen, dus nooit zichtbaar voor klanten of op de website; zonder map terugval op Overige). Header `X-Bewaard` zegt of dat lukte; de klaar-pagina toont dat. Migratie `099_DocumentMapBudgetten.sql` (map Budgetten) vóór gebruik. (4) Een foutstaat met opnieuw proberen is toegevoegd.

### Update 14/10/2026 — Nieuw budget (39l), Budgetten vergelijken (39m modal, 39n pagina)
Vanuit het overzicht (39a): topbar **Vergelijken** (secondary) + **Nieuw budget** (primary), de knop "Vergelijking openen" in de kaart *Definitief budget* en de lege gestreepte kaart
"Nieuw budget" (`.bw-ix-nieuw-kaart`, klik = dezelfde modal). Alles staat in `Views/Projecten/Budget/` (`BudgetIndexV2`, `BudgetVergelijkV2`, partial `V2/_BwVergelijkModal`),
CSS onderaan `gl-v2-budget.css` (`.bw-mod-*`, `.bw-start*`, `.bw-overnemen*`, `.bw-check`, `.bw-vg-*`), JS `gl-v2-budget-nieuw.js` en `gl-v2-budget-vergelijk.js`. Geen migratie.

**Modals (formulier-type 2, `gl-v2-modal-form bw-modal`).** Kop met pictogramtegel (34px, `--gl-v2-primary-tint`), titel in Playfair 18px + projectnaam, `.gl-v2-modal-close`; voet op `#F7F9F5`
met Annuleren links en de hoofdactie rechts. Breedte via `--bw-modal-w` (600px Nieuw budget, 640px Vergelijken; onder 768px schermvullend). LET OP: `gl-v2/modals.css` maakt van
`.modal-body` een raster met twee kolommen en geeft `.modal-dialog` een vaste breedte; deze modals overschrijven beide met `.gl-v2 .bw-modal …` (specificiteit 0,3,0 of meer, want de
page-CSS laadt vóór de shell-CSS). Radiokaarten (`.bw-start`) en aanvinkvakjes (`.bw-check`, 16px, gevuld groen met witte vink) zijn eigen componenten boven een verborgen `input`
(focus-ring goud, 2,5px); uitgezette vakjes (zonder kopie) krijgen `:has(input:disabled)` opacity .55.

**39l Nieuw budget.** Velden: Naam (verplicht, "zichtbaar in de lijst; versies krijgen v1, v2…"), Startpunt (**Leeg budget** of **Kopie van een bestaand budget**), bij een kopie twee
keuzelijsten (budget gegroepeerd "Dit project" / andere projecten, daarna de versie) en **Overnemen** (Gegevens, Oppervlaktes, Sanitair, Gevels, Dak & afbraak, Activiteiten, Parameters
standaard aan; Verkoop en Opmerkingen standaard uit), Eenheden en Index (keuzelijsten, volgen de keuzes erboven), toggle **Meteen actief budget maken** (standaard uit) en
**Aanmaken & naar stap 1**. Server (`BudgetMasterAanmaken` POST): de stappen gaan als `Overnemen[]` mee naar `BudgetWizardService.KopieerVersieInhoud(bron, doel, stappen)`
(`KopieStappen`; Gevels en Dak splitsen `BudgetGevelElementen` op `ElementType`; Gegevens kopieert elk veld via reflectie, ook in de al bestaande lege rij van een nieuw budget;
Opmerkingen = bevestigde aandachtspunten + de opmerking bij een correctie); zonder kopie of zonder Oppervlaktes krijgt het budget de eenheden van het project
(`SeedOppervlaktesUitProject`), tenzij "Geen eenheden"; Index "actueel" zet S/I-huidig op de actieve index. Actief: enkel met de toggle (of als het het eerste budget is) wordt het nieuwe
budget actief en de andere inactief. De modal stuurt `OvernemenIngevuld=true` mee: zonder dat veld (klassiek formulier) wordt alles gekopieerd.

**39m Vergelijken (modal).** Lijst van alle versies van het project (status-badge, totaal, marge), aanvinken 2 of 3 (volgorde van aanvinken telt, een vierde is geblokkeerd), Basis (standaard het
definitieve budget, anders de eerste gekozen) en Vergelijken op (**Kostprijs, verkoop en marge** / **Enkel kosten per activiteit**), "N gekozen", knop vanaf 2. De partial wordt ook op de
vergelijkingspagina gebruikt voor "Versie toevoegen". Vanuit Resultaat opent `BudgetVergelijken(masterId)` het overzicht met `?vergelijk=<versieId>` en de modal meteen open.

**39n Vergelijkingspagina** (`ProjectenController.BudgetVersiesVergelijken`, `ServiceCore/Budget/BudgetVergelijkService`, HelpScreenId `budget-vergelijken`). Versiekaarten A/B/C (A = basis, kruisje enkel bij
drie versies, "Versie toevoegen" onder drie), vier KPI-kaarten (kostprijs, verkoopprijs, marge, kostprijs per m² GBA) met een verschilpil (oker `#F6EEDC`/`#8A6A32` = duurder of lagere opbrengst,
groen `#E4EEDD`/`#2F6038` = goedkoper of hogere opbrengst), tabel *Kostprijs per hoofdgroep* (kolomraster `--bw-vg-kol` per aantal versies, groep klikbaar met de activiteiten eronder, de groep
met het grootste verschil staat open, **Enkel verschillen** staat standaard aan, balk vanaf het midden enkel bij twee versies), *Verkoop per eenheid* en *Gewijzigde parameters* (enkel wat
verschilt). **Exporteren** = Excel (`BudgetVergelijkService.NaarExcel`: kerncijfers, hoofdgroepen met activiteiten, verkoop, parameters). De cijfers komen uit dezelfde berekeningen als stap 9
(`BerekenAsync`, `VerkoopResultaat`, herberekende verkooplijnen); een concept telt mee tot wat ingevuld is, verkoop en marge enkel zodra alle stappen doorlopen zijn
(afgerond, definitief of stap 9 bereikt).

**Bewust anders dan het mockup.** (1) De verkoopkosten staan als aparte rij ónder de totale kostprijs: bij ons zitten ze niet in de kostprijs, het totaal blijft zo gelijk aan het resultaat van stap 9.
(2) De marge is de marge op kostprijs (resultaat na verkoopkosten / totale kostprijs), niet het percentage op de verkoop uit het mockup. (3) Basis en Vergelijken op zijn gewone `select`s in een
`.gl-v2-field-box` (de lijst past zich aan de aangevinkte versies aan). (4) EENHEDEN en INDEX zijn keuzelijsten met één tot twee opties die meebewegen met de gekozen stappen.
(5) Max. drie versies; bij drie ontbreekt de balk en staan verschil en % per versie naast elkaar.

### Update 08/10/2026 — Punten (design-handoff punt 40/41), fase 1
- `Projecten/Issues/IndexV2` (40a + 40n): KPI-strip per fase, zoek + Filters (Status standaard "Open", Eenheid, Aannemer, Fase, Deadline, Prioriteit, Op plan), sorteerbare tabel, ··· menu per rij, donkere selectiebalk (Goedkeuren, Status…, Deadline…, Aannemer…, Verwijderen) met paneeltjes erboven. Namespace `gl-v2-pt-*`.
- `Projecten/Issues/DetailsV2` (40o): foto's & beschrijving, historiek met berichten intern/naar aannemer, "In de wacht" (reden + opvolgdatum, deadline pauzeert tot hervatten), details/aannemer. Namespace `gl-v2-pd-*`.
- Statusreeks: Concept 8 · Ter goedkeuring 9 · Doorgestuurd 10 · Gemeld uitgevoerd 11 · Afgesloten 5 · Afgewezen 6 · In de wacht 12; legacy waarden (0–4, 7) worden door migratie 079 omgezet en via `PuntenWeergave.Canon` ook zonder migratie goed getoond. Nieuwe punten starten als Concept.
- Nog te bouwen: Punt toevoegen-paneel (40c), Goedkeuren & doorsturen (40d), Op plan/tablet (40b/40k), Verslagen (40i/40l), gsm-flows (41), spraak/rondgang (41c/d, 40f–h).

**Dropdown: chevron altijd zichtbaar (08/10/2026).** `.gl-v2-select-trigger.is-filled .gl-v2-select-trigger-caret { display:none }` is verwijderd uit `gl-v2/forms.css`: na een keuze verdween de chevron en leek de dropdown een tekstveld. Projectbreed; een wis-knop (`.gl-v2-select-trigger-clear`) verschijnt desgewenst naast de chevron.

## Veldstaten fout en waarschuwing — design-handoff punt 14d (09/10/2026)
Projectwijd voor elk gl-v2-veld (`.gl-v2-field`), bron: CRM Menu Wireframes 14d "1 · Getal met eenheid" en "1B · Waarschuwing naast fout".

| Staat | Rand | Icoon (15px, rechts in het veld) | Hulptekst (11px, onder het veld) | Gedrag |
|---|---|---|---|---|
| Fout `.is-error` | 1,5px `#8B2A2A` | cirkel met uitroepteken, `#8B2A2A` | zelfde kleur, zegt wat er mis is ("Maximaal 100 %.") | blokkeert opslaan |
| Waarschuwing `.is-warning` | 1,5px `#C9A96E` (goud) + ring 3px `rgba(201,169,110,.16)` | driehoek, `#8A6A32` | zelfde kleur, zelfde zin als in het meldingskader ("0 % — klopt dit?") | opslaan mag; telt mee in het Stappenplan; verdwijnt zodra de waarde in orde is of met "Negeren" |

Een fout wint van een waarschuwing (`.is-warning:not(.is-error)`). De foutkleur is overal `#8B2A2A`; eerdere `#8A3B2A`-waarden in `gl-v2/forms.css` en `forms-extra.css` zijn gelijkgetrokken.
Implementatie: CSS in `gl-v2/forms.css` (`.gl-v2-field.is-warning`, `.gl-v2-field-state-icon.is-w/.is-e`, `.gl-v2-select-trigger.is-warning`). De templates renderen beide statusiconen en laten de klasse op `.gl-v2-field` kiezen welk zichtbaar is, dus een pagina-JS hoeft enkel de klasse te togglen (zoals stap 7 doet voor de decennale).
Aanroepen: `GlV2NumberUnit` leest `ViewData["Warning"]` naast de bestaande ModelState-fout; `GlV2SelectListVm` kreeg `Warning` naast `Error`; `BwNumVm` kreeg `Warning` en `Error`. Toegepast op Budgetflow stap 7: decennale 0 % is een veldwaarschuwing én het waarschuwingskader met "Bevestigen".

## Budgetflow — meldingen per stap, design-handoff punt 39k (09/10/2026)
Alle fouten en waarschuwingen van de budgetwizard komen uit één plaats: `ServiceCore/Budget/BudgetControleService` (`BudgetMelding`: stap, type, code, tekst, plaats, sleutel). De controller cachet het resultaat per versie (`GetMeldingenAsync`, sleutel = GewijzigdOp + genegeerde codes + status; de filter wist ze bij elke geslaagde schrijvende actie) en zet ze in `BudgetWizardChromeVm.Meldingen`. Het Stappenplan telt `IsOpen` (type ≠ Info, niet genegeerd, `Telt`): rood = fouten (blokkeren Afronden/Definitief, ook server-side), goud = waarschuwingen. Veldstaat volgt 14d (zie "Veldstaten fout en waarschuwing").

| Stap | Type | Wanneer | Plaats |
|---|---|---|---|
| 1 Gegevens | Waarschuwing | index zonder peildatum of ouder dan 6 maanden | veld + kader |
| | Waarschuwing | grondwerk of funderingen leeg terwijl er eenheden zijn | veld |
| | Fout | geen daktype gekozen, wel dakoppervlakte in stap 5 | veld |
| | Waarschuwing | garages zonder type poorten (bestaand) | veld |
| 2 Oppervlaktes | Waarschuwing | woning zonder grond of zonder bewoonbare oppervlakte | rij + veld |
| | Fout | naam van een eenheid komt twee keer voor | rij + veld |
| | Waarschuwing | aantal eenheden ≠ aantal in het project | kader |
| 3 Sanitair | Waarschuwing | woning zonder badkamer of zonder toilet | rij |
| 4 Gevels | Fout | negatieve regel (gebruik tabblad Ramen) | rij |
| | Fout | ramen groter dan de geveloppervlakte (nieuwbouw / bestaand) | kader |
| 5 Dak & afbraak | Fout | geen enkel daktype aangezet (plat, hellend of groen) | kader |
| | Waarschuwing | veluxen bij een plat dak | veld |
| 6 Activiteiten | Waarschuwing | afwijking > 50 % tegenover de referentie | rij |
| | Waarschuwing | correctie ≠ 100 % zonder reden | veld (redenveld onder de activiteit, waarschuwingsstaat zodra het niet in focus is) |
| | Info | activiteit op € 0 | rij (grijs) |
| 7 Parameters | Waarschuwing | decennale op 0 % | veld + kader (bestaand) |
| | Waarschuwing | percentage wijkt > 50 % af van Instellingen | veld |
| | Fout | Breyne / straight loan zonder aantal maanden | veld |
| | Waarschuwing | aankoopprijs grond leeg | veld |
| 8 Verkoop | Waarschuwing | vraagprijs onder de minimumprijs (keuze Niels 09/10: geen fout, je mag verder) | rij + veld |
| | Waarschuwing | eenheid zonder vraagprijs | rij |
| | Waarschuwing | prijscode ouder dan 12 maanden | label onder de eenheid |
| 9 Resultaat | Waarschuwing | alle open waarschuwingen, per stap, met link | kader |
| | Fout | marge negatief | kader |
| | Waarschuwing | marge meer dan 5 procentpunt lager dan het definitieve budget | kader |

**Plaatsen.** *Veld*: `_BwNum`, `_SelectList` en de custom velden lezen de melding op hun veldnaam (`BudgetWizardChromeVm.Op(sleutel)`) en tonen rand, icoon en hulptekst volgens 14d. *Rij*: `tr.is-warn` (goud) of `tr.is-fout` (rood) plus `_BwRijIcoon` (driehoek of cirkel met de tekst als tooltip); `tr.is-info-rij` is grijs. *Kader*: `V2/_BwKaders` bovenaan de stap, één per onderwerp (`gl-v2-notice-compact is-danger|is-warning`). *Label*: kleine gouden tekst bij het element.
**Negeren.** Enkel waarschuwingen: knop "Negeren" in het kader of op stap 9; `BudgetWaarschuwingBevestigen` bewaart per code `code~naam~datum` in `BudgetVersie.WaarschuwingenBevestigd`; de waarschuwing telt dan niet meer en staat grijs met "Terugzetten".
**Afronden.** `BudgetVersieAfronden`/`BudgetVersieDefinitief` weigeren zolang er een open fout is; de knop "Afronden & definitief maken" staat dan ook uit.

## Helpcentrum — design-handoff punt 41 (10/10/2026)
Nieuwe, volledig geïsoleerde feature: `HelpController` (`/Help`, `/Help/Artikel/{slug}`,
`/Help/Search`, `/Help/Feedback`, `/Help/Support`) + `CPMCore/Views/Help/IndexV2.cshtml`
(41a) en `ArtikelV2.cshtml` (41c) + `Views/Shared/Components/HelpPanel/Default.cshtml`
(`HelpPanelViewComponent`, het contextuele zijpaneel uit 41d, gerenderd op élke gl-v2-pagina via
`_LayoutV2.cshtml`). Geen permissiecode — het Helpcentrum is voor élke ingelogde rol.

**Content = markdown, geen DB (bewuste keuze, besproken met Niels).** Artikels zijn `.md`-bestanden
onder `CPMCore/HelpContent/<topic-slug>/<slug>.md` — frontmatter (titel, topic, rol, toestel,
leestijd, bijgewerkt-datum, `screens:`/`related:`/`synonyms:` als comma-lijst, `startOrder`/
`newsTag` voor de startpagina, een `faq:`-lijst) + markdown-body waar elke `## Titel` een
genummerde stap wordt (41f #05) behalve `## Let op`, die het waarschuwingskader wordt (41f #06).
Een `![bijschrift](pad)` als eerste regel van een stap wordt de schermafbeelding; ontbreekt die,
dan toont de view dezelfde gestippelde placeholder als het mockup — nooit een broken image.
**Schermafbeeldingen horen onder `wwwroot/`, niet onder `HelpContent/`** — dat laatste wordt
enkel server-side geparset, nooit als static file geserveerd. Conventie:
`wwwroot/img/help/<topic-slug>/<artikel-slug>/1.png` (oplopend genummerd per stap), referentie in
de markdown als `![Lijst met "+ Nieuw" open](/img/help/facturatie-wijzigingen/wijzigingsopdracht-opmaken/1.png)`.
De map per seed-artikel staat al klaar (leeg, met `.gitkeep`) onder `wwwroot/img/help/` — screenshot
erin droppen en het pad in de `.md` zetten, geen code nodig.
`HelpMarkdownParser`/`HelpContentService` (eigen kleine parser, geen YAML-library — de vorm is
klein en vast) lezen alle bestanden in geheugen, met een 2s-herlaad-venster in Development zodat
een artikel bewerken geen herstart vergt. Negen vaste onderwerpen (`HelpContentService.FixedTopics`, Marktanalyse kwam op 23/10/2026 achteraan erbij)
in de volgorde van het hoofdmenu (41a "zelfde volgorde als het menu") — dit zijn geen
frontmatter-velden, artikels verwijzen er enkel naar via `topic:`.
**Seed, geen 64 artikels.** Deze pass schrijft 6 echte artikels (aan-de-slag, projecten, budget,
2× punten-verslagen, facturatie-wijzigingen) als sjabloon/bewijs — de overige rubrieken staan leeg
(`Nog geen artikels`, geen "Alle artikels"-link) tot er echt geschreven wordt. Verder schrijven
volgt exact 41f se opbouw, zie `HelpContent/facturatie-wijzigingen/wijzigingsopdracht-opmaken.md`
als volledigste voorbeeld (intro, voor-je-begint, stappen, let-op, FAQ).
**Screen-id — nieuwe conventie, bestond nergens.** `ViewData["HelpScreenId"]` (comma-lijst),
gezet per actie net als `SetPageHeader(...)`. Vandaag enkel gezet op twee echte pagina's —
`InvoicesController.Core.cs` (`"invoices-index"`) en `ProjectIssuesController.cs` se V2-tak
(`"issues-index"`) — gekoppeld aan de artikels die er echt voor bestaan. Bewust een eigen
beschrijvende slug i.p.v. de wireframe-nummers (28a/36a enz.): die nummers citeren het ontwerp-
document, niet een stabiele identifier van een draaiende pagina. Geen `ViewData`-key zonder
bijpassend artikel — een loze koppeling zou enkel "niets gevonden" tonen.
**Feedback & support = één DB-tabel.** `HelpFeedback` (`DALCore/Migrations/HelpFeedback.sql`,
hand-geschreven zoals alle `DALCore/Migrations/*.sql` — **nog uit te voeren op de dev-DB**, geen
EF-migratie in dit project) + scaffolded POCO/`DbSet`/entity-config in `cpmRunningContext.cs`
(zelfde patroon als `UserCoachmarkState`). Drie `Kind`-waarden: `SupportQuestion`
("Vraag stellen aan support", zowel vanuit het zijpaneel als de startpagina-lege-zoekresultaten),
`ArticleHelpful`/`ArticleNotHelpful` ("Was dit nuttig?" op 41c — ook "Ja" schrijft een rij, zonder
tekst, zodat later zichtbaar is welk artikel nooit een "Nee" krijgt). `UserId` via
`User.GetCpmUserId()` (`CpmClaims`), niet via de losse string-`UserId`-kolom op `Users` die
elders (toewijzingen) gebruikt wordt — zelfde FK-stijl als `UserCoachmarkState`.
**Hergebruik, geen nieuwe knop-/veld-CSS.** Zoekveld = bestaand `.gl-v2-field` (forms.css),
feedback-/support-knoppen = bestaand `.gl-v2-btn-primary/-secondary/-text`, "Voor je begint"/
"Let op" = bestaand `.gl-v2-notice-compact` (punt 25, basis-variant = info zonder `is-`-klasse).
Enkel het zijpaneel (`gl-v2/help-panel.css`) en de start-/artikelpagina (`gl-v2-help.css`) zijn
nieuwe CSS — beide gedocumenteerd gl-v2-help-*/gl-v2-hp-*-namespaces.
**"?"-topbarknop, bewust NIET het belletje-patroon.** Het bestaande `.gl-v2-topbar-bell`
(`gl-v2/meldingen.css`) is `display:none` op desktop (enkel <1024px zichtbaar — op desktop zit
het meldingenpaneel al vast in de kolom). Help moet overal bereikbaar zijn, dus een eigen klasse
`.gl-v2-topbar-help-btn` (zelfde visuele taal, altijd `display:flex`). De knop zelf heeft, anders
dan de bel, geen `ViewData`-gate — het paneel toont zonder gekoppeld artikel gewoon de algemene
uitweg naar het Helpcentrum.
**Rail + gebruikersmenu.** Nieuw, laatste rail-item ná Marktanalyse/vóór de spacer
(`_RailPartialV2.cshtml`, zelfde plek als de mockup se eigen rail-array), plus het mobiele-
menu-equivalent. De userbox-dropdown se "Help & support" — tot nu een bewust leeg gelaten
placeholder-comment (zie Userbox, "komen pas mee zodra die pagina's/data bestaan") — wijst nu
naar `/Help`; de rest van die placeholder-comment (Mijn profiel, Voorkeuren & meldingen,
Instellingen, wissel facturatiebedrijf) blijft onvervuld.
**Bewuste vereenvoudigingen (niet gebouwd in deze pass):**
- Geen scroll-spy op "Op deze pagina" (41c rechterkolom) — toont de lijst, markeert geen actief item.
- "Gekoppelde schermen" in diezelfde kolom is platte tekst, geen "Open dit scherm in de app ↗"-
  link — er bestaat geen registry die een screen-id naar een echte URL vertaalt.
- 41b se derde zoekgroep "SCHERMEN IN DE APP" is niet gebouwd — enkel ARTIKELS en
  STAPPEN & VRAGEN; er is geen in-app-schermendirectory om tegen te zoeken.
- Markdig toegevoegd als nieuwe NuGet-dependency (`CPMCore.csproj`) — eerste markdown-renderer in
  dit project.

### Follow-up (11/10/2026) — HelpController rendert onder de oude layout zonder de preview-cookie
`ViewData["UseGlV2Layout"]` hangt normaal af van de `gl_v2_preview`-cookie (`BaseController.
OnActionExecuting`) — nodig voor pagina's met een echte legacy-tegenhanger (Index/IndexV2 enz.).
Het Helpcentrum heeft geen legacy-versie: zonder de cookie landde `/Help` dus alsnog op
`_Layout`, met een view vol gl-v2-klassen zonder de gl-v2-CSS/rail/topbar eromheen — volledig
onopgemaakt, en de boomstructuur (41c) zag er daardoor ook kapot uit (geen sidebar-grid, gewoon
een platte lijst). `HelpController.OnActionExecuting` forceert nu `UseGlV2Layout = true`,
ongeacht de cookie. Zelfde les als de `ProjectsIssues`-/`Invoices`-pagina's zou *niet* opgaan hier
— controllers zonder legacy-tegenhanger horen dit altijd onvoorwaardelijk te zetten.

### Follow-up (11/10/2026) — twee artikels met échte, geanonimiseerde schermafbeeldingen
`projecten/project-detail-overzicht.md` (nieuw) en `projecten/project-aanmaken.md` (herschreven —
de eerste versie verzon een "type en aantal eenheden"-veld dat op het echte formulier niet
bestaat) gebruiken schermafbeeldingen van de echte, draaiende app (projecten 64/68/69) i.p.v.
gestippelde placeholders. Namen, adressen, klant-/leverancier-/notaris-/architectnamen zijn
vervangen door fictieve waarden via een Playwright-script dat de live DOM herschrijft vóór de
screenshot (consistente fictieve naam per echte naam, ook over de drie projecten heen) — bewust
gekozen boven blur-vakken: geen layoutverschuiving, en onomkeerbaar i.p.v. mogelijk terug te
draaien. Cijfers (bedragen, percentages, oppervlaktes) bleven ongemoeid: eenmaal losgekoppeld van
een echte naam/adres zijn die niet meer herleidbaar tot een klant.
`ProjectenController.Core.cs` se `Detail`- en `Toevoegen`-acties (GET + de POST-redisplay bij een
ongeldig model) zetten nu `ViewData["HelpScreenId"]` (`"projecten-detail"`/`"projecten-toevoegen"`)
— het zijpaneel (41d) toont dus voor het eerst artikels op een scherm dat niet Facturen/Punten is.
Bijvangst tijdens het maken van de screenshots: een dode `else { ... }`-blok (geen bijbehorende
`@@if`, dus pure HTML-tekst, geen Razor-fout) in `ToevoegenV2.cshtml` se actiebalk toonde letterlijk
"else { 2 verplichte velden: naam en gemeente }" — restant van vóór de JS-only-actiebalk-refactor
(zie de `gl-v2-error-summary.js`-comment er net boven), nu verwijderd.

### Follow-up (11/10/2026, vervolg) — zichtbare afwijkingen van 41c, FAQ-bug in vier artikels, en een parent/child-boom
Niels wees een reeks echte problemen aan op screenshot, niet enkel in tekst:
- **Elke stap zonder afbeelding toonde een "Nog geen schermafbeelding"-vak.** `ArtikelV2.cshtml` se
  `else`-tak (ontbrekende afbeelding) is verwijderd — een afgewerkt artikel toont nu gewoon niets
  op een stap zonder afbeelding (41f #05: "enkel waar ze iets toont dat de tekst niet zegt").
- **Volle-pagina-screenshots naast één alinea tekst** (2046px hoog, veel te groot/onleesbaar) —
  vervangen door 5 losse, met `sharp` (nieuwe npm-dev-dependency, enkel gebruikt om screenshots te
  bewerken, geen runtime-afhankelijkheid van de app zelf) uitgesneden kaart-crops, één per stap,
  zonder de rail/het dossiermenu erbij (enkel de kaart die de stap bespreekt).
- **FAQ geschreven als `## Veelgestelde vragen`-body-heading met `- q:/a:`-bullets i.p.v.
  frontmatter `faq:`** — rendert dan als een gewone genummerde stap met letterlijke "q:"/"a:"-tekst,
  geen accordion. Zat in **vier** artikels (`project-detail-overzicht`, `project-aanmaken`,
  `wijzigingsopdracht-opmaken`, `punten-lijst-overzicht`), overal verplaatst naar frontmatter.
- **Markdown-tabellen renderden als platte "| Cijfer | Betekent |"-tekst** — `HelpMarkdownParser`
  se Markdig-pipeline had geen `UseAdvancedExtensions()` (GFM-pipe-tables zijn geen Markdig-
  standaard zonder die extensie). Nu aangezet; CSS voor `table/th/td` toegevoegd in `gl-v2-help.css`.
- **Boom/body hadden geen witte kaartachtergrond/randen zoals 41c** — `.gl-v2-help-article-layout`
  was drie losse, zwevende stukken i.p.v. één witte kaart met interne randen. Herbouwd naar 41c se
  eigen structuur: `.gl-v2-help-tree` krijgt `--gl-v2-bg`-tint + `border-right`, body/toc delen de
  witte kaartachtergrond met een `border-left` op de toc — zelfde "één kaart, interne randen i.p.v.
  gap"-patroon als `.gl-v2-card` elders, hier met 3 kolommen.
- **"Vraag stellen aan support" ontbrak op de Help-startpagina zelf** (41a toont de knop in de
  topbar, enkel via het "?"-zijpaneel bereikbaar in de eerste versie) — nieuwe knop in
  `IndexV2.cshtml` se `@@section PageActions`, hergebruikt hetzelfde paneel/formulier
  (`gl-v2-help-panel.js`: `#gl-v2-help-support-cta` opent het paneel én toont meteen het formulier).
- **Parent/child-boom** (Niels se eigen genummerde structuur, bv. "1 Algemeen / 1.1 Toevoegen
  nieuw project"): nieuw frontmatter-veld `parent: <slug>` op `HelpArticle` (één niveau diep,
  valt terug op hoofdartikel bij een onbestaande/foute-topic ouder — nooit een crash of een kind
  dat nergens onder hangt). `HelpController.BuildTreeArticles` bouwt de boom nu als
  hoofdartikel-gevolgd-door-haar-kinderen i.p.v. een platte, alfabetische lijst;
  `.gl-v2-help-tree-item.is-child` (44px inspringing) toont het niveau.

### Follow-up (12/10/2026) — boom openklapbaar, willekeurig diep
De helpboom (links op de artikelpagina) is niet langer plat of twee niveaus diep. `HelpController.BuildTreeNodes`
bouwt per topic een recursieve boom (`HelpTreeNodeVm.Children`, elk artikel hangt onder zijn `parent:`; een
parent-cyclus wordt afgevangen met een `visited`-set). Elk onderwerp en elk artikel met kinderen heeft een chevron
(`ph-caret-right`, draait 90° bij open) en klapt open/dicht in de browser (`gl-v2-help.js`, `data-tree-toggle`).
Bij het laden staat enkel het pad naar het huidige artikel open (`IsOpen` = actief artikel met kinderen, of een
bovenliggend artikel); de server geeft altijd de volledige boom mee zodat klappen geen herlaad kost. Het
weergavegedeelte is de recursieve partial `Views/Help/_HelpTreeNode.cshtml`; inspringing via `--depth` per rij.
Op schermen vanaf 1600px is de boomkolom 340px, vanaf 1800px 500px (anders 280px); de kolom "Op deze pagina" is dan 360px breed (anders 220px, 240px vanaf 1600px). Is een titel afgeknot, dan toont hover de volledige
tekst (`title`, op het moment van hover gemeten). Enkel de onderwerpen staan vet; artikels en subartikels niet (ook het actieve niet, dat valt op door kleur en groene balk). Inspringing 24px per niveau. Het actieve artikel
krijgt de groene balk links.
De kolom "Op deze pagina" (`.gl-v2-help-toc`) scrolt mee (sticky, top 20px), de punten zijn ankerlinks naar de blokken
(`toc-before`, `toc-steps`, `toc-step-N`, `toc-faq`) en het punt dat je ziet staat actief (41c: vet, groen, groene lijn).
Sticky vereist dat geen voorouder `overflow:hidden` heeft; `.gl-v2-body` heeft dat in de shell, daarom zet
`gl-v2-help.css` op deze pagina `overflow: clip` via `:has(.gl-v2-help-article-layout)`. Gebruik dezelfde aanpak als een andere
gl-v2-pagina een sticky kolom nodig heeft, i.p.v. de shell zelf te wijzigen.

### Een nieuw help-artikel schrijven — stappenplan
Inhoud, toon, woordenlijst en `[VRAAG: ...]`-regel: zie `HELP_SCHRIJFGIDS.md` (eerst lezen).

1. **Bestand**: `CPMCore/HelpContent/<topic-slug>/<artikel-slug>.md`. De negen topic-slugs liggen
   vast in `HelpContentService.FixedTopics` (`aan-de-slag`, `projecten`, `budget`,
   `facturatie-wijzigingen`, `punten-verslagen`, `traject-dossiers`, `documenten`,
   `instellingen`, `marktanalyse`) — zelfde volgorde als het hoofdmenu, geen nieuwe topic verzinnen zonder dat
   lijstje ook aan te passen.
2. **Frontmatter** (tussen de twee `---`-lijnen bovenaan):

   | Veld | Verplicht? | Betekenis |
   |---|---|---|
   | `title` | ja | paginatitel, ook de link-tekst in de boom |
   | `topic` | ja | één van de acht topic-slugs hierboven |
   | `parent` | nee | slug van een ánder artikel **in hetzelfde topic** — maakt dit een kind in de boom (41c), 41f/41a-lijsten blijven plat |
   | `role` / `device` | nee | badges onder de titel, bv. `Projectleider` / `Desktop · tablet` |
   | `minutes` | nee | "N min lezen" |
   | `updated` | nee | `YYYY-MM-DD`, toont als "bijgewerkt dd/MM/yyyy" |
   | `screens` | nee | comma-lijst van screen-id's (zie punt 4) — koppelt dit artikel aan het "?"-zijpaneel (41d) van die pagina's |
   | `synonyms` | nee | comma-lijst, meetelt in zoeken (41b) zonder in de titel te hoeven staan |
   | `startOrder` | nee | plaatst dit artikel in "Begin hier — eerste week" (41a), oplopend |
   | `newsTag` | nee | `Nieuw` of `Bijgewerkt` — plaatst dit artikel in "Nieuw en bijgewerkt" (41a) |
   | `description` | nee | korte ondertitel, gebruikt op de topic-kaart (41a) |
   | `related` | nee | comma-lijst van slugs voor "Verder lezen" onderaan |
   | `intro` | nee | `\|`-blokscalar, de inleidende alinea('s) vóór "Zo werkt het" |
   | `before` | nee | `\|`-blokscalar, het "Voor je begint"-kader (enkel tonen als er écht een voorwaarde is) |
   | `faq` | nee | lijst van `{q, a}` — **altijd hier, nooit als `## Veelgestelde vragen`-heading in de body** (dat rendert als platte tekst, geen accordion — zie de follow-up hierboven) |

   `faq` schrijf je zo:
   ```yaml
   faq:
     - q: Vraag hier?
       a: Antwoord hier.
     - q: Nog een vraag?
       a: Nog een antwoord.
   ```
3. **Body** — elke `## Titel` wordt een genummerde stap (41f #05), behalve `## Let op` (41f #06,
   wordt het waarschuwingskader). Markdown-tabellen werken (`UseAdvancedExtensions()`). Een
   `![bijschrift](pad)` als **eerste regel** van een stap wordt de schermafbeelding van die stap;
   laat een stap zonder afbeelding gewoon zonder `![...]`-regel — er verschijnt dan terecht niets,
   geen placeholder-vak.
4. **Schermafbeeldingen**: nooit een volle paginascreenshot — snijd uit tot de kaart/sectie die de
   stap echt bespreekt (zie "Twee nieuwe artikels" hierboven voor het `sharp`-crop-recept). Pad:
   `wwwroot/img/help/<topic-slug>/<artikel-slug>/<n>-<korte-naam>.png`, in de markdown als
   `![Bijschrift](/img/help/<topic-slug>/<artikel-slug>/<n>-<korte-naam>.png)`. Bevat een
   screenshot echte klant-/leverancier-/notarisnamen of -adressen, vervang ze eerst — zie het
   Playwright-DOM-herschrijf-recept hierboven (consistente fictieve naam per échte naam, bedragen/
   percentages mogen blijven staan zodra de namen weg zijn).
5. **Screen-id koppelen aan een echte pagina** (optioneel, voor het "?"-zijpaneel): kies een
   beschrijvende slug (bv. `projecten-detail`, niet een wireframe-nummer als "28a" — dat citeert
   het ontwerp, geen stabiele identifier van een draaiende pagina) en zet in de controller-actie,
   vlak vóór de `return View(...)`:
   ```csharp
   ViewData["HelpScreenId"] = "projecten-detail";
   ```
   Zet deze enkel op een pagina waarvoor er ook écht een artikel met dat `screens:`-id bestaat —
   een losse koppeling zonder artikel toont enkel de lege "nog geen artikel"-staat van het paneel.
6. **Build/herstart**: content (`.md`) en afbeeldingen zijn statische bestanden — een wijziging is
   meteen zichtbaar (2s-herlaadvenster in Development, zie `HelpContentService`). Een wijziging aan
   C#/.cshtml (`HelpController`, `ArtikelV2.cshtml`, `HelpMarkdownParser` …) heeft wél een
   build+herstart nodig — Razor-runtime-compilation staat niet aan in dit project.

### Schermafbeeldingen maken — herbruikbaar Playwright-recept (13/10/2026)
Elke keer opnieuw uitvinden kost tijd en leidde al tot fouten (zie onder). Dit is het vaste recept,
telkens uit te voeren als een help-artikel echte schermafbeeldingen nodig heeft. Het script zelf
hoort **niet** in de repo (het bevat geen productiecode en verandert elke keer een beetje), bouw het
telkens opnieuw op in de scratchpad van de sessie.

1. **Opzet** (eenmalig per sessie, in de scratchpad, niet in de repo):
   ```
   npm init -y
   npm install playwright
   npx playwright install chromium
   ```
2. **Eigen automatiseringsprofiel, nooit het echte browserprofiel van Niels.** Gebruik
   `chromium.launchPersistentContext(profileDir, { headless: false, ignoreHTTPSErrors: true })` met
   een `profileDir` in de scratchpad. `headless: false` is verplicht: Niels moet zelf inloggen
   (Entra ID/Microsoft-login), een geautomatiseerd account bestaat niet. `ignoreHTTPSErrors: true`
   is nodig voor het self-signed dev-certificaat op `https://localhost:7046`.
3. **Wachten op een handmatige login — poll `page.url()` vanuit Node, niet
   `page.waitForFunction(...)` in de pagina zelf.** De login gaat via een cross-origin redirect naar
   `login.microsoftonline.com`; een in-page `waitForFunction` verliest zijn execution context bij
   die navigatie en kan een valse-positieve `LOGIN_OK` geven **voordat** er echt ingelogd is (gebeurd
   op 13/10/2026: de eerste poging herkende de Microsoft-loginpagina zelf al als "ingelogd" en sloot
   de browser meteen, nog vóór Niels had kunnen inloggen). Correct patroon:
   ```js
   function isLoggedInUrl(u) {
     const url = new URL(u);
     if (url.hostname !== 'localhost') return false;        // nog bij Microsoft
     const p = url.pathname.toLowerCase();
     if (p.includes('/account/login')) return false;
     if (p.includes('signin-oidc')) return false;           // transiente OIDC-callback
     return true;
   }
   // in een lus: await page.waitForTimeout(2000); check isLoggedInUrl(page.url());
   ```
4. **De gl-v2-preview-cookie aanzetten, ALTIJD, vóór je iets screenshot.** Zonder de cookie
   `gl_v2_preview=1` (`BaseController.GlV2PreviewCookie`) rendert elke pagina de **legacy V1-view**
   met heel andere CSS-klassen/selectors dan hieronder gebruikt worden — gebeurde op 13/10/2026,
   Niels moest het zelf melden ("you are watching version 1 layout not version 2"). Zet 'm meteen na
   het inloggen, één keer:
   ```js
   await page.goto(`${BASE}/LayoutPreview/On?returnUrl=/`, { waitUntil: 'networkidle' });
   ```
5. **Een project met echte data zoeken, niet blind een id gokken.** Navigeer naar `/Projecten/Index`
   en haal met een regex (`/projectid=(\d+)/gi`) over `page.content()` de echte, bestaande
   project-id's op. Loop daarna over die id's en open per kandidaat-scherm (bv.
   `/Projecten/DetailClients?projectid=<id>`) tot je er één vindt met rijen in de tabel (DataTables
   `tbody tr`-telling). Klanten, leveranciers en contactaanvragen staan vaak niet in hetzelfde
   project — zoek elk apart.
6. **Anonimiseren met gerichte CSS-selectors, nooit een blinde regex over heel de pagina** (zou
   bedragen/percentages/data mee kapotmaken). Vervang per bekende klasse (bv.
   `.gl-v2-dc-client-name`, `.gl-v2-pc-supplier-name`, `.gl-v2-kd-contact-name`, `mailto:`/`tel:`-
   links) met een deterministische fake naam/bedrijf/e-mail (simpele hash van de originele tekst →
   index in een vaste lijst) zodat dezelfde persoon op één pagina overal dezelfde fake naam krijgt.
   Cijfers blijven altijd ongemoeid.
   - **Elk scherm apart nalopen — een lijst gl-v2-selectors dekt geen legacy-pagina's.**
     Gebeurd op 13/10/2026: de anonimisatie draaide enkel op gl-v2-klassen; `Projecten/
     DetailContacts` (legacy, geen V2-tegenhanger, zie punt 5 van het stappenplan hierboven) heeft
     geen van die klassen — een screenshot van die tabel ging de deur uit met **echte namen,
     e-mailadressen en telefoonnummers**, ongefilterd (zelfs dat van Niels zelf, als testcontact).
     Bij een legacy Bootstrap-tabel zonder eigen klassen anonimiseer je op **kolompositie** binnen
     de rij (`tr td:nth-child(n)`), niet op klasse. Lees de `.cshtml` van het scherm dat je
     screenshot vóór je de selectors schrijft — ga er nooit van uit dat de gl-v2-lijst hierboven
     volstaat.
   - **Bekijk zelf elke screenshot met het Read-tool vóór je 'm gebruikt** (zie punt 8) — een
     "MISS, selector not found"-log in de scriptoutput is geen garantie dat een andere, wél
     gevonden selector ook werkelijk alles anonimiseerde.
7. **Crop per kaart met `elementHandle.screenshot({ path })`, nooit `page.screenshot()` op de hele
   pagina.** Kies de selector van de sectiekaart die de stap echt bespreekt (bv. `.gl-v2-kd-stats`,
   `.gl-v2-detail-table-card`, `.gl-v2-pcd-grid`) — dat is tegelijk de bestaande regel uit punt 4
   hierboven en de makkelijkste manier om de topbar/pagina-titel (vaak een klant-/bedrijfsnaam) al
   buiten beeld te houden.
8. **Eerst naar een scratch-outputmap, nooit rechtstreeks naar `wwwroot/img/help/...`.** Bekijk de
   PNG's met het Read-tool (dat toont afbeeldingen) vóór je ze verplaatst — controleer dat er geen
   echte naam, adres of telefoonnummer meer leesbaar is. Pas dan verplaatsen naar
   `wwwroot/img/help/<topic-slug>/<artikel-slug>/<n>-<korte-naam>.png` en de `![...]`-regel
   toevoegen in het artikel.

## Projecten/RecalculationV2 — Nacalculatie, overzicht (design-handoff punt 42a, 10/10/2026)
Vervangt de kaart-per-categorie-opbouw van het legacy-scherm (`Contracts/Recalculation.cshtml`, 11 Bootstrap-accordionkaarten met herhaalde labels) door ÉÉN tabel: elke categorierij is een `<button>` (CSS-grid `26px minmax(0,1.4fr) repeat(4,minmax(0,1fr)) minmax(0,1.05fr) 150px`) die bij een klik een activiteitenblok toont/verbergt — zelfde idee als `.gl-v2-section-card.is-collapsible` (zie de invoice-detail precedent hoger in dit bestand), maar hier eigen markup/JS (`gln-nc-*`) omdat de kop een tabelrij is, geen sectiekaart-header. Sommen/statuslogica zijn 1-op-1 overgenomen uit het legacy-scherm, nu vooraf berekend in `ProjectenController.Contracts.BuildRecalculationIndexV2Vm` i.p.v. in de Razor-view.

**Herbruikt, geen nieuwe component geschreven**: `GlV2/_KpiStrip` (6 KPI's, compacte vorm vanaf >4 items — automatisch), `.gl-v2-section-card`, `.gl-v2-badge` (`is-attention`="Zonder contract", `is-blocked`="Overschrijding"/"Niet begroot" — **niet** `is-warning`/`is-danger`, die bestaan niet als badge-tint, enkel als KPI/progress-tint), `.gl-v2-notice-compact.is-warning` (waarschuwingsbanner), `.gl-v2-progress-track`/`.gl-v2-progress-fill`/`.is-over` (uit `gl-v2/progress.css`, rechtstreeks de CSS-klassen gebruikt i.p.v. via `GlV2/_ProgressBar` — dat component heeft geen vorm "enkel balk + percentage ernaast, geen labelrij erboven", wat hier nodig was), het gedeelde `.gl-v2-menu`/`js-gl-v2-menu-trigger`-contextmenu (zelfde idioom als ChangeOrdersV2's "+ Nieuw") voor de knop "Toevoegen", en `.gl-v2-field-box`/`.gl-v2-field-input` voor het zoekveld.

**Voortgangsbalk = gefactureerd/gecontracteerd**, niet t.o.v. begroot, en 0% zolang er niets gecontracteerd is (ook al zijn er al facturen — zie Onderbouw/Omgevingswerken/Bureel algemeen in het ontwerp, die allemaal op 0% staan met facturen > 0). Rood (`.is-over`) + balk geklemd op 100% breedte zodra > 100%, het percentagecijfer zelf mag wél de echte waarde tonen.

**Badge-prioriteit per categorie** (`RecalculationCategoryV2.BadgeLabel`, hoogste eerst): "Niet begroot" (begroot = €0) → "Zonder contract" (gecontracteerd = €0) → "Overschrijding" (contract − factuur < 0) → geen badge. Een categorie zonder enige activiteit (begroot/contract/factuur allemaal €0, bv. "Schilderwerken" in het ontwerp) krijgt bewust GEEN badge en wordt niet uit de tabel gefilterd — enkel gedimd (`opacity:.55` via `.is-empty`) en niet uitklapbaar, anders zou "Niet begroot" ten onrechte op elke lege categorie verschijnen.

**Waarschuwingsbanner** (`RecalculationIndexV2Vm.WaarschuwingTekst`) is geen vaste tekst — ze wordt opgebouwd uit de badges van alle categorieën ("X is Y % boven contract gefactureerd · A en B hebben facturen zonder contract · C heeft facturen maar geen budget"), inclusief correcte meervoudsvorm ("heeft"/"hebben").

**Bewust niet gebouwd (zie 42e, de "wat ontbrak"-lijst in het ontwerp zelf)**:
- Punt 01, "Vergeleken met [definitief budget]": de KPI-rij toont nog gewoon de huidige budget/contract/factuur-sommen, geen bron-selector tussen "Definitief budget" en "Handmatig" — hoort bij de budgetflow-koppeling, niet bij deze visuele overzet.
- Punt 06, "Factuur inlezen (PDF)": stond in het ontwerp als derde item in de "Toevoegen"-dropdown, hier niet toegevoegd (geen OCR-intake voor facturen).
- De link "Open [categorie] per activiteit (42f) →" onderaan een opengeklapte categorie gaat tussentijds naar de **bestaande** `RecalculationDetail`-pagina (legacy, per activiteit) — niet naar een nieuwe 42f-pagina (categorie met sub-tabbar + leverancierskaarten + contractinfo), die nog gebouwd moet worden.
- De "Inkomende factuur"-dropdown-items blijven twee apart (met/zonder contract, zoals legacy) i.p.v. één formulier waarin je kiest — dat zit bij 42c ("Factuur toevoegen"), een volgende stap.
- Filterchips/zoekveld filteren client-side (plain JS, geen eigen endpoint) — geen `.gl-v2-filters-toggle`-paneel zoals andere lijstpagina's, want het ontwerp toont de chips altijd direct zichtbaar, geen inklapbaar paneel.

**Update 10/10/2026 — ook de "wat ontbrak"-lijst (42e) wordt nu meegebouwd**, op expliciet verzoek, inclusief waar nodig additieve databasemigraties (`_migrations/NNN_*.sql`, handmatig in SSMS, zoals de rest van deze codebase) — nooit een bestaande kolom/BO-eigenschap wijzigen of verwijderen, zodat alle legacy-schermen exact blijven werken. Zie de 42b/42f-sectie hieronder voor wat daarvan al verwerkt is.

## Projecten/RecalculationDetailV2 — Nacalculatie, categorie-/activiteit-detail (design-handoff punt 42b "Categorie Bovenbouw" + 42f "Subcategorieën", 10/10/2026)
Eén view voor zowel 42b als 42f: `Views/Projecten/Contracts/RecalculationDetailV2.cshtml`, gevuld door `ProjectenController.Contracts.BuildRecalculationDetailV2Vm`. 42f is gewoon 42b met een extra pill-rij zodra de categorie meer dan 1 activiteit heeft (`RecalculationDetailV2Vm.SubTabs`) — leeg = geen pill-rij, exact zoals "Bovenbouw" (1 activiteit) in het ontwerp. De route (`RecalculationDetail(int projectId, int activityId, int groupid)`) is **ongewijzigd** t.o.v. legacy; `activityId == 0` betekent in de V2-tak "alle activiteiten van deze categorie" (in de legacy-tak betekent het nog steeds "toon gewoon de eerste tab", zie `Recalculation Detail.cshtml`'s eigen `Model.ActivityID == 0 ? activity == filteredActivities.First() : ...` — geen van beide interpretaties raakt de andere, het is enkel een andere manier om "geen specifieke keuze" te lezen).

**Correctie 11/10/2026**: de subcategorieën onder de categorie-tabbar zijn GEEN tweede tabbar — het ontwerp (42f se eigen titel) zegt letterlijk "activiteit-pills in de inhoud, onder de categorie-tabbar". De eerste versie had dit verkeerd als een kleinere, groene tweede `.gl-v2-tabbar` gebouwd; vervangen door het nieuwe, project-brede `GlV2/_PillSelector`-component.

**Nieuw project-breed component: `GlV2/_PillSelector.cshtml` + `Models/GlV2/GlV2PillItemVm.cs` + `css/gl-v2/pills.css`** (eerste toepassing hier, 11/10/2026) — een rij navigatie-pills met een telling-chip (bv. "Alle activiteiten · 3", "Elektrische installatie · 4"), elk item een eigen URL (geen formuliertoestand). De pill-stijl zelf bouwt uitsluitend op bestaande tokens (`--gl-v2-radius-pill`, `--gl-v2-primary`, `--gl-v2-neutral-tint`) — geen nieuwe kleuren/radii verzonnen.

**Regel: maximaal 6 pills; bij meer valt de rij terug op een doorzoekbare combo** (`ViewData["Threshold"]`, standaard 6) i.p.v. te laten wrappen/overlopen — box met zoekveld + een kruisje op de trigger dat de selectie wist (`ViewData["ClearUrl"]`, getoond zodra de actieve keuze niet al die url is; "geen selectie" = terug naar "Alle activiteiten"). **Update 11/10/2026, na feedback dat de eerste versie (een kale `<select>`) onzichtbaar was** (een `<select class="gl-v2-field-input">` zonder omringende `.gl-v2-field-box` — die klasse is bewust rand-/achtergrondloos, bedoeld om IN een `.gl-v2-field-box` te zitten, zie DESIGN.md's eigen les hierover): vervangen door het bestaande, projectbrede combo-skelet uit `gl-v2/forms.css` (`.gl-v2-select`/`-trigger`/`-trigger-clear`/`-panel-search`/`-search-field`/`-options`/`-option` — exact dezelfde klassen als `GlV2SearchSelect.cshtml`). Elke optie is een gewone `<a href>` (kiezen = navigeren, geen JS nodig voor de keuze zelf); enkel open/dicht-zetten en het live filteren op tekst (`.gl-v2-select-option[hidden]`, al een gedocumenteerd mechanisme in `forms.css`) zijn nieuw, als `initGlV2NavCombo()`/`window.GlV2NavCombo` in `gl-v2-shell.js` — hergebruikt `glV2SelectCloseAll()`/`glV2SelectPosition()` van de bestaande `initGlV2Select()` (de gedeelde "klik buiten sluit"-listener herkent nu zowel `data-gl-v2-select` als `data-gl-v2-navcombo`). Bewust geen 6e page-kopie van het "zoekend dropdown"-patroon (zie de les uit het vorige gesprek over waarom er zoveel page-CSS bestaat die eigenlijk projectbreed hoort) — dit is de eerste écht gedeelde implementatie ervan.

**Naamcorrectie, zelfde dag**: eerst `data-gl-v2-combo`/`window.GlV2Combo` genoemd, zonder te beseffen dat dat al bestond — design-handoff punt 34's eigen "Keuzelijst met zoekveld en knop" (`GlV2/_GlV2Combo.cshtml` + `gl-v2-combo.js`, een heel ander, formuliergebonden AJAX-zoekveld, bv. de leveranciers-picker op `Projecten/AddContractV2.cshtml`). Beide scripts laden projectbreed (`_LayoutV2.cshtml`), dus dit was een echte botsing: `window.GlV2Combo` zou door welk bestand ook als laatste laadt overschreven worden, en `[data-gl-v2-combo]`-elementen van de een zouden (onschadelijk maar verwarrend) ook door de JS van de ander bekeken worden. Hernoemd naar `GlV2NavCombo`/`data-gl-v2-navcombo` vóór dit ergens anders hergebruikt werd. Les: grep altijd op de EXACTE naam die je gaat gebruiken (`data-gl-v2-*`, `window.GlV2*`) vóór je 'm kiest, niet enkel op het concept.

Aanroep: `@await Html.PartialAsync("GlV2/_PillSelector", new List<GlV2PillItemVm> { ... }, new ViewDataDictionary(ViewData) { ["Label"] = "...", ["ClearUrl"] = "..." })`. Project-breed geladen (`_LayoutV2.cshtml`, naast `kpi.css`), dus meteen beschikbaar voor elke volgende pagina die een korte rij geteld-getagde keuzes nodig heeft — geen nieuwe page-CSS/JS ervoor nodig.

**Herbruikt**: de categorie-tabbar is letterlijk `.gl-v2-tabbar`/`.gl-v2-tabbar-tab` (het goudkleurige actief-lijntje en `.gl-v2-tabbar-error-dot` bleken al precies de signaal-stip uit het ontwerp — geen nieuwe CSS nodig), nu als volle paginalinks (groupid verandert) i.p.v. JS-tabs, consistent met hoe deze pagina sowieso al navigeert. `_KpiStrip`, `.gl-v2-section-card`, `.gl-v2-badge`, `.gl-v2-notice-compact.is-info` (infokader bij "geen contract") allemaal ongewijzigd hergebruikt.

**Gedeelde sommen met 42a**: `ContractSom`/`FactuurSom`/`BudgetSom`/`Geld` en de categorieën-met-badges-opbouw zijn uit `BuildRecalculationIndexV2Vm` getrokken naar vrije instance-methodes (`RecalcContractSom`/`RecalcFactuurSom`/`RecalcBudgetSom`/`RecalcGeld`/`BuildCategorieenV2`) zodat deze pagina exact dezelfde badge-logica gebruikt voor haar tier-1-signaaldots — geen tweede, licht-andere kopie.

**Contractstrook per leverancier** (CONTRACT/MEERWERK/GEFACTUREERD/SALDO/BORG/BETAALTERMIJN — design-handoff 42b), allemaal uit bestaande `ContractBO`-velden, geen nieuwe kolom nodig:
- `CONTRACT` = `Contract.Activities` (binnen de scope van deze categorie/activiteit) `.Sum(EffectivePrice)` — inclusief bijbestellingen.
- `MEERWERK` = som van facturen met `IncommingInvoiceType.Meerwerk` (niet `Meerwerk_Klant`) voor dit contract.
- `GEFACTUREERD` = som van `Contract`- + `Meerwerk`-type facturen samen (dus al inclusief de MEERWERK-kolom hierboven — geverifieerd tegen het ontwerp se eigen cijfers: €336.388 contract + €3.210 meerwerk = €339.598 gefactureerd, 100,9 % van het contract).
- `SALDO` = `CONTRACT − GEFACTUREERD` (niet `CONTRACT + MEERWERK − GEFACTUREERD`, want GEFACTUREERD omvat MEERWERK al) — negatief = "meer dan contract + WO" (rood).
- `BORG` = `GEFACTUREERD × Contract.GuaranteePercentage / 100`, enkel bij `GuaranteeType.FinancialGuarantee` (een bankwaarborg houdt niets in op de factuur).
- `BETAALTERMIJN` = `Contract.PaymentTerm` dagen, met `· {CashDiscountPercentage}% / {CashDiscountPaymentTerm} d` erbij als `Contract.CashDiscount` aan staat.
- De 5e KPI op categorieniveau ("Ingehouden borg", enkel als er geen specifieke activiteit gekozen is) is dezelfde BORG-formule, gesommeerd over alle contracten met een financiële waarborg in deze categorie.

**Betaalstatus/korting per factuurrij** — gebruikt de net aan `IncommingInvoiceActivityBO` toegevoegde `DueDate`/`StatusId` (zie hieronder, 42e punt 09): `Betaald` (`StatusId == IncomingInvoiceStatus.Paid`, groen) · `Vervallen` (`DueDate` voorbij en niet betaald, rood) · anders, als het contract `CashDiscount` heeft en de kortingsdatum (`Invoicedate + CashDiscountPaymentTerm` dagen) nog niet voorbij is, een amberkleurig "Korting tot dd/MM" label — anders geen badge, zoals de meeste rijen in het ontwerp.

**Facturentabel per groep** (CONTRACT/MEERWERK/MEERWERK KLANT/GEEN CONTRACT — enkel groepen met minstens 1 rij worden getoond). Geen "LOT"-kolom: het ontwerp heeft die, maar er bestaat in deze codebase geen apart "lot"-veld los van de activiteit/omschrijving om hem mee te vullen — bewust weggelaten i.p.v. verzonnen.

**42f se "Activiteiten"-kaart** (enkel bij "Alle activiteiten" én een categorie met >1 activiteit): klikbare rijen die naar diezelfde pagina met een specifieke `activityId` linken — "Gegund" (is-positive) als er een contract bestaat voor die activiteit, anders "Nog te gunnen" (is-neutral).

**Bewust niet gebouwd**: 42c se "+ 5 facturen tonen"-uitklaplink (alle rijen van een groep worden altijd getoond, geen inklap-limiet) en de losse "WO"-kolom bij meerwerk-klant-rijen (zie 42c, moet nog gebouwd worden — vraagt een eenheid/WO-koppeling op de factuurregel die vandaag niet bestaat).

**42e, wat hier al in verwerkt is**:
- Punt 02 (contractinfo bij de factuur) — de contractstrook hierboven, nu ook getoond per leverancier in Nacalculatie, niet enkel op de (enkelvoudige) factuurdetailpagina.
- Punt 03 (vervaldatum/korting automatisch) — "Korting tot"-label, berekend, niet opgeslagen.
- Punt 08 (signalen als filter/label) — al in 42a gebouwd, hier hergebruikt voor de tier-1-tabbar-stippen.
- Punt 09 (betaalstatus), deels: `IncommingInvoiceBO`/`IncommingInvoiceActivityBO` kregen een `DueDate`/`StatusId`-property (**geen migratie** — de kolommen bestonden al in `DALCore.Models.IncommingInvoices`, gevuld door de verrijkings-/Octopus-pijplijn, maar werden door `IncommingInvoiceTranslator`/`IncommingInvoiceActivityTranslator` niet doorgegeven — "dode infrastructuur", nu enkel alleen-lezen aangesloten). Bewust **geen schrijfpad**: het legacy Add/Edit-formulier heeft geen veld hiervoor, en zou bij een gewone POST deze kolommen op hun CLR-default (Nothing/0) binden en zo de pijplijn se eigen waarden overschrijven — vandaar dat `IncommingInvoiceTranslator.TranslateBOToEntity` deze twee velden nooit terugschrijft. Betaalstatus is dus enkel zichtbaar voor facturen die via de verrijkings-/Octopus-pijplijn liepen; handmatig ingevoerde facturen (dit scherm se eigen Add/Edit) blijven zonder badge, exact zoals voorheen.
- Nog open van 09: een echte koppeling met een "Betalingen"-module bestaat niet (die module bestaat niet — "Betaling"/"Payment" elders in de codebase zijn onverwante verkoop-betalingsschijven); de badge hier is enkel afgeleid van `StatusId`/`DueDate`, niet van een echte betaling-registratie.

**Update 10/10/2026 — 42e punt 01 (definitief budget als Begroot-bron) is nu verwerkt**, in zowel 42a als 42b/42f: `ProjectenController.Contracts.GetBegrootRegelsV2(projectId, legacyBudget)` zoekt eerst of er een `BudgetVersie` met `Status == "Definitief"` bestaat voor dit project (`_uow.BudgetVersies`); zo ja, dan komt "Begroot" uit `BudgetActivityService.GetLotGroepenAsync(definitiefVersieId)` (dezelfde `ActivityId`/`GroupId`-taxonomie, via `BudgetActivityLijnBO.TotaalAlternatief`), en toont de Begroot-KPI de bron als hint ("Budgetnaam vN", zoals het ontwerp se "Vergeleken met [definitief budget]" — een losse bron-pil zoals het ontwerp toont is niet gebouwd, enkel de hint). Zonder Definitief budget valt het terug op het oude, eenvoudige `ProjectContractsModel.BudgetActivities` (`CalculationSettings`/legacy Recalculation blijven dat ongewijzigd gebruiken/bewerken — deze twee bronnen zijn en blijven volledig gescheiden datamodellen, enkel toevallig dezelfde `ActivityBO`/`ActivityGroupBO`-sleutels). `GetLotGroepenAsync` is async; de actie zelf bleef bewust sync (`.GetAwaiter().GetResult()` op die ene aanroep) om de bestaande, ook door de legacy-view gedeelde actie-signatuur niet te moeten wijzigen.

## Projecten/AddIncommingInvoiceV2 — Factuur toevoegen (design-handoff punt 42c, 10/10/2026)

**Foutoverzicht (punt 24, 04/12/2026)** — Add en Edit tonen fouten via `GlV2/_ErrorSummaryV2` + `GlV2ErrorSummary`. Regels: contract of leverancier, factuurdatum, factuurbedrag, minstens één factuurregel, som van de regels = factuurbedrag. Dezelfde regels en teksten in `validateFactuur` (gl-v2-projecten-incommininvoice-add.js) en `ProjectenController.ValideerFactuurV2` (server-vangnet). Bedragen in zo'n validator via `AutoNumeric.getNumber()` lezen, niet uit de tekst: bij submit staat er "1234.56".
Geen nieuw formulier/opslagpad: `Views/Projecten/IncomingInvoices/AddIncommingInvoiceV2.cshtml` post naar de **bestaande** `ProjectenController.AddIncommingInvoice`-actie (zelfde model `ProjectIncommingInvoiceAddUpdateModel`, zelfde `Html.BeginCollectionItem("details")`-binding, zelfde validatie: factuurbedrag moet gelijk zijn aan de som van de regels). De actie branchet enkel op `ViewData["UseGlV2Layout"]` naar deze view (GET en de twee invalid-model-terug-naar-dezelfde-view-paden) — geen enkele legacy-gedraging veranderde. Edit (`EditIncommingInvoice`) heeft bewust nog geen V2-tegenhanger — bijna identiek aan Add, volgende stap.

**Herbruikt, ongewijzigd**: de AJAX-lookups zelf (`GetContractActivities`/`GetCompanyActivities`/`GetCompanys` — generieke endpoints in `ProjectenController.Lookups.cs`), `Html.BeginCollectionItem`, `GetContractChangeOrdersForSelect` (WO-lijst per contract), de `GlV2Text`/`GlV2Date`/`GlV2Currency`-EditorTemplates, `.gl-v2-form-actionbar`, `.gl-v2-detail-grid`/`-field` (contractinfo-zijbalk, zelfde opbouw als de al bestaande kaart op `IncommingInvoiceDetailV2.cshtml`).

**Correctie 11/10/2026 — de drie select2/Bootstrap-velden (Contract-dropdown, Bedrijf-zoekveld, Activiteiten-multiselect) renderden onzichtbaar** (`.gl-v2-field-input` zonder `.gl-v2-field-box`, select2 se eigen Bootstrap-thema zit niet consistent in een gl-v2-pagina) — vervangen door gl-v2-native componenten:
- **Contract**: `GlV2/_SelectList.cshtml` (`window.GlV2Select`), opties client-side ververst via de bestaande `window.GlV2Select.setItems(wrap, items, value)` (al generiek, voor elke afhankelijke keuzelijst — niets nieuws geschreven).
- **Leverancier (zonder contract)**: `GlV2/_GlV2Combo.cshtml` + `GlV2ComboVm`, zelfde `data-lookup-url`/`GetCompanys`-aanroep als `Projecten/AddContractV2.cshtml`'s leveranciersveld — zelfwerend bedraad (`gl-v2-combo.js`, al projectbreed geladen), geen eigen JS nodig.
- **Activiteiten**: niet meer meervoudig (select2 multi + bulk-Toevoegen) maar één `GlV2/_SelectList` + "Toevoegen"-knop, één regel per klik — matcht het ontwerp se eigen toevoegrij (42c: "dashed select + knop", geen meervoudige keuze) exact, en is tegelijk de eenvoudigste oplossing voor een lijst die server-side niet gegroepeerd hoeft te worden.
- **Met/zonder contract** is nu een segmented control IN het formulier (zie hieronder) i.p.v. een server-side `Model.Type`-branch — de twee velden staan allebei in de DOM, de knop toont/verbergt enkel en wist de verborgen waarde van het veld dat net onzichtbaar wordt (anders zou bv. een eerder gekozen ContractID stiekem blijven meesturen).

**Correctie 11/10/2026 — 42a had bewust geen twee aparte menu-items** ("Inkomende factuur · contract" / "· zonder contract") — het ontwerp heeft er één ("met of zonder contract — je kiest in het formulier"), plus het derde item uit het ontwerp dat nog ontbrak, "Factuur inlezen (PDF)" (gaat naar dezelfde pagina, `focusUpload=true` scrollt naar de dropzone i.p.v. een aparte intake-pagina te bouwen). `RecalculationV2.cshtml`'s "Toevoegen"-menu aangepast; `AddIncommingInvoice(..., bool focusUpload = false)` geeft dit door via `ViewData["FocusUpload"]`.

**Correctie 11/10/2026 — de actiebalk hing niet aan de onderkant**: `.gl-v2-form-actionbar` heeft al een projectbrede `margin-top:auto` (zie DESIGN.md's eigen eerdere les hierover), maar dat werkt enkel als de DIRECTE flex-ouder `flex:1;min-height:0` heeft — hier het `<form>`-element zelf. `#gln-ai-form` had `display:flex;flex-direction:column` maar miste `flex:1;min-height:0`; toegevoegd (zelfde recept als `Leveranciers/EditV2`'s eigen formulier-wrapper).

**Naambotsing gevonden en gecorrigeerd**: de nieuwe pill-selector-combo (zie de `GlV2/_PillSelector`-sectie hierboven) heette eerst ook `data-gl-v2-combo`/`window.GlV2Combo`, zonder te beseffen dat dat al bestond voor dit AJAX-zoekveld. Hernoemd naar `data-gl-v2-navcombo`/`window.GlV2NavCombo` vóór het ergens een probleem gaf — zie de toelichting daar.

**Nieuw voor deze view** (eigen partial `_IncommingInvoiceDetailRowV2.cshtml` + acties, bewust NIET in de legacy partial/actie hergebruikt — twee kleine, losse stukken i.p.v. één met twee opmaak-takken):
- **Soort (Vordering/Eindvordering/Creditnota, 42e punt 07)**: segmented control, schrijft naar een losse, plain `<input type="hidden" name="IncommingInvoice.Kind">` (bewust GEEN `asp-for` — die zou de waarde overschrijven met Model.IncommingInvoice.Kind, dat bij een nieuwe factuur Nothing is, en dan verstuurt deze V2-form net als de legacy-form geen expliciete waarde meer — het hele punt van een losse `Kind`-property was net dat de V2-form altijd iets expliciets meestuurt, zie de translator-toelichting bij 42b/42f hierboven). Bij een validatiefout toont de segmented control gewoon de eerder gekozen waarde terug (serverside berekend, niet hardcoded op "Vordering").
- **Contractinfo-zijbalk (42e punt 02)**: nieuwe actie `GetContractInfoForInvoiceFormV2(contractId)` (JSON: leverancier, contractbedrag, btw%, betaaltermijn+korting-tekst, waarborg) — live opgehaald zodra de gebruiker een contract kiest (op de bestaande detailpagina staat het contract al vast, hier nog niet, dus kan het niet server-side vooraf berekend worden zoals daar).
- **Vervaldatum/korting (42e punt 03)**: client-side berekend (factuurdatum + contract.PaymentTerm/CashDiscountPaymentTerm) uit de zelfde contractinfo-JSON — **niet verstuurd/opgeslagen**, blijft bewust een puur informatief veld (zie 42b/42f: `IncommingInvoiceBO.DueDate` heeft hier nog steeds geen schrijfpad).
- **PDF-intake (42e punt 06)**: nieuwe actie `AddIncommingInvoiceV2ExtractPdf`, roept de al bestaande maar tot nu toe enkel door de Octopus-achtergrondpijplijn gebruikte `IAzureInvoiceAnalysisService` (Azure Document Intelligence, `prebuilt-invoice`) aan en vult Factuurnummer/Factuurdatum/Factuurbedrag in (plus zet "Creditnota" als Azure zelf al `DocumentType == "CreditNote"` herkende). Vult de leverancier NIET automatisch in — geen matching op bedrijfsnaam, te foutgevoelig om blind te vertrouwen; de melding toont enkel de herkende naam zodat de gebruiker ze zelf kan kiezen. Het bestand wordt via `DocStorageService` (map "invoices") wel bewaard, maar hangt nergens aan — er is geen bijlageveld op `IncommingInvoiceBO` (zie 42b/42f se toelichting bij de "dode infrastructuur"-aanpak: geen nieuw veld verzinnen zonder een echt gebruik).
- **Somcontrole-actiebalk (42e punt 05)**: pure client-side JS, herrekent bij elke regel-/bedragwijziging — groen "N regels = € X · gelijk aan factuurbedrag" of rood met het echte factuurbedrag erbij; de server-side validatie (al legacy, ongewijzigd) blijft de echte bron van waarheid bij Opslaan.
- **WO-kolom bij meerwerk klant**: de rij se Type-dropdown (`window.GlV2IncommingInvoiceAdd.onTypeChange`) zet de WO-select actief zodra Type = "Meerwerk klant" — exact dezelfde `value !== "3"`-voorwaarde als de legacy rij se eigen `change(this)`-functie.

**Nog te bouwen**: 42d (Budget instellen — bron definitief budget vs. handmatig, verschilkolom), losse 42e-punten 04-UI (borg "vrijgeven"-knoppen — de migratie/velden bestaan al, zie 42b/42f hierboven).

**Correctie 11/10/2026, tweede ronde — lay-out klopte op meerdere punten niet met 42c**:
- **Dropzone enkel in kolom 1**: stond eerst boven de volledige `.gln-ai-grid` (dropzone + zijbalk samen), waardoor het contractinfo-paneel er altijd ONDER kwam i.p.v. ernaast — verplaatst in `.gln-ai-main`, boven de "Algemene info"-kaart, binnen dezelfde kolom als de zijbalk.
- **Contract-veld (met contract) is nu ook een `GlV2/_GlV2Combo`**, net als het leveranciersveld — niet meer `GlV2/_SelectList`. Verschil met het leveranciersveld: `OptionsJson` (statische lijst, `MinChars = 0`) i.p.v. `LookupUrl`, zodat alle contracten van het project meteen zichtbaar zijn zodra je erin klikt (`data-list-label="Alle contracten"`) — er typen is niet verplicht zoals bij de leveranciers-AJAX, een project heeft doorgaans maar een handvol contracten. Gevolg: de "Met/zonder contract"-toggle reset nu beide velden op dezelfde manier (`window.GlV2Combo.setValue(..., '', '', '')`) — de eerdere aparte `wisTrigger()`-functie voor een `_SelectList`-trigger is weg.
- **Contractinfo-zijbalk herordend**: kop is nu een vaste titel "Contract" met de "Getekend"-badge op de uiterst rechtse plek (`.gl-v2-section-card-spacer`, niet meer `.gl-v2-field-divider`) i.p.v. een dynamische titel met de badge ernaast. In het lichaam: rij 1 = Leverancier, rij 2 = Contractnaam — **enkel getoond als het contract écht een naam heeft** (`GetContractInfoForInvoiceFormV2` geeft nu `contractNaam: null` terug i.p.v. het verzonnen `"Contract #" + c.Id"`-fallback van de eerste versie; de JS verbergt de hele rij als er niets is, toont nooit meer een betekenisloos nummer). Alle velden in `.gl-v2-detail-grid` kregen `.is-full` — die klasse is standaard een 4-KOLOMS grid (`gl-v2/page.css`), wat in een smalle 360px-zijbalk Contractbedrag/Btw over elkaar liet overlappen (precies het "niet goed geordend" dat gemeld werd).
- **Veldengrid herverdeeld**: Factuurnummer is nu `col-6` (zoals Leverancier/Contract). Factuurdatum/Vervaldatum/Factuurbedrag staan samen op één rij, elk `col-4` (drie gelijke kolommen) — een eerste tussenversie zette Factuurdatum per ongeluk alleen op `col-12`, gecorrigeerd na feedback: op desktop horen alle drie op dezelfde rij, elk veld vult de breedte van zijn eigen kolom. De Vervaldatum-rij kreeg ook de ontbrekende `.gl-v2-field`-wrapper (vroeger los `<label>`+`.gl-v2-field-box`+`.gl-v2-field-help` zonder gemeenschappelijke flex-kolom-container) — dat was de bron van de ontbrekende label-naar-veld-ruimte t.o.v. Factuurdatum (die via `GlV2Date` wél al in `.gl-v2-field` zat).
- **Toevoegrij**: `.gln-ai-addrow > .gl-v2-field { flex:1 }` toegevoegd — het activiteitenveld nam voorheen enkel zijn eigen inhoudsbreedte in, niet de volledige breedte min de knop.
- **Factuurregels-tabel: dezelfde `.gl-v2-field-input`-zonder-`.gl-v2-field-box`-fout als eerder** (zie de 42c-sectie hierboven, "de drie select2/Bootstrap-velden") — nu ook in `_IncommingInvoiceDetailRowV2.cshtml`: Type/Omschrijving/Bedrag/WO renderden als onopgemaakte, randloze invoervelden. Elk veld kreeg zijn `.gl-v2-field-box`-wrapper (34px, zelfde "veld in een tabelrij"-recept als `gl-v2-bw-table .gl-v2-field-box`, DESIGN.md/Budgetflow), Bedrag kreeg er ook de `.gl-v2-field-suffix`-€-badge bij (zoals `GlV2Currency`).
- **Legende onder de tabel** (ontbrak volledig): de 4 regeltype-chips uit 42c, woord voor woord overgenomen — Contract (`is-positive`) "telt mee in gecontracteerd vs gefactureerd", Meerwerk klant (`is-attention`) "wordt doorgerekend aan de klant · eenheid verplicht, WO optioneel", Meerwerk algemeen (`is-neutral`) "kost voor het project, niet doorgerekend", Geen contract (`is-neutral`) "enkel als de factuur geen contract heeft".

**Correctie 11/10/2026, derde ronde**:
- **Factuurdatum/Vervaldatum/Factuurbedrag op één rij, elk `col-4`** (drie gelijke kolommen op desktop) — de vorige ronde zette Factuurdatum per ongeluk alleen op `col-12`.
- **Activiteit-toevoegen uitgeschakeld zolang er geen leverancier/contract gekozen is**: `setActiviteitenDisabled()` zet `aria-disabled="true"` op de `lstActivities`-trigger (dezelfde eigenschap die `initGlV2Select()` se eigen klik-handler al checkt om te weigeren te openen — geen nieuwe CSS/blokkeerlogica nodig, enkel het attribuut) en `disabled` op de Toevoegen-knop. Staat standaard aan bij laden; `refreshActiviteiten()` (na een echte contract-/leverancierskeuze) zet 'm weer uit, `leegActiviteiten()` (toggle wisselen, keuze gewist) zet 'm terug aan.

**Correctie 11/10/2026, vierde ronde — contractkaart herbouwd naar de echte 42c-kaart** (voorbeeldscreenshot: naam/ondertitel, voortgangsbalk "Gefactureerd incl. deze factuur" met "eerder"/"deze"-segmenten + legende, financieel grid Contractbedrag/Meerwerk (WO)/Reeds gefactureerd/Saldo na deze factuur, BORG/KORTING CONTANT/BETAALTERMIJN/BTW-detailrijen, "Contract openen"-knop) i.p.v. de eerdere platte `.gl-v2-detail-grid` met 6 losse label/waarde-rijen:
- **Eerst uitgezocht wat écht bestaat** (onderzoeksronde, geen giswerk): contractnummer ("C-2025-004"), ondertekend-datum (enkel een verzend-datum bestaat, `ContractSentDate`), "alle loten", actief/inactief-status, prijsherzieningsformule en de BTW-regimetekst ("verlegd") bestaan **nergens** in `ContractBO`/de DB — op uitdrukkelijk verzoek bewust NIET verzonnen/toegevoegd, die rijen/velden ontbreken dus gewoon in de kaart i.p.v. een nep-waarde te tonen. De borg-50/50-VO/DO-splitsingstekst uit het voorbeeld is om dezelfde reden weggelaten (enkel het percentage + "op deze factuur"-bedrag staan er, geen verzonnen vrijgaveregeling).
- **"Reeds gefactureerd"/"Meerwerk (WO)" zijn nieuw in `GetContractInfoForInvoiceFormV2`** — zelfde filteridioom als `RecalcLeverancierKaartV2` (`ProjectenController.Contracts.cs`, ~regel 1211-1213): alle `IncommingInvoiceActivityBO` van dit contract (`_projectService.GetProjectIncommingInvoicesForRecalculation(c.ProjectId)`, gefilterd op `ContractId`), "gefactureerd" = type Contract+Meerwerk samen, "meerwerk" enkel het Meerwerk-deel (Meerwerk_Klant telt in geen van beide mee, dat wordt aan de klant doorgerekend, niet aan dit contract).
- **"Deze factuur" (het 2e balksegment, de legende, het saldo, de borg-/korting-bedragen) is bewust client-side**, niet van de server: op het moment dat de contractinfo opgehaald wordt (zodra je een contract kiest) staan de factuurregels er nog niet — `dezeFactuurBedrag()` telt de huidige `#DetailRows`-prijzen op, nieuwe functie `updateContractLiveCijfers()` herrekent balk/legende/saldo/borg-hint, aangeroepen vanuit `recomputeSomcontrole()` (elke regel-toevoeging/verwijdering/bedragwijziging) én vanuit `laadContractInfo()`/`toonGeenContract()`. De korting-hint ("€X als betaald vóór DD/MM") blijft in `recomputeVervaldatum()` zitten (heeft de factuurdatum nodig, die al daar berekend werd) — `updateContractLiveCijfers()` roept die gewoon mee aan i.p.v. de datumlogica te dupliceren.
- **Gesplitste voortgangsbalk bestaat nergens anders in gl-v2** (nagevraagd: `GlV2/_ProgressBar.cshtml`/`gl-v2/progress.css` is single-fill, de 42a/42b-balken in Recalculation(Detail)V2 ook) — hier page-scoped nieuw gebouwd (`.gln-ai-contract-track{display:flex}` + twee `.gl-v2-progress-fill`-kinderen die als flex-items naast elkaar renderen i.p.v. het bestaande absolute-positionering-patroon) i.p.v. een generieke component te forceren voor één enkel gebruik; een goede kandidaat om later alsnog projectbreed te trekken als een tweede scherm 'm nodig heeft.
- **"Contract openen"** gebruikt de al bestaande route (`DetailContract`/`Projecten`, zelfde actie als `DetailContractsV2.cshtml`se eigen link) — `cfg.contractOpenUrl` bevat een placeholder (`contractid=0`), de JS vervangt die string zodra een contract geladen wordt; geen nieuwe actie nodig.

## Update 14/10/2026 — Werfverslagen en Punten: verslag-PDF, voorbereid-pagina (design-handoff punt 35k/35l/35m en 44)

Gebouwd, nog niet browser-getest. Handover en open punten: `docs/voortgang/PUNTEN_VOORTGANG.md`.

### Werfverslag-PDF (35k pagina 1, 35l pagina 2, 35m bijlage plannen)
- **Basisdocument**: `WerfverslagDocumentV2` en `WerfverslagBijlageDocumentV2` (`Documents/GlV2/WerfverslagDocumentV2.cs`) erven van `GlV2PdfDocumentBase`, net als de wijzigingsopdracht. Kop, voet en logo komen uit `ChangeOrderPdfBuilder.BuildGlV2CompanyForProjectAsync(projectId)`: het facturatiebedrijf van het project, logo zonder tekst ernaast op de eerste pagina.
- **Opbouw pagina 1/2**: kerngegevens in een raster van 3 kolommen (datum, project, vorig bezoek, aanwezig, weer, volgend bezoek), samenvatting met vier tellers (nieuw, open, afgesloten, kritiek), nieuwe punten als kaarten (kop met bol, nummer, titel, eenheid, aannemer, statuspil; body met beschrijving, deadline, plan en foto's 30×22 mm), openstaande en afgesloten punten als tabel met groene kop en statuspillen (Vorig verslag / Nu), algemene opmerkingen (rubriek vet vóór " — "), verdeling.
- **Samenhouden**: elke kaart en elke tabelrij is `ShowEntire`; "Algemene opmerkingen" en "Verdeling" zijn elk één blok (kop + inhoud); een sectiekop gebruikt `EnsureSpace` (in punten, niet mm) zodat ze niet alleen onderaan een pagina blijft staan. Een kaart zonder beschrijving, deadline, plan of foto toont geen lege body.
- **Pil**: een achtergrond in QuestPDF vult de beschikbare hoogte. In een tabelcel dus altijd `AlignLeft().AlignTop()` vóór de pil, anders rekt ze mee met de rij.
- **Bolletjes en pins**: groen = nieuw punt, rood `#8B2A2A` = kritiek, goud `#8A6A32` met "O" = open punt uit een vorig verslag. Dezelfde kleuren in `drawPins` (JS) en `WerfverslagStijl.Bol` (PDF); het nummer in het verslag en op het plan is hetzelfde.
- **Bijlage plannen**: één document per plan (A4 liggend, raster 1fr / 64 mm: plan links, "Punten op dit plan" rechts, de toelichting staat in die rechterkolom zodat er geen losse voetnootpagina ontstaat). Elke bijlagepagina heeft de volledige kop (enkel logo). Plannen zonder punten worden niet afgedrukt.
- **Paginanummers**: `GlV2PdfDocumentBase` heeft twee additieve virtuals, `PageNumberOffset` en `TotalPagesOverride`. De controller maakt het verslag eerst om de pagina's te tellen en daarna alle delen met het juiste totaal ("3 / 5"), en voegt ze samen met PdfSharpCore. Andere documenten (wijzigingsopdracht, budget) gebruiken de standaard "x / y".
- **Plannen als beeld**: de server kan PDF-plannen niet renderen. De browser rastert elke planpagina met pdf.js, tekent de pins en post ze als `planimg:{planId}:{pagina}` (data-URL) mee met `PdfPreview` en `Finish`.
- **Compacte kop vanaf pagina 2** (logo + bedrijfsnaam) is de standaardkop van alle gl-v2-documenten (35a/35e) en is bewust niet aangepast.

### Voorbereid-pagina (design 44a/44c) — `#vs-prep`
- **Geen overlay en geen apart venster**: bij **Voorbeeld PDF** en **Afronden en versturen** verdwijnt het formulier (`body.gl-v2-vsprep-on #gl-v2-vs-edit { display:none }`) en komt een volle pagina in het contentvlak (achtergrond `#F7F9F5`, kolom 460 px). De topbar blijft staan.
- **Inhoud**: kunst 260×200 (twee bladen met een gouden scanlijn die op en neer loopt en groene regels die zich vullen, zwevend), kicker, titel in Playfair 26 px, ondertitel met het aantal punten en plannen, een 6 px voortgangsbalk, een stappenkaart (afgevinkt, bezig met spinner, nog te doen) en een wisselende voetregel met bouwhumor.
- **Echte voortgang**: "Plannen met aanduidingen" telt `n / totaal` terwijl de browser de plannen rastert; daarna wordt "PDF opmaken" actief tijdens de serverrequest.
- **Voorbeeld**: de PDF wordt met `fetch` opgehaald en niet meer in een nieuw venster gepost. Bij klaar toont de pagina de afgevinkte versie (44c, groene schijf met ring) met **Terug naar verslag** en **Voorbeeld openen**; de PDF opent dan met een gebruikersklik (geen pop-upblokkering).
- **Afronden**: het bevestigingsvenster sluit, de pagina toont stap 1 van 2, het formulier wordt daarna gepost en de server stuurt door naar de lijst met verslagen. De serverstap (PDF en mails) heeft geen eigen voortgang.
- **Beweging**: keyframes `vl-line`, `vl-scan`, `vl-float`, `vl-spin`, `vl-bar`, `vl-pop`, `vl-ring`, `vl-msg` komen letterlijk uit het ontwerp. Met `prefers-reduced-motion` staan zwevend, scanlijn, ring en balk stil; de spinner draait trager en de stappen blijven de voortgang tonen.
- **Nog niet gebouwd uit 44**: 44b (verzenden met voortgang per aannemer) en het automatisch doorgaan naar het verslag; de server doet het afronden nu in één request.

### Help
`HelpContent/punten-verslagen/werfverslag-opmaken.md` en `werfverslag-afronden-en-versturen.md` (scherm-id `verslagen-edit`, gezet in `ProjectVerslagenController.Edit`). Conform `HELP_SCHRIJFGIDS.md`; onbeantwoorde bedrijfslogica staat als `[VRAAG: ...]`.

### Verlaat-bewaking op het werfverslag (14/10/2026)
- `Projecten/Verslagen/EditV2` volgt de conventie van "Verlaat-bewaking": `#vs-dirty-badge` (`.gl-v2-badge.is-attention`, "NIET-OPGESLAGEN WIJZIGINGEN") in `PageTitleBadges` plus de modal `#gl-v2-discard-changes-modal` met bevestigingslink `#gl-v2-discard-changes-confirm`. Geen eigen dialoog in de pagina-JS.
- **Wat dirty betekent**: het verslag bewaart zichzelf (algemene velden 600 ms na de laatste invoer via `Save`, "ter plaatse"-keuze en opmerking per openstaand punt via `Point`, nieuwe punten meteen via `AddPoint`). Dirty is dus een wijziging die nog niet als bewaard bevestigd is (wachtend, onderweg of mislukt, bijgehouden met `editRev`/`savedRev` en `pointDirty`) of een getypte titel bij "Nieuw punt" die nog niet is toegevoegd. De badge wordt elke 400 ms ververst.
- `beforeunload` blijft enkel over voor tabblad sluiten of herladen en valt stil zodra de badge verborgen is of de pagina zelf vertrekt (`window.__vsLeaving`).
- **Nieuw in `gl-v2-leave-guard.js`**: een link met `data-gl-v2-leave-ok` wordt niet onderschept. Gebruikt voor "Opslaan & terug naar verslagen", die zelf eerst opslaat.
- **Flush**: "Voorbeeld PDF" en "Afronden" schrijven eerst alles weg wat nog wacht (`flushAll`), omdat de server het verslag uit de database leest.


## Update 14/10/2026 — Punten op gsm, fase 5 (design-handoff punt 41a/41b)
Gebouwd, nog niet op een echt toestel getest (camera vraagt https). Inspreken en Rondgang (41c/41d) volgen in fase 6.
- **Snelactiesbar** op `Projecten/Issues/IndexV2` (zie "Mobile Quick-Actions Bar"): **Punt**, **Foto**, **Doorsturen**, **Afdrukken** (de eerste drie enkel met schrijfrecht). Afdrukken klikt de verborgen topbarknop `#pt-print` door (`#pt-print-m`).
- **Kaartlijst** (`gl-v2-punt-mobile.js`, `gl-v2-projecten-punten-mobile.css`): onder 768 px verbergt `.gl-v2 .gl-v2-pt-card` de tabel en toont `#pt-cards` kaarten (foto 52 px of icoon, titel, "eenheid · zone · aannemer", statusbadge, tags, deadline rood als te laat). De kaarten volgen exact de gefilterde en gesorteerde rijen van de DataTable (`draw.dt`), dus alle filters en de KPI-kaarten werken ongewijzigd. De selectiebalk (vinkjes) bestaat enkel op breder dan gsm. Foto-url komt uit `PuntRowV2.FirstPhotoUrl` via `data-photo` op de rij.
- **Foto-flow (41b)**: de tegel opent een eigen camera (`getUserMedia`, achtercamera, flits indien het toestel dat ondersteunt, meerdere opnames na elkaar met miniaturen en verwijderknop, **Galerij** als alternatief of als de camera niet beschikbaar is). **Klaar (n)** gaat naar **Foto markeren**: cirkel (ook een tik), pijl, tekst, **Wis**, **Terug**, bladeren tussen foto's; de markering wordt in de afbeelding gebakken (kleur `#D64545` met witte rand). Daarna opent het nieuw-puntformulier met de foto's al aan het formulier gehangen en de eenheid en zone van de vorige keer.
- **Formulier op gsm (41a stap 2)**: eenheid als chips (Algemeen, de gekozen eenheid, de laatst gebruikte, aangevuld tot vier, plus **+ ander** dat de gewone keuzelijst opent); de bestaande zone-chips zijn groter (36 px). De gekozen foto's staan als miniaturen in het formulier en zijn weg te halen (`#pt-new-thumbs`).
- **Laatst gebruikt**: na het bewaren van een nieuw punt onthoudt `localStorage` (`gl-v2-pt-last-{projectId}`) eenheid en zone. Dat voedt de chipvolgorde en de camerakop.
- **Bevestiging**: na het bewaren herlaadt de pagina; `sessionStorage` (`pt-toast`) toont dan kort "P-035 bewaard als concept" boven de snelactiesbar. "Ongedaan maken" uit het ontwerp is niet gebouwd.
- **KPI-kaarten zijn verborgen op gsm** (beslissing Niels): de lijst wordt beperkt met het zoekveld en het Filters-paneel.
- **Bewust niet gebouwd**: aannemervoorstel "op basis van kamer" (Niels: niet haalbaar; eventueel later op type punt). "Ongedaan maken" vervalt (beslissing Niels).

### Punt-detail: Status en Verwijderen in de actiebalk (14/10/2026)
`Projecten/Issues/DetailsV2` heeft naast **Status** (menu "Status wijzigen naar", enkel logische vervolgstappen) nu ook **Verwijderen** (`gl-v2-btn-danger`, enkel met verwijderrecht, `PuntDetailV2Vm.CanDelete`). Verwijderen vraagt eerst bevestiging via `GlV2/_ModalConfirm` (`#pd-delete-modal`, toon Danger) en post naar `ProjectsIssues/Delete/{id}`; daarna terug naar de lijst. Op gsm staan dezelfde twee acties als tegels in de snelactiesbar (`MobileQuickActions`), naast "Alle punten" (en "Hervatten" bij een punt in de wacht).

### Plan kiezen en Nieuw plan op gsm — design-handoff 40s/40t (14/10/2026)
Onder 768 px worden de twee modals van het nieuw-puntpaneel bottom sheets (`gl-v2-punt-plansheets-m.css`, `gl-v2-punt-plansheets-m.js`, geladen op Punten-lijst en Op-plan-pagina). Breder blijft de gewone modal; de logica blijft in `gl-v2-punt-panel.js`.
- **Plan kiezen (40s)**: 86 % hoog, afgeronde bovenhoeken (20 px), greep, titel in Playfair met "voor punt …", zoekveld 46 px, pillen "Lot 2 + algemeen" / "Alle eenheden" (actief = groen), groepskoppen per eenheid, rijen van 60 px met een pictogram van 44 px, naam, "soort · niveau · vX · datum", aantal punten als badge en een vinkje bij de keuze (accent: balk links 3 px). **Een tik kiest meteen**; er is geen aparte bevestigingsknop. Vast onderaan: gestippelde knop **Nieuw plan toevoegen** met hulpregel.
- **Nieuw plan (40t)**: 94 % hoog, kop met terugpijl links en kruisje rechts. Veldvolgorde: **Hoort bij** als segmentknop Eenheid / Algemeen (de eenheidskeuzelijst verdwijnt bij Algemeen), Soort en Niveau naast elkaar, Naam (standaard eenheid + niveau), Bestand met bestandskaart en twee knoppen **Foto van plan** en **Bestand kiezen**. Voet: **Terug** (1/3) en **Toevoegen & kiezen** (2/3). Het infokader van de desktopmodal is verborgen.
- **Foto van plan** gebruikt de camera (`capture`), draait de foto recht volgens de EXIF-oriëntatie en verkleint ze tot maximaal 3200 px. Daarna opent **Plan rechttrekken** (`.gl-v2-ptdeskew`, volle pagina): vier hoeken (wit met groene rand, 44 px grijpzone) staan net binnen de rand van de foto en worden naar de hoeken van het plan gesleept; **Rechttrekken** zet het plan om naar een rechthoek, **Overslaan** laat de foto zoals ze is. De omzetting is een perspectiefcorrectie (homografie uit de vier hoeken, bilineaire bemonstering, uitvoerformaat uit de langste tegenoverliggende zijden, max. 3000 px) volledig in de browser; er is geen automatische randdetectie, de hoeken zet je zelf. Resultaat: jpeg in hetzelfde bestandsveld als een gekozen bestand.
- De segmentknop en het Terug-gedrag zijn een laag boven dezelfde velden (`#pt-plan-add-unit`, `#pt-plan-add-file`, `#pt-add-back`); het formulier post ongewijzigd naar `UploadPlanV2`.

## Update 14/10/2026 — Punten, fase 6: Inspreken en Rondgang (design-handoff 41c/41d, 40f/40g/40h)
Gebouwd, nog niet getest met echte sleutels of op een toestel (microfoon en camera vragen https).

**Instellen (beheerder).** Sectie `PuntenSpraak` (`Services/PuntenSpraak/PuntenSpraakOptions.cs`): `OpenAiApiKey` (spraak naar tekst) en `AnthropicApiKey` (punten herkennen; valt terug op `QuoteExtraction:AnthropicApiKey`, dus er is meestal enkel een OpenAI-sleutel bij te zetten). Lokaal `dotnet user-secrets set "PuntenSpraak:OpenAiApiKey" "…"`, op de server een omgevingsvariabele `PuntenSpraak__OpenAiApiKey`. Nooit in appsettings (staat onder git). Modellen staan in `appsettings.json` onder `PuntenSpraak` (geen geheimen, wel overschrijfbaar via omgevingsvariabele `PuntenSpraak__TranscribeModel` enz.); de sleutels niet. Modellen: `TranscribeModel` standaard `gpt-4o-mini-transcribe` (korte berichten), `RondgangTranscribeModel` standaard `whisper-1` (enkel dit model levert tijdstempels per zin), `AnthropicModel` standaard `claude-sonnet-5-5`, `MaxAudioMb` 24 (OpenAI-limiet 25). Zonder sleutels toont de pagina "Inspreken is nog niet ingesteld" en doet niets.

**Server.** `PuntenSpraakService` (twee HttpClient-calls: `audio/transcriptions` en de Messages API met tool use zodat het antwoord altijd gestructureerd is). Hij krijgt de eenheden, aannemers en open punten van het project mee en geeft voorstellen terug met `unitId`, `zone`, `contractorId`, `priority`, `existingNr` (ontdubbelen) en bij een rondgang `atSeconds` en `photoIndexes`; id's die niet in de lijsten staan worden genegeerd. Endpoints in `ProjectIssuesController.Spraak.cs`: `SpraakStatusV2`, `SpraakTranscribeV2` (stap 1), `SpraakVoorstelV2` (stap 2), `RondgangStartV2`, `RondgangStatusV2`, `RondgangLopendV2`, `RondgangFotoV2`, `RondgangAudioV2`, `RondgangVerwijderV2` en `SpraakBewaarV2` (maakt per voorstel een concept via `CreateV2`, met de foto's, en koppelt eventueel aan een open verslag).
- Een **rondgang** staat in de database (**migratie 100**: `PuntRondgang` en `PuntRondgangFoto`) en in de bestandsopslag (map `docs`; audio en foto's worden daar privé bewaard). `RondgangService` maakt, leest, verwerkt en ruimt op; `RondgangHostedService` (BackgroundService) pakt elke 5 seconden de volgende rondgang met status wacht (0) en zet hem op bezig (1), klaar (2) of fout (3). Een rondgang die langer dan 15 minuten op "bezig" blijft staan (bv. na een herstart) wordt opnieuw opgepakt, maximaal twee pogingen. Een rondgang blijft **14 dagen** bewaard (`RondgangService.BewaarDagen`); bewaren of weggooien verwijdert meteen de rij en de bestanden, en een uurlijkse opruiming verwijdert wat ouder is. De pagina haalt de lopende rondgang van de gebruiker op via `RondgangLopendV2` (ook op een ander toestel). Persoonlijk: een rondgang is enkel zichtbaar voor wie hem opnam. Zonder migratie 100 blijft de rest van Punten werken (de lopende-rondgang-aanvraag valt stil terug) en logt de achtergrondtaak elke minuut een waarschuwing.
- Het antwoord van de AI wordt nooit blind vertrouwd: een eenheid of aannemer die niet bij het project hoort, wordt leeg gelaten, een `existingNr` dat niet bestaat ook.

**Inspreken (41c)**: tegel **Inspreken** in de snelactiesbar. Volle pagina met eenheidskeuze, uitleg, timer en een ronde microfoonknop: ingedrukt houden = opnemen, loslaten = klaar; een korte tik laat de opname doorlopen tot een volgende tik. Dan het verwerkscherm met dezelfde stappenkaart als punt 44 (Uitschrijven, Punten herkennen, Aannemer voorstellen) en het uitgeschreven bericht. Dan **Controleer & bewaar** (40f): kaart "JOUW BERICHT · 0:14", per voorstel een vinkvak, titel, "eenheid · zone · aannemer" (of "aannemer?"), label "bestaat al: P-031" (staat standaard uit) en acties **Foto toevoegen · Op plan · Wijzigen**, die alle drie het gewone nieuw-puntformulier openen, vooraf ingevuld (`PuntPanel.open` kreeg `title`, `description`, `contractorId`, `priority`, `files` en `onSaved`; met `onSaved` herlaadt de pagina niet na bewaren). Voet: **Opnieuw** en **N punten bewaren**.
- **Titel inspreken (41a)**: een microfoontje in het titelveld van het formulier (gsm); tik, spreek, tik, en de titel wordt ingevuld.

**Rondgang (41d)**: tegel **Rondgang**. Startscherm (eenheden als chips, koppelen aan een open verslag, tips), dan een donker opnamescherm met de camera als zoeker, een blinkend opnamelampje, tijd, een lijst met fotomomenten, **Pauze** en een stopknop. Een tik op het scherm neemt een foto en onthoudt het tijdstip. **Afwijking van het ontwerp**: er wordt **geen video opgenomen** (enkel geluid plus foto's: kleiner, sneller, en genoeg om foto's aan punten te koppelen), en de markeringen "Lot 2 · badkamer" verschijnen niet live maar na de verwerking uit het transcript (de browser kan niet betrouwbaar live spraak herkennen). Na stoppen wordt de opname geüpload (voortgangsbalk) en toont de lijst een **balk** "Rondgang 12:48 wordt verwerkt · 64 %" (poll elke 3 s; bij elk bezoek van Punten wordt de lopende rondgang opnieuw opgehaald, dus ook na het sluiten van de pagina), daarna "Rondgang verwerkt · 9 punten voorgesteld · tik om te controleren". Het controlescherm (40h) heeft de filters Alle / Nieuw / Bestaand, de foto's van het punt, **Beluister** (speelt de opname vanaf het moment waarop het punt wordt genoemd) en de voet **Later** / **N punten als concept bewaren**.
- Bestanden: `gl-v2-punt-spraak-m.js`, `gl-v2-punt-spraak-m.css`, `ProjectIssuesController.Spraak.cs`, `Services/PuntenSpraak/*`, `DALCore/Models/PuntRondgang.cs` en `cpmRunningContext.PuntRondgang.cs`, `_migrations/100_PuntRondgang.sql`; registratie in `Program.cs`.


### Foto verwijderen in het punt-paneel: eigen bevestiging (16/10/2026)
Het verwijderen van een foto bij **Punt bewerken** (`_PuntPanelV2`) gebruikte `window.confirm`. Dat is nu de gl-v2-bevestiging (TYPE 1, toon Danger): modal `#pt-photo-delete-modal` met "Foto verwijderen?", knoppen Annuleren / Verwijderen, klasse `gl-v2-pt-over` zodat ze boven het paneel staat (zelfde `body.pt-over`-mechanisme als de plan-modals). `askDeletePhoto(run)` in `gl-v2-punt-panel.js` vervangt de bevestigingsknop telkens door een kloon, zodat een klik nooit de foto van een vorige keer verwijdert. Ook de laatste browserdialoog in Punten/Verslagen is omgezet: bij "Opslaan & terug naar verslagen" toont een mislukte opslag nu de modal `#vs-savefail-modal` (Warning, "Blijven" / "Toch terug naar de lijst") in plaats van `window.confirm`.

### Upload van audio met codec-parameters (16/10/2026)
`AssetStorageClient.UploadAsync` maakte het bestandstype met `new MediaTypeHeaderValue(...)`; een type met parameters (`audio/webm;codecs=opus`, wat MediaRecorder levert) laat die constructor falen, waarna de upload stil `null` gaf ("kon niet opgeslagen worden"). Nu `MediaTypeHeaderValue.TryParse`, en `RondgangService` stuurt enkel het basistype mee.

### Inspreken en Rondgang: opmaak volgens 41c/41d, foto en plan per voorstel, fotofix (16/10/2026)
- **Opmaak volgens het ontwerp**: groene kop (#00532D) met terugpijl, titel 16/600 wit, ondertitel #D6E5CC; achtergrond #F2F5EF; witte kaarten; voet met een outline-knop (flex 1) en de hoofdactie (flex 2), 46 px, radius 10.
  - **41c stap 2 Inspreken**: eenheid kiezen via de ondertitel ("Lot 2 · laatst gebruikt ▾", een transparante `select` eroverheen), uitleg, **golfvorm** van 30 balken die met het echte geluidsniveau meebeweegt (AnalyserNode; valt terug op een CSS-animatie), timer 30 px, microfoonknop 110 px met halo, "Houd ingedrukt · loslaten = klaar".
  - **Stap 3 Verwerken**: één kaart per stap met een rondje (afgevinkt groen / bezig met spinner / nog te doen grijs) en "klaar" of "bezig…", daaronder het uitgeschreven bericht in cursief. De "geen netwerk"-zin uit het ontwerp is weggelaten (er is geen offline wachtrij).
  - **Stap 4 Controleer & bewaar**: kaarten (radius 14, rand 1,5 px #D6E5CC) met vinkvak 20 px, titel, "eenheid · kamer · aannemer" en de acties **Wijzigen · Foto · Op plan**. De bericht-kaart uit 40f staat er niet in (41c heeft ze niet).
  - **41d** Rondgang starten (chips 36 px, verslag-keuzelijst, tips), opnemen op een donker scherm (#1F2A1E; opnamelampje, tijd 40 px, camera als afgeronde zoeker, fotomomenten met miniatuur, pauze / stop 76 px / camera 52 px), de kaart met 6 px voortgangsbalk op de lijst en het controlescherm met rijen (foto of ▶ van 52 px, titel, "eenheid · kamer · tijd", aannemer of "aannemer kiezen", vinkje of "bestaat al").
- **Foto per voorstel (41c stap 4)**: **Foto** opent meteen de camera (`window.PuntCamera.open(cb, label)` in `gl-v2-punt-mobile.js`): een nieuwe foto nemen, of **Galerij**, daarna optioneel markeren; de foto's worden aan het voorstel gehangen en pas bij **Bewaren** opgeslagen.
- **Plan per voorstel**: **Op plan** roept `window.PuntPanel.pickPlan({unitId,title}, cb)` aan: het formulier blijft verborgen, de plannen van de eenheid (en de algemene) komen meteen in beeld (is er precies één plan van de eenheid zelf, dan opent dat direct), daarna plaats je het punt op het grote plan. Resultaat `{planId, key, page, x, y, name}` hangt aan het voorstel. Is er geen plan, dan een melding. Annuleren geeft `cb(null)`.
- **Bewaren (`SpraakBewaarV2`)** neemt nu per voorstel mee: `idx`, `planId/planPage/planX/planY` en eigen foto's (formulierbestanden `foto_{idx}`), naast de foto's van de rondgang. `ResolveMediaFiles` kreeg een uitzondering (`HttpContext.Items["pt-geen-formulierfoto-terugval"]`): bij dit bewaren mag een punt zonder eigen foto's nooit alle formulierbestanden overnemen.
- **Rondgang: foto's.** De zoeker is er om foto's te nemen; er wordt geen video bewaard. Foto nemen kan met een tik op het beeld (`pointerup`, want een tik op een `<video>` geeft op iOS geen betrouwbare `click`) of met de cameraknop rechts, die het aantal foto's toont; elke foto toont een flits, een trilling (waar mogelijk) en een rij met tijd en miniatuur. Kan er geen beeld gelezen worden, dan een melding in plaats van niets. De `video` wordt via script aangemaakt met `muted` als eigenschap (nodig voor autoplay op iOS). **Server**: `RondgangService.KoppelFotos` hangt elke foto die de AI aan geen enkel punt koppelde aan het punt dat vlak ervoor (anders vlak erna) werd genoemd, zodat een punt altijd zijn foto's krijgt.

### Werfverslag: einde, verontschuldigd, voorbeeld vanuit de lijst en afronden in stappen (21/10/2026)
- **Einde en verontschuldigd (35k)**: het formulier heeft **Begin** en **Einde** (migratie **104** `Werfverslag.EindUur`, nullable); de PDF toont onder de datum "16:29 – 17:40 · weer". Bij **Aanwezig** heeft elke chip een knop "Verontschuldigd" (`ph-user-minus`): de persoon verhuist naar een apart blok **Verontschuldigd** in de PDF (rij 2 van het raster: Aanwezig / Verontschuldigd / Volgend bezoek; het weer staat nu bij de datum). Het is een vlag `excused` in `Werfverslag.AanwezigenJson`, zonder kolom. Een verontschuldigde krijgt het verslag nog altijd per mail; bij een nieuw verslag (hernemen) wordt de vlag niet overgenomen (`ZonderVerontschuldigd`).
- **Voorbeeld PDF vanuit de lijst**: de knop gaat naar `Edit?preview=1`; de bewerkpagina start dan meteen het voorbeeld met de plannen (de browser rastert ze), zodat het voorbeeld uit de lijst hetzelfde is als dat uit het verslag. De oude GET `Pdf` blijft bestaan, zonder plannen.
- **Afronden in stappen (44b/44c)**: `FinishStart` keurt de punten goed en maakt de PDF (30 minuten in het geheugen, `FinishCache`), `FinishSend` mailt één aanwezige per aanroep, `FinishDone` sluit het verslag af. De voorbereid-pagina toont de echte voortgang: Punten verzamelen, Plannen met aanduidingen (x / y), PDF opmaken, Naar aanwezigen (x / n). Daarna het klaar-scherm 44c ("Verslag verzonden", aantal ontvangers, aantal goedgekeurde punten, knoppen Terug naar verslagen / Verslag openen) dat na 6 seconden vanzelf naar het verslag gaat. Eén mislukte mail stopt het afronden niet; het klaar-scherm meldt hoeveel er niet vertrokken zijn. Fouten tonen op dezelfde pagina (geen browserdialoog). De oude `Finish` blijft bestaan, maar de pagina gebruikt hem niet meer. Verschil met 44b in het ontwerp: er zijn geen aannemers-mails met enkel hun punten en geen kopie naar bouwheer/klant (de PDF gaat naar de aanwezigen).

## Update 21/10/2026 — Nacalculatie: borgen, inhoudingen, budget instellen en help (design-handoff punt 42)
Volledige stand, beslissingen en testvolgorde: `docs/voortgang/NACALCULATIE_VOORTGANG.md`. Hier alleen wat je nodig hebt om de code terug te vinden.

- **Schermen**: `Views/Projecten/Contracts/RecalculationV2` (42a), `RecalculationDetailV2` (42b/42f), `CalculationSettingsV2` (42d, "Budget instellen"), `BorgenV2` (42i/42j); `Views/Projecten/IncomingInvoices/Add|EditIncommingInvoiceV2` (42c/42k/42l) met de partials `Partials/_IncommingInvoiceBorgV2` (borg + extra inhouding) en `Partials/_InhoudingAfhandelenV2` (venster rechts, ook op Borgen).
- **Berekeningen op één plek**: `CPMCore/Services/Borg/BorgService.cs` (overzicht per contract en per leverancier zonder contract, extra inhoudingen, afhandelen, vrijgeven). Controller `ProjectenController.Borgen.cs`; factuurvalidatie in `ValidateBorgInhoudingV2`; budget in `ProjectenController.CalculationSettingsV2.cs`.
- **Migraties** (hand te draaien, in volgorde, VOOR de app start): `105_BorgenEnInhoudingen.sql`, `106_BorgZonderContract.sql`, `108_BorgVrijgaveIngetrokken.sql` en `109_FactuurKortingContant.sql` (ingetrokken vrijgaves/afhandelingen blijven als spoor staan; een EF query filter laat ze overal weg).
- **Het gl-v2-formulier schrijft borg, extra inhouding en vervaldatum enkel als `IncommingInvoiceBO.FormV2` waar is** (verborgen veld). Het legacy formulier laat die kolommen ongemoeid.
- **Help** (`CPMCore/HelpContent/projecten/`): `nacalculatie-lezen`, `budget-instellen-nacalculatie`, `factuur-van-leverancier-toevoegen`, `borg-op-een-factuur`, `extra-inhouding-op-een-factuur`, `borgen-vrijgeven`; aangevuld: `project-leverancier-toevoegen`. Screen-id's: `nacalculatie-overzicht`, `nacalculatie-detail`, `nacalculatie-budget`, `nacalculatie-factuur`, `nacalculatie-borgen` (gezet via `ViewData["HelpScreenId"]` in de V2-takken). Nog zonder schermafbeeldingen (de app is niet gedraaid); de woordenlijst in `HELP_SCHRIJFGIDS.md` kreeg de termen borg, vrijgave, extra inhouding en vrijgeven.

## Segmented control (schakelaar) — projectbreed component (22/10/2026)
Eén component voor "kies er één van enkele", i.p.v. een eigen kopie per pagina. Css: `CPMCore/wwwroot/css/gl-v2/segmented.css` (geladen in `_LayoutV2.cshtml`, na `pills.css`). Partial: `Views/Shared/GlV2/_Segmented.cshtml` met `Models/GlV2/GlV2SegmentedVm.cs`.

- **Twee tekeningen.** Standaard = *baan*: grijze baan (`--gl-v2-neutral-tint`, padding 3, radius 9), de gekozen optie als wit vlak met primary tekst (filters, modals, weerverlet, foto's). `.is-outline` = *omlijnd*: wit met rand, de gekozen optie volledig groen met witte tekst, 40px hoog (formulierkeuzes volgens 42c: Met/Zonder contract, factuurtype, afhandelvenster).
- **Maten en gedrag.** Optie-hoogte standaard 34px, `.is-sm` = 28px (filterbalken), `.is-compact` = kleinere tekst voor smalle modals, `.is-fill` = opties even breed. Zonder `.is-fill` zijn de opties zo breed als hun inhoud.
- **Twee markups.** *Knoppen* (`<button type="button">`, de pagina-JS zet `.is-active` en leest `data-*`; dit is wat de partial rendert) of *radio's* in de vorm `<label><input type="radio" name="…"><span>Tekst</span></label>` (de browser zet `:checked`; gebruik dit als de keuze met het formulier meegepost wordt). Dezelfde css doet beide.
- **Label en ruimte.** Zet label en schakelaar in een `.gl-v2-field`: dan is de ruimte tussen label en schakelaar 5px, gelijk aan een tekstveld. Een schakelaar direct onder een los label zonder die wrapper krijgt die ruimte niet.
- **Aanroep (knoppen).** `@await Html.PartialAsync("GlV2/_Segmented", new GlV2SegmentedVm { Id = "…", Outline = true, Items = new() { new() { Text = "Vordering", Active = true, Data = { ["kind"] = "0" } }, … } })`. Selecteer in JS op `#id > button`, niet op een paginaklasse.
- **Waar gebruikt.** Factuurformulier toevoegen en bewerken (omlijnd, via de partial), afhandelvenster van een extra inhouding (omlijnd, via de partial), omzetten van een offerte (radio's, `is-fill is-compact`), verzendmodals van wijzigingsopdracht en offerte (radio's, `is-fill`), foto's (twee filters, `is-sm`, eigen klasse `gl-v2-dp-segmented` blijft voor de JS en de responsive regels) en weerverlet (type-keuze met kleurvlak en teller, eigen klasse `gl-v2-weer-segmented` voor de extra's).
- **Niet overgezet, bewust.** `traject.css` `.gl-segmented` (TrajectSjabloonAdmin) en `marktanalyse-custom.css` `.btn-group-segmented` horen bij de oudere, niet-gl-v2-thema's.
- **Een nieuwe pagina** gebruikt dit component en schrijft geen eigen segmented-css. Heeft de pagina extra's (iconen, tellers, kleuren), zet dan de extra's in de pagina-css met een selector van minstens twee klassen (de componentfiles laden NA de pagina-css; zie "Vóór je nieuwe pagina-CSS schrijft").

## Contacten gl-v2 (design-handoff punt 44a-d)
- **Pagina's**: `Projecten/DetailContacts` (lijst, 44a + lijsten/export 44d), `ContactV2` (detail met opvolging, 44b), `ContactFormV2` (toevoegen/bewerken, 44c). Het legacy `DetailContacts` blijft bereikbaar met `?classic=true`. Help-screens: `projecten-contacten`, `projecten-contact`, `projecten-contact-nieuw`.
- **Data (migratie 105)**: `CrmContact`, `CrmContactUnit`, `CrmContactEvent`, `CrmContactList` (filters als JSON), `CrmExportLog`. Tijden staan in UTC, weergave via `ContactenWeergave.Local`.
- **Import**: `CrmContactService.SyncLegacyAsync` neemt onverwerkte `ContactRequests` over (anti-join op `CrmContactEvent.LegacyRequestId`) bij het openen van de lijst.
- **Statussen**: Nieuw (solid groen), Contact en Bezichtiging (neutraal), Optie (goud), Verkocht (positief), Afgevallen (rood). Bron-pills: Website groen, Makelaar goud, rest neutraal.
- **Lijst**: DataTable met client-side filters via `$.fn.dataTable.ext.search` (tabs, zoeken, 6 filters, KPI-klik), selectiebalk onderaan (status, toewijzen, opslaan als lijst, exporteren), lijstenpaneel met live telling.
- **Export**: Excel (ClosedXML, extra blad Opvolging), CSV (`;`, BOM), PDF (QuestPDF, `ContactenLijstDocumentV2`). Contacten zonder `ConsentContact` worden uitgesloten; elke export staat in `CrmExportLog`.
- **Bewuste vereenvoudigingen**: filters zijn enkelvoudig, makelaar is vrije tekst, Omzetten naar klant zet status Verkocht en opent Klanten/AddClientAccount zonder voorinvulling, geen bulk-verwijderen.
- **Niet browser-getest.** Migratie 105 vóór gebruik.

## Projecten/DetailInsurancesV2 en AddInsuranceV2 — Verzekeringen (design-handoff punt 43a/43b/43c, 22/10/2026)
Volledige stand en testvolgorde: `docs/voortgang/VERZEKERINGEN_VOORTGANG.md`. Hier alleen wat je nodig hebt om de code terug te vinden.

- **Schermen**: `Views/Projecten/Insurances/DetailInsurancesV2.cshtml` (43a tab "Polissen en aandachtspunten", 43b tab "Attesten aannemers", via `?tab=attesten`) en `AddInsuranceV2.cshtml` (43c, toevoegen én bewerken: `AddInsurance?projectid=&id=&type=&building=&unit=&from=`). Het legacy `DetailInsurances.cshtml` met zijn modals blijft ongewijzigd en wordt gekozen als de V2-layout uit staat.
- **Berekeningen op één plek**: `CPMCore/Services/Verzekeringen/VerzekeringService.cs` (polisrijen, status, aandachtspunten, KPI's, tijdlijn, attesten, opslaan). Viewmodels: `Models/Projecten/VerzekeringenV2Vm.cs`. De aandachtspunten worden telkens opnieuw afgeleid en nergens bewaard.
- **Controller**: `ProjectenController.Insurances.cs`, sectie "gl-v2 (design-handoff 43)": `DetailInsurances` (V2-tak), `AddInsurance`, `SaveInsurance`, `EndInsuranceV2`, `DeleteInsuranceV2`, `InsuranceAttestSave`, `InsuranceAttestMails`, `InsuranceAttestMarkRequested`. Schrijven vraagt `ProjectsInsurances` schrijfrecht, verwijderen verwijderrecht.
- **Data (migratie 110, VOOR de app start)**: `Insurances.ContractActivityID` wordt NULL-baar (polis rechtstreeks bij de maatschappij, zonder makelaar), met een gefilterde unieke index; nieuwe kolommen `ProjectId` (voor bestaande rijen ingevuld via het contract), `Building`, `AppliesTo`, `UnitId`, `InsuredValue`, `Premium`, `Note`, `IsRequested`, `StartAtDelivery`, `DurationYears`, `EndReason`, `RemindStart/Sale/Expiry`, `DocumentId`; nieuwe tabel `InsuranceAttest` (per contract en soort). Types: 1 ABR, 2 Brand, 3 Tienjarige, 4 BA, 5 Andere (de VB-enum `InsuranceType` kreeg `ba` en `other`). **Zonder deze migratie falen alle pagina's die verzekeringen laden**, ook het projectdetail en het legacy-scherm, want de entiteit selecteert de nieuwe kolommen. **Migratie 111** (na 110) voegt `Contract.TienjarigeBron` en de tabel `InsuranceAttestUnit` toe; zonder 111 falen alle pagina's die contracten laden.
- **Legacy blijft werken**: `InsuranceService`, `InsuranceTranslator` en `ProjectService.GetProjectInsurances` zijn null-veilig gemaakt voor een polis zonder contractactiviteit en zoeken op `ProjectId` óf op het contract. De legacy modals maken nog altijd een polis mét makelaar.
- **Aandachtspunten (regels)**: brand nieuwbouw ontbreekt (rood; enkel als de VO van het project bereikt is en een woning of appartement geen koper en geen lopende brandpolis heeft, een polis zonder eenheid dekt alle; er bestaat geen opleveringsdatum per eenheid, dus de VO van het project geldt), tienjarige-attesten ontbreken (goud), ABR-waarde lager dan de bouwkost van het definitieve budget (via `BudgetBerekeningService.BerekenAsync`, `TotaalBouw`), ABR-termijn voorbij en verlenging actief (grijze mededeling, tone info, telt niet mee op het dashboard), polis vervallen, vervalt binnen 30 dagen (met `RemindExpiry`), aangevraagd zonder polisnummer, eenheid verkocht terwijl de polis voor die eenheid gold (met `RemindSale`), en als opgelost: een beëindigde polis met reden.
- **Status van een polis**: Aangevraagd, Start dd/MM/jjjj, Lopend (· verlengd), Vervalt over N d., Waarborgperiode, Beëindigd (einddatum ingevuld) of Verlopen (berekend einde voorbij), Vervallen (ABR-termijn voorbij zonder oplevering). Een ingevulde einddatum vóór het berekende ABR-einde wint; de oude pagina vult termijn, verlenging en waarborgperiode samen als einddatum in en verandert daardoor niets aan het einde van de werken.
- **Attesten**: een contract dat enkel uit de activiteit 142 "Verzekeringen" bestaat, is een makelaarscontract en komt niet in de lijst. "Tienjarige vereist" (`TjVereist`): de keuze voor het hele project (`Project.TienjarigeBron` NULL per aannemer afgeleid of 1 via globale projectpolis, `Project.TienjarigeOpmerking`; migratie 112; kaart "Tienjarige voor het hele project" bovenaan de tab Attesten aannemers, POST `InsuranceTienjarigeSave`) geldt voor alle contracten zonder eigen keuze, en de keuze op het contract gaat voor (`Contract.TienjarigeBron`, migratie 111: 0 via de aannemer, 1 via de projectpolis, 2 niet vereist, NULL niet bepaald; gl-v2 contractformulier, groep "Veiligheid & attesten", radio's `is-outline is-fill` met een verborgen `Contract.TienjarigeBronGepost` zodat het oude formulier de keuze niet leegmaakt). Bij NULL leidt CPM het af uit de namen van activiteitengroep en activiteit (ruwbouw, onderbouw, bovenbouw, dak, stabiliteit, fundering, structuur, gevel, architect, ingenieur, studiebureau); een attestrij met Niet vereist blijft gelden. "Via projectpolis" geldt voor woningen en appartementen: een tienjarige polis zonder eenheid (`Insurances.UnitId` leeg) dekt het hele project, anders zijn er polissen per eenheid (`TjDekking`: gedekt tegenover totaal). De attestrij toont "dekt de projectpolis" of "N van M eenheden gedekt"; zonder polis het aandachtspunt "Projectpolis tienjarige ontbreekt", met polissen die niet alle eenheden dekken "Eenheden zonder tienjarige polis". Bij een nieuwe tienjarige polis vink je in het formulier eenheden aan (`VzPolisInput.UnitIds`): `SavePolisAsync` maakt dan per eenheid één polis met dezelfde gegevens. BA is aanbevolen: zonder rij staat het op "Niet ontvangen" en telt het mee bij "ontbreekt".
- **Woningen en kopers**: bij een ontvangen tienjarige vink je de woningen aan waarvoor het attest geldt (`InsuranceAttestUnit`, migratie 111; woningen = eenheden met "woon" in de groepsnaam van het eenheidstype). Met een bestand koppelt `KoppelAttestAanKopersAsync` het document aan elke woning en aan de koper ervan en deelt het meteen in het klantenportaal (`IDocumentService.AddLink`, share = true bij een verkochte woning; bestaande koppelingen blijven ongemoeid). **Nieuwe koper**: `BuyerLinkInterceptor` (EF `SaveChangesInterceptor` op `cpmRunningContext`, geregistreerd in `Program.cs`) onthoudt per verzoek de eenheden die een `ClientAccountId` kregen (Added of Modified) in `PendingBuyerLinks`; `BuyerLinkActionFilter` (globale MVC-filter) roept na de actie `KoppelEenheidAanKoperAsync` aan, zodat er geen transactie meer open staat. Dat koppelt en deelt de tienjarige polissen van de eenheid, de polis voor het hele project en de attesten voor die eenheid. Werkt enkel voor de DI-context binnen een MVC-actie (niet voor achtergrondtaken of de context uit `ServiceFactory`); `Aan kopers koppelen` blijft het vangnet. Een polis zonder eenheid met een document koppelt bij het bewaren alle verkochte woningen (`KoppelProjectPolisAanKopersAsync`). Hetzelfde doet `SavePolisAsync` voor een tienjarige polis met één eenheid en een document (`KoppelDocumentAanEenheidAsync`; een polis zonder eenheid koppelt niets). Het aandachtspunt "Tienjarige attesten bezorgen aan de kopers" telt gekoppelde tegenover mogelijke kopers, attesten en eenheidspolissen samen en heeft een POST-knop `InsuranceAttestKoppelKopers` voor wie later kwam.
- **Dashboard**: `VerzekeringService.GetDashboardWarningsAsync` levert de rode en gouden aandachtspunten van projecten in uitvoering (de eigen projecten, of alle voor een admin) als `WarningBO` met categorie "verzekering"; `HomeController` voegt ze toe aan `InsuranceWarnings`. Zonder de berekening van het definitieve budget, en elke fout wordt ingeslikt zodat het dashboard nooit stukgaat. De ABR-vervaldata die `InsuranceService.CheckInsurances` al meldt (sleutels `vervallen-abr`, `vervalt-abr`, `abr-verlengd`) komen er niet dubbel bij.
- **Opvragen**: CPM verstuurt niets. Het venster toont per aannemer een `mailto:`; **E-mail openen** legt eerst `LastRequestedAt` vast en opent dan het e-mailprogramma. Dezelfde keuze als "Herinnering sturen" bij contracten. Een uploadlink voor de aannemer bestaat niet.
- **Polisdocument en attest** komen via `DocsSvc.Upload` in Documenten, map `verzekeringen` (`Insurances.DocumentId`, `InsuranceAttest.DocumentId`). "Polis openen" gaat naar `DetailDocs?open=<id>`.
- **Herbruikt, geen nieuw component**: `GlV2/_KpiStrip` (4 kaarten), `.gl-v2-section-card`, `.gl-v2-badge`, `GlV2/_SelectList`, `GlV2/_DateField`, `GlV2Currency`, `GlV2Text`, `.gl-v2-segmented` (radio's, `is-outline is-fill` voor Gebouw en `is-fill is-compact` in de modals), het contextmenu `.gl-v2-menu`, `GlV2/_BevestigModal` (verwijderen), `.gl-v2-notice`, `.gl-v2-form-actionbar`.
- **Nieuw, pagina-eigen** (`gl-v2-projecten-insurances.css`, namespace `gln-vz-*`): aandachtspunt-rijen in de kleuren van de meldingskaders (`--gl-v2-notice-*`), de polissen- en attestentabel als CSS-grid, de tijdlijn "Dekking in de tijd" (balken met percentages van een jarenschaal, vandaag-lijn, markers voor VO en DO) en de typekaarten van het formulier. Het geheel-getal-met-eenheid veld in het formulier is een lokale functie, omdat `GlV2NumberUnit` enkel `decimal?` aankan.
- **Help**: `HelpContent/projecten/verzekeringen-overzicht.md`, `verzekering-toevoegen.md`, `attesten-aannemers-opvragen.md`; screen-id's `verzekeringen-overzicht`, `verzekeringen-attesten`, `verzekering-toevoegen`. Woordenlijst en bedrijfslogica staan in `HELP_SCHRIJFGIDS.md` onder "Verzekeringen". Afbeeldingen ontbreken (`/img/help/projecten/verzekeringen-overzicht/`, `verzekering-toevoegen/`, `attesten-aannemers-opvragen/`): de artikels verwijzen er al naar, maak ze met het Playwright-recept hierboven.
- **Bewust niet gebouwd**: een uploadlink voor aannemers, het versturen van mails door CPM (het opvragen van attesten opent het e-mailprogramma), herinneringen per mail, en een voorstel voor de verzekerde waarde per eenheid (het voorstel is de totale bouwkost van het definitieve budget).
- **Niet browser-getest, niet eens tegen de database gedraaid.** Migratie 110 vóór gebruik.

### Contacten gl-v2, vervolg 22/10/2026 (migratie 113)
- **Makelaars zijn bedrijven**: tabel `ProjectBroker` (project + bedrijf uit Leveranciers), beheerd op Project bewerken > Partners (zoekveld + chips, `gl-v2-projecten-brokers.js`, `EditProjectDetail.BrokerIds/BrokersPosted`). `CrmContact.BrokerCompanyId` bewaart de gekozen makelaar bij bron Makelaar (BrokerName blijft de weergavenaam), zodat er later commissies aan gekoppeld kunnen worden.
- **Toegewezen aan** = medewerker (`AssignedUserId`) of makelaar van het project (`AssignedCompanyId`). Sleutel `u12` / `c34` (`CrmContactService.ParseAssignee`), overal een doorzoekbare `GlV2/_GlV2Combo` met statische opties (formulier, detail) en in de selectiebalk en het filter Wie. "Wie" bij de volgende actie blijft enkel medewerkers.
- **Gemeente/postcode** via `GlV2/_GlV2Combo` met `Shared/GetPostcodesByCountry` (België vast, id 19) en `CrmContact.PostcodeId`; Postcode en Gemeente worden uit `PostalCode` ingevuld.
- **Omzetten naar klant**: `Klanten/AddClientAccount?id=&contactId=` vult naam (achternaam), voornaam (met partner: "Jeroen & Lien"), e-mail, telefoon, straat/nr/bus (regex `SplitContactStreet`), gemeente en, bij precies één eenheid van interesse, die eenheid. Een melding vraagt om te controleren. Partner wordt geen mede-eigenaar.
- **Rechten**: nieuw recht `Projects.ContactsExport` (Rollen), onder Contacten. Zonder dat recht ontbreken de exportknoppen en weigert `ContactExportV2`. Beheerders hebben het vanzelf; andere rollen moeten het nog krijgen.
- **Nieuwsbriefexport**: keuzevak in het exportvenster (`newsletter=true`): enkel `ConsentNewsletter`; de export wordt gelogd met "(nieuwsbrief)".
- **Exportvenster**: `.gl-v2-modal-form .modal-body` is een 2-koloms grid; het venster zet er een gewone stapel van (`#ct-export-modal`), formaten als kaartjes, kolommen als aanvinkrijen.
- **Detail**: bewerken en verwijderen als icoonknoppen zonder tekst in de topbar (desktop); website-link (Origin van de aanvraag) als link onder de titel in de tijdlijn; groter tijdlijn-icoon; meer witruimte rond het notitieveld; datumveld even breed als de andere velden (`.gl-v2-datepicker .gl-v2-field-box { flex: 1 }`).
- **Validatie telefoon/e-mail op het contactformulier** (volgens "Telefoon-/gsm-voorvoegsel + validatie"): `ContactFormV2` gebruikt `GlV2Telefoon`/`GlV2Email` (via `CrmContactFormVm.Phone/Email`), staat in een `<form novalidate>` met het Foutoverzicht (`_ErrorSummaryV2` + `GlV2ErrorSummary.init`); bij fouten blokkeert het indienen vóór er iets naar de server gaat. Server-kant: `[GlV2Phone]`/`[EmailAddress]` op `CrmContactService.ContactInput`, `ContactSaveV2` geeft de fout terug. Het telefoonveld bewaart het voorvoegsel mee ("+32 495123456").

## Facturen bewerken en verzenden gl-v2 (design-handoff punt 11f en 11g, 23/10/2026)
- **Pagina's**: `Invoices/Edit` (definitieve factuur, `Views/Invoices/Editor/EditV2.cshtml`, 11f) en `Invoices/Send` (`Views/Invoices/Send/SendV2.cshtml`, 11g). De controller kiest de V2-view met de gewone `UseGlV2Layout`-schakelaar (`EditView()`/`SendView()` in `InvoicesController`); het oude scherm blijft voor de oude layout. Een conceptfactuur gaat nog naar `EditDraft` en `Create` (niet herbouwd). Help-screens: `facturen-bewerken`, `facturen-verzenden`.
- **Edit (11f)**: kaart met stappen Omschrijvingen en Lijnen (`GlV2/_Steps`, Lijn-variant, twee instanties die de pagina-JS om en om toont, `EmitStepEvents`), melding "Deze factuur is definitief" (`gl-v2-notice-expanded is-info`) met knop **Creditnota maken**, vier vergrendelde velden (`.gl-v2-ie-locked`: klant, factuurdatum, vervaldatum, te betalen), omschrijving en detailomschrijving (zonder factuurvermeldingen, zie hieronder). Rechts een live A4-voorbeeld volgens documentlayout 35b waarin gewijzigde blokken geel gemarkeerd worden. POST en model ongewijzigd (`InvoiceEditVM`, enkel adresvelden erbij voor het voorbeeld).
- **Btw per lijn (stap 3, Lijnen)**: de gedeelde Basis-keuzelijst (`GlV2/_SelectList`-markup, `window.GlV2Select.init(body)` na elke hertekening van de lijnen), niet meer een native `<select>`. De zichtbare tekst blijft kort (`code · percentage`); de volledige naam (`code · omschrijving (percentage)`) staat als tooltip op elke optie en op het veld. Daarvoor kreeg `GlV2SelectItem` een optionele `Title` en leest `GlV2Select.setItems()` een `title` per item, dus elke keuzelijst kan dit gebruiken.
- **Eenheidsprijs per lijn**: valutaveld volgens `GlV2Currency` (`.gl-v2-field-box` > `.gl-v2-field-input.Currencymask` + `.gl-v2-field-suffix` "€"), AutoNumeric via `CurrencyMask.init()` op de nieuwe lijnvelden na elke hertekening. De pagina leest het kale getal uit AutoNumeric (`priceOf()`, ook op `autoNumeric:rawValueModified`) en zet de beginwaarde als `1234.50` (zoals `GlV2Currency`); de eigen blur-opmaak voor de prijs is weg. `parseNum` laat een echt getal ongemoeid (anders wordt 1.23 als duizendtal gelezen).
- **Creditnota maken**: `Invoices/Create?duplicateInvoiceId=&creditNote=true` neemt de lijnen over, positief ingegeven, met de schakelaar Creditnota aan.
- **Vermeldingen**: de btw-vermelding per tarief (`VatMentionsByRate`, uit Instellingen) is niet aanpasbaar en staat niet als invoer (beslissing Niels 23/10/2026). Wel aanpasbaar is de **bijkomende vermelding** (`ExtraInfo`, oud veld "Footer"); die staat op de pdf onder "BIJKOMENDE VERMELDING".
- **Voorbeeld = de echte factuurlayout** (Niels: zo dicht mogelijk): `Views/Invoices/Partials/_InvoiceSheetV2.cshtml` bouwt de gl-v2-layout ("layoutA", `InvoiceDocumentV2`) na in HTML uit exact dezelfde gegevens als de pdf (`IInvoicePdfService.BuildPreview` geeft `InvoiceVm` + `TemplateContext` met logo, EPC-QR en huiskleur). Maten zijn de pdf-maten in mm en pt, omgerekend met container-eenheden (`.gl-v2-ps-wrap { container-type: inline-size }`, `--mm: calc(100cqw / 210)`), dus de verhoudingen kloppen op elke breedte. Het toont de eerste pagina; een andere layout (B, HE) wordt ook als layoutA getoond. De JS werkt omschrijvingen, lijnteksten en bijkomende vermelding live bij en markeert gewijzigde blokken.
- **Send (11g)**: kanaalkeuze als drie keuzetegels (E-mail, Peppol via Octopus, Beide) via `InvoiceSendVM.Channel`. Peppol alleen slaat de mail over (en markeert de factuur als verzonden na een geslaagde Peppol-verzending); zonder `Channel` (oude scherm) gedraagt de controller zich als voorheen. Eén melding in plaats van drie. Ontvangers als tags (komma of Enter), bericht als opgemaakte tekst (contenteditable + `execCommand`, zodat de HTML van het sjabloon behouden blijft, met "Veld invoegen" en een linkbalk zonder browserdialoog), bijlagen als tegels met schakelaar, rechts Factuur- en Klantkaart en een succesmelding "Al verzonden", onderaan de verzendgeschiedenis met kanaal (e-mails, Peppol-document en Octopus-status) en de actiebalk met Download UBL, een live samenvatting, **Kopie naar mezelf** (`submitMode=copy` + `copyToSelf=1`: pdf alleen, naar het adres van de ingelogde gebruiker) en **Verzenden/Opnieuw verzenden**. Opnieuw via Octopus blijft zichtbaar als de factuur al is opgeladen.
- **Niet gebouwd**: het oogje per geschiedenisregel (er is geen detailweergave van een verzending), bestandsgroottes bij de bijlagen, een eigen peppol-controle-tijdstip (de tekst "vandaag hh:mm" is het laadtijdstip van de pagina).
- **Niet browser-getest.**
- **Update Send 23/10/2026 (Niels)**: **Peppol via Octopus** = de factuur doorsturen naar de eigen Octopus (`SendInvoiceToOctopusAsync`, `skipClassicEmail: true`, hervat vanaf de stap waar het mislukte), Octopus verstuurt enkel via Peppol. Beschikbaar enkel als Octopus gekoppeld is (`OctopusDossierNumber`) en de factuur nog niet naar Octopus is verstuurd of dat mislukt is (`InvoiceSendVM.CanSendViaOctopus`, `OctopusNote`). Beide = e-mail + doorsturen. De rechtstreekse Peppol-verzender blijft enkel voor het oude scherm. **Geschiedenis**: logboekrijen zonder @ (Octopus, verzendmethode) zijn kanaal Peppol; echte e-mails kanaal E-mail; de Octopus-leveringsstatus "EMAILED" staat niet meer apart. **Peppol-controle van de klant** (`PeppolCheck`: found, notfound, unknown) zoekt altijd in de openbare directory, los van de Peppol-instelling van het bedrijf; `PeppolDirectoryClient` probeert nu `0208:` + 10 cijfers zonder "BE" (de oude kandidaat met "BE" bestaat niet in Peppol).


## Projecten/DetailSales en SalesSettings — Verkoop gl-v2 (design-handoff punt 45a/45b, 23/10/2026)

Fase 1 van punt 45. Bestanden: `Views/Projecten/Sales/DetailSalesV2.cshtml`, `SalesSettingsV2.cshtml`, `css/gl-v2-projecten-verkoop.css` en `-verkoopinstellingen.css`, `js/gl-v2-projecten-verkoop.js` en `-verkoopinstellingen.js`, controller `ProjectenController.VerkoopV2.cs`, service `Services/Verkoop/VerkoopService.cs` (één plaats voor de cijfers). Het legacy scherm blijft voor `?classic=true`. Menu: item **Instellingen** onder Verkoop.

**Te koop (45a).** Vijf KPI-kaarten, melding "Prijzen komen uit het definitieve budget" met Open budget, tabbar Alle / Te koop / Optie / Verkocht, zoekveld, gewone tabel (geen DataTables) met totaalrij die de zichtbare rijen telt, selectiebalk met Status wijzigen, Website en Prijslijst (PDF). Status is afgeleid: verkocht = koper gekoppeld, optie = optievlag, anders te koop. Tienduizendsten-kolom enkel bij appartementen. T.o.v. budget = som van de eenheidsprijzen min Grondwaarde+Bouwwaarde van de gekoppelde verkooplijnen van het definitieve budget.

**Verkoopinstellingen (45b).** Drie sectiekaarten in een raster van 12 kolommen, live voorbeeld koper rechts (sticky), vaste actiebalk met wijzigingsteller. Opslaan via fetch naar `SalesSettingsSaveV2`, rechtstreeks via de context (niet via BO/translator). "Verkoop onder" + "Type registratie" zijn twee segmented controls op het bestaande `RegistrationType`: Btw-stelsel+Grond = 2 (gemengd), Btw-stelsel+Enkel btw = 0, Registratierechten = 1. Websitetekst: contenteditable met vet, cursief, lijst; opgeslagen als p/br/b/i/ul/li (ook server-side gezuiverd).

**Kosten koper en btw:** zoals de oude Ramingsprijs: 21 % btw op akte, hypotheek, basisakte, verkaveling, landmeter en eigen posten; aansluitkosten aan het btw-percentage van het project. Het ontwerp toont de kosten zonder btw; Niels wil de oude berekening. **Notariskosten** volgens het Tarief 2026 (art. 17 nr. 81 2° en art. 2 §2), in `NotarisTarief` (VerkoopService.cs, gespiegeld in gl-v2-projecten-verkoopinstellingen.js): schaal J (Jbis met schakelaar "enige eigen woning"), grondslag grond + helft bouw (bij registratierechten op alles grond + volle bouw, nooit lager dan de registratiegrondslag), vacaties 855 euro, 21 % btw. De oude, verkeerde schaal uit `CalculateNotaryFeesFromTotals` is niet overgenomen; de vroegere Vaste aktekost is vervallen (overlapt met de vacaties) maar blijft in de database staan. Indexatie om de twee jaar op 1 januari (volgende 2028).

**Nieuwe gegevens (migratie 115, vóór de app-start te draaien):** `Units.OptionUntil`, `OptionHolder`, `SaleVia`, `OnlineSince` en tabel `ProjectSalesExtraCost` (Kost toevoegen).

## Marktanalyse gl-v2 (design-handoff punt 46a-c, 23/10/2026)
`Marktanalyse/Gemeenteanalyse` en `Marktanalyse/VergelijkbarePanden` hebben een gl-v2-versie naast het oude scherm: `MarktanalyseController` kiest `GemeenteanalyseV2`/`VergelijkbarePandenV2` als `UseGlV2Layout` aanstaat, anders blijven `Gemeenteanalyse.cshtml`/`VergelijkbarePanden.cshtml` (met `marktanalyse-custom.css`) ongewijzigd. Model, services en acties zijn dezelfde. `Projectdetail` (46d) heeft `ProjectdetailV2.cshtml` + `gl-v2-marktanalyse-project.js` en staat bewust NIET in de tabbar of in het menu (rail, mobiel menu en oude zijbalk): het opent enkel vanuit een rij van de Gemeenteanalyse of de Vergelijkbare panden, met terugknop (`BackUrl`) naar de Gemeenteanalyse. Kop met projectwissel (vorige/volgende + keuzelijst), één strip van 7 cijfers (`.is-auto`), projectinformatie, en een kaart met Units/Bronnen en een statusfilter; bronrijen klappen uit. Niet gebouwd: een unit zonder type uit het gemiddelde houden (rekent de service; de rij krijgt wel "waarschijnlijk perceel, controleren") en Exporteren.

- **Bestanden.** `Views/Marktanalyse/_TabsV2.cshtml` (tabbar onder de topbar, globale module zonder binnenmenu), `GemeenteanalyseV2.cshtml` (46a), `VergelijkbarePandenV2.cshtml` (46b lege staat, 46c resultaat), `wwwroot/css/gl-v2-marktanalyse.css` (namespaces `gl-v2-ma-*` voor het gedeelde en de gemeente, `gl-v2-vp-*` voor vergelijkbare panden), `wwwroot/js/gl-v2-marktanalyse-gemeente.js` en `-vergelijkbaar.js`. De pagina's zetten `GlV2FullHeightBody`; de tabbar staat vast en `.gl-v2-ma-scroll` scrollt (zelfde opbouw als Instellingen/Prijsreferenties). De pagina-CSS laadt vóór de componenten, dus elke regel staat onder `.gl-v2-ma`.
- **Hergebruikt, geen eigen kopie.** Tabbar, `.gl-v2-section-card` (sectiekop met icoon, titel, scheidingslijn en omschrijving) voor de grafieken en de tabellijsten, `.gl-v2-segmented` in de radio-variant (type, aanbod, periode, status, slaapkamers; de browser zet `:checked`, het formulier blijft een gewone GET) en in de knoppen-variant (Projecten/Losse eenheden, Alle/Beschikbaar/Verkocht), `GlV2/_GlV2Combo` voor de gemeente van de Gemeenteanalyse (ids `m<gemeente>` en `s<deelgemeente>`, de pagina-JS zet daaruit `geoMunicipalityId`/`geoMunicipalSectionId`), `.gl-v2-field-box`/`-unit`, `.gl-v2-badge`, `.gl-v2-notice-compact`, het formuliermodaal-type (`gl-v2-modal-form`) voor "Profiel opslaan" en `GlV2Toast` i.p.v. PNotify.
- **Eigen onderdelen.** De twee kerncijfer-strips (`.gl-v2-ma-strip`, kop + 4 of 6 cellen; 46c gebruikt er één met `--ma-cols:6`), de staafgrafieken met waarden en goud voor de grootste klasse (server-side CSS-staven, 120px hoogste staaf; geen Chart.js nodig), de verkoopgraad-rijen (groen vanaf 50 %, anders lichtgroen i.p.v. blauw) en de marktconclusie-kaart (groene rand links). De maandgrafiek blijft Chart.js (tooltips, responsief) met de legenda in de sectiekop. Tabellen zijn echte `<table>`s met DataTables 2 (zelfde CDN-bundel als Facturen) in de tabelstijl van Facturen (kop 11px groen op wit, rijen 54px, hover-tint, paginering `.page-link` 30×28 met haarlijn erboven; enkel `.dt-layout-table` scrolt horizontaal, nooit de voet), een eigen zoekveld; de status- en zoekfilters op 46c werken client-side (kolomzoekopdracht op de statuskolom, `Verkocht` omvat ook "Vermoedelijk verkocht").
- **Keuzevelden op 46b.** De gemeenten-meerkeuze en het rond-adres-paneel (Leaflet, middelpunt en straal) behouden hun gedrag uit het oude scherm maar zijn herbouwd als 40px-veld met paneel (`gl-v2-vp-pick*`/`gl-v2-vp-panel`); het combo-component is enkelvoudig en past hier dus niet. Een gekozen gemeente, het sluiten van de kaart, type en status zoeken meteen (`form.requestSubmit()`), de rest via de knop. De "Snel starten"-presets en de opgeslagen profielen zijn één lijst "Opgeslagen profielen" (profielen eerst), zoals de verbeterlijst van 46b vraagt.
- **Bewust afwijkend of niet gebouwd.** (1) *Exporteren* op de Gemeenteanalyse ontbreekt: er bestaat geen export van die pagina (enkel `ExportVergelijkbarePanden`, die op 46c wel in de topbar staat). (2) De "+ nieuw"-labels en "bijgewerkt vandaag 06:00" uit 46a ontbreken: het model weet niet welke units nieuw zijn en bewaart geen crawltijdstip; de bronregel toont enkel de bronnen uit de projectrijen. (3) "Koppel aan een eenheid" (46b) en "Gebruik in budget" (46c) ontbreken: er is geen koppeling tussen een zoekprofiel en een eenheid of stap 8 van het budget. (4) Slaapkamers heeft naast Alle/2/3/4+ ook 1 (en Studio zodra een oud profiel 0 bevat), anders kan een kleine woning niet gezocht worden. (5) De kolommen Type en Doorlooptijd van de projectentabel vallen weg (type is al een filter, de mediaan staat in het kerncijfer Verkooptempo); op 46c verschijnt Doorlooptijd enkel als minstens één pand er een heeft. (6) Op telefoon scrollen de tabellen horizontaal; er zijn geen kaartjes zoals bij Facturen.
- **Niet browser-getest.** De build slaagt (Razor-compilatie), maar de pagina's zijn niet in een draaiende browser bekeken: loop de CSS na op Gemeenteanalyse (strips bij 1400px, grafieken bij 1200px) en op het rond-adres-paneel.
- **Help.** Nieuw onderwerp `marktanalyse` (`HelpContentService.FixedTopics`, icoon `ph-chart-line-up`) met drie artikels: `gemeenteanalyse-lezen` (screen-id `marktanalyse-gemeente`), `vergelijkbare-panden-zoeken` en `zoekprofiel-opslaan` (beide `marktanalyse-vergelijkbaar`). De screen-id's staan in de controller. Zonder schermafbeeldingen (de pagina's draaiden niet); de open vragen staan als `[VRAAG: …]` in de artikels en in `HELP_SCHRIJFGIDS.md`.

### Verkoop gl-v2, fase 2: Eenheid berekenen (design-handoff punt 45c, 23/10/2026)
`Views/Projecten/Sales/SalesCalculateV2.cshtml`, `css/gl-v2-projecten-verkoopberekenen.css`, `js/gl-v2-projecten-verkoopberekenen.js`, controller `ProjectenController.VerkoopBerekenV2.cs` (`SalesCalculateV2`). Enkel rekenen en bekijken (keuze Niels): alles rekent live in JS, niets wordt bewaard en er is geen "Prijs opslaan"; de eenheidskiezer is een rij chips (links, geen formulier). Grond en bouw: Code (uit `BudgetPrijsReferentie`, G-xx/B-xx) of Eigen, €/m² en bedrag rekenen in beide richtingen; bouw rekent op de gereduceerde oppervlakte uit het definitieve budget (anders woonoppervlakte); Afronden (richting + stap) enkel bij een bouwcode. Rechts: Prijs voor de koper (zelfde regels als `VerkoopService.Bereken`, gespiegeld in JS) en Tegenover het budget: kostprijs en minimum uit `VerkoopVoorstelService.BerekenAsync`, verkoopkosten makelaar volgens `VerkoopResultaat` (btw enkel op het grondaandeel; overige verkoopkosten niet per eenheid), netto marge op de kostprijs. Zonder verkooplijn voor de eenheid toont de kaart een uitleg. Berekenen staat als knop bovenaan Te koop en in de selectiebalk bij precies één eenheid. Afdrukken volgt in fase 3.

**Notaris, bijgewerkt na vergelijking met de rekenmodule van de notarissen (23/10):** Lot 3 (grond 121.000, bouw 446.000) gaf op de website ereloon 3.055,74 en btw op diensten 907,15; dat komt exact uit met schaal **Jbis op de volledige prijs** (grond + volledige bouw), niet met schaal J op grond + helft bouw zoals de tekst van het tarief doet vermoeden. Opbouw in `NotarisTarief`: ereloon + administratieve kosten 855 + uitgaven aan derden 309 + kosten overschrijving (= hypotheekkantoor uit de instellingen, zonder btw) + recht op geschriften 100 + registratierecht op bijlagen 100; 21 % btw op ereloon, administratieve kosten, uitgaven en één van de twee 100-bedragen (afgeleid uit de website, niet bevestigd welk; totaal klopt). Voorbeeld Lot 3: notaris 5.611,89. Met "Enige eigen woning" (Jbis) rekent CPM zoals de website; standaard staat de schakelaar aan (Jbis, besluit Niels 23/10).


## Nieuwe factuur gl-v2 (design-handoff punt 47a–d) en nummeren/boeken (punt 48), 23/10/2026
- **Pagina's**: `Invoices/Create` heeft een gl-v2-versie `Views/Invoices/Editor/CreateV2.cshtml` (CSS `gl-v2-invoices-create.css`, JS `gl-v2-invoices-create.js`, namespace `gl-v2-ic-*`). De actie kiest `CreateV2` met de gewone `UseGlV2Layout`-schakelaar; `?classic=true` houdt het oude `Create.cshtml` (de actie zet dan `UseGlV2Layout` op false, zoals Instellingen). Help-screen: `facturen-nieuw`. Het oude scherm en `Save` zijn ongewijzigd en blijven in gebruik voor de oude layout.
- **Opbouw**: kaart met stappen (`GlV2/_Steps`, vier instanties met sub-tekst: Partijen, Instellingen, Lijnen, Tekst), rechts een live A4-voorbeeld (`.gl-v2-ps-*` uit `gl-v2-invoices-edit.css`, door JS opgebouwd uit dezelfde klassen als `_InvoiceSheetV2`; proforma tot het nummeren), onderaan de actiebalk met **Opslaan als draft** (hoofdknop op stap 4), Vorige/Volgende. **Nummeren gebeurt nooit op deze pagina** (beslissing Niels 24/10/2026): een factuur wordt altijd eerst als concept bewaard en daarna genummerd via Invoices/Index. De knop "Opslaan en nummeren" uit het mockup (47d) is dus bewust weggelaten. Soort = segmented (Factuur/Creditnota) boven een verborgen `IsCreditNote`; "Al betaald" is de gl-v2-toggle. Klant zoeken (`PartyLookup`), recente klanten (`RecentPartiesV2`), kaart met adres, btw, e-mail en Peppol-status (`PartyDetails` + `PartyDeliveryV2`), project (`ProjectLookup`), bij een leverancier het contract (`SupplierContractLookup`). Opbouw = Vrije lijnen / Uit openstaande posten (`ComposeStageLinesJson`, schijven) / Uit offerte (`ComposeChangeOrderLinesJson`, wijzigingsopdrachten met percentage). Lijnen: slepen (HTML5 drag), Tab, Enter in de laatste prijs voegt een lijn toe, totaal per lijn en btw-overzicht.
- **Zelfde model, zelfde regels**: het formulier post (fetch, multipart) met dezelfde veldnamen als het oude scherm (`InvoiceComposeVM`, `Lines[i].…`, getallen met komma) naar de nieuwe actie `SaveDraftV2` (zelfde `BuildInvoiceDraftBoAsync` + `CreateWithLinesAsync` + `SavePdfAppendixAsync`, altijd `issueNow: false`). `IssueV2` wordt enkel vanuit Invoices/Index gebruikt.
- **Gedeelde methodes (enige wijziging aan bestaande code)**: de stappen van `Issue` zitten nu in `IssueInvoiceCoreAsync(id, issueDate)` (Editor.cs), de e-mail erna in `TrySendClassicEmailAfterIssueCoreAsync` (Send.cs) en het boeken in `BookInvoicesCoreAsync` (Core.cs). De oude acties `Issue`, `BookInvoices` en `TrySendClassicEmailAfterIssueAsync` roepen ze aan en zetten het resultaat om naar exact dezelfde meldingen in dezelfde volgorde als voorheen (waarschuwing voor de e-mail vóór de succesmelding). Niets aan de volgorde Octopus → `IssueDraftAsync` → e-mail, de `Generating`-vergrendeling of de foutafhandeling is veranderd. `Save`, `ResendOctopus` en de oude schermen zijn niet aangeraakt.
- **Nieuwe JSON-acties** in `InvoicesController.FlowV2.cs` (allemaal `PermissionWrite(Invoicing)` + antiforgery bij POST, rechten per facturatiebedrijf zoals de oude acties; `IssueV2` controleert het bedrijf van de factuur zelf): `SaveDraftV2`, `IssueV2` (datum = vandaag, of de gekozen factuurdatum bij "Opslaan en nummeren", zoals het oude "Start als factuur"), `ResendPeppolV2` (zelfde stap als `ResendOctopus`), `BookInvoicesV2`, plus de opzoekingen `ComposeStageLinesJson`, `ComposeChangeOrderLinesJson`, `RecentPartiesV2`, `PartyDeliveryV2`, `IssuerSheetV2` (logo, huiskleur, adres voor het voorbeeld), `ProjectNameV2`.
- **Voortgangsschermen (punt 48)**: `wwwroot/js/gl-v2-invoices-flow.js` (`GlV2InvoiceFlow.issue(...)` voor 48c–f en `.book(...)` voor 48a–b) bouwt op het gedeelde **voortgangsscherm** (zie "Voortgangsscherm op volle pagina" hieronder), hetzelfde als "Verslag voorbereiden" (punt 44) en de budget-pdf. Ze worden enkel gebruikt door `Invoices/IndexV2` (Nummeren in de rij en Boeken facturen; `gl-v2-invoices.js` valt terug op de oude navigatie als het script of de config ontbreekt). Het scherm toont tijdens het wachten wat er gebeurt en daarna wat er echt gebeurd is: nummer en gestructureerde mededeling, doorgestuurd naar Octopus, Peppol-status uit `OctopusDeliveryState` (afgeleverd / onderweg / mislukt / niet gemeld) en e-mail (verzonden / mislukt / niet nodig). Bij een mislukte Peppol-levering (48f) staat **Peppol opnieuw proberen**; bij een mislukte e-mail **Verzenden**; na succes gaat het scherm na 6 s naar de factuur.
- **Bewuste afwijkingen van het mockup**: (1) geen gesimuleerde voortgang: nummeren en boeken zijn één serveraanroep, dus tijdens het wachten is de eerste stap actief en de rest wacht. (2) Boeken in Octopus is alles of niets (`BookInvoiceAsync` per reeks): er is geen "11 van 12 geboekt"; een mislukking toont de reden van Octopus en niets is als geboekt gemarkeerd. (3) "Concept · automatisch bewaard" bestaat niet: het concept wordt pas bewaard met Opslaan als draft. (4) Geen kolom Eenheid (st/km) bij de lijnen en geen keuze "Taal van de factuur": het model heeft die velden niet. (5) De voettekst wordt niet vooraf ingevuld uit het sjabloon; het veld heet zoals bij Factuur bewerken **Bijkomende vermelding**. (6) De verzendkanalen in stap 2 zijn informatief (ze volgen de klantgegevens), geen keuze: het nummeren stuurt altijd naar Octopus en mailt als er een adres is. (7) **Nieuwe klant** opent een gl-v2-formuliermodaal (punt 47e–g, `gl-v2-invoices-newparty.js`, `.gl-v2-ic-newparty-modal`) die naar de **bestaande** `Klanten/QuickCreate` post (zelfde velden als de oude modal). Onderneming: ondernemingsnummer eerst, **Controleren** gebruikt de bestaande `Klanten/ValidateVat` (vult naam en adres in, postcode via `Klanten/FindPostalMatch`) en daarna `PeppolCheckV2`; particulier: aanspreking, voornaam, naam, e-mail; "niet gevonden" (47g) laat zelf invullen toe. Niet gebouwd: de telefoon (QuickCreate bewaart er geen), "Zoek op naam in KBO" (er is geen naamzoeker) en het markeren als "te controleren" in Contacten (geen veld). "Beide" maakt twee records (klant en leverancier) met dezelfde gegevens. "Particulier met woning ouder dan 10 jaar" zet 6 % als standaard btw-tarief van déze factuur (er wordt niets bij de klant bewaard). Een zoekterm zonder resultaat biedt "Nieuwe klant aanmaken: …". (8) **Kopieën, creditnota's en conceptfacturen** staan nu in dezelfde pagina: een factuur uit schijven (Dupliceren, Creditnota maken) toont de schijven van die factuur voorgeselecteerd, ook als ze al gefactureerd zijn (de lijnen gaan mee in `Lines[i]` met `PaymentStageId`, zoals `BuildInvoiceDraftBoAsync` ze verwacht); bij wijzigingsopdrachten worden de regels aangevinkt die nog beschikbaar zijn, de andere krijgen een melding (zoals de server ze toch zou weigeren). **Nutsaansluitingen** als opbouw bestaat niet meer (de actie `ComposeUtilityLines` werd op 22/10/2025 verwijderd, commit 32da2672, waardoor het oude scherm er al sindsdien niets meer kon laden); een factuur uit nutsaansluitingen wordt als vrije lijnen overgenomen. (9) **Een concept bewerken** (`Invoices/Edit` bij een conceptfactuur) gebruikt dezelfde pagina `CreateV2` (model `InvoiceDraftEditVM`, actie `UpdateDraftV2` met dezelfde controles en stappen als `UpdateDraft`, knop **Opslaan**, bestaande pdf-bijlage met Verwijderen, terug naar de lijst of de factuur). Een concept uit schijven is vergrendeld zoals in het oude EditDraft (klant, project, opbouw, btw en schijven; het bedrijf is bij elk concept vast, anders dan in het oude scherm waar het bij een gewoon concept nog kon wijzigen). `?classic=true` houdt het oude EditDraft/Create. Help-screen: `facturen-concept-bewerken`.
- **Help**: `HelpContent/facturatie-wijzigingen/factuur-aanmaken.md` (screen `facturen-nieuw`), `factuur-nummeren-en-verzenden.md` en `facturen-doorboeken.md` (screen `invoices-index`, dat de Index al zette). Nog zonder schermafbeeldingen.
- **Niet browser-getest.** De build geeft geen CS/RZ-fouten voor deze bestanden (de Verkoop-fouten komen van een andere werkstroom). Test: nieuwe factuur met vrije lijnen, met openstaande posten, met offerte, creditnota, bijlage, Opslaan als draft; concept nummeren vanuit de lijst; Opslaan en nummeren; Peppol mislukt; boeken van meerdere facturen; en daarna het klassieke pad (`Create?classic=true`, `Issue`, `BookInvoices` zonder gl-v2).


## Pagina's todo V2 (stand 23/10/2026)

Overzicht van de CPMCore-pagina's die nog geen gl-v2-versie hebben (een `…V2.cshtml` of een verwerking in de bestaande view) of waar nog een beslissing over openstaat. Bepaald door per view te kijken of er een V2-broertje bestaat, of de controller op `UseGlV2Layout` schakelt, en waar de view nog naar gelinkt wordt. Opruimdossier met de al weggehaalde views en de volledige analyse: `docs/voortgang/V2_OPRUIMEN.md`.

### 1. V2 nog te bouwen (in gebruik, geen V2)
| Pagina | Toelichting |
|---|---|
| `Invoices/Editor/EditDraft` | Concept-facturen renderen altijd `EditDraft`, ook met gl-v2 aan (`EditView` kiest enkel voor niet-concept `EditV2`). |
| `Projecten/Issues/CreateQuick` + `CreateQuickSuccess` | Snel een punt aanmaken (dashboard-snelactie, `/Projects/{id}/Issues/CreateQuick`). |
| `Werfportaal/ContractorInvite/Aanmaken` + `Overzicht` | Interne beheerpagina's op de hoofdlayout, gelinkt vanuit `DetailContract`. |

### 2. Beslissen vóór er iets gebouwd of verwijderd wordt
| Pagina | Vraag |
|---|---|
| `Projecten/ChangeOrders/DetailsChangeOrder`, `AddChangeOrder`, `EditChangeOrder` (+ `Klanten/Partials/ChangeOrders`) | Nog gelinkt vanuit V2-schermen (`Klanten/DetailV2`, `_SnelactiesCard`, dashboard, ondertekenflow-terug-urls, `SigningAdmin`). V2-flow bestaat (`ChangeOrdersV2`, `ChangeOrderDetailV2`, `QuoteIntakeV2`): die links ernaar laten wijzen, dan kunnen de oude weg. |
| `Projecten/Media/DetailNews` (+ `Partials/News`) | Alleen de oude `DetailMenu` linkt ernaar, het V2-projectmenu niet. Is nieuws nog nodig? Zo ja V2 bouwen. |
| `Projecten/Invoicing/PaymentGroupLink` | Niets linkt ernaar, geen V2-equivalent. Dode functionaliteit of gemist V2-scherm? |
| `Projecten/Budget/BudgetVergelijken` | `BudgetVergelijkV2` bestaat, maar `BudgetResultaatV2` linkt nog naar de actie `BudgetVergelijken`: schakelt die naar V2 door? |
| `Projecten/Coordinatie/CoordinatieInstellingen` | V2-instellingen zitten al in `_CoordinatieV2Settings`; enkel de oude `DetailCoordinatie` linkt nog. Waarschijnlijk weg. |

### 3. Weg zodra de klassieke layout (`?classic=true`) stopt
Fallbacks met een V2-doorverwijzing, niet nu verwijderen:
- Contacten: `Projecten/Clients/AddContact`, `ContactDetails`, `EditContact` (V2: `ContactFormV2`, `ContactV2`).
- Eenheden: `Projecten/Units/AddUnit`, `EditUnit` (V2: `UnitFormV2`).
- Betaalstadia: `Projecten/Invoicing/PaymentStagesAddUpdate` (V2: `PaymentGroupEditV2`, `PaymentStagesV2`).
- Budget: `Projecten/Budget/BudgetMasterAanmaken` (GET-view; de POST-actie blijft, `BudgetIndexV2` gebruikt een modal).
- `Klanten/Core/Form` (V2: `DetailsV2`).
- Oude tab-partials `Projecten/Partials/*`: `Clients`, `Contracts`, `Docs`, `Insurances`, `News`, `Sales`, `Units`, `ProjectActionButtons`.
- PDF-sjablonen die zolang nodig blijven als de oude PDF bestaat: `ChangeOrders/ChangeOrderPDF`, `ChangeOrderFooter`, `Contracts/PrintRecalculation`.

### 4. Bewust buiten het gl-v2-werk (houden)
- `Werfportaal/ContractorPortal/Dashboard`, `Werven`, `WerfDetail`: externe aannemerspagina's met eigen `_Layout`. V2 hiervoor is een apart besluit.
- `Werfportaal/ContractorInvite/ResendInviteResult`: `Layout = null`, kleine statuspagina.
- `Ondertekenen/Signing/Index`, `Expired`, `Invalid`: publieke ondertekenpagina's voor klanten.

### 5. Algemeen en gebruiker (nog geen V2)
- `Account/Login`, `Account/AccessDenied` (`Account/MijnHandtekening` is sinds 26/10 het tabblad Handtekening van `Account/MijnProfiel` op gl-v2, zie hieronder)
- `Deadlines/Index` en `MijnTaken/Index` staan sinds 26/10 op gl-v2, zie hieronder
- `Search/Index`
- `DocumentenCentrum/Index`, `DocumentenCentrum/Detail`
- `Home/Index`: de dashboards CeoCfo, Ontwikkelaar en Verkoper staan nog op de oude shell/CSS. Projectleider is gl-v2 (zie hierboven), Boekhouding sinds 05/11/2026 (zie onderaan).

### 6. Instellingen (nog geen V2)
Reeds op gl-v2: `Algemeen/IndexV2`, `Budget/BudgetPrijsReferentiesV2`, `BudgetReferentieImportControleV2`, `BudgetReferentieProjectenV2`, `Facturatie/IssuerCompaniesV2`, `IssuerCompaniesEditV2` en de `_Ice…V2`-partials. Nog te doen:
- **Algemeen**: niets meer (`Activities` en `VacationDays` staan sinds 24/10 op gl-v2)
- **Rollen en gebruikers**: `UserAdmin/Index`, `Rechten` en `Rollen` staan sinds 24/10 op gl-v2. Nog classic: `UserAdmin/Create`, `UserAdmin/Edit` en `AppRoles/Index`, `AppRoles/Create` (vervangen door de nieuwe schermen, kandidaten voor `_te-verwijderen`)
- **Inhoud**: niets meer (`BlogBeheer`, `VacatureBeheer`, `EmailTemplateBeheer` en `HomeHeroProject` staan sinds 25/10 op gl-v2)
- **Meldingen en data**: niets meer (`IssueNotificationAdmin`, `Marktdata/MarketDataStatus` en `TrajectSjabloonAdmin` staan sinds 25/10 op gl-v2)
- **Budget**: `KostprijsUpdatePreview` (`Bouwindexen` sinds 24/10, `BudgetFormules` en `KostprijsMaterialen` sinds 25/10 op gl-v2)
- **Facturatie**: `BankAccountCreate`, `BankAccountEdit`, `IssuerCompaniesCreate`, `OctopusRelationSuggestions`, `Sequences`, `SeriesCreate`, `SeriesEdit`

> Ongebruikt/dood is bepaald op verwijzingen in `Controllers`, `Views` en `.js`; hardcoded URL's of verwijzingen van buiten de repo kunnen gemist zijn. Niet browser-getest.

## Gedeelde onderdelen die de facturenpagina's gebruiken (24/10/2026)
Regel van Niels: bestaande componenten hergebruiken, geen eigen variant bouwen. CreateV2 gebruikt: `GlV2/_Steps`, `GlV2/_DateField`, `GlV2/_SelectList`, `GlV2/_GlV2Combo` (klant, project, contract, postcode), `GlV2/_Segmented` (soort, opbouw, en in de nieuwe-klantmodal), de editor-template `GlV2ToggleSwitch` ("Al betaald"), `GlV2/_ErrorSummaryV2` + `GlV2ErrorSummary` (Foutoverzicht, punt 24: onze controles komen als `validators` mee en een klik springt naar de stap met het veld) en de twee nieuwe componenten hieronder. Bewust zelf gebouwd omdat er niets bestond: de lijnentabel met slepen, de klantkaart, de totalenkaart en het live voorbeeld (`gl-v2-ic-*`). De toggles in de nieuwe-klantmodal staan met de bestaande handgeschreven markup (ze zijn niet aan een modeleigenschap gebonden, zoals in `IssuerCompaniesEditV2`).

### Dropzone (bestand slepen of kiezen) — project-wijd component
`Views/Shared/GlV2/_Dropzone.cshtml` (+ `Models/GlV2/GlV2DropzoneVm`), `wwwroot/js/gl-v2-dropzone.js` (`window.GlV2Dropzone`, geladen in `_LayoutV2`, bedraadt elke `[data-gl-v2-dropzone]` vanzelf en meteen bij het laden), `wwwroot/css/gl-v2/dropzone.css`. Het echte `<input type="file">` ligt over de zone (kiezen zonder code, bestand gaat gewoon mee met het formulier); slepen vangt de zone zelf op, controleert elk bestand (`Accept`: extensies, mime-types of groepen als `image/*`; `MaxMb` per bestand), zet de geldige in het veld en stuurt daarna een gewoon `change`-event, zodat pagina-code die op `input.change` luistert blijft werken. Bij kiezen via het venster blijft het eigen change-event ongemoeid. Het component is gl-v2: de CSS hangt aan `.gl-v2`; de publieke layout laadt hem per pagina (`Verifieer`).
**VM**: `Name` (leeg = geen name), `Id` (zone = `<Id>_zone`), `Accept`, `MaxMb`, `Multiple`, `Required`, `Layout` (`box` | `bar` één regel | `compact` laag vak), `Mode` (`row` bestandsrij met Verwijderen | `inline` naam en grootte op de plaats van de tekst, met `ChangeText` | `select` de zone blijft staan en de pagina toont zelf wat gekozen is | `list` meerdere bestanden onder de zone, een kruisje per bestand en met `ItemNameField` een naamveld per bestand dat in dezelfde volgorde meegaat; nieuwe bestanden komen erbij), `Icon`, `Title`/`LinkText`/`Sub` (Sub mag \n voor een regelbreuk), `TitleTouch`/`SubTouch` (andere tekst onder 1024px), `CurrentName`/`CurrentSub`, `StatusSlot`, `AsideText`/`AsideHref`, `Preview` (miniatuur van een afbeelding in row en list), `AcceptPaste` (Ctrl+V: bestand of schermafdruk uit het klembord, zolang de zone zichtbaar is), `Camera`/`CameraText` (knop "Foto nemen", enkel op toestellen zonder muis), `Label` + `RequiredMessage` (de zone staat in een `.gl-v2-field` met `data-gl-v2-required`, zodat het Foutoverzicht van punt 24 er zonder code mee werkt), `Hidden`, `Data`, `CssClass`, `Content` (eigen inhoud, bv. een rij of een canvas; de zone krijgt dan geen eigen rand of achtergrond), `DropOnly` (geen klikvlak; de pagina opent de keuze zelf), `AriaLabel`.
**Toegankelijkheid**: het bestandsveld heeft `aria-describedby` naar een foutregel met `role="alert"` (en `aria-invalid`), elke Verwijderen-knop noemt het bestand (`aria-label`), de zone krijgt `aria-busy` tijdens het uploaden en de focus van het bestandsveld toont een duidelijke ring op de zone.
**Events** (bubbelen vanaf de zone): `gl-v2:dropzone-change { root, file, files }`, `gl-v2:dropzone-remove-current`, `gl-v2:dropzone-progress { loaded, total, percent }`, `gl-v2:dropzone-uploaded { response }`, `gl-v2:dropzone-upload-error { error }`. **API**: `GlV2Dropzone.init/clear/reset/getFile/getFiles/setFiles/setStatus` en `upload(root, { url, method, fields, fileField, formData, headers })` → Promise `{ status, ok, text, url }` met een voortgangsbalk in de zone (XMLHttpRequest; zonder `formData` bouwt het component de FormData zelf, inclusief de namen van een lijst en het antiforgery-token) en `cancel(root)`. Gebruik `upload` enkel bij een actie die JSON teruggeeft: een actie die met een redirect en een flashmelding antwoordt zou haar melding kwijtraken, want de redirect wordt dan door het XHR-verzoek zelf afgehaald. `Projecten/UploadImage` doet daarom beide: zie `UploadImageResult` in `ProjectenController.Media.cs` (met de header `X-Requested-With: XMLHttpRequest` krijg je JSON `{ ok, message }`, zonder die header precies de oude flashmelding plus redirect). `setError(root, tekst)` toont een fout onder de zone.
**Omgezet naar dit component (24/10/2026)**, telkens met de tekst, het bestandstype en de grootte van die pagina: pdf-bijlage van `Invoices/CreateV2` (row), logo van het facturatiebedrijf in `IssuerCompaniesEditV2` (compact + inline, voorbeeld via het event), factuur van een leverancier in `Add/EditIncommingInvoiceV2` (bar + select + statusregel voor het inlezen), polis in `AddInsuranceV2` (bar + select, "huidig document openen" als aside), uploaden in de documentenmodal `_DocModalsV2` (box + inline; **upload met voortgangsbalk** via `GlV2Dropzone.upload` naar dezelfde JSON-actie; "Wat is dit?" is nu `GlV2/_Segmented`, de modal is 760px breed), verkoopplan (select) en uitvoeringsplannen (**list** met een naamveld per plan, `executionPlanNames`; de eigen wachtrij van de pagina is weg) in `UnitFormV2`, foto's en video's in `DetailPhotosV2` (de tegel per sectie, de rij van een lege sectie met `Content`, en de uploadmodal met **voorbeeld en camera**; type `image/*,video/mp4,video/webm`, maximaal 60 MB (de grens van het platform: IIS `maxAllowedContentLength` 62914560 in web.config; een foto mag 50 MB); het uploaden gaat nu met een **voortgangsbalk** via `GlV2Dropzone.upload` naar `UploadImage`, dat bij een AJAX-aanroep JSON teruggeeft. 60 MB is de limiet voor alle uploads: een `RequestSizeLimit` hoger dan 60 MB (o.a. 120 MB bij `ProjectIssuesController.Spraak`, 200 MB bij `DocsV2` en `DossierDocs`) werkt daarom niet, want IIS weigert eerst.), standaardfoto in de projectvorm (inline + camera), Excel in `BudgetReferentieProjectenV2` (bar + inline, verplicht), het canvas van `ChangeOrders/QuoteIntakeV2` (DropOnly + Content + **AcceptPaste**: slepen op het canvas en plakken laden de offerte, de knoppen Bestand en Foto nemen blijven zoals ze waren) en de controlezone van `Ondertekenen/Verifieer` (publieke layout, Content met het eigen svg-pictogram, geen upload: het bestand blijft in de browser).
**Nog niet omgezet**: het documentencentrum van de oude layout (`dc-dropzone`, `Views/DocumentenCentrum/_UploadModal`): dat is geen gl-v2-pagina, het component heeft de gl-v2-tokens nodig. De pagina's die nog `~/lib/dropzone` laden (de oude `AddContract`, `EditContract`, `AddUnit`, `AddChangeOrder`, `EditChangeOrder`, `AddIncommingInvoice`, `EditIncommingInvoice`, `AddClientAccount`, `EditProject`, `SalesSettings`) gebruiken de bibliotheek nergens zelf (geen `new Dropzone`, geen `.dropzone`-formulier); `AddContractV2` en `EditContractV2` laden hem niet meer.

### Voortgangsscherm op volle pagina — project-wijd component
`wwwroot/js/gl-v2-progress-screen.js` (`window.GlV2ProgressScreen.render(host, o)`, `.updateSteps`, `.stop`, `.stepsHtml`; geladen in `_LayoutV2`) en `wwwroot/css/gl-v2/progress-screen.css` (klassen `.gl-v2-vsprep__*`, verplaatst uit `gl-v2-projecten-verslagen.css`, ongewijzigd behalve een raster voor de stappen zodat er een detailregel onder kan). Eén opmaak voor: `Projecten/Verslagen/EditV2` (punt 44, `art: "report"`), `Budget/BudgetPdfOpmakenV2` (punt 44d–f) en `Invoices/IndexV2` (punt 48, `art: "invoice" | "send" | "sync"`). Elke pagina houdt haar eigen host-element, voortgangslogica en knoppen; de component bouwt de inhoud: `art`, `kicker` (`warn` = goud), `title`, `sub` (gewone tekst, wordt geëscaped), `steps [{ t, m, d, s: done|act|todo|err|skip, strike, muted }]`, `busy` (lopende balk en rollende tekst `foot`), `note`, `actions` (HTML of `[{ label, id, href, primary }]`, knoppen met `data-pscr`). `body.gl-v2-vsprep-all` verbergt de rest van de pagina (facturen); de verslagpagina verbergt enkel haar eigen formulier. Let op: verslag en budget-pdf zijn hiervoor omgebouwd (alleen het bouwen van de inhoud, de logica is dezelfde); test "Afronden" en "Voorbeeld" op het verslag en de budget-pdf opnieuw.


## Instellingen/Bouwindexen gl-v2 (design-handoff punt 48a–d), 24/10/2026
- **Pagina**: `Views/Instellingen/Budget/BouwindexenV2.cshtml` (CSS `gl-v2-instellingen-bouwindexen.css`, JS `gl-v2-instellingen-bouwindexen.js`, namespace `gl-v2-bwi-*`). `InstellingenController.Bouwindexen()` kiest `BouwindexenV2` met de gewone `UseGlV2Layout`-schakelaar (`?classic=true` houdt `Bouwindexen.cshtml`); `BackUrl` = Instellingen. Help-screen: `instellingen-bouwindexen` (topic `instellingen`, vijf artikels in `HelpContent/instellingen/`).
- **Opbouw**: `.gl-v2-tabbar` S-index (lonen) / I2021 (materialen) / ABEX met aantal; per tab een intro, een kerncijferkaart (`.gl-v2-bwi-kpis`, 4 cellen bij S en I2021, 3 bij ABEX: geldende waarde in primair-groen, Δ, bron) en een sectiekaart met de waarden. S-index = jaargroepen (twee recentste open, rest samengevouwen) met kolommen maand · categorie · waarde · Δ vorige · geldig vanaf · status; I2021 = raster jaar × maand (cel = knop, omlijnd = geldend, oker = vóór de basisperiode november 2020, stipje op de basismaand, Gem. met * bij een onvolledig jaar) met `.gl-v2-segmented` naar Index I+ (historisch) en Exporteren (csv, puntkomma, BOM); ABEX = lijst met een inline invoerrij (`Nieuw jaar toevoegen`, Enter = opslaan, Esc = annuleren, live Δ) en een `gl-v2-notice-expanded is-warning` als het lopende jaar ontbreekt.
- **Per rij**: `⋯`-menu (`.js-gl-v2-menu-trigger`/`.gl-v2-menu`): Bewerken, Geldend maken, Verwijderen (`GlV2Bevestig`, TYPE 1 danger). Toevoegen/bewerken van S-index en I2021 in één TYPE 2-formuliermodal (`#bwi-modal`; jaar en maand liggen vast bij een bestaande waarde of een aangeklikte lege cel). Chips `.gl-v2-badge` Geldend (`is-positive`) / Historisch (`is-neutral`). Een Δ van ≥ 5 % staat in oker. Schrijfknoppen alleen met `PermissionService.HasWrite(SettingsBouwIndexen)`.
- **Geldend**: de rij met `IsActief`, anders de meest recente — dezelfde regel als `BouwIndexService.GetActieveIndexAsync`, dus wat de pagina toont is wat een nieuw budget overneemt. Sync zet `IsActief=false`; "Geldend maken" gebruikt `SetActiefAsync`.
- **Nieuwe acties** (`InstellingenController.BouwindexenV2.cs`, allemaal `PermissionWrite(SettingsBouwIndexen)` + antiforgery): `BouwindexOpslaanV2` (één waarde per type+jaar+maand, ABEX per jaar; bestaande waarde behoudt bron/jaar/maand/geldend, nieuwe krijgt bron "Manueel"; ABEX van het meest recente jaar wordt automatisch geldend), `BouwindexVerwijderV2`, `BouwindexGeldendV2`. Synchroniseren hergebruikt `SyncSIndex`/`SyncI2021`. Na elke actie herlaadt de pagina met een toast (sessionStorage), zodat Δ's en kerncijfers uit de database komen.
- **Bewust anders dan het mockup**: (1) geen "uitsluiten van berekeningen": het model heeft geen uitgesloten-vlag (zou een migratie vergen); verwijderen staat wel in het menu. (2) Geen "laatste synchronisatie": die wordt nergens bewaard; de vierde kerncel van de S-index toont de nieuwste waarde en of die al geldt. (3) Geen waarschuwing "een waarde in een vastgelegd budget kan niet verwijderd worden" en geen wijzigingslog (wie/wanneer/oud → nieuw): beide bestaan nog niet in de backend. (4) De ABEX-melding noemt geen aantal lopende budgetten en geen publicatie: niets in de app weet daarvan. (5) De synchronisatie overschrijft bestaande maanden (gedrag van `SIndexScraperService`/`I2021SyncService`, niet aangepast), terwijl het mockup "overschrijft nooit manueel aangepaste waarden" vraagt. (6) "Index I (historisch)" is de bestaande reeks type `I+`. (7) De budgetcode gebruikt enkel de S-index en de I2021; waar de ABEX gebruikt wordt, is niet vastgelegd, dus het ABEX-helpartikel zegt er niets over.
- **Niet browser-getest** (de app draaide tijdens het bouwen; build naar een aparte uitvoermap is geslaagd). Test: elke tab, jaar open/dicht, een waarde toevoegen/bewerken/verwijderen, geldend maken, I2021-cel (leeg en gevuld), Index I+-schakelaar, exporteren, ABEX nieuw jaar + bewerken + Esc, synchroniseren, tablet (< 1024 px) en telefoon (< 768 px), en de pagina zonder schrijfrecht.


## Factuurtemplates opgeruimd (24/10/2026)
- De pagina Instellingen › Factuurtemplates (`InvoiceTemplates`, `…Create`, `…Edit`) is weg: niemand gebruikt de JSON-layout `layoutB`, en `layoutA` is de gl-v2-factuur die de JSON niet leest. Views, controller-acties en de gewijzigde plekken staan met herstelinstructies in `docs/voortgang/V2_OPRUIMEN.md` (sectie 4).
- **Bedrijf bewerken › Lay-out & e-mail** toont nog de huiskleur (`BrandPrimaryColor`, de accentkleur van de gl-v2-factuur), de e-mail bij een factuur en het live PDF-voorbeeld. Sjabloonkeuze, secundaire kleur, lettertype, juridische footer, sjabloon-JSON en "Reset naar standaard" zijn uit het scherm; de bijhorende kolommen blijven bestaan en reizen als verborgen velden mee.
- `InvoicePdfService.LoadLayout` leest de bedrijfs-JSON enkel nog voor `layoutB`. Open opruimwerk (later): de JSON-pijplijn en de kolommen verwijderen, zie het README.


## Jaarkalender (GlV2YearCal) — projectbreed component, 24/10/2026
Uit de weerverlet-kalender (design-handoff 10a) gehaald zodat meerdere pagina's ze kunnen hergebruiken. Bestanden: `wwwroot/css/gl-v2/yearcal.css` en `wwwroot/js/gl-v2-yearcal.js`, beide globaal geladen door `_LayoutV2` (zoals dropzone/combo). Klassen `.gl-v2-yc-*`.
- **Gebruik**: `GlV2YearCal.create(el, { year, categories, locks, summary, armed, readonly, getCats(iso), getLock(iso), onToggle(iso, key), onRange(isos, key), onRender(info) })`. Het component tekent 12 maandkaarten (1 kolom op gsm, 3 vanaf 768px, 6 vanaf 1200px), telt per categorie (weekends en vastliggende dagen tellen nooit mee), vangt klik en sleep op en kent geen server: de pagina bewaart de dagen en vertelt via `getCats`/`getLock` wat er op een dag staat. Daarna `cal.render()`. API: `render`, `getYear`, `setYear`, `prev`, `next`, `getArmed`, `setArmed`, `setReadonly`, `setMessage`.
- **Categorieën** hebben `label`, `bg`, `fg` (mogen `var(--gl-v2-…)` zijn). Een dag met twee categorieën krijgt een diagonaal gesplitste cel. Een categorie op een weekenddag (bv. een feestdag op zaterdag) toont een stip in de kleur van de categorie; de cel blijft weekend en niet klikbaar. `locks` zijn dagen die vastliggen (bv. verlof op de weerverlet-kalender): ingekleurd, nooit klikbaar.
- **Interactie** (zoals 10a): één klik toggelt (de pagina beslist zetten of wissen), slepen met muis of pen zet een reeks en wist nooit, aanraking scrollt gewoon. De hoverring en de sleepvoorvertoning gebruiken de kleur van de gewapende modus (`--yc-armed`). Toetsenbordbediening van de dagcellen bestaat niet (365 tabstops); dat was ook zo bij de oude weerverlet-kalender.
- **Hulpstukken**: `GlV2YearCal.renderLegend(el, items, hint)` tekent de legende (`kind`: `weekend`, `weekend-dot`, `hover`); `.gl-v2-yc-yearbar` (+ `-text`, `-stat`, `-divider`, `-yearnav`, `-yearvalue`) is de jaarbalk met totalen en ‹ jaar ›, `.gl-v2-yc-message` de laad- of foutmelding in het raster.
- **Toegepast op**: Projecten/Weather (`WeatherV2`, regen en wind, verlof als lock; zelfde endpoints en gedrag, enkel het tekenen en de klik/sleep zitten nu in het component) en Instellingen/Verlofdagen (bouwverlof en feestdag).

## Instellingen/Verlofdagen gl-v2 (design-handoff punt 50), 24/10/2026
- **Pagina**: `Views/Instellingen/Algemeen/VacationDaysV2.cshtml` (CSS `gl-v2-instellingen-verlofdagen.css`, JS `gl-v2-instellingen-verlofdagen.js`), via de `UseGlV2Layout`-ternary in `Vacationdays()`. Help-screen `instellingen-verlofdagen`.
- **Opbouw**: toolbar met "Wat zet je bij een klik" (`.gl-v2-segmented`: Bouwverlof groen paar, Feestdag goud paar, elk met teller), jaarbalk (bouwverlof, feestdagen, werkbare dagen, ‹ jaar ›), een waarschuwingskader als het getoonde jaar niets bevat (met "Feestdagen invullen"), de kalender en de legende (bouwverlof, feestdag, weekend, feestdag in het weekend). Topbar-actie **Wettelijke feestdagen invullen**. "Klik zet · nog eens klikken wist · andere modus overschrijft · slepen zet een reeks".
- **Acties** (`InstellingenController.VacationDaysV2.cs`, schrijfrecht `Settings.Holidays`, antiforgery): `VerlofdagenV2Dagen` (lijst), `VerlofdagenZetV2` (dagen + soort; weekends overgeslagen; omzetten van soort), `VerlofdagWisV2`, `FeestdagenInvullenV2` (de 10 Belgische feestdagen van het jaar: Nieuwjaar, Paasmaandag, 1 mei, Hemelvaart, Pinkstermaandag, 21 juli, 15 augustus, Allerheiligen, Wapenstilstand, Kerstmis; Pasen via Meeus/Jones/Butcher). Elke actie geeft de volledige lijst terug.
- **Schema**: migratie `116_VacationDaysKind.sql` voegt `VacationDays.Kind` (0 = bouwverlof, 1 = feestdag) toe; bestaande rijen en projectverlof zijn bouwverlof. Ook aangepast: `VacationDayBO` (VB), `VacationDayTranslator`, en `ProjectService.InsertUpdateVacationDay` controleert de uniciteit nu per bereik (een algemene dag botst niet meer met een projectdag).
- **Bewust anders dan het mockup**: de mockup toont 11 feestdagen in het voorbeeld, de app vult de 10 wettelijke; geen aparte tellers per maand in de jaarbalk.

## Instellingen/Activiteiten en Activiteitgroepen gl-v2 (design-handoff punt 51a/51b), 24/10/2026
- **Pagina**: `Views/Instellingen/Algemeen/ActivitiesV2.cshtml` (CSS `gl-v2-instellingen-activiteiten.css`, JS `gl-v2-instellingen-activiteiten.js`), via de `UseGlV2Layout`-ternary in `Activities()`. Help-screen `instellingen-activiteiten`. De pagina krijgt de volledige stand als JSON en tekent de lijsten zelf.
- **Activiteiten (51a)**: tabbar Activiteiten / Activiteitgroepen met aantal; links de loten als filter (`ACTIVITEITGROEP`, op < 1024px een keuzelijst), rechts een sectiekaart: zoekveld, een inline rij "Nieuwe activiteit…" (voorvertoning van het nummer, naam, groep, Toevoegen), kolommen Lot · Naam ↑ · Activiteitgroep (sorteerbaar), 25 per pagina met pager, bewerken per rij (één rij tegelijk, nummer met voorvoegsel "lot."), verwijderen met bevestiging, exporteren als csv. Lotnummer = lot van de groep + eigen volgnummer ("5.11"); een nummer is binnen een groep uniek. Er wordt niets automatisch genummerd: een activiteit zonder nummer toont "5.–" en je vult het nummer zelf aan via het potlood.
- **Activiteitgroepen (51b)**: lot vooraan als sleutel (uniek, 1–999), naam, aantal activiteiten als link naar de gefilterde lijst, bewerken per rij, verwijderen pas als de groep leeg is. Noot onderaan (`gl-v2-notice-compact is-info`).
- **Acties** (`InstellingenController.ActivitiesV2.cs`, schrijfrecht `Settings.Activities`, antiforgery): `ActiviteitOpslaanV2`, `ActiviteitVerwijderV2`, `ActiviteitgroepOpslaanV2`, `ActiviteitgroepVerwijderV2`; elk geeft de volledige stand terug. Een activiteit in een budget, contract of factuur kan niet verwijderd worden (melding i.p.v. fout).
- **Schema**: migratie `117_ActivityVolgnr.sql` voegt `Activity.Volgnr` (INT NULL) toe. Ook aangepast: `ActivityBO` (VB), `ActivityTranslator` (het volgnummer wordt enkel geschreven als het gevuld is, zodat het oude scherm het niet wist), `ActivityService` (lezen).

## Instellingen/Gebruikers en rollen gl-v2 (design-handoff punt 49a/49b/49c), 24/10/2026
Drie schermen op de bestaande beveiligingstabellen (`SecurityRole`, `SecurityUserRole`, `SecurityRolePermission`, `SecurityUserPermissionOverride`, `UserGuestInvitation`); `UserAdminController` is `partial` gemaakt en kiest de V2-schermen met de `UseGlV2Layout`-schakelaar (classic blijft ongewijzigd). Gedeelde CSS `gl-v2-useradmin.css`; de modellen zijn JSON-tekst (`ViewJson`).
- **Rechtenmodel in de UI**: één niveau per functie (**Geen · Lezen · Bewerken · Verwijderen**, elk niveau bevat het vorige) bovenop de drie vlaggen in de database (`PermissionTreeV2`: `Flags.Level`/`FromLevel`). Effectieve rechten volgen exact `PermissionService`: een rechtstreekse rij is definitief, anders erft een code van de code erboven (punt-notatie). De rol Admin heeft altijd alle rechten (net als in `PermissionService`) en is niet aanpasbaar of verwijderbaar. Een gebruiker heeft één rol; een andere rol zet zijn afwijkingen terug (zoals het oude scherm). Een afwijking is een override-rij en verdwijnt automatisch als ze gelijk wordt aan de rol.
- **Rechtenboom (`GlV2RightsTree`, `js/gl-v2-rechtenboom.js`)**: component met groepen (caret, "n functies", "gemengd"), niveauknoppen (actief = gevuld, lagere niveaus lichter getint), bron-kolom ("uit rol X" / "afwijking · rol: Lezen" met reset-knop, goud), filter "Enkel afwijkingen", zoeken en "Alles openklappen". Een groep klikken zet alle onderliggende functies. API: `create(el, { items, levels, base, baseLabel, changed, readonly, onChange, onReset })`, `update`, `setFilter`, `expandAll`.
- **Bedrijfstoegang**: de database kent geen "bedrijfstoegang"; ze is afgeleid uit de bestaande bedrijfscodes (`Customers.Company.{id}`, `Suppliers.Company.{id}`, `InvoicingByBillingCompany.Company.{id}`): een bedrijf staat aan als de rol of gebruiker er lezen mag. Een niveau of een bedrijfschip schrijft die rijen mee (ze volgen het niveau van hun functie; uit = geen rechten). Een bedrijf telt dus pas mee bij minstens Lezen op Klanten, Leveranciers of Facturatie. Documentencentrum per bedrijf heeft geen bedrijfsrijen en volgt gewoon het niveau.
- **49a Gebruikers (`IndexV2`)**: één lijst intern/aannemers/gasten (type uit `UserCompanyAccess` en `UserGuestInvitation`), kolommen gebruiker · type · rol · afwijkingen · bedrijven · Entra · status (Actief, Uitgenodigd = uitnodiging verstuurd maar nog niet gebruikt, Uitgeschakeld) · laatste login, filters (zoek, type met aantal, rol, status, enkel afwijkingen), 25 per keer met "Toon alle", ⋯-menu (rechten bekijken, uitnodiging sturen/opnieuw, uitschakelen/inschakelen, verwijderen). Topbar: **Importeren uit Entra** (kandidaten via Graph, lazy) en **Gebruiker uitnodigen** (intern: aanmaken; gast: ook uitnodiging via `IEntraGuestInvitationService`). Een waarschuwingskader meldt Entra-gasten zonder gebruiker, met **Koppelingen nakijken** (voorstel op e-mailadres, aannemers gemarkeerd). Je kunt jezelf niet uitschakelen of verwijderen.
- **49b Gebruiker · rechten (`RechtenV2`, `/UserAdmin/Rechten/{id}`)**: links account (rol, bedrijfstoegang-chips met "BCO toegevoegd bovenop de rol (rol: …)", toegang actief, Entra-koppeling, laatste login, uitnodiging opnieuw, rechten kopiëren van…), rechts de effectieve rechten met een samenvattende zin ("X volgt de rol Y met 3 afwijkingen: Budget bewerken, geen Nacalculatie …") en **Alles terug naar rol**. Elke wijziging is meteen actief (geen Opslaan).
- **49c Rollen (`RollenV2`, `/UserAdmin/Rollen/{id}`)**: links de rollen met ledenaantal, intern en portaal gescheiden (een rol is portaal als al haar leden aannemers of gasten zijn); rechts naam (inline bewerkbaar), Dupliceren, Verwijderen (enkel zonder leden, nooit Admin), bedrijfstoegang, leden (avatars, "n leden hebben afwijkingen", **Leden beheren** = gebruikers naar deze rol verplaatsen), rechtenboom. Wijzigingen zijn lokaal tot **Opslaan**; de sticky balk toont wat verandert en voor hoeveel leden, en na het opslaan hoeveel leden hun afwijking behouden. Verlaat-vraag bij wisselen van rol of sluiten met niet-opgeslagen wijzigingen. Een nieuwe rol begint zonder rechten.
- **Acties** (`UserAdminController.V2.cs`, `.V2Acties.cs`, `.V2Entra.cs`; antiforgery, schrijfrecht `Settings.Users` of `Settings.Roles`, JSON met `stand`): `GebruikerRolV2`, `GebruikerNiveauV2`, `GebruikerResetV2`, `GebruikerBedrijfV2`, `GebruikerToegangV2`, `GebruikerKopierenV2`, `RolOpslaanV2`, `RolNieuwV2`, `RolVerwijderV2`, `RolLedenV2`, `GebruikerUitnodigenV2`, `UitnodigingV2`, `EntraKandidatenV2`, `EntraImporterenV2`, `KoppelingenV2`, `KoppelenV2`. De oude `Delete` weigert nu jezelf te verwijderen.
- **Bewust anders dan het mockup of nog niet gebouwd**: (1) geen tabs Rechten · Account · Activiteit op de gebruikerspagina: het account staat links en een activiteitenlog bestaat niet; (2) geen wijzigingslog (wie, wanneer, functie, oud → nieuw): er is geen tabel voor; (3) rollen hebben geen omschrijving (bestaat niet in de database); (4) laatste login bestaat enkel voor gasten en aannemers met een uitnodiging; (5) "enkel portaal" als Entra-status ontbreekt; (6) een gebruiker kan in de database meerdere rollen hebben (oude scherm); het nieuwe scherm toont en zet er één; (7) de oude schermen `UserAdmin/Create`, `Edit` en `AppRoles/*` bestaan nog en zijn vervangen: kandidaten voor `_te-verwijderen`.

## Migraties van 24/10/2026 — eerst draaien!
`_migrations/116_VacationDaysKind.sql` (VacationDays.Kind) en `_migrations/117_ActivityVolgnr.sql` (Activity.Volgnr + vulling). Beide zijn additief en idempotent, maar de nieuwe code leest de kolommen overal waar `VacationDays` of `Activity` geladen wordt (weerverlet, planning, budget, contracten, facturen): **draai de scripts vóór je de nieuwe versie van de applicatie opstart**, anders mislukken die plekken met "Invalid column name".

## Instellingen/Kostprijzen materialen en Budgetformules gl-v2 (design-handoff punt 52 en 53), 25/10/2026

**Kostprijzen materialen** (`KostprijsMaterialenV2.cshtml`, `gl-v2-instellingen-kostprijs.js/.css`, `InstellingenController.KostprijsV2.cs`): tabbar met drie tabs (`?tab=`): materialen, bouwkost %, formule koppelingen. Pagina-JSON ingebed, JS tekent de lijsten, endpoints geven `{ok, bericht, stand}`; schrijfrecht `SettingsKostprijsMaterialen` + antiforgery-header.
- Componenten: `.gl-v2-tabbar`, `.gl-v2-section-card`, `_SelectList`, `_DateField`, `_BevestigModal`, `GlV2Toast`, badges, `gl-v2-notice-*`, TYPE 2-modals.
- Verouderde prijs = referentiedatum ouder dan 24 maanden (gouden melding met filter). Eén rij tegelijk inline bewerken.
- Bouwkost %: wijzigingen worden verzameld en met één balk opgeslagen; groepen versleep je (HTML5 drag); systeempercentages (Sleutel) enkel waarde wijzigen; groep met percentages niet verwijderbaar.
- Koppelingen: wijzigen = meteen opslaan; verwijderen geweigerd als een budgetformule ze gebruikt.
- Afwijkingen van het mockup: geen kolom "berekend op" bij vaste parameters; slotfilter volgt de activiteitgroep van het gekoppelde materiaal.

**Budgetformules** (`BudgetFormulesV2.cshtml`, `gl-v2-instellingen-budgetformules.js/.css`, `InstellingenController.BudgetFormulesV2.cs`): drie kolommen (formules per lot, editor, parameters), "Testen met" bovenaan.
- Opslaan/verwijderen: `BudgetFormuleOpslaanV2` / `BudgetFormuleVerwijderV2` (`SettingsCalculatie`, antiforgery). Testen en parameters hergebruiken `BudgetFormuleTest` en `GetBudgetFormuleParameters`.
- Live doorrekenen (debounce 600 ms) zodra een testbudget gekozen is; `@` in het veld geeft suggesties; klik op een parameter voegt in op de cursor; bij weggaan met openstaande wijzigingen volgt een bevestiging.
- Een nieuwe formule voor een activiteit die er al een heeft, bewerkt de bestaande.
- Afwijkingen van het mockup: "Laatst gewijzigd" toont datum en uur zonder gebruiker; gewoon tekstveld (parameters als blokjes enkel in de uitwerking).

Help: `kostprijs-materialen-beheren`, `bouwkost-percentages-instellen`, `formule-koppelingen-beheren` (scherm `instellingen-kostprijzen`) en `budgetformule-beheren` (scherm `instellingen-budgetformules`). Oude weergave blijft bereikbaar met `?classic=true`.

## Instellingen/Inhoud, Cookiebanner en Budgetreferenties gl-v2 (design-handoff punt 54 en 55), 25/10/2026

Zeven pagina's in één ronde, telkens met `?classic=true` als terugweg. Bestaande acties zijn niet gewijzigd; nieuw zijn enkel weergave-acties in een eigen bestand (`…Controller.V2.cs`, controller dan `partial`) en `VacatureBeheer/SollicitatieGelezenV2`.
- **Gedeeld**: `css/gl-v2-instellingen-inhoud.css` (`.gl-v2-inh-*`: lijstrijen, sleepbare puntenlijsten, editor met zijkolom, sollicitaties), `css/gl-v2-richtext.css` (`.gl-v2-rte`: Quill in de veldstijl; Quill zelf komt van de CDN, vaste versie 2.0.2) en het formaat voor puntenlijsten: rij met greep, potlood en prullenbak, slepen bewaart via de bestaande `…Volgorde`-actie.
- **Patroon voor editors met sublijsten (vacature, blog)**: één hoofdform voor de velden van het item zelf; de sublijsten posten via één gedeelde modal en één gedeeld verwijderformulier **buiten** dat form naar hun eigen, ongewijzigde acties. Daarom zijn de lijsten pas beschikbaar nadat het item een eerste keer is opgeslagen (zoals voordien). Na een mislukte POST laadt de controller de lijsten opnieuw (`HervulLijsten`), anders zouden ze verdwijnen.
- **Home hero (55g)**: `HomeHeroProject/IndexV2`, formulier links en live voorbeeld rechts; "Overnemen uit project" vraagt bevestiging als er al tekst staat. Voorbeeld met de standaardfoto of -video van het project (opgehaald via ProjectTekst), met dezelfde bron als de website.
- **Cookiebanner**: `CookieConsentStats/IndexV2` (geen eigen nummer in het ontwerp): uitleg in een uitgebreid meldingskader en per periode een sectiekaart met de gedeelde `GlV2/_KpiStrip`.
- **E-mailtemplates (55f)**: `EmailTemplateBeheer/IndexV2`, lijst en editor op één scherm (Bewerken, Aanmaken en Index tonen dezelfde pagina), Quill, klikbare tokens, live voorbeeld met een vast voorbeeldcontact. Ontbreekt: "Testmail naar mij" (de code kan geen testmail versturen).
- **Vacatures (55c, 55d, 55e)**: `IndexV2` (sollicitaties per vacature met aantal nieuwe), `BewerkenV2` (inhoud links, publicatie, video en posterbeeld via `GlV2/_Dropzone` rechts; must-haves en mooi meegenomen naast elkaar), `SollicitatiesV2` (lijst met filter Alle/Nieuw/Gelezen, kandidaat rechts, dubbele sollicitaties gemarkeerd op e-mailadres + vacature). Ontbreekt: slepen van vacatures in de lijst (de volgorde staat in het veld Volgorde), de status-pijplijn en de interne notitie bij sollicitaties (vragen nieuwe databasevelden).
- **Blog (55a, 55b)**: `IndexV2` (status als filter met aantallen, zoeken, rij is link), `BewerkenV2` (één Opslaan voor het artikel, inhoudsblokken en FAQ in modals, "Ontdek meer" met twee `_SelectList`s waarvan de tweede de opties van het type volgt, Google-voorbeeld en tellers, Keywords en geo in een uitklapper). Bij de omslagfoto en de blokfoto geldt `GlV2/_Dropzone`.
- **Prijsreferenties verkoop (54a)**: `BudgetPrijsReferentiesV2` herwerkt: codes gegroepeerd per project (Algemeen eerst), toevoegen als eerste rij, "+ bron toevoegen" bij een ontbrekende bron, gouden datum bij ouder dan 12 maanden. Het zoekveld, het projectfilter en de schakelaar "ouder dan 12 maanden" van 38a zijn weg.
- **Referentieprojecten (54b)**: `BudgetReferentieProjectenV2` herwerkt: één toevoegkaart met keuze (segmented) tussen een project uit de app en Excel, voorbeeld "De snapshot neemt mee" (eenheden, GBA, facturen, activiteiten, totaal) en per rij de kost per lot met aandeel, plus "Bekijk alle activiteiten". Ontbreekt: "Exporteren naar Excel" per referentieproject (geen actie voor).
- **Help**: `homehero-instellen`, `cookiebanner-statistieken`, `emailtemplate-beheren`, `vacatures-overzicht`, `vacature-bewerken`, `sollicitaties-bekijken`, `blogartikelen-overzicht`, `blogartikel-bewerken`, `prijsreferenties-beheren` en `referentieprojecten-beheren`.

## Instellingen/Automatisatie gl-v2 (design-handoff punt 56), 25/10/2026

Drie onderdelen, telkens met `?classic=true` als terugweg en zonder wijziging aan bestaande acties (enkel `IsV2`-keuzes in de controllers, die daarvoor `partial` zijn). Gedeelde CSS: `css/gl-v2-instellingen-automatisatie.css` (`.gl-v2-auto-*` voor lijsten en puntmeldingen, `.gl-v2-tsa-*` voor de sjablooneditor).
- **Puntmeldingen (56a, 56b)**: `IssueNotificationAdmin/IndexV2` (schema's als zin met prioriteitsniveau 1-4 of "Standaard"; recente uitvoeringen met samenvatting van 10 dagen, filter Alle/Geslaagd/Fout/Vastgelopen, gedempte rijen bij 0 mails), `EditV2` (dag met één tik, uur als keuzelijst, samenvatting in gewone taal, eerstvolgende drie verzendmomenten en de prioriteitsladder met dit schema aangeduid), `LogsV2` (paginering) en het gedeelde onderdeel `_RunsV2`. Voor wie kies je met `GlV2/_GlV2Combo` (leeg = alle). Acties: Nu versturen, Testmail en Test uitnodigingsmail blijven de bestaande JSON-acties. Afgeleid zonder wijziging aan de verzender: een run die langer dan een uur op "Bezig" staat is "Vastgelopen".
- **Marktdata-status (56c)**: `Marktdata/MarketDataStatusV2`: actieve bronnen groot met cijfers, inactieve compact, recente runs. Afgeleide toestanden: "Geblokkeerd" = voltooid met 0 gevonden (met "Al N runs op rij"), "Vastgelopen" = langer dan 6 uur "Bezig". Ontbreekt: "Bron nu crawlen" (de worker is niet vanuit CPM te starten).
- **Tijdlijn van Trajectsjabloon bewerken (67c, bijgewerkt 24/11/2026):** schaal **Passend** (lange pauzes zonder mijlpalen, > 400 dagen, worden ingekort tot een gearceerde strook "+ 8 jaar 10 mnd" met een melding erboven) of **Ware schaal** (alles op echte afstand, horizontaal scrollen, fasenamen vast links); de as toont jaren, kwartalen of maanden naargelang er plaats is, nooit afgekapte labels; toolbar met Fictieve projectstart, Laatste mijlpaal en Schaal.

- **Trajectsjablonen (56d, 56e; herwerkt 24/11/2026 naar 67a/67b/67c)**: `TrajectSjabloonAdmin/IndexV2` is nu één vlakke lijst met de sjabloontabs (`_SjabloonTabs`) en een `gl-v2-notice-compact` erboven; kolommen Naam (+ omschrijving), Projecttype, Fases, Mijlpalen ("15 · 7 automatisch" = `BronBinding` ongelijk aan Handmatig; "nog geen" in goud), Duur ("± 43 mnd" = de langste keten van streefdatums, `DuurInDagen` in de controller), Standaard (`gl-v2-badge is-positive`), Gebruikt in (projectsjablonen + aantal projecten), Gewijzigd (datum · voornaam, `ModifiedDate ?? CreatedDate`), Status en het gedeelde ⋯-menu (`#sj-lijst-menu`, `gl-v2-instellingen-sjablonen-lijst.js`: Bewerken, Dupliceren, Inactief zetten via de nieuwe actie `Actief`, Verwijderen enkel als geen projectsjabloon en geen project het gebruikt). `--tsa` in `gl-v2-instellingen-automatisatie.css` verbergt onder 1500 px Duur en Gewijzigd. `EditV2` (67b/67c): sjabloontabs bovenaan, rechts naast de eigen tabs (Structuur, Tijdlijn & simulatie, Controle) de samenvatting "7 fases · 15 mijlpalen · 7 automatisch" (`#tsaSummary`); in de boom per fase het aantal mijlpalen onder de naam en een bolletje (rood = op te lossen, goud = aandachtspunt), per mijlpaal "per eenheid"; bij Automatisch een zin die zegt wat CPM detecteert (`autoZin`); bij Geldt voor een uitleg per keuze; Tijdlijn = lineaire schaal met maanden bovenaan, een balk per fase en een ruit per mijlpaal (vol = automatisch, klik opent ze in Structuur; de simulatiedatum en "Laatste mijlpaal" staan in de toolbar; de oude schaal in dagen/datums is weg); Controle meldt nu ook een mijlpaal die vóór het einde van de vorige fase ligt en telt "automatisch zonder voorwaarde" als rood; **Opslaan met een rood punt blokkeert en springt naar Controle** (toast). Niet overgenomen uit het ontwerp: de keuzelijst met bouwstaten uit het planningssjabloon bij Bron (de echte bronnen zijn de `ComputedBinding`-waarden) en de controle "bouwstaat niet in de planning". De editor is een gl-v2-versie van `trajectsjabloon.admin.js` (`gl-v2-instellingen-trajectsjabloon.js`): dezelfde state, berekening van de streefdag, controle en opslag (`payloadJson` naar `Opslaan`), maar met de projectbrede keuzelijst, het datumveld, de schakelaar en de bevestigingsmodal. Slepen is HTML5 (jQuery-sortable niet meer nodig), Alt + pijl blijft. De klassieke editor en `traject.css` blijven ongewijzigd voor `?classic=true`.
- **Help**: `puntmeldingen-beheren`, `puntmelding-schema-bewerken`, `marktdata-status-lezen`, `trajectsjablonen-overzicht` en `trajectsjabloon-bewerken`.

## Account/Mijn profiel gl-v2 (design-handoff "CRM Mijn profiel", alle vier de tabbladen), 26/10/2026
- **Pagina**: `Views/Account/MijnProfielV2.cshtml` (CSS `gl-v2-account-profiel.css`, JS `gl-v2-account-profiel.js`), controller `AccountController.Profiel.cs` (`MijnProfiel` GET/POST, `?tab=profiel|handtekening|meldingen|beveiliging`). Eén formulier, één **Opslaan** voor alle tabbladen, één dirty-badge `mp-dirty-badge` met de verlaat-modal ("Verlaat-bewaking"). Tabbladen = `.gl-v2-tabbar`, de URL volgt het tabblad (`history.replaceState`). Een fout bij het opslaan opent het tabblad van de eerste fout. `Account/MijnHandtekening` stuurt in gl-v2 door naar het tabblad Handtekening; `?classic=true` toont de oude pagina (die eigen POST blijft). Userbox en mobiel menu wijzen naar Mijn profiel. Help-screens `account-profiel`, `account-handtekening`, `account-meldingen`, `account-beveiliging`.
- **Schema**: migratie `119_UserProfileSettings.sql` (één rij per gebruiker, aangemaakt bij het eerste opslaan: vast nummer, werkdagen-bitmask, werkuren en pauze, afwezigheid, meldingen als JSON, samenvatting, stille uren, herinnering). Entiteit `DALCore/Models/UserProfileSettings.cs` + `DbSet` + config in `cpmRunningContext`. **Draai de migratie vóór de app start**, anders faalt Mijn profiel. Naam, functie en gsm staan in `Users` (e-mail is de login en enkel weergave).
- **Profiel**: persoonlijke gegevens (foto = weergave uit het Microsoft/Google-account, `Users.Photo` wordt bij het aanmelden vernieuwd), werkuren (`.gl-v2-mp-day`-knoppen als bitmask), rol en toegang (enkel lezen: rol, aantal projecten, aanmeldmethode), afwezigheid (schakelaar, `GlV2/_DateField` ×2, `GlV2/_SelectList` voor de back-up, drie `.gl-v2-check`-opties). Validatie: voornaam verplicht, uren als uu:mm, werkuren eindigen na het begin, periode en back-up bij afwezigheid.
- **Handtekening**: `GlV2/_Segmented` Opbouwen (Quill 2.0.2) / Eigen HTML plakken, controle (lokale `<img>` rood, VML geel, tabellen groen), voorbeeld licht/donker in een iframe, Kopiëren voor Outlook. Quill laadt enkel bij formaat Visual; van HTML naar Opbouwen vraagt `GlV2Bevestig` eerst, tenzij de bron leeg of gelijk is. Opslag via de bestaande `IUserSignatureService.Save`.
- **Meldingen**: matrix gebeurtenis × (in het CRM, e-mail) met `.gl-v2-check`, catalogus in `Models/Account/MeldingCatalogus.cs` (stabiele sleutels, standaarden uit het ontwerp; onbekende sleutels uit de JSON worden weggefilterd), dagelijkse samenvatting, stille uren, "dringend toch doorlaten", herinnering (`_Segmented`).
- **Wachtwoord en beveiliging**: bewust geen eigen formulier. De login is Microsoft Entra of Google, CPM kent geen wachtwoord of tweestapsverificatie. Het tabblad legt dat uit en linkt naar het account van de aanbieder (wachtwoord, beveiligingsmethodes), met **Afmelden** voor dit apparaat.
- **Bewust anders dan het mockup / nog niet gebouwd**: (1) foto wijzigen/verwijderen en e-mail wijzigen (foto en login komen van de aanbieder); (2) facturatielimiet en "account sinds" bij Rol en toegang; (3) back-up als avatarchip i.p.v. keuzelijst; (4) wachtwoordformulier met sterktemeter, tweestapsverificatie aan/uit, herstelcodes en een lijst met apparaten ("Overal anders afmelden"); (5) handtekeningopbouwer met velden, logo/social-toggles, Volledig/Kort/Geen per soort mail en testmail; (6) **de instellingen worden bewaard maar nog nergens gelezen**: Mijn taken plant niet binnen de werkuren, de afwezigheid stuurt niets door en toont niets aan collega's, en de meldingen/samenvatting/stille uren/herinnering sturen geen enkele verzender aan. Dat is vervolgwerk per verzender. Niet browser-getest.
- **Help**: `aan-de-slag/mijn-profiel-bijwerken`, `meldingen-instellen`, `wachtwoord-en-beveiliging`, `mijn-handtekening-instellen`; `account-en-rol` verwijst ernaar.

## Mijn taken als persoonlijke assistent + Deadlines gl-v2 (design-handoff punt 2 en 1b), 26/10/2026
Niet browser-getest. **Migratie `120_MijnTakenAssistent.sql` vóór app-start** (extra kolommen op `ProjectTaak`, tabellen `TaakTijd` en `TaakWeekReview`), anders falen alle pagina's die `ProjectTaak` lezen. Beide pagina's hebben `?classic=true` als terugweg (de oude lijst en tabel zijn ongewijzigd). Gedeelde CSS `gl-v2-mijntaken.css` (`.gl-v2-mt-*`), JS `gl-v2-mijntaken.js`; Deadlines heeft `gl-v2-deadlines.css`/`.js` (`.gl-v2-dl-*`).
- **Wat is gebouwd (punt 2, Mijn taken)**: vier tabbladen (`.gl-v2-tabbar`, links): **Vandaag** (`Index`, `VandaagV2`), **Week** (`WeekV2`), **Inbox** (`InboxV2`) en **Overzicht** (`OverzichtV2`) in `MijnTakenController` (+ `MijnTakenController.Assistent.cs`), alle logica in `Services/MijnTaken/MijnTakenAssistent.cs` (scoped, `Program.cs`) en `MtFormat`. Viewmodels in `Models/MijnTaken/MtModels.cs`. Gedeelde partials in `Views/MijnTaken/Partials/`: `_MtTabsV2` (tabs, inbox-teller, datum/week, antiforgery-token), `_MtActiesV2` (▶ Start en de timer-chip in `PageActions`), `_MtSnelStartV2`.
- **Vandaag (2a)**: links vastleggen (Enter = naar de inbox), komende deadlines van jouw rol met **Taak** (maakt een taak met `MijlpaalId`), volgende acties (context-filter, afvinken, ▶, slepen) en Wachten op; midden de tijdlijn 07–19u (omlijnd = gepland, gevuld = gewerkt, rode lijn = nu; neerzetten plant op 15 minuten, verplaatsen kan, kruisje haalt uit de planning); rechts Nu bezig (Pauzeren/Hervatten, Klaar), Mijn dag (gewerkt van gepland per project) en Deze week nog.
- **Week (2b)**: ma–vr, belasting per dag en per week uit de **werkuren van Mijn profiel** (`UserProfileSettings`: dagcapaciteit = werkuren min pauze), deadlines als vlag, links "Nog te plannen" om in te slepen; bladeren met Vorige/Deze/Volgende week (niet in het mockup).
- **Inbox (2c)**: zelf vastgelegde notities (`ProjectTaak.IsInbox`); verwerken met de zes GTD-keuzes: Nu doen (afgerond), Plannen (`GeplandStart` + schatting), Volgende actie, Delegeren (`Status = Wachtend`, `WachtOp`, `WachtOpDatum`), Ooit (`Ooit`), Archief of weg (`Geannuleerd`). Project, context (`@bureau`, `@telefoon`, `@werf`) en schatting worden meegeschreven.
- **Overzicht (2d)**: uit `TaakTijd` en de planning: gewerkt, gepland, afgerond, focus-tijd (sessies ≥ 25 min), tijd per project, soort werk (afgeleid van de context), gepland vs. gewerkt per dag, wekelijkse review (bitmask per week in `TaakWeekReview`) en focus volgende week (3 open taken op prioriteit en deadline).
- **Snel starten (2e)**: Ctrl K / ⌘ K of de knop **Start**; `#project` (begin van de projectnaam), `@context`, `+20m` / `+1u` (terugwerkende kracht), bestaande taken verschijnen terwijl je typt, recent bij een leeg veld, pijltjes + Enter. Een nieuwe taak krijgt `Status = Bezig`; een lopende timer stopt en wordt gelogd. Timer = rij in `TaakTijd` zonder `Einde`; Pauzeren zet `Einde`, Hervatten start een nieuwe rij, Klaar rondt ook de taak af.
- **Acties** (`MijnTakenController.Assistent.cs`, schrijfrecht `MijnTaken`, antiforgery-header, JSON `{ ok, bericht }`): `Leg`, `Verwerk`, `Plan`, `Ontplan`, `Afvinken`, `TimerStart`, `TimerPauze`, `TimerHervat`, `TimerKlaar`, `TaakVanMijlpaal`, `ReviewZet`; `Snel` (GET). Een taak is "van jou" volgens dezelfde regel als de klassieke lijst (`SearchMijnTaken`): toegewezen aan jou, aan je rol zonder persoon, of door jou gemaakt zonder toewijzing; enkel binnen je zichtbare projecten.
- **Deadlines (1b)**: `Deadlines/IndexV2` via `DeadlinesController.Index` (`MijnTakenAssistent.DeadlinesOverzicht`). Kerncijfers (achterstallig, komende 30 dagen, bereikt van totaal, "Datum nakijken" = datum meer dan 5 jaar vooruit, gemeld voor het project met de meeste), `_Segmented` Openstaand/Achterstallig/Alles, **Enkel mijn rollen** (rol van je dashboardtype of verantwoordelijke gebruiker), zoeken, projecten in- en uitklapbaar met voortgangsbalk, bereikte mijlpalen ingeklapt ("Toon N bereikte mijlpalen"), rij met naam (link naar het traject), rol, datum (+ `?` bij onwaarschijnlijk), relatieve tekst, status en **Taak maken** / "In Mijn taken". Filteren gebeurt in de browser.
- **Bewust anders dan het mockup / nog niet gebouwd**: (1) **punt 1a** (Mijn taken als lijst met zijpaneel, ook taken uit werfpunten, facturen, verslagen en sollicitaties) is niet gebouwd op verzoek; de klassieke lijst blijft via `?classic=true`; (2) agenda-afspraken zie je sinds de koppeling hieronder (enkel lezen) en er is geen "Inspreken"; (3) de inbox bevat enkel zelf vastgelegde notities, mails, werfverslagen en CRM-meldingen komen er niet automatisch in; (4) "Soort werk" is afgeleid van de context (geen eigen soortkeuze), "Budget en ontwerp" en "Verkoop" bestaan daarom niet; (5) geen "Aanvullen" na het stoppen van een timer; (6) de week toont enkel ma–vr; (7) "Uitstellen" en de "Hoog"-markering uit 1a ontbreken; (8) Deadlines: de rol-filter volgt `DashboardType` zoals de klassieke Mijn taken, een gebruiker zonder dashboardtype ziet alleen mijlpalen waarvoor hij als persoon verantwoordelijk is.
- **Bestaand scheef**: `MijnTakenController.GetGebruikers` (klassieke toewijzing) bewaart de gebruikerscode (`Users.UserId`), terwijl "Mijn taken" op `Users.Id` als tekst filtert; een taak die via de oude modal aan een collega wordt toegewezen, verschijnt dus niet bij die collega. Niet aangepast in deze ronde.
- **Help**: `aan-de-slag/mijn-taken-vandaag`, `mijn-taken-week`, `mijn-taken-inbox`, `mijn-taken-overzicht`, `snel-een-taak-starten` en `traject-dossiers/deadlines-overzicht` (nieuwe map voor het bestaande topic).

### Outlook-agenda in Mijn taken (26/10/2026)
- **Service**: `Services/GraphCalendarService.cs` (singleton, `Program.cs`): leest `/users/{Entra-oid of e-mail}/calendarView` via Graph (SDK 4) met dezelfde Entra-app als login en mail (`AzureAd:TenantId/ClientId/ClientSecret`, app-only). Tijdzone via `Prefer: outlook.timezone="Romance Standard Time"`, geannuleerde afspraken worden overgeslagen, 5 minuten bewaard per mailbox en periode (fouten 1 minuut). Mailbox = `Users.EntraObjectId`, anders `Users.Email`.
- **Weergave**: Vandaag heeft nu drie banen (afspraken gearceerd links, geplande taken, gewerkte tijd) met een legenda "afspraak", hele-dag-afspraken als chips boven de tijdlijn en afspraken in "Deze week nog"; Week toont ze gearceerd links in elke dag en hele-dag-afspraken in de dagkop. Bij een fout of ontbrekende toestemming staat bovenaan een waarschuwing met de reden.
- **Enkel lezen**: er wordt niets naar Outlook teruggeschreven (geplande taakblokken komen dus niet in je agenda). Daarvoor is `Calendars.ReadWrite` nodig, zie hieronder.
- **Vereist**: Graph-toepassingsmachtiging **`Calendars.Read`** (Application) met beheerderstoestemming op de Entra-app. Zonder toestemming geeft Graph 403 en toont de pagina de melding. **Beperk de app in Exchange Online** met `New-ApplicationAccessPolicy` tot een groep (zelfde nog openstaande beleid als voor `Mail.Send`): een toepassingsmachtiging leest anders elke mailbox van de tenant.
- **Nog niet**: afspraken tellen niet mee in de weekbelasting en blokkeren het slepen niet; geen herhalende-afspraak-uitzonderingen buiten wat `calendarView` zelf uitrolt; geen meerdere agenda's (enkel de standaardagenda); geen schrijven.

### Kalender van Mijn taken werkt zoals Outlook (27/10/2026)
- **Eén baan** voor afspraken uit Outlook en geplande taken (gewerkte tijd staat ernaast). `MtFormat.Kalender` bepaalt per dag clusters van overlappende items en geeft elk item een kolom (`Kol`/`Kols`): overlappende items staan naast elkaar en delen de breedte; een item telt voor de indeling minstens 25 minuten, zodat korte items niet onder elkaar verdwijnen. Eén blok = `Views/MijnTaken/Partials/_MtKalItemV2.cshtml` (Vandaag en Week).
- **Korte blokken** (onder ±46px, rond een half uur) tonen titel en uur op één regel (`.is-short`); langere blokken tonen de titel op maximaal twee regels, plus project of plaats.
- **Bewerken**: verplaatsen door te slepen (de plek waar je het blok vastpakt blijft onder de cursor), vergroten of verkleinen via de boven- of onderrand (15 minuten, mouse-events; slepen is uitgeschakeld tijdens het vergroten), klikken opent een popover (titel, datum, van, tot, duur; Opslaan, Start, Klaar, Uit planning), slepen over een leeg stuk of dubbelklikken maakt een nieuwe taak als blok. Een afspraak uit Outlook opent een leesbare popover met "Openen in Outlook". De popover hangt in `.gl-v2` (de `--gl-v2-*`-tokens bestaan niet in `<body>`).
- **Acties**: `PlanWijzig` (titel, exact begin, duur) en `NieuwBlok` in `MijnTakenController.Assistent.cs`; `Plan` (slepen) blijft op 15 minuten afronden.
- **Niet gebouwd**: Outlook-afspraken verplaatsen of wijzigen (daarvoor is `Calendars.ReadWrite` nodig); aanraak-bediening van het vergroten (muis); slepen van een blok naar een andere dag in Vandaag.

### Outlook-afspraken wijzigen en aanraakbediening (27/10/2026)
- **Afspraken wijzigen**: `GraphIngang.BijwerkenAfspraakAsync` (via `IGraphIngang`) doet een PATCH op `/users/{oid}/events/{id}` (titel, begin, einde, tijdzone "Romance Standard Time") en wist de bewaarde agenda van die gebruiker. Vereist de Graph-toepassingsmachtiging **`Calendars.ReadWrite`** (door Niels reeds toegekend); zonder die machtiging, of voor een vergadering van iemand anders, geeft Graph 403 en toont de pagina een duidelijke melding. Endpoint `MijnTakenController.AgendaWijzig` (schrijfrecht `MijnTaken`): de mailbox komt altijd uit de ingelogde gebruiker, nooit uit de aanvraag.
- **Wie mag wijzigen**: enkel de organisator (`isOrganizer`, een afspraak zonder deelnemers is altijd van jou). Andere afspraken openen een leesbare popover met "Openen in Outlook". Bij een vergadering met deelnemers stuurt Outlook zelf een update. Bij een reeks wijzigt het enkel dat voorkomen (Outlook maakt er een uitzondering van).
- **Eén gedrag voor taken en afspraken**: verplaatsen (slepen), vergroten (randen), wijzigen (popover met titel, datum, van, tot) en nieuw maken. `verplaats()` en `pasTijdAan()` in `gl-v2-mijntaken.js` kiezen `AgendaWijzig` voor een afspraak en `Plan`/`PlanWijzig` voor een taak. Het echte begin/einde staat in `data-start`/`data-einde`, ook als het blok op het zichtbare uurbereik is afgekapt.
- **Aanraking (tablet, gsm)**: vergroten werkt met pointer-events (muis, vinger en pen) met grotere grepen bij `pointer: coarse`; verplaatsen = ingedrukt houden (350 ms) en slepen, met een zwevend blok; een leeg stuk ingedrukt houden en slepen maakt een nieuw blok; scrollen blijft werken zolang je niet lang ingedrukt houdt. Extra, zonder slepen: de knop **Nieuwe taak** (Vandaag en Week) en een tik op een volgende actie opent **Inplannen** (datum, van, tot). Op een scherm tot 600px staat de popover als blad onderaan.
- **Niet gebouwd**: locatie, deelnemers, herhaling of beschrijving van een afspraak wijzigen; een afspraak verwijderen of nieuw in Outlook aanmaken; vergroten tijdens het scrollen op een zeer klein scherm (de greep is dan 14px bij korte blokken).

### Outlook-sync en mails in de Inbox (28/10/2026, spec #2, tickets #3, #5 en #6)
Niet browser-getest. **Migraties `121_OutlookSync.sql` en `122_OutlookMail.sql` vóór app-start** (tabellen `OutlookSyncStatus`, `OutlookMail`, `OutlookGeblokkeerdeAfzender`), anders falen Mijn profiel, de Inbox en de achtergrondservice.
- **Eén ingang naar Graph**: `IGraphIngang` (`Services/GraphIngang.cs`) voor agenda lezen/wijzigen, mail versturen, toegang controleren en mail ophalen (delta). Tests gebruiken `FakeGraphIngang` (ServiceCore.Tests). Een gebruiker wordt gevonden via `IGraphIngang.GebruikerSleutel`: Entra-object-id, anders e-mailadres.
- **Opt-in en status**: blok "Outlook" op Mijn profiel (tabblad Profiel, `#mp-outlook`), standaard uit, aan/uit via `AccountController.OutlookAan/OutlookUit` (los van Opslaan, knoppen met `formaction` in het profielformulier). Beheerders: `UserAdminController.OutlookSync` (knop "Outlook-sync" op de gebruikerslijst): zelfde lijstopbouw als Gebruikers (`.gl-v2-list-head` + `.gl-v2-ua-row`, kolommen `.gl-v2-ua-grid--o`), enkel status en foutcode, nooit inhoud.
- **Achtergrondservice**: `OutlookSyncHostedService` draait elke 5 minuten `OutlookSyncService.SynchroniseerAlleAsync`; per opt-in gebruiker eerst `ControleerToegangAsync`, dan `OutlookMailSyncService`. Een fout stopt niets: de volgende ronde probeert opnieuw. Status `ok` met een laatste sync ouder dan 20 minuten toont "Sync loopt niet".
- **Mailregels** (`OutlookMailRegels`, puur en getest): uitsluiten (concept, geblokkeerde afzender, nieuwsbrief/no-reply, enkel interne collega's zonder projectverwijzing), Outlooks "Overige" sluit uit tenzij bekende afzender of projectverwijzing, opnemen bij bekende klant/leverancier/contactpersoon/makelaar of project (naam, code, straat + nummer, of straat + gemeente voor projecten zonder huisnummer; hoofdletter- en accentongevoelig) in het onderwerp. Publieke domeinen (gmail.com e.d.) tellen niet als "intern". Eén project per mail: project in het onderwerp, anders het enige actieve project van de bekende partijen, anders status `te-koppelen`. Verzonden mails krijgen meteen status `afgehandeld`. Enkel mails vanaf `OutlookSyncStatus.AangezetOp`; dedup op Graph-id en internet-message-id; voorvertoning maximaal 300 tekens; geen bijlagen of volledige tekst.
- **Inbox**: `MijnTakenAssistent.Inbox` geeft naast de notities `Mails` (ontvangen, niet afgehandeld) en `Verzonden` (ingeklapt). Eén mailrij = `Views/MijnTaken/Partials/_MtMailV2.cshtml` (`.gl-v2-mt-mail` in `gl-v2-mijntaken.css`): afzender, onderwerp, voorvertoning, badges voor project/klant/leverancier, "Nog te koppelen", "Verwijderd in Outlook", en icoonknoppen Afgehandeld (`MijnTakenController.MailAfgehandeld`) en Open in Outlook. De teller bij de Inbox telt ontvangen, niet-afgehandelde mails mee. Bewust nog niet gebouwd (volgende tickets): handmatig koppelen, taak maken, afzender negeren, contact toevoegen, privé, rolgebonden zichtbaarheid, opruimen bij uitzetten of vertrek. De acties staan altijd zichtbaar (niet het hover-patroon van "Rij-acties").
- **Rechten Entra-app**: de mailsync vraagt naast `Calendars.Read` ook `Mail.Read` (toepassing, met admin consent). Zonder `Mail.Read` toont een gebruiker de status "Geen toegang". Het Exchange-toegangsbeleid (ticket #4) is bewust uitgesteld.
- **Teller bij de Inbox** (`[data-mt-inbox-count]` in `_MtTabsV2`): werkt zichzelf elke minuut bij via `GET /MijnTaken/InboxAantal` (`MijnTakenAssistent.InboxAantal`, enkel als het tabblad zichtbaar is). Geen melding, geen geluid en de lijst zelf wordt niet vernieuwd. Het eindpunt is bedoeld om later ook een zijbalk te voeden.
- **Mails koppelen en verwerken (ticket #12, migratie `123_OutlookMailVoorstel.sql`, ook vóór app-start)**: `OutlookMailRegels` kent nu een thread-koppeling (`MailGebruiker.ThreadProjecten`: conversatie-id → project van de eigen gekoppelde mails; een antwoord erft het project, ook een verzonden antwoord of een nieuwe deelnemer) en een voorstel (`VoorgesteldProjectId`: bij meerdere kandidaten het project waaraan de gebruiker het recentst een mail koppelde; zonder recente koppeling geen voorstel, nooit een stille gok). Voorrang: één project in het onderwerp > de gekoppelde thread > het enige actieve project van de bekende partijen > "Nog te koppelen". `OutlookMailActies` (scoped): `KoppelAsync` (ook herkoppelen; andere mails van de thread zonder project volgen), `MaakTaakAsync` (Inbox-item met `InboxBron = "Mail"`, mail wordt afgehandeld), `NegeerAfzenderAsync` (rij in `OutlookGeblokkeerdeAfzender`, openstaande mails van die afzender afgehandeld) en `VoegContactToeAsync` (`CrmContactService`, bron "E-mail", geen toestemmingen, geweigerd voor een adres dat CPM al kent; de sync maakt nooit zelf contacten). Endpoints in `MijnTakenController.Assistent.cs`: `MailKoppel`, `MailTaak`, `MailNegeer`, `MailContact`. UI: "···"-menu per ontvangen mail (`.gl-v2-menu`, delegated `js-gl-v2-menu-trigger`), voorstelchip `.gl-v2-mt-voorstel` en een koppelmodal (`#mt-mail-koppel-modal`, `GlV2/_SelectList`). Negeren is nog niet ongedaan te maken in de UI.
- **Afspraken aan projecten koppelen (ticket #7, migratie `124_OutlookAfspraak.sql`, ook vóór app-start)**: koppelrecord `OutlookAfspraak` (event-id, medewerker, project, `GekoppeldOp`; geen kopie van agenda-inhoud). `OutlookAfspraakService` (scoped): `VerrijkAsync` zet op de afspraken uit Graph het project (label) of het voorstel (`AgendaAfspraak.ProjectId/ProjectNaam/VoorstelProjectId/VoorstelProjectNaam`, altijd allemaal overschreven omdat Graph-resultaten 5 minuten bewaard worden), `KoppelAsync` en `OntkoppelAsync`. Voorstel (`Voorstel`, puur): precies één project in de titel (`OutlookMailRegels.ProjectenInOnderwerp`), anders het enige actieve project van de deelnemers die bekende contactpersonen zijn (eigen adres uitgesloten); meerdere kandidaten of een hele-dag-afspraak geven geen voorstel; enkel projecten die de gebruiker ziet. Graph levert de deelnemers en organisator mee (`AgendaAfspraak.Deelnemers`, niet bewaard). UI: het blok toont `▪ projectnaam` in plaats van de plaats (`_MtKalItemV2`, `data-project-id`, `data-voorstel-id`), de popover van een afspraak krijgt **Koppel aan {voorstel}**, **Koppelen aan project** / **Ander project** en **Ontkoppelen** (`koppelBlok` in `gl-v2-mijntaken.js`), en een koppelmodal `#mt-afspraak-koppel-modal` (`Partials/_MtAfspraakKoppelV2`, in Vandaag en Week). Endpoints `AfspraakKoppel` en `AfspraakOntkoppel` in `MijnTakenController.Assistent.cs`. Uurvoorstellen en afspraken aanmaken in CPM volgen in de tickets #8 en #9.


## Dashboard Boekhouding (design-handoff "Dashboards per rol", punt 1a)

Gebouwd 05/11/2026, niet browser-getest. `Home/Index` kiest bij `DashboardType.Boekhouding` en gl-v2 de partial `Views/Home/_DashboardBoekhoudingV2.cshtml`; de oude `_DashboardBoekhouding.cshtml` blijft voor de legacy shell. Alles is hergebruik: `GlV2/_KpiStrip` (4 kaarten, ruime vorm), `GlV2/_MeldingenPaneel` (zelfde drie groepen als de projectleider, zonder snooze: `CanSnooze=false`), `.gl-v2-card`/`-card-header`, `.gl-v2-tabbar`, `.gl-v2-badge`, `.gl-v2-list-head`/`.gl-v2-list-empty`, de Snelacties-kaart (`.gl-v2-snelacties-card`, `.gl-v2-snelactie-row`, gedimd met `.is-dimmed` als de actie nog niet bestaat) en twee `GlV2/_SearchModal`s. Eigen klassen (`.gl-v2-bk-*`) staan in `wwwroot/css/gl-v2-dashboard-boekhouding.css` (geladen via `PageStyle` in `Home/Index`, dus voor shell.css). Tabbladwissel: `initBoekhoudingTabs()` in `gl-v2-dashboard.js` (alle panelen staan server-side in de pagina). De tabbar zit hier in een kaart: `.gl-v2-bk .gl-v2-bk-tabs` heft de negatieve marge en de sticky-stand van de gedeelde balk op.

**Facturatiebedrijven (altijd).** Meerdere facturatiebedrijven: alles op dit dashboard is beperkt tot de bedrijven waartoe de gebruiker leesrecht heeft bij Facturatie (`Services/Security/BillingCompanyScope.ReadableCompaniesAsync`: zelfde regel als `InvoicesController.ResolveInvoicingIssuerScopeAsync` en de rail, zonder de verzamelbak voor externe coördinatie) en elke rij, melding en agenda-item draagt zijn bedrijf (`.gl-v2-bk-co`). Onder de KPI-strip staan de meetellende bedrijven als chips (`.gl-v2-bk-companies`); de kaart Openstaand toont een blok "Per facturatiebedrijf". Documentencentrum heeft geen eigen bedrijfsscope in de code, dus ook de inkomende facturen volgen de Facturatie-scope.

**Btw-aangifte per bedrijf.** Nieuwe kolom `IssuerCompany.VatReturnFrequency` (`'Monthly'`, `'Quarterly'` of NULL, migratie `127_IssuerCompanyBtwAangifte.sql`, **vóór app-start**), ingesteld op `IssuerCompaniesEditV2` (veld Btw-aangifte, `_SelectList`). `BoekhoudingDashboardBuilder.NextVatReturn`: uiterlijk de 20e na de periode (maandelijks: 20e van de maand erna; per kwartaal: 20 jan/apr/jul/okt). De KPI toont de eerstvolgende over alle bedrijven, Deze maand en de meldingen één regel per bedrijf; NULL = geen datum, wel een melding "Stel in" met link naar het bedrijf (`Target = "Settings"`).

**Data.** `HomeController.Index` vult `HomeModel.Boekhouding` via `BoekhoudingDashboardBuilder.BuildAsync` (`Models/Home/BoekhoudingDashboardVm.cs`) en zet het belletje (`HasNotificationsBell`/`NotificationsBellCount`) in de controller, niet in de partial. De uitgaande cijfers komen uit `IInvoiceQueryService.GetDashboardSummaryForIssuersAsync` (`InvoiceDashboardSummaryBO` met aging-buckets, `OldestOverdueDays`, `ByCompany` en `IssuerCompanyId` per regel). Tabbladen inkomende facturen: Te goedkeuren = status Nieuw, Te keuren, Verrijkt en Vraagt aandacht; Klaar om te betalen = Goedgekeurd en Geboekt; maximaal zes rijen per tabblad.

**Klaar om te factureren (echte data).** Twee delen in `#gl-v2-bk-tobill`. (1) Proforma's = `Invoices` met `StatusId = Draft` en `CompanyId = null` (klantfactuur) van de toegelaten bedrijven, bedrag uit `VwInvoiceBalance.GrossTotal`, actie "Definitief maken" naar `Invoices/Detail`. (2) Te factureren per klantenaccount: dezelfde regels als `ProjectenController.InvoicingV2` maar over alle projecten in één set-based pass: eenheid met klantenaccount waarvan `DateDeedOfSale <= morgen`, `UnitConstructionValue.ValueSold > 0`, schijf bereikt (groep-brede `Invoicable` of `UnitPaymentStageReached`) en niet op een `InvoicesDetails`-regel met `LineType = "Stages"` (dus ook niet op een proforma); bedrag = `ValueSold * Percentage / 100`; facturatiebedrijf = `Project.IssuerCompanyIdBuilder`; gegroepeerd per klantenaccount, aflopend op bedrag (max. 30), actie "Factuur maken" naar `Projecten/InvoicingV2`. Rijen vanaf de zesde zijn verborgen achter "Toon alle n" (`data-bk-more`, `initBoekhoudingMore()` in `gl-v2-dashboard.js`). (3) Wijzigingsopdrachten: `Invoiceable`, ondertekend (`DateAgreement != null`), klantenaccount, minstens één detailregel met `Invoicable != false && Invoiced != true`; restbedrag per regel = `Number * Price * (1 + Commission/100)` min wat op een `InvoicesDetails`-regel met `LineType = "ChangeOrders"` staat (ook een proforma); het project moet een toegelaten `IssuerCompanyIdBuilder` hebben. Het bedrag komt bij hetzelfde klantenaccount (`BkToBillAccountVm.ChangeOrders`); niet-ondertekende WO's (geblokkeerd in InvoicingV2) staan hier niet bij. Wijzigingsopdrachten met termijnen (`LineType = "ChangeOrderTerm"`) volgen nog de oude lump-sum-regel.

**Nog niet beschikbaar (bewust leeg of gedimd, geen verzonnen cijfers).** Tabblad Geblokkeerd (inhoudingsplicht, attest tienjarige aansprakelijkheid), snelacties Betaling registreren, Herinnering versturen, Export naar boekhoudpakket, Bankafschrift importeren en Btw-overzicht, betaalrun in Deze maand, de rolwisselaar "Weergave Boekhouding" uit het ontwerp, en de link Naar klantfacturen (de factuurlijst vraagt een facturatiebedrijf).

**Nog niet op punt: verborgen (05/11).** `BoekhoudingDashboardFeatures.ShowIncomingInvoices` en `.ShowOpenCustomers` (`Models/Home/BoekhoudingDashboardVm.cs`, beide `false`) verbergen de kaarten Inkomende facturen en Openstaand bij klanten en de meldingen over inkomende facturen en vervallen klantfacturen (de builder maakt ze dan niet aan, dus ook het belletje telt ze niet). De KPI-strip blijft. Zet de vlag op `true` om terug te tonen; is Openstaand verborgen, dan krijgt Klaar om te factureren de volle breedte (`.gl-v2-bk-pair.is-single`).

**Oude facturen (migratie `128_OudeFacturenNormaliseren.sql`, handmatig te draaien, nog niet uitgevoerd).** Facturen uit de oude werkwijze (`Invoices.StatusId IS NULL`, geen `IssuerCompanyId`/`ProjectId`, regels zonder `LineType`) vallen buiten `StatusId != Draft`-filters (NULL-vergelijking), de projectlijst op de klantpagina (`GetByProjectAsync`/`ClientInvoices` filteren op project) en `LineType = "Stages"` (InvoicingV2 en dit dashboard), waardoor hun schijven nog als te factureren verschenen. Het script geeft ze `LineType = 'Stages'` op schijfregels, `ProjectId` (via eenheid/schijf, altijd precies één), `IssuerCompanyId` (bouwheer van het project, anders BCO = 4), `StatusId = 5` (Betaald) en een betaling + toewijzing ter grootte van het factuurtotaal (`Payments.Method = 'Historisch'`, betaaldatum = factuurdatum) zodat het saldo 0 is.

**Bedrijfsfilter.** De pillen onder de KPI-strip zijn links naar `Home/Index?bedrijven=1,2`: een klik zet een bedrijf aan of uit (meerdere mogelijk), "Alle" en geen keuze = alle toegelaten bedrijven. De controller filtert de toegelaten bedrijven op die ids (andere ids worden genegeerd), dus KPI's, meldingen, kaarten en agenda rekenen mee met de keuze. Server-side bewust: het houdt de totalen kloppend zonder dubbele rekenlogica in JS.

**Dashboardtype kiezen (gl-v2 gebruikersbeheer).** `UserAdmin/RechtenV2`, blok Dashboard onder Rol: `GebruikerDashboardV2` bewaart `Users.DashboardType` (leeg of Geen = null = projectenlijst), opties uit `data.dashboards` in de paginadata, JS `setDash()` in `gl-v2-useradmin-rechten.js`.

**Knop achteraan in een veldvak.** Een `.gl-v2-btn` als laatste kind van `.gl-v2-field-box` (bv. Nieuwe rol + Maken) ligt vlak tegen de rechterrand: `forms.css` zet dan `padding-right: 2px` en een knophoogte van 32px, zodat de lucht rondom de knop overal 3px is. Geen inline marge meer op de knop.

**Mobiel.** `Home/Index` zet `HasMobileQuickActions` ook voor Boekhouding en vult `MobileQuickActions` met Factuur, Inkomend, Klant en Leverancier. Help: `HelpContent/aan-de-slag/dashboard-boekhouding-lezen.md`.
- **Uren goedkeuren (ticket #9, migratie 132 vóór gebruik)**: kader "Uren goedkeuren" bovenaan de zijkolom van Mijn taken › Overzicht (`OverzichtV2`, `#mt-uren`, enkel zichtbaar met voorstellen of een agendafout). `OutlookUrenService.OverzichtAsync` leest de agenda van de week en maakt voorstellen voor afspraken die aan een project met `Project.ContractType` Regie (2) of Gemengd (3) gekoppeld zijn (`OutlookAfspraak`), behalve hele dag, "beschikbaar", privé (`AgendaAfspraak.Prive`, Graph `sensitivity`) en afgewezen (`Afgewezen`, `responseStatus`); geannuleerde komen er niet in. Duur = afgerond op 15 min (minstens 15). Alles staat aangevinkt; `Overlap` (andere kandidaat op hetzelfde moment) en `GeenTarief` (geen `ProjectHourlyRate` voor de gebruiker, link naar `Projecten/DetailCoordinatie`) zijn waarschuwingen, geen blokkades. `KeurGoedAsync` leest de voorstellen opnieuw (de browser stuurt enkel event-id's) en maakt een gewoon `ProjectRegieUur` (UserId = CPM-gebruikers-id als tekst, Date, Hours, Description = titel) met `OutlookEventId` + `OutlookStart/-Einde` (migratie 132; unieke gefilterde index op UserId + OutlookEventId = dedup). De factureerflow verandert niet. Goedgekeurde uren blijven in het kader zichtbaar; is de afspraak nadien gewijzigd of weg en het uur niet gefactureerd, dan een melding en (bij wijziging) `BijwerkenAsync` via "Uur bijwerken"; een gefactureerd uur blijft ongemoeid. Endpoints `UrenGoedkeur`, `UrenBijwerken`. Nog niet: voorstellen uit afgeronde timers (ticket #11).
- **Verwijderen, slepen en koppeling in de agenda (ticket #16 en #8, nov. 2026)**: **Verwijderen** in de popover van een blok (afspraak enkel voor de organisator, taak, en actie uit de lijst) vraagt altijd eerst `GlV2Dialog.confirm` (`gl-v2-dialog.js` staat nu op elke Mijn taken-pagina) en haalt de blokken meteen uit de kalender; pas daarna volgt de aanvraag (`AgendaVerwijder` → `OutlookAfspraakService.VerwijderAsync` → `IGraphIngang.VerwijderAfspraakAsync`, DELETE `/events/{id}`, 404 = gelukt; `TaakVerwijder` → `MijnTakenAssistent.Verwijder`: status Geannuleerd, planning weg, timer gestopt, tijdregistraties blijven) en bij een fout staan de blokken terug. Een afspraak en haar blok Reistijd gaan samen weg, ook als je het blok kiest (`OutlookAfspraakReistijd`, migratie 134); mislukt de afspraak, dan blijft alles staan. De koppeling is zichtbaar: `AgendaAfspraak.KoppelId`/`IsReistijd` (ingevuld door `VerrijkAsync`) geven `data-koppel` en de klassen `has-koppel` en `is-reistijd` (gestippeld, icoon `ph-car` of `ph-link-simple`), en bij hover lichten beide blokken op (`is-koppel-hover`). **Slepen**: bij het slepen toont het doel een plaatshouder (`.gl-v2-mt-plek`, gestippeld met het uur) op de afgeronde plek; bij loslaten staat het blok meteen daar (`is-bezig`), daarna volgt de opslag, en bij een fout springt het terug (`neerzetten`/`plaatsBlok` in `gl-v2-mijntaken.js`; na gelukt herlaadt de pagina met behoud van de scrollpositie via `sessionStorage`). Sleep je het blok Reistijd, dan gaat de afspraak mee met dezelfde duur (`ReistijdBlokVerplaatsen`); enkel de bovenrand slepen wijzigt alleen de reistijd. **Timer**: een lopende timer gaat altijd voor op een gestopte (ook als ze met `+20` terugwerkend begon, dus vóór de laatst gestopte begint) en na pauzeren en hervatten telt de timer de eerdere sessies van dezelfde taak die dag mee (`MijnTakenAssistent.LaatsteTimer`, begin virtueel naar achter in `Shell`).
- **Nieuwe afspraak (ticket #8, geen migratie; herwerkt 06/11/2026 naar het ontwerp `CRM Nieuwe afspraak`)**: knop **Nieuwe afspraak** naast Nieuwe taak (Vandaag en Week, `#mt-afspraak-nieuw`) opent `#mt-afspraak-nieuw-modal` (`Partials/_MtAfspraakNieuwV2`, JS-blok "Nieuwe afspraak" in `gl-v2-mijntaken.js`). Opbouw: grote titel (`.gl-v2-field-box.is-title`) met soortknoppen (`.gl-v2-pill.is-sm`: Werfbezoek 90 min/projectadres, Overleg 60/kantoor, Bezoek klant 60/projectadres, Telefonisch 15, Online 30; vult enkel een lege of automatische titel, duur en plaats) · project (`_GlV2Combo` met groepskopjes RECENT / ALLE PROJECTEN / ZONDER PROJECT; "Geen project" = persoonlijke afspraak, `EmptyValue` "0") · datum (`_DateField` met `QuickDates` en `DimPast`) · van en tot (`_TimeField`: tikken of kiezen; de lijst van Van toont je bezette afspraken in oker, die van Tot de duur; wijzigt het begin, dan schuift het einde mee met dezelfde duur) · duurknoppen (`.gl-v2-pill.is-xs`) en "Je agenda is vrij" of een `.gl-v2-notice-compact.is-warning` "Overlapt met …" (endpoint `AfspraakDag` → `OutlookAfspraakService.BezetOpAsync`; hele dag en "vrij" tellen niet mee; overlap blokkeert niet) · plaats (`.gl-v2-segmented.is-sm`: Projectadres (enkel met project), Kantoor (uit `GlV2PdfCompanyOptions`), Ander adres met `_SuggestField` → `PlaatsZoek` (eerst CPM-adressen en recente plaatsen, daaronder vanaf 3 tekens "Nieuw adres" uit Google Places Autocomplete (New), enkel België, via `IAdresVoorstel`/`GooglePlacesAdresVoorstel`, sleutel `GoogleMaps:ApiKey`, server-side, 1 uur in het geheugen, geen Place Details-aanroep), Online = Teams-vergadering, Telefonisch) · deelnemers (`_PersonPicker` → `UitnodigingZoek`: collega's bovenaan, dan OP DIT PROJECT (klanten van de eenheden, hun contacten, contactpersonen van leveranciers met een contract), dan CONTACTEN, en een getypt e-mailadres als extern adres; wie je kiest krijgt een uitnodiging, de knop wordt "Maken en uitnodigen") · herinnering (Geen/15 min/1 uur/1 dag, standaard 15, plus **Bij vertrek** = reistijd + marge vóór het begin) · **vertrekblok** (screenshot van Niels, 06/11/2026) bij Projectadres, Kantoor en Ander adres: vertrektijd = begin − reistijd − marge (geen/+10/+15/+30, standaard +10), reistijd met −/+ (5 min) en bron ("geschat via Google Maps", "zelf ingesteld", "schatting, stel zelf bij"), Vanaf = Kantoor of Vorige afspraak (de laatste afspraak van die dag met een plaats; Thuis bestaat niet, er is geen thuisadres), schakelaar "Reistijd hh:mm–hh:mm wordt in je agenda geblokkeerd" (maakt een apart bezet blok "Reistijd: …" via `reistijd` in `AfspraakMaak`, niet aan het project gekoppeld; de koppeling afspraak ↔ blok staat in `OutlookAfspraakReistijd` (migratie 134, ook voor persoonlijke afspraken): `AgendaWijzig` verplaatst het blok mee (lengte blijft, eindigt op het nieuwe begin, nieuwe titel; voor afspraken van vóór de migratie via het blok dat er vlak voor eindigt met titel "Reistijd: …"), en `OutlookAfspraakService.SynchroniseReistijdAsync` zet bij het laden van Vandaag en Week het blok recht na een wijziging in Outlook zelf, of ruimt de koppeling op als het blok in Outlook verwijderd is) en een waarschuwing als een andere afspraak over het vertrekmoment loopt. Reistijd: `IReisTijd`/`GoogleRoutesReisTijd` (Google Routes `computeRoutes`, `TRAFFIC_UNAWARE` + veldmasker `routes.duration` = SKU Compute Routes Essentials, 10.000 gratis aanroepen per maand, daarna ongeveer 5 dollar per 1.000; sleutel `GoogleMaps:ApiKey`; adressen als tekst, geen geocodering; 24 uur in het geheugen onthouden; endpoint `AfspraakReis`) · "+ Notitie" · Ctrl+Enter bewaart. Er is **geen vinkje "Deelnemers uitnodigen"** meer: het ontwerp maakt de keuze van deelnemers zelf de uitnodiging. `IGraphIngang.MaakAfspraakAsync(gebruiker, NieuweAfspraak)` (POST `/users/{id}/events`, vereist `Calendars.ReadWrite`) zet titel, tijd, plaats, Teams (`isOnlineMeeting`), herinnering, notitie (als tekst) en enkel de gekozen deelnemers op de afspraak. `OutlookAfspraakService.MaakAsync` valideert (titel, duur, project binnen bereik, adressen, hoogstens 25 uitnodigingen), maakt de afspraak en koppelt ze via `KoppelAsync` als er een project is; endpoint `AfspraakMaak`. Wijzigen in CPM loopt via de bestaande `AgendaWijzig`, wijzigen in Outlook is meteen zichtbaar omdat de agenda live gelezen wordt. Wat het ontwerp toonde en er niet is: "een nieuw adres wordt bewaard voor de volgende keer" (de recente plaatsen komen uit je afspraken van de voorbije maand) en een rijtje "recente" adressen uit CPM zelf.

**Keuzerondje en keuzekaart (nov. 2026).** Projectbreed component voor een gewone `<input type="radio">` met de huisstijl uit de design-handoff ("Keuzerondjes"). *Opt-in*: de klasse staat op het `<label>` rond de input, zodat radio's met eigen opmaak (segmentknoppen, `.bw-start`, kaarten met verborgen input) ongemoeid blijven; CSS in `wwwroot/css/gl-v2/forms.css`. **A · rondje met label:** `<div class="gl-v2-radio-group" role="radiogroup"><label class="gl-v2-radio"><input type="radio" name="…" value="…" /><span>Tekst</span></label>…</div>`. **B · keuzekaarten, wanneer elke optie uitleg nodig heeft:** `<div class="gl-v2-radio-cards"><label class="gl-v2-radio-card"><input type="radio" … /><span><b>Titel</b><small>Uitleg</small></span></label>…</div>` (gekozen = groene rand 1,5 px en lichtgroen vlak `#EEF3EA`). Rondje 18 px, rand 1,5 px `#9AA898`, binnenste stip 8 px in `--gl-v2-primary`; hover en gekozen kleuren de rand groen, `:focus-visible` geeft een ring van 3 px (`rgba(0,83,45,.18)`), uitgeschakeld is `#F2F5EF` met rand `#C9D1C5`; het label wordt vet (600) als het gekozen is. De radio's blijven gewone formuliervelden: een label zonder rondje of een eigen kleur per pagina bestaat niet. Een keuze tussen twee of drie korte opties in een modal (afzender in `_ModalSendQuoteV2`, "Kopie als" in `_ModalCopyChangeOrderV2`) blijft een `.gl-v2-segmented is-fill` met radio's erin; het rondje is voor lijsten waar elke optie een eigen regel of uitleg heeft. Nieuwe keuzes tussen enkele opties gebruiken dit component; `.gl-v2-segmented` blijft voor filters en keuzes in een balk.

**Keuzekaarten in gebruik (nov. 2026).** Variant B (`.gl-v2-radio-cards` + `.gl-v2-radio-card`) staat in *Berekening afdrukken* (Versie), *Nieuwe betalingsgroep* (Vertrek van) en *Factuur versturen* (Kanaal; icoon staat in de `<b>`, een eventuele pil "Niet beschikbaar" ook). Variant A (`.gl-v2-radio`) staat bij de bronlijst van de nieuwe betalingsgroep en in de kaart "Startpunt" van het nieuwe budget; daar blijft de kaart (`.bw-start`) het omhulsel omdat de keuzelijsten van de kopie niet in het `<label>` mogen. *Welke eenheden* en *Opmaak* bij Verkoop zijn `.gl-v2-segmented is-fill`.

## Terugkerende facturen (design-handoff punt 49 en 50, `CRM Terugkerende facturen.dc.html`, nov. 2026, migratie 133)

Eén schema zet bij elke factuurdatum een concept klaar. Alle rekenregels staan in `ServiceCore/Invoicing/RecurringScheduleCalculator.cs` (datums, weekend en feestdagen, periode, variabelen, indexering; getest in `ServiceCore.Tests/RecurringScheduleCalculatorTests.cs`); het klaarzetten, pauzeren, hervatten en stopzetten in `RecurringInvoiceService`. `RecurringInvoiceHostedService` loopt elk uur. De controllerlogica staat in `InvoicesController.Recurring.cs`, de views in `Views/Invoices/Recurring/` (functiemap `Recurring` in `CustomViewLocationExpander`), de opmaak in `css/gl-v2-invoices-recurring.css` (namespace `gl-v2-ri-*`).

**Schakelaar Facturen / Terugkerend (50a/50b).** Zelfde pagina, geen extra menu: `_RecurringSwitchV2` is een `.gl-v2-segmented` met gewone links (`?view=recurring`) en een telling per tab (`.gl-v2-ri-count`). Hij staat links in de `.gl-v2-toolbar-card`, ook als er nog geen facturen zijn. De topbarknoppen wisselen: *Instellingen* en *+ Nieuw schema* in plaats van Boeken, Nieuwe factuur en export.

**In de lijst met facturen.** Een factuur uit een schema krijgt naast de klantnaam het label `.gl-v2-ri-tag` (↻ + "Coördinatie · dec") dat naar het schema linkt. Een concept uit een schema is een gewone Proforma met de pil `.gl-v2-ri-pill.is-review` ("Ter controle") in de statuskolom en een crème rij (`tr.gl-v2-ri-review`). Het label en de koppeling staan op `Invoices` (kolommen `RecurringScheduleId`, `RecurringOccurrence`, `RecurringLabel`, `RecurringPeriodText`); er is geen aparte lijst voor concepten.

**Overzicht (50b).** `.gl-v2-table-card` met `.gl-v2-pill`-filters (Alle, Actief, Nog niet gestart, Concept, Gepauzeerd, Gestopt), een uitgebreide waarschuwingskaart `.gl-v2-notice-expanded.is-warning` (25b, geen paginabalk: ze raakt enkel dit overzicht; knop "Toon in Facturen" rechts naast titel en tekst) als er concepten klaarstaan, en een gewone tabel `.gl-v2-ri-table` die in de browser gefilterd wordt (geen DataTables: enkele tientallen rijen). Statuspillen: groen = actief of betaald, goud = ter controle, blauw = nog niet gestart of open, grijs = gepauzeerd, concept of stopgezet.

**Zijpaneel Instellingen (50c).** `.gl-v2-ri-panel` schuift van rechts (zelfde patroon en z-index als het help-zijpaneel, 520px, op gsm volledig scherm). Keuzekaarten zijn `.gl-v2-radio-card`, de schakelaars `GlV2ToggleSwitch`. Het zijn de standaardwaarden voor nieuwe schema's van het facturatiebedrijf (`RecurringInvoiceSettings`); lopende schema's behouden hun waarden. *Automatisch nummeren en versturen* staat uitgeschakeld: die optie bestaat nog niet, het CRM zet altijd een concept klaar.

**Schemadetail (50d).** `.gl-v2-section-card`s (Schema, Lijnen, Aangemaakte facturen, Komende, Geschiedenis), `.gl-v2-notice-expanded` voor "Concept staat klaar", "Indexatie wacht op bevestiging" en "Gepauzeerd", status als `.gl-v2-badge` in de topbar. Pauzeren, Nu factuur maken en Bewerken staan bovenaan, stopzetten onderaan (rode tekstknop). Bevestigingen zijn TYPE 1 (`_BevestigModal`); Hervatten met gemiste periodes heeft een eigen TYPE 1 met twee uitkomsten.

**Nieuwe factuur (49a/49c).** Dezelfde `CreateV2`: in stap 2 staat bovenaan *Soort* (keuzekaarten Eenmalig / Terugkerend). Bij Terugkerend vervalt de factuurdatum (de betaaltermijn blijft) en verschijnen de blokken *Schema* en *Telkens als het zover is*; stap 4 heet dan *Controleren / schema activeren*. De planning rechts en het voorbeeld van de komende facturen in stap 3 komen van de server (`RecurringPlanV2`), met dezelfde regels als bij het echt klaarzetten, zodat het scherm nooit anders rekent dan het schema. Variabelen: `{maand}`, `{jaar}`, `{kwartaal}`, `{periode}`, `{volgnr}`. Per lijn: *Elke factuur / Enkel de eerste* en *Geïndexeerd*. `gl-v2-invoices-recurring-create.js` hangt zich via `window.GlV2InvoiceCreateHooks` aan `gl-v2-invoices-create.js`.

**Bewuste keuzes.** (1) De index (gezondheidsindex, consumptieprijzen) wordt niet opgehaald: de gebruiker vult het percentage in, ook pas bij het bevestigen. (2) De eerste factuur moet vandaag of later zijn, zodat er geen reeks oude concepten ontstaat. (3) Een schema bestaat uit vrije lijnen: geen creditnota's, schijven of offertes. (4) Concepten worden nooit automatisch genummerd of verstuurd. (6) De facturenlijst (gl-v2) laadt enkel het gekozen boekjaar (`?bookyear=`, "alle" = alles; `GetByCompanyAsync(…, from, to)`): de teller bij Facturen telt dat boekjaar en de boekjaarkeuze herlaadt de pagina. (7) Een schema verwijderen mag wie verwijderrechten heeft, in elke status; de facturen blijven staan zonder koppeling. Een stopgezet schema kan opnieuw geactiveerd worden. (9) Gezondheidsindex (migratie 135): `HealthIndexService` haalt de Statbel-JSON (laatste 13 maanden, vier basisjaren) op de laatste dag van de maand op, bewaart alles (de historiek groeit) en het CRM rekent met basis 2013 = 100. Nieuwe prijs = basisprijs × index van de maand vóór de laatste indexatiedatum ÷ index van de maand vóór de startdatum (of de zelf ingevulde basisindex). Is die index nog niet gepubliceerd, dan wacht het concept en komt er een waarschuwingskaart op het schemadetail. Mislukt het ophalen, dan gaat er maximaal één keer per dag een e-mail naar `HealthIndex:AlertEmail` (standaard niels.lataire@groupln.be). Consumptieprijzen en vast percentage blijven met een zelf ingevuld percentage werken. (8) Een concept uit een schema verwijderen vraagt in de TYPE 1-bevestiging met keuzekaarten: terug in het schema (enkel de laatst aangemaakte factuur) of definitief verwijderen (periode vervalt). (5) Het teken ↻ is `ph-arrows-clockwise`.



## Inhoudingsplicht gl-v2 (design-handoff 57, "Menu en toast design updates – CRM Inhoudingsplicht.html")
Gebouwd 09/11/2026, niet browser-getest, migratie `138_InhoudingsplichtLijstnaam.sql` (kolom `BatchName`) vóór app-start. Pagina `Inhoudingsplicht/IndexV2.cshtml` (Facturatie → Inhoudingsplicht, recht Facturatie; schrijven via `HasWrite(Invoicing)`), HelpScreenId `inhoudingsplicht`, artikel `HelpContent/facturatie-wijzigingen/inhoudingsplicht-controleren.md`.

**Opbouw.** Twee kolommen (`.gl-v2-ip-grid`, rechts 400px sticky): links kaart "Aannemers kiezen" (bron-segmented `.gl-v2-segmented.is-sm` Actieve werven · Laatste 12 maanden · Alle leveranciers, zoekveld, werf-chips `.gl-v2-ip-chip`, tabel met `.gl-v2-check`, textarea "Extra btw-nummers"), rechts "Te controleren" (naam van de lijst, gekozen aannemers, extra nummers met chip Nieuw/Ongeldig, waarschuwing "had bij de vorige controle inhoudingsplicht", knop "Controleer en bewaar (n)"). Eronder "Eerdere controlelijsten" met zoekveld en "Opnieuw selecteren" (`Index?herhaal=<batchId>`, server vinkt aan en zet de rest bij de extra nummers, naam + " (herhaling)"). De uitslag opent in een zijpaneel (`.gl-v2-ip-drawer`, gevuld door `Inhoudingsplicht/Paneel` → `_ListPanelV2.cshtml`; na het bewaren `Index?open=<batchId>`).
**Gegevens.** `FillSuppliersAsync`: leveranciers = `CompanyInfo` met `!IsCustomer && IsActive`; werven uit contracten en facturen (factuur via `CompanyId` of het contract); "actief" = project in Uitvoering; laatste factuur = max `IncommingInvoices.Date`; laatste controle via `IRetainmentCheckService.GetLastChecksAsync` (huidige omgeving, ook mislukte). Filteren, aanvinken, het overzicht en het parsen van de extra nummers zijn client-side (`wwwroot/js/gl-v2-inhoudingsplicht.js`); de server parst opnieuw (`ParseExtra`, dezelfde regels: BE + 9/10 cijfers of buitenlands `XX…`) en slaat ongeldige over.
**Paginering van de aannemerstabel.** 10 rijen per pagina, footer in dezelfde vorm als de DataTables-footer elders (`.gl-v2-ip-pager`: info "1–10 van 42" links, 28px vierkante knoppen ‹ 1 2 … ›, actieve knop primary). Bewust geen DataTable: de rijen staan in een formulier en DataTables haalt rijen buiten de huidige pagina uit de DOM, waardoor hun aangevinkte vakjes niet meegestuurd worden. Eigen paginering in `gl-v2-inhoudingsplicht.js` (`applyFilters(keepPage)`) verbergt enkel rijen (`hidden`); alle rijen blijven in de DOM. Filter/bron/zoekopdracht → terug naar pagina 1; aanvinken/weghalen houdt de pagina. "Alles selecteren" in de kop vinkt alle gefilterde rijen aan, ook op andere pagina's. Footer verborgen bij ≤ 10 rijen.
**Bewijs blijft volledig.** Per onderneming bewaard (migratie 137): consultatiereferentie, BelGov-trace-id, ruw RSZ-antwoord (JSON), CheckedAt/By, omgeving; nieuw: lijstnaam. Het zijpaneel toont per onderneming referentie + trace-id (+ attest fiscus) en de geldigheid; "Bewijs (PDF)" = de afdrukbare `Details`-pagina, "Bewijs (JSON)" = `Bewijs` met het volledige antwoord. Percentages komen uit het RSZ-antwoord (niet vast 35/15 zoals in het ontwerp). Een geplakt nummer van een bestaande leverancier krijgt diens naam in de lijst.
**PDF (design-handoff punt 35s, "Controlelijst inhoudingsplicht").** `Documents/GlV2/InhoudingsplichtDocumentV2.cs` (A4 staand, standaard gl-v2-kop/-banden): kicker INHOUDINGSPLICHT, titel Controlelijst, datum; gegevens van de controle (naam indien gegeven, gecontroleerd op, door, bron, lijst-ID, trace-ID's) + OPDRACHTGEVER rechts (72mm); kader "Testomgeving" + diagonaal watermerk TESTGEGEVENS enkel bij een controle uit de simulatie; samenvatting via `GlV2PdfComponents.Fiche` (nieuwe parameter `waardePunten`, hier 12); tabel per onderneming met vaste kolommen in mm, kop herhaalt, rij splitst nooit, referentie RSZ per rij en attest fiscus onder Fiscaal; blok "Bij betaling" (`VlakGroen`) met per onderneming de te houden percentages en wie ze krijgt; wettelijke vermelding tegen de voet (`Extend().AlignBottom().ShowEntire()`); eigen voet (adres · lijst · "Afgedrukt dd/MM/yyyy door … · x / y"). De basisklasse kreeg een `Watermark`-eigenschap. Route `InhoudingsplichtController.Pdf(id)`; knop "Bewijs (PDF)" in het zijpaneel en op `DetailsV2`. Opdrachtgever = het als "externe standaard" gemarkeerde facturatiebedrijf (`ChangeOrderPdfBuilder.BuildGlV2CompanyForDefaultAsync`, de controle hangt niet aan één project), met de gewone terugval uit `GlV2PdfCompanyOptions`. Visueel getest met voorbeelddata (1 en 3 pagina's); niet met echte RSZ-data.
**Bewust anders dan het ontwerp.** Het logo is groter dan de 16mm-plaatshouder (de standaardkop van alle gl-v2-documenten, 28mm); sorteren op inhoudingsplicht → mislukt → rest, daarbinnen op naam; "Door" toont `CheckedBy` zoals bewaard; statuschips in de app zijn `.gl-v2-badge` (is-positive/-blocked/-neutral/-attention/-info) i.p.v. eigen kleuren.


## Zoekvak in de topbalk — `@section TopbarSearch` (design-handoff 42a + 42m, Nacalculatie "Factuur zoeken")
Gebouwd 10/11/2026, niet browser-getest. Een optioneel zoekvak in de topbalk dat iets **zoekt en opent**, los van een filter in de pagina zelf (Nacalculatie heeft er twee: dit vak zoekt een factuur, "Zoek categorie of activiteit" in de tabel filtert de categorieën; twee taken, twee plaatsen).

**Shell.** `_LayoutV2.cshtml` rendert `@section TopbarSearch` (optioneel, zelfde `IsSectionDefined`-patroon als `PageTitleBadges`) in `.gl-v2-topbar-search`, tussen titel/badges en de spacer. Boven 1440px flexibel tot 460px naast de titel; onder 1440px een eigen strook onder de topbalk (zelfde techniek als `.gl-v2-topbar-badges`: `flex: 1 0 100%`, `order: 20`, negatieve marge). Het vak zelf is het gewone `.gl-v2-field > .gl-v2-field-box > .gl-v2-field-input` (type `search`, `role="combobox"`).

**Suggestielijst.** `position: fixed` (niet afgeknipt door de topbalk), 620px breed (op telefoon 8px marge links en rechts), `z-index: 99997`, radius `--gl-v2-radius-md`, dezelfde schaduw als de keuzelijsten. Opbouw van boven naar onder: kop **Zoekt op** met chips (Nummer · Leverancier of categorie · Datum · Bedrag) · koprij "Beste 6 van N facturen" · max. 6 rijen (icoon, leverancier met gemarkeerde treffer, nummer in mono, datum · intern nummer, rechts bedrag en type-badge) · groep **Leveranciers** (enkel als een woord op een leveranciersnaam past; "alle facturen →") · **Probeer**-chips (enkel bij een leeg vak, met echte voorbeelden uit het project) · **Niets gevonden** met uitleg i.p.v. een lege illustratie · voet met "Alle N resultaten" en de toetsenhints (↑↓ kiezen, ↵ openen, Esc sluiten; verborgen op telefoon). Leeg vak = recent geopende facturen (per project in `localStorage`) + voorbeelden.

**Gedrag.** Geen knop "Zoeken": na 1 teken (140 ms debounce) verschijnen de beste 6. De bovenste is voorgeselecteerd, ↵ opent ze, ↑↓ kiest, Esc sluit (nogmaals Esc wist het vak), Tab sluit. Selecteren gebeurt op `mousedown`, anders verliest het vak zijn focus vóór de klik. Treffers in naam en nummer staan in `<mark>`; een datum of bedrag waarop gezocht werd staat vet.

**Slim zoeken (server).** `ProjectenController.RecalculationInvoiceSearch(projectid, q, take)` (`ProjectenController.RecalculationSearchV2.cs`) parst elk woord: `202630` of `F26/0861` = nummer (intern of van de leverancier, leestekens genegeerd) · `demeyer` = leverancier of categorie/activiteit · `10/2026`, `okt`, `21/10` = datum · `€ 7.670` of `7670,00` = bedrag (afgerond op € 1) · een los getal zoekt nummer **én** bedrag · `2026` zoekt het jaar. Combineren mag, elk woord moet ergens passen. Bedragen zijn excl. btw (`NetAmount`, anders `Price`); een creditnota is negatief. Type per factuur uit de eerste factuurlijn: Contract · Meerwerk algemeen · Meerwerk klant · Geen contract (zelfde kleuren als 42b/`gl-v2-badge`).

**Bewust anders dan het ontwerp.** "Intern nummer" is `OctopusDocumentSequenceNr`, anders het Id van de factuur (het ontwerp noemt geen bron). Een klik op een leverancier toont al haar facturen in dezelfde lijst (de tabel filteren op leverancier kan pas als de overzichtstabel een leverancierdimensie heeft). "Alle N resultaten" breidt de lijst uit tot 25; een aparte resultatenpagina is er niet. Facturen van een ander project staan er niet in (de uitleg bij "Niets gevonden" zegt dat).

**Bestanden.** `Views/Projecten/Contracts/RecalculationV2.cshtml` (sectie + `ViewData["CoachmarkPageKey"]`), `wwwroot/css/gl-v2-projecten-recalculation-search.css` (`gln-nc-fs-*`), `wwwroot/js/gl-v2-projecten-recalculation-search.js`, topbar-regels in `gl-v2-shell.css` (`.gl-v2-topbar-search`), coachmark `Projects.Recalculation.InvoiceSearch`, help-artikel `HelpContent/projecten/nacalculatie-lezen.md` (sectie "Een factuur zoeken").


## Coachmarks — design-handoff punt 58 (`design-handoff/Menu en toast design updates – CRM Coachmarks.html`)
Herwerkt 10/11/2026 (`wwwroot/css/coachmarks.css`, `wwwroot/js/coachmarks.js`), niet browser-getest. Een coachmark toont een nieuwe of verborgen functie. Los te houden van een **tooltip** (donkere inkt `#1F2A1E`, enkel hover/focus), een **popover** (wit, met inhoud of acties) en een **toast** (donker, na een actie): een coachmark moet verschillen van wat al op het scherm staat en blijft toch in de huisstijl, daarom **groen**.

**Anatomie (58a).** Bubbel `clamp(280px, 30vw, 320px)`, radius 12, padding 14/16, achtergrond `#00532D`, schaduw `0 2px 6px rgba(0,40,20,.18), 0 24px 48px -16px rgba(0,40,20,.55)`. Pijl 12 × 12, 45° gedraaid, wijst naar het midden van het doel (minstens 16px van de hoek, `--gl-cm-arrow`), afstand tot het doel 10px. **Kicker** `NIEUW` (goud `#E9D3A6` op inkt `#1F2A1E`, Plex 700 9,5px, letter-spacing .12em) of in een rondleiding "2 VAN 3" (lichtgroen `#D6E5CC`, zonder vlak). **Titel** Plex 600 14px wit, max. 5 woorden, zegt wat je kan doen ("Facturen zoeken", niet "Wist je dat…"). **Tekst** Plex 450 12,5/1,55 `#E4EEDD`, max. 2 zinnen met één concreet voorbeeld in **vet** (`**…**` in de definitie) of een sneltoets; geen uitroeptekens, geen emoji. **Knoppen**: primair wit met groene tekst (32px hoog), secundair als tekst (Overslaan, Vorige), sluiten (×) altijd rechtsboven.

**Drie varianten (58b).** (1) *Hotspot*: pulserende gouden stip (`#C9A96E`, 12px, witte rand) op iets nieuws; een klik opent de coachmark; max. 2 per pagina; weg na één keer openen of 14 dagen. **Nog niet gebouwd.** (2) *Coachmark, één tip*: geen overlay; klik buiten of Esc sluit; primaire knop "Begrepen". (3) *Rondleiding, 3 tot 5 stappen*: overlay met spotlight op het doel, Overslaan · Vorige · Volgende, laatste stap "Klaar", enkel voor een nieuwe module of grote wijziging (een definitie met `SequenceKey` en oplopende `StepIndex`). *Met beeld* (268 × 120, voor een handeling) is nog niet gebouwd.

**Plaatsing (58c).** Voorkeur onder → boven → rechts → links; `coachmarks.js` kantelt vanzelf als de bubbel buiten het venster zou vallen. Rechts voor iets in de rail of het dossiermenu, links voor de zijkolom of rechts in de topbalk. **Spotlight** (enkel rondleiding): overlay `rgba(31,42,30,.45)` met uitsparing, 6px marge, radius 10, gouden rand 2px `#C9A96E` + gloed 4px, `pointer-events: none` (het doel blijft klikbaar), schuift 250ms. **Telefoon** (<576px): geen bubbel met pijl maar een bottom sheet (radius 16 16 0 0), het doel omkaderd (gouden rand) erboven.

**Regels (58e).** *Wanneer:* hotspot voor iets nieuws of verplaatst; coachmark voor één niet-voor-de-hand-liggende handeling; rondleiding enkel bij een nieuwe module of grote wijziging. *Wanneer niet:* niet voor uitleg die in het scherm hoort (label, hulptekst, lege toestand), niet voor fouten (meldingskaders, punt 25), niet tijdens het invullen van een formulier of in een zijpaneel. *Eén tegelijk:* nooit twee coachmarks of coachmark + toast tegelijk. *Wanneer tonen:* na het laden, als de pagina rustig is (`coachmarks.js` wacht tot een open modal gesloten is). *Onthouden:* per gebruiker gezien/gesloten/overgeslagen (`UserCoachmarkState`); sluiten = weg. *Toetsenbord:* `role="dialog"`, focus op de primaire knop, Esc sluit (rondleiding: overslaan), Tab blijft in de bubbel tijdens een rondleiding, het doel krijgt `aria-describedby` naar de tekst. *Beweging:* enkel de hotspot pulseert, de spotlight schuift 250ms; bij `prefers-reduced-motion` geen puls en geen schuiven.

**Niet gebouwd uit punt 58.** Hotspot-stip; "Met beeld"-variant; opnieuw bekijken via Help › Rondleidingen en terugzetten in Mijn profiel › Meldingen › Tips en rondleidingen; beheer van de tips als lijst in Instellingen › Website & app › Tips (titel, tekst, pagina, doel, start/einddatum, rollen). Tot dan staan de definities in `Models/Coachmarks/CoachmarkRegistry.cs`. De oudere definities daar (Issues, Invoices.Create, Projectleider-dashboard, Projecten/Detail) hebben nog langere teksten dan de regel van 2 zinnen; herschrijf ze wanneer je ze aanraakt.

**Techniek.** De bubbel hangt aan `<body>`, buiten `.gl-v2`: de `--gl-v2-*` tokens bestaan daar niet (zie "tokens-scope"), dus `coachmarks.css` gebruikt letterlijke waarden met de lettertype-tokens als terugval. Wijzigt het palet, dan moet dat bestand mee.

## Update 12/11/2026 — Punten afdrukken (design-handoff punt 40u)

Knop **Afdrukken** (`#pt-print`, op gsm via de snelactie `#pt-print-m`) opent een TYPE 2 formulier-modal (`.gl-v2-modal-form.gl-v2-pp-modal`, 720px; <1024px een bottom sheet) in plaats van de oude directe pdf.

- **Bestanden**: `Views/Projecten/Issues/Partials/_PuntPrintModalV2.cshtml`, `css/gl-v2-punten-print.css` (namespace `gl-v2-pp-*`), `js/gl-v2-punten-print.js`. De lijst-JS (`gl-v2-projecten-punten.js`) exposeert enkel `window.GlV2PuntenList` (applied/all/checked/statusFilter/filtersText).
- **Keuzes**: welke punten (huidige selectie met filters · alle open · aangevinkt), soort (puntenlijst A4 liggend · per aannemer A4 staand, groeperen vast · rondgang met afvinkvakje), groeperen (geen/aannemer/eenheid/fase), sorteren, opnemen (foto's, plannen met aanduidingen, historiek, afgesloten, interne notities in goud + waarschuwing). Voorbeeld rechts met geschat aantal pagina's.
- **Standaarden**: zijn er punten aangevinkt, dan staat "Aangevinkt" klaar; filter je op status Afgesloten of Alle, dan staat "Afgesloten punten" aan. Soort/groeperen/sorteren/opnemen worden per browser onthouden (localStorage `gl-v2-punten-print`, NIET de scope en NIET "afgesloten").
- **Server**: `ProjectsIssues/PrintPdf` (POST, antiforgery) → `IConstructionIssueReportService.GeneratePrintPdf(projectId, ConstructionIssuePrintOptions)` (`ServiceCore/ConstructionIssueReportService.Print.cs`, QuestPDF). De pagina haalt de pdf op via fetch: **Afdrukken** zet hem in een verborgen iframe en roept `print()` aan, **Download PDF** bewaart hem. De ids worden server-side beperkt tot het project; zonder "Afgesloten punten" valt alles met status Afgesloten/Opgelost weg. Interne notities = `ConstructionIssueHistory.IsInternal` met een commentaar; berichten enkel met "Historiek en opmerkingen".
- **Oude `DownloadPdf`** (vaste kaartlayout, `GenerateReportPdf`) wordt door de lijst niet meer aangeroepen; `GenerateReportPdf` zelf blijft in gebruik voor het versturen naar aannemers en het portaal.
- **Help**: `HelpContent/punten-verslagen/punten-afdrukken.md` (screen `issues-index`).

### Update 12/11/2026 — ChangeOrderDetailV2: foutoverzicht + omschrijving optioneel
- **Foutoverzicht**: `Projecten/ChangeOrderDetailV2` draait op het gedeelde foutoverzicht (punt 24, zie de verplichte regel daar). `_ErrorSummaryV2` is het eerste kind van `#gl-v2-co-root`; `gl-v2-projecten-changeorderdetail.js` roept `GlV2ErrorSummary.init` aan. De klant · eenheid draagt `data-gl-v2-required` (enkel zolang het een keuzelijst is). Bij verzenden of omzetten komen de regels-controles als validators in de lijst: minstens één regel, een leverancier zonder regels, regels op "controleer", facturatieplan niet 100 %. De oude toasts "Nog niet compleet" en "Nog niet te verzenden" zijn weg; de waarschuwingstoasts "Nog geen leverancier" en "Geen contract" blijven, want die blokkeren niets.
- **Server-vangnet**: `ChangeOrderDetailV2Save` bewaart een geweigerde opslag (geen klant, ondertekend, verzonden, omgezet) met `AddFormError` in `TempData["GlV2FormErrors"]`; de GET-actie zet die terug in `ModelState`. Het ingelezen-offerte-scherm (20c) heeft geen foutoverzicht en houdt zijn toast.
- **Omschrijving voor de klant is optioneel**: `SendProblem` vraagt ze niet meer, de omzetmodal (`_ModalConvertQuoteV2`) heeft geen verplicht-sterretje meer, beide velden zeggen "optioneel". Leeg blijft leeg op de offerte-pdf en de factuur.
- **Regels en totalen op elke breedte (12/11/2026)**: in de lijnen- en kaartvorm (container `co-rows` ≤ 1080px) zijn label en bedrag van de totaalrijen de eerste en de laatste cel (`td:first-child` / `td:not(:first-child)`), niet `[colspan]`: de bedragcel heeft zelf een colspan en werd als label links uitgelijnd. De 20px opvulling van de eerste/laatste cel in de tabelvorm wordt in de lijnen- en kaartvorm op 0 gezet (de rij heeft zelf opvulling), anders sprongen omschrijving en totaal 20px in. Het totalenblok onder de groepen (`.gl-v2-co-totals-scroll`, 17px) staat op dezelfde rechterrand als dat in de groepskaart (16px + 1px rand), op elke breedte; de 10px-versmalling van `.gl-v2-co-groups` onder 560px is weg omdat ze die rand liet verspringen.
- **Verplicht op een offerte of wijzigingsopdracht (12/11/2026)**: klant · eenheid, onderwerp en minstens één regel met een omschrijving en een prijs > 0 (client: `data-gl-v2-required` + validator, ook bij gewoon opslaan; server: vangnet in `ChangeOrderDetailV2Save`, niet voor 20c). Het verplicht-sterretje is de gedeelde `.gl-v2-field-req`.


## Tabelstatus onthouden — VERPLICHT voor elke lijst met filters (13/11/2026)

**Regel.** Elke gl-v2-lijst of -tabel met filters, zoekveld of sortering onthoudt zijn toestand: filters, zoekterm, sortering en pagina. Gebruiker doet een wijziging (bulkactie, formulier) of opent een detail en gaat terug: de lijst staat er weer zoals hij hem achterliet. Zonder dit moet hij telkens opnieuw filteren, en dat is de meest gehoorde ergernis bij lijsten (Punten, 13/11/2026).

**Wanneer toepassen.** Bij elke nieuwe lijst met filters of zoekveld, **en** bij elke bestaande lijst die je aanraakt (wijzigen, fixen, restylen). Omgezet op 13/11/2026: Punten, Klanten, Leveranciers, Contacten (project), Contracten (project), Klanten in een project en Dossiers (`dossiers.js`, enkel waar de module geladen is, dus gl-v2). Elke nieuwe of aangeraakte lijst met filters volgt hetzelfde. Nooit een tweede, pagina-eigen bewaarmechanisme schrijven.

**Hoe: projectbrede module.** `wwwroot/js/gl-v2-table-state.js` (`window.GlV2TableState`, geladen in `_LayoutV2` na `gl-v2-shell.js`). De pagina houdt haar eigen filterlogica en geeft de module enkel twee dingen: hoe haar toestand eruitziet en hoe ze terug te zetten is.

```js
var state = GlV2TableState.attach({
    table: dataTable,                                   // DataTables API-object, al aangemaakt
    collect: function () { return { q: search.value, f: { /* enkel filters die niet op standaard staan */ } }; },
    restore: function (s) { /* zoekterm en filters terugzetten, bv. via je bestaande setFilter(k, v) */ }
});
// ... eerste draw + paginagrootte instellen ...
state.finish();                                          // springt naar de bewaarde pagina en schakelt het bewaren in
```

- **Opslag**: `sessionStorage`, sleutel `gl-v2-table-state:` + pad (dus per project en per pagina), enkel in de huidige browsertab. Onbeschikbare of kapotte opslag wordt stil genegeerd: de lijst werkt dan gewoon met de standaardwaarden.
- **Volgorde**: `attach` zet de sortering terug en roept `restore` aan vóór de eerste draw; tijdens het terugzetten wordt niets opnieuw bewaard. `finish()` komt pas ná de paginagrootte (`syncPageLength`), want de pagina springen kan pas als het aantal pagina's vaststaat. Bestaat de bewaarde pagina niet meer (minder rijen), dan blijft de lijst op pagina 1.
- **"Filters wissen"** en het verwijderen van een chip gaan via dezelfde `setFilter`, dus ook dat wordt bewaard.
- **Niet bewaard**: selectie van rijen, geopende filterpanelen. Gebruik de module niet voor toestand die de gebruiker niet verwacht terug te zien, zoals een open bevestigingsvenster.
- **Controle bij oplevering van een lijst**: filter, open een detail, ga terug (terugknop én kruimelpad), doe een bulkactie: filters, sortering en pagina staan er nog. Kies "Filters wissen": de lijst start weer op standaard.

Eerste gebruiker: `gl-v2-projecten-punten.js` (Projecten/Issues). Help-artikels over een lijst hoeven hier niets over te zeggen, tenzij er een uitleg over "Filters wissen" staat.


## Kaart die actie vraagt: `.is-alert` (13/11/2026)
De kaart "Vraagt actie" (Projecten/Detail en Contract/Detail) heeft een lichtrode achtergrond zodat ze opvalt tussen de neutrale kaarten. Het is een projectbrede modifier in `css/gl-v2/page.css`: `.gl-v2-section-card.is-alert` (ook op `.gl-v2-card`), kleur = het bestaande token `--gl-v2-danger-tint` (#F8EBEB), scheidingslijnen binnen de kaart `rgba(139, 42, 42, .12–.14)`. De gekleurde bovenrand (`has-items` warning, `has-urgent` danger) blijft. Elke nieuwe kaart die iets vraagt van de gebruiker gebruikt `.is-alert`; geen eigen rode tint per pagina. Binnen zo'n kaart: iconchip op `--gl-v2-surface` (wit), hover op een rij `rgba(139, 42, 42, .06)` (niet het groene `--gl-v2-hover-tint`), en de scrollschaduw van een scrollende lijst gebruikt de kaartkleur i.p.v. wit.


### Update 13/11/2026 (punt 60): Projecten/Detail "Vraagt actie" in drie toestanden
De kaart op Projecten/Detail volgt nu design-handoff punt 60 en gebruikt niet meer `.is-alert` (die modifier blijft voor Contract/Detail). Eigen klassen `gl-v2-pd-attention-card` en `gl-v2-pd-att-*` in `css/gl-v2-projecten-detail.css`.
- **Rood** (er is iets dringend): rode kopband (`--gl-v2-danger`), kaart in de tint #FBF1F1 met ring #D9A5A5, regels als witte kaartjes. **Goud** (`.is-calm`, enkel aandacht): kopband `--gl-v2-warning`. **Groen** (`.is-ok`, niets open): één smalle regel met groene rand, geen kopband.
- De groepen heten **DRINGEND** en **AANDACHT** (voorheen "Actie vereist" en "Op te lossen"). De kop toont het totaal en twee pillen met de aantallen.
- Het filter per categorie is een segmentbediening op de kopband (`.gl-v2-pd-chips`, knoppen `.js-gl-v2-pd-chip`, `aria-selected`). Een knop met pijl klapt de kaart in tot één regel met een samenvatting.
- Drie of meer meldingen van hetzelfde type en dezelfde categorie worden een bundel (`.gl-v2-pd-att-bundle`) die openklapt tot hun regels.
- De tinten #FBF1F1 en #D9A5A5 zijn nog geen tokens. Zet ze in `gl-v2-tokens.css` zodra een tweede pagina ze nodig heeft.
- Niet gebouwd: de directe acties per regel uit 60a (Herinnering sturen, Nieuwe datum, Alle 3 koppelen). Elke regel opent het bijhorende scherm via de pijl.


## Projecten/Planning — bouwplanning (design-handoff `CRM Planning` 59a–59c, nov. 2026)

Takenlijst en Gantt naast elkaar, taken en fases met een duur in werkdagen en voorgangers (FS/SS/FF/SF met wachttijd, ook negatief); een wijziging schuift alles mee.
Status, beslissingen en wat nog volgt: `E:\TFS\PLANNING_VOORTGANG.md`. **Migraties `_migrations/144_BouwplanningUitbreiding.sql` én `145_MeerderePlannings.sql` vóór app-start** (zonder 145 faalt élke query op `PlanningSectie`).

**Bestanden.** `Views/Projecten/Planning/IndexV2.cshtml` · `Controllers/ProjectPlanningController.cs` (route `Projects/{projectId}/Planning`, permissiecode `Projects.Planning`, menu-item "Planning" in `Opvolging`) ·
`wwwroot/css/gl-v2-projecten-planning.css` + `wwwroot/js/gl-v2-projecten-planning.js` (namespace `gl-v2-pl-*`) · `ServiceCore/Planning/` (`WerkKalender`, `PlanningCalculator`, `PlanningService`) ·
`FacadeCore/Planning/PlanningDtos.cs` · help: `HelpContent/projecten/planning-*.md` (`screens: planning-index`). Tests: `ServiceCore.Tests/PlanningCalculatorTests.cs`, `PlanningServiceTests.cs`.

**Eén eigenaar per feit.** Fase = `PlanningSectie` (deelfases via `ParentSectieId`), taak = `PlanningTaak` (duur 0 = mijlpaal, werkelijk einde = `AfgerondOp`). `Startdatum`/`Einddatum` zijn BEREKENDE waarden (cache voor traject en dashboards), nooit invoer.
Start = `Project.StartDateConstruction`; de deadline oplevering wordt BEREKEND (`StartDateConstruction` + `ExecutionDays` in werkdagen, via `WerkKalender`), per klant enkel als `ClientAccount.ExecutionDays`/`StartDateConstruction` afwijkt.
`Project.DeliveryDate` is de effectieve oplevering, geen deadline. Een trajectmijlpaal volgt de planning via `Mijlpaal.BronBinding = PlanningTaak|PlanningSectie` (+ `BronRefId`): `TrajectRecalculationService.GeplandUitPlanning` zet de geplande einddatum in `DoeldatumBerekend`
(een handmatige `Doeldatum` blijft voorrang houden). De koppeling leg je in het taak- of fasepaneel (zie "Koppeling met trajectmijlpaal" hieronder).

**Werkkalender.** `ServiceCore.Planning.WerkKalender`: werkdag = ma–vr, geen feestdag/bouwverlof (`VacationDays`, bedrijf + project samen), geen verletdag (`BadWeatherDays` van het weerstation van het project; zonder weerstation geen verlet, met waarschuwing op Projectdetail en in het projectformulier).
Eén bron voor `ProjectService.GetFinalConstructionDay/GetWorkingDaysLeft/AddWorkDays/BusinessDaysUntil` én de planning, zodat deadline en planning nooit uit elkaar lopen.

**Commando-contract.** De pagina tekent alles uit één JSON-staat (`PlanningStaat`, in `#gl-v2-pl-config`). Elke wijziging = `POST …/Planning/Commando` met een `PlanningCommando` (`taakToevoegen`, `faseToevoegen`, `wijzig`, `verwijder`, `verplaats`, `basisVastleggen`, `verletMeetellen`, `herstel`),
antwoord = volledig herberekende staat + `verschoven` (rij-sleutels `t12`/`f3`) + `samenvatting` + `undo` (momentopname van de planning vóór de wijziging; "Ongedaan maken" stuurt ze als `herstel` terug). `ProjectPlanning.Versie` telt op; een verouderde versie geeft `conflict` en de pagina herlaadt.
Een cyclus wordt geweigerd (databasetransactie rolt terug). Voorgangers typ je als `5.1FS+3d; 4.2SS`; een verwijzing naar een fase telt voor al haar taken.

**Gantt-component (projectwijd).** `wwwroot/css/gl-v2/gantt.css` + `wwwroot/js/gl-v2-gantt.js`, `GlV2Gantt.render(el, model, {onOpen, onSelect})`: tijdschaal dag/week/maand, balken (taak, fase met haakjes, mijlpaal als ruit), voortgang, afhankelijkheidspijlen (FS/SS/FF/SF), weekends/verlof/verlet gearceerd,
vandaag- en deadlinelijn, basisplanning (grijze lijn), kritiek pad (rood gearceerd, niet enkel kleur), vastgepind (punaise), verschoven (gouden rand). Elke balk is een `<button>` met een volledige `aria-label`. De component tekent enkel de grafiek; rijen links zijn van de pagina en zijn precies `rowHeight` (34px) hoog.
Wordt via `@section PageStyle` geladen (niet in `_LayoutV2`).

**Koppeling met trajectmijlpaal (15/11/2026, ontwerp 59a).** In het paneel van een taak (binding 4) en van een fase (binding 5, bij Budgetlot) staat de keuzelijst "Koppeling met trajectmijlpaal". Opties = `PlanningStaat.TrajectMijlpalen`: mijlpalen van het project-niveau (`UnitId` null, status niet "niet van toepassing") met `BronBinding` null/0 (handmatig) of 4/5 (al planning); een mijlpaal die iets anders volgt (document, dossier, factuur …) staat bewust NIET in de lijst, want koppelen zou die bron overschrijven; de service weigert ze ook (`Koppel`). Een mijlpaal die al aan een andere taak hangt, toont "(nu aan 3.2 Dakbedekking)" en verhuist bij kiezen.
Eigen endpoint `POST …/Planning/Koppeling` (`PlanningKoppelCommando`, geen planningsversie, geen undo) met schrijfrecht op Planning ÉN op Traject (`CanLinkTraject`; zonder dat recht is de keuze verborgen). De koppeling zit aan de trajectkant (`Mijlpaal.BronBinding/BronRefId`, historiek `Bijgewerkt`); na koppelen en na elke planningswijziging herrekent `HerberekenTrajectAsync` het Traject (enkel als er gekoppelde mijlpalen zijn), zodat `DoeldatumBerekend` meeschuift en een mijlpaal op Bereikt springt zodra haar taak/fase afgerond is. Een handmatige `Doeldatum` blijft voorrang houden en "bereikt" wordt nooit teruggedraaid. Een nieuwe taak heeft nog geen id: de keuze verschijnt enkel bij bewerken. Niet gebouwd: automatisch koppelen op `Mijlpaal.Code` (planningstaken hebben geen code).

**Scrollen en overzicht (15/11/2026).** Vanaf 768px vult de planningkaart de schermhoogte (`.gl-v2-pl > .gl-v2-pl-card { flex: 1 1 0; min-height: 440px }`, in de keten `.gl-v2-body.is-full-height` > `.gl-v2-content` > `.gl-v2-pl`); kop, meldingen en wijzigingsbalk nemen hun eigen hoogte, de kaart de rest.
Lijst en Gantt zitten in EEN scrollvlak (`#gl-v2-pl-scroll`, `overflow:auto`, `tabindex=0`): zo blijven beide koppen (`position:sticky; top:0`) en de lijst (`position:sticky; left:0`) staan en liggen de scrollbalken onderaan de kaart. **Een sticky kop werkt NOOIT binnen een ouder met `overflow:hidden` of een eigen `overflow-x:auto` zonder begrensde hoogte** (dat was de oorzaak van de kop die wegscrolde); gebruik `overflow:clip` waar iets moet blijven plakken (zoals `.gl-v2-gantt-h1`).
Maand-/jaarlabels plakken links naast de lijst (`--gl-v2-gantt-stick` = lijstbreedte, gezet via `--pl-list-w`); "vandaag" en "deadline" zijn vlaggen in de vaste kop met een lijn door de grafiek.
Lijstbreedte: versleepbare scheiding (`.gl-v2-pl-split`, ook pijltjestoetsen en dubbelklik voor compact), bewaard in localStorage (`gl-v2-pl-ui-{projectId}`, veld `listW`). Welke kolommen passen bepaalt een **container query op de lijst** (`container: pl-list / inline-size`; kolomklassen `c-dur/c-start/c-einde/c-vg/c-pct`), niet het scherm: ≥640px alles, <640 zonder voorgangers en %, <480 zonder duur, <340 zonder start.
Zoom: dag, week, maand en **Alles** (`scale:"alles"` + `fitWidth`: de hele planning in de breedte naast de lijst; de kopmodus volgt de pixelbreedte). Bij herteken en zoomwissel blijft de datum links in beeld (`dateAt`/`xOf`) en de verticale positie behouden. Vandaag en deadline tellen enkel mee in het bereik als ze binnen 90 dagen van de planning liggen, anders rekt de grafiek onnodig uit; de pagina opent op vandaag, of op het begin van de planning als vandaag buiten het bereik valt (knop **Vandaag** is dan uitgeschakeld).
Overzicht: rijmarkering over lijst en grafiek (`gantt.hover/select`), de grafiek vastpakken en slepen (enkel muis; aanraking scrolt zelf), **Volledig scherm** (`.is-fullscreen`, `html.gl-v2-pl-fs`, Esc sluit), aandachtspunten standaard dichtgeklapt op één regel, `scrollToKey` bij "Toon taak" en bij een rij kiezen. Gsm (<768px): enkel de lijst, de pagina scrolt zelf.

**Meerdere plannings per project (16/11/2026, stap 0 van het projectsjabloon; herwerkt 18/11/2026: planning los van de betalingsgroep, migratie `149_PlanningEenheden.sql` vóór app-start).** Een project heeft een **hoofdplanning** (geldt voor het hele project) en daarnaast plannings voor één of meer **eenheden** (`Units`: woning, appartement, gebouw) via de koppeltabel `BouwPlanningEenheid` (unieke index op `UnitId`: een eenheid zit in hoogstens één planning; `BouwPlanning.PaymentGroupId` blijft staan maar wordt niet meer gebruikt). Zo kunnen eenheden uit dezelfde betalingsgroep elk een eigen planning hebben (een schijf wordt per woning op een ander moment bereikt) of samen één planning vormen. In het planningspaneel kies je de eenheden met een lijst vinkjes (`.gl-v2-pl-eenheden`), in "Sjabloon toepassen" zijn de rijen de bestaande plannings (vullen of, na bevestiging, vervangen) en elke eenheid zonder planning (nieuwe planning, naam = naam van de eenheid). De staat levert `Eenheden` (`PlanningEenheidOptie`) en per planning `EenheidIds`/`EenhedenTekst`. **Importeren uit MS Project-XML (18/11/2026, design-handoff 59b):** knop "Importeren" naast Sjabloon opent de modal `#gl-v2-pl-imp` (`.gl-v2-pl-imp-modal`, stappen Bestand · Controle · Opties · Resultaat). Stap 1 en 2: POST `ProjectPlanningController.ImportControle` (multipart, antiforgery; enkel .xml, max. 10 MB, .mpp krijgt de uitleg "opslaan als XML") leest het bestand met `MsProjectXmlParser.Lees` en geeft `PlanningImportBestand` terug (niets wordt bewaard): samenvattingstaken met onderliggende regels worden fases, mijlpalen duur 0, uren worden werkdagen (`MinutesPerDay`), `LinkLag` (tienden van een minuut) wordt werkdagen, MSP-linktype 0/1/2/3 = FF/FS/SF/SS, MSP-beperking 2/3/4/5/6/7 wordt MoetBeginnenOp/MoetEindigenOp/NietEerderBeginnen/NietLaterBeginnen/NietEerderEindigen/NietLaterEindigen (ALAP wordt ASAP met melding), een voorganger naar een fase wordt wachten op al haar taken, een fase als opvolger geldt voor haar eerste taak, onbekende voorgangers en kringen vallen weg (melding per regel). Stap 3: doelplanning (nieuwe met naam en eenheden, of de huidige: toevoegen of vervangen met `GlV2Bevestig`) en startdatum (bestand · nieuw · niet aanraken). Daarna commando `importeren` (`PlanningCommando.Import` = `PlanningImportOpdracht`, de regels uit het voorbeeld komen terug; `PlanningService.Importeren`, in dezelfde transactie als de andere commando's: een kring in het resultaat draait alles terug; geen `undo`). Taken op niveau 1 zonder fase komen in een fase "Taken". Excel/CSV: later. Resources worden genegeerd.

**Uitvoerder (19/11/2026, migratie `150_PlanningUitvoerder.sql`):** `PlanningSectie.UitvoerderCompanyId` en `PlanningTaak.UitvoerderCompanyId` (verwijzen naar `CompanyInfo.CompanyId`, optioneel; een taak zonder eigen uitvoerder neemt die van haar (boven)liggende fase over: `PlanningRij.UitvoerderEffectiefId/UitvoerderNaam/UitvoerderGeerfd`). De staat levert `Uitvoerders` (bedrijven met een `Contract` in het project plus alle al gekozen). Keuzelijst "Uitvoerder (aannemer)" in het taak- en fasepaneel (commandovelde `uitvoerder`); ook in de momentopname. **Import-stap "Uitvoerders koppelen":** de parser leest `Resources`/`Assignments` (`PlanningImportRij.Resources`, `PlanningImportBestand.Resources`), `ImportControle` geeft alle bedrijven mee (`Bedrijven`), de JS stelt een koppeling voor op naamgelijkenis (`impSuggestie`) en stuurt `PlanningImportOpdracht.Uitvoerders` (resourcenaam → bedrijf) mee; niet-gekoppelde namen komen als "Uitvoerder (uit MS Project): …" in de notitie. Stappen van de importmodal nu: Bestand · Controle · Uitvoerders (alleen met resources) · Opties · Resultaat. **Betalingsschijven in de planning (19/11/2026, migratie `151_PlanningSchijfKoppeling.sql`):** tabel `PlanningSchijfKoppeling` (schijf, planning, taak of fase; gewone kolommen zonder FK naar planning/taak, verweesde koppelingen worden genegeerd en bij het volgende koppelen opgeruimd; FK naar de schijf met cascade). Service `KoppelSchijf` en `MarkeerSchijf` (`VulSchijven` vult `PlanningRij.Schijven` en `PlanningStaat.SchijfOpties`); endpoints `SchijfKoppeling` en `SchijfMarkeren` (laatste vraagt ook schrijfrecht op facturatie). Eenheden van een planning = gekozen eenheden (hoofdplanning: eenheden zonder eigen planning). Markeren slaat niet-verkochte eenheden of eenheden zonder bouwwaarde over, zoals de modal Schijf bereikt. UI: keuzelijst "Koppeling met schijf" in het taak- en fasepaneel, label `.gl-v2-pl-schijf` (groen bij klaar), aandachtsblok bovenaan en items in het rijmenu. **Betalingsgroep vast:** is één schijf van de groep gefactureerd, dan liggen aantal, naam en percentage van alle schijven vast (`PaymentGroupEditV2Vm.GroupInvoiced`, server-side check in `SavePaymentGroupV2`).

**Grens tijdens het slepen:** elke taakrij heeft `vroegsteStart`/`vroegsteDoor` uit de rekenmotor. De balk stopt daar (`begrensTaak`, `planFase`: wat begrensd is blijft staan, en wie erop wacht ook); een vastgepinde taak kent geen grens, een werkelijk gestarte schuift niet. Zo springt er na het bewaren niets terug.

**Meteen tonen, dan bewaren (03/12/2026):** `send(cmd, { voorlopig: fn })` past de rijen eerst lokaal aan en tekent; opdrachten gaan na elkaar naar de server (versie van de vorige). `serverRijen` bewaart de laatste serverstand: bij een fout verdwijnt enkel die wijziging. Tijdens het wachten de pil `.gl-v2-pl-opslaan`. Opvolgers rekent enkel de server. De fasebalk heeft een grijpvlak over de hele rij (`.gl-v2-gantt-grijp`).

**Voorgangers trekken (04/12/2026):** bij hover over een taakbalk twee bolletjes `.gl-v2-pl-knoop` (broers van de balk in `.gl-v2-gantt-body`, want de balk heeft `overflow:hidden`; een muntje schuift het rechtse bolletje op). Rechts = FS, links = SS. Tijdens het trekken `.gl-v2-pl-koppellijn`, doelrij met `.is-koppeldoel`/`.is-koppelfout`, uitleg in het sleeplabel, automatisch scrollen aan de rand. Enkel muis en pen; toetsenbord via het veld Voorgangers.

**Klikbare pijlen (04/12/2026):** `GlV2Gantt.render(..., { onLink })` legt over elke pijl een onzichtbaar breder pad `.gl-v2-gantt-linkhit` (hover kleurt de pijl). De planning opent daarmee het venster `#gl-v2-pl-vg` (soort, wachttijd, Verwijderen via `GlV2Bevestig`). Aanraakscherm: rijmenu › Voorganger trekken zet de bolletjes vast; `@media (pointer: coarse)` maakt bolletjes en pijlen groter.

**Meerdere rijen (59a punt 15):** vakje `.gl-v2-pl-sel` in de WBS-kolom, selectie in `gekozen{}`, balk `.gl-v2-pl-selbar`, een commando `selectie` (items + actie). **Conflict (59c):** `samenvoegen()` vergelijkt de ingevulde velden (`VELDEN`) en voert de opdracht opnieuw uit op de nieuwste versie; venster `#gl-v2-pl-cf`. **Tablet (punt 16):** lijst standaard 260 px (`@container pl-list (max-width: 299.98px)` verbergt Einde), knop `#gl-v2-pl-lijstbreed`.

**Fiche, alleen lezen, mailen:** `.gl-v2-pl-fiche` (450 ms hover op een balk, enkel muis), chip `.gl-v2-pl-ro` naast de titel zonder schrijfrecht, venster `#gl-v2-pl-am` bij Per aannemer (pdf via `PlanningAannemer.Filter`, verzenden via `IWerfMail`).

**Punt 69 (04/12/2026, branch planning-69, status in `docs/voortgang/PLANNING_69.md`):**
- Meldingen boven de planning: rood blijft uitgebreid; de rest is `.gl-v2-notice-compact.gl-v2-pl-mel` naast elkaar met een knop (`.gl-v2-pl-mel-a`). De server geeft `Kort` en `Actie` (`verlof`, `project`) mee.
- Wijzigingsmelding: donkere pil linksonder (`.gl-v2-pl-changebar`), weg na 8 s (blijft bij hover of focus); Ctrl+Z is de weg terug.
- Lijst: rijen 32 px, vakjes altijd zichtbaar. Gantt: week 4,5 px/dag met enkel even weeknummers, maand 2,2; weekends gearceerd vanaf 6 px/dag.
- Zijpaneel: groepen `.gl-v2-pl-groep`; blokjesveld `.gl-v2-pl-vchips` + `.gl-v2-pl-vchip` met `.gl-v2-pl-vadd` (voorgangers en schijven) boven een verborgen bronveld; voortgang `.gl-v2-pl-pctk`.
- Een opdracht enkel doorrekenen: `PlanningCommando.Proef` (transactie wordt teruggedraaid). De pagina vraagt dat enkel als de stand `proefKan` heeft.
- Eigen scherm binnen een bestaande pagina (69e Projectsjabloon): `?scherm=…` zet `.is-pj` op de wortel; stappenbalk `.gl-v2-pl-pjs-stappen`, links de genummerde secties, rechts "Wat er gebeurt", vaste voetbalk; onder 992 px één stap per scherm met een samenvattingsbalk en blad. Eén AI-knop per beschrijvingsveld.

**Een hele fase slepen (03/12/2026):** de fasebalk sleept in modus "fase": de balken van haar inhoud (niet de afgeronde) krijgen tijdens het slepen dezelfde `translateX`; loslaten stuurt één commando `verschuifFase` (werkdagen, dus één keer "Ongedaan maken"). Pijltjes op een fasebalk = één werkdag.

**Slepen in de planning (19/11/2026, fase 4 deels):** balken slepen met de muis (`#gl-v2-pl-gantt` pointerdown): verschuiven (zet beperking "niet eerder beginnen dan" of behoudt "moet beginnen op"; werkdagen volgens `state.nietWerkdagen` en ma-vr), duur (rechterrand, 6 px) en voortgang (streepje, stappen van 5 %), met label `.gl-v2-pl-draglabel`. Toetsenbord op een balk: 0-4, pijltjes, Delete, menutoets of Shift+F10. Rijen slepen aan `[data-grip]`: nieuwe verplaats-actie `naar` (`SectieId` = doelfase, `NaId/NaSoort` of `NaSoort=begin`), drop-indicatie `.gl-v2-pl-dropline` of `.is-dropinto`. Nog niet: een hele fase slepen, afhankelijkheid trekken, selectiebalk met meerdere rijen (punt 15), PDF A3 (59d), samenvoegen bij een conflict, tablet-/gsm-verfijning.

**Rechtsklikmenu (19/11/2026):** rechtsklik op een rij in de lijst of op een balk/rij in de grafiek opent hetzelfde menu als ⋯, met voor taken een voortgangsrij 0-25-50-75-100 %, Vandaag gestart, Bijwerken volgens schema (`voortgangVolgensSchema`) en Vastpinnen (beperking 1 op de startdatum) zoals in de design-handoff (punt 12). Shift+F10 en toetsen 0-4 werken op een balk (zie Slepen) (`#gl-v2-pl-menu`, `buildMenu`) bij de muis; enkel met schrijfrecht, niet in Globaal/Per aannemer. Opent het paneel zelf (`is-open` + backdrop) en gebruikt `GlV2Menu.closeAll`.

**Per aannemer (19/11/2026):** pseudo-tab "Per aannemer" (id -2, enkel client-side, geen migratie) in `gl-v2-projecten-planning.js` (`openAann/aannGroepen/renderAann`): haalt de globale staat (-1) op, groepeert taken op `UitvoerderEffectiefId`, toont per aannemer een tabel (taak, planning, fase, start, einde, duur) met keuzelijst en "Afdrukken" (eigen printvenster). Container `#gl-v2-pl-aann`. Help: `planning-per-aannemer`. Nog niet: delen via het leveranciersportaal, Gantt per aannemer.

**Globaal overzicht (18/11/2026):** tab "Globaal" (planning-id `-1`, `PlanningService.GlobaalId`) toont alle plannings samen, enkel lezen. `GlobaleBoom` bouwt kopieën van de bomen met per planning een groep (fase met de planningsnaam, WBS leeg, niveau 0) zodat kop, rijen, Gantt en kritiek pad via de bestaande `Bouw` lopen; de WBS-nummers blijven die van de eigen planning, voorgangers in andere plannings krijgen hun planningsvoorvoegsel. De JS zet `canWrite` uit zolang `actiefPlanningId === -1` (`canWriteBasis` is het echte recht). Gepland: veld Uitvoerder (optioneel, uit de leveranciers van het project) bij fase en taak, en een weergave "Planning van [aannemer]". Entiteit `BouwPlanning` (`IsHoofd`, `StartDatum`, `Volgorde`), `PlanningSectie.BouwPlanningId` (null = hoofdplanning, zodat bestaande code blijft werken).
Alle plannings van een project worden **samen** doorgerekend (`PlanningService.Rekenen` bouwt een boom per planning, één `PlanningCalculator.Bereken`): voorgangers mogen over plannings heen lopen. `PlanTaak.StartVanaf` = de startdatum van de planning, een ondergrens; `IsPlanningStart` zet de eerste taak van elke planning vrij van de waarschuwing "geen voorganger".
WBS-nummers gelden per planning. In een bouwdeelplanning verwijs je met `H:3.1` naar de hoofdplanning (`ParseVoorgangers`). Het voorgangersveld toont en vervangt **alle** voorgangers van een taak: eigen planning (`3.1`), hoofdplanning (`H:3.1`) en een andere bouwdeelplanning (**estafette**, `Woning 1:3.2`, de planningsnaam is het voorvoegsel). Planningsnamen mogen daarom geen `:` `;` `,` bevatten, niet `H` heten en moeten uniek zijn (`ControleerBouwdeel`). Per taak bestaat `PlanningRij.EstafetteVoorstellen`: dezelfde taak (op naam, anders hetzelfde nummer) in **elke andere** bouwdeelplanning, dus geen vaste volgorde tussen woningen; in het taakpaneel (sectie Estafette) kies je in een keuzelijst "Planning toevoegen…" de planning, ze verschijnt als chip (`.gl-v2-pl-chip`, kruisje haalt ze weg) en komt in het veld Voorgangers (enkel client-side, geen nieuw commando). Chips plus keuzelijst, geen schakelaar per planning, zodat het ook bij tientallen woningen werkbaar blijft. De estafette blijft dus per taak optioneel.
**Keuzelijst bij Voorgangers:** knop "Kies uit de lijst" klapt onder het veld een zoekveld met lijst open (`#gl-v2-pl-kies`, `.gl-v2-pl-kies-*`), gevoed door `PlanningStaat.Keuzes` (alle fases en taken van alle plannings, gegroepeerd per planning, eigen planning eerst, daarna de hoofdplanning; `Verwijzing` = de tekst voor het veld). Zoeken op naam of nummer, klik zet de verwijzing in of uit het veld; het veld blijft de bron en typen blijft werken. De taak die je bewerkt staat zelf niet in de lijst.

**Blokkerende fouten op deze pagina (design-handoff 4g):** een afgewezen commando (inline bewerken, koppelen, netwerkfout) toont geen toast maar `.gl-v2-inline-error.gl-v2-pl-fout`: een gecentreerde, opvallende melding (`position: fixed`, ~34% van boven, rode rand en schaduw, `role="alert"`). Ze blijft staan tot je ze sluit (kruisje of Esc) of een volgende actie lukt (`toonFout`/`verbergFout`). Toasts blijven voor succes en niet-blokkerende meldingen. Fouten in het zijpaneel blijven in het paneel zelf (`#gl-v2-pl-form-error`).
Staat: `PlanningStaat.ActiefPlanningId`, `Planningen` (tabs, met aantal taken, start en einde), `Bouwdelen`; `Rijen`, `Kop` en meldingen gelden enkel voor de getoonde planning (`Laad(projectId, planningId)`, `?planningId=`). Zonder rij in `BouwPlanning` is er een virtuele hoofdplanning met Id 0; de eerste schrijfactie maakt ze echt aan en neemt de bestaande fases over (`ZorgVoorHoofdplanning`).
Commando's `planningToevoegen`, `planningWijzig`, `planningVerwijder` (verwijderen vraagt het verwijderrecht en de bevestigingsmodal; geen `undo`); alle andere commando's krijgen `planningId` mee. UI: tabbalk `.gl-v2-pl-tabs` boven de kop (pillen, `+ Planning`, tandwiel = deze planning instellen in het zijpaneel, modus `planning-nieuw/bewerken`). Een bouwdeel heeft hoogstens één planning; de hoofdplanning kan niet verwijderd of aan een bouwdeel gehangen worden.
Tests: `ServiceCore.Tests/PlanningMeerderePlanningsTests.cs`.

**Schijvensjablonen (20/11/2026; migratie `155_Schijvensjablonen.sql` vóór app-start).** Tabellen `SchijfSjabloon` (`MinimumPercentage`, standaard 5) → `SchijfSjabloonSchijf` (omschrijving met optionele `{verdieping}`, `PlanningCode`, `VastPercentage` OF `Gewicht`, `PerVerdieping`); `InvoicingPaymentStages` krijgt `PlanningCode` en `PlanningVolgnr`. Rekenen: `SchijfSjabloonUitrol.Rol` (vaste percentages eerst, de rest naar gewicht, afrondingsrest op de laatste schijf met gewicht, per verdieping gelijk verdeeld, onder het minimum = waarschuwing). Beheer: Instellingen › Schijvensjablonen (`SchijfSjabloonAdminController`, route `Instellingen/Schijvensjablonen`, zelfde recht `Settings.Planningssjablonen`, view-map in `CustomViewLocationExpander`, kaart onder Automatisatie); lijst met gewone formulieren (`data-bv-*` + `GlV2/_BevestigModal`), editor met rijen en één JSON-post (`gl-v2-instellingen-schijvensjabloon.js/.css`, klassen `.gl-v2-sjs-*`). Toepassen: op `PaymentGroupEditV2` de knop **Sjabloon toepassen** (modal `#gl-v2-pg-sjabloon-modal`, voorbeeld via POST `SchijfSjabloonVoorbeeldV2`), die de niet-vaste rijen van het formulier vervangt; opslaan blijft de gewone `SavePaymentGroupV2` (de verborgen parallelle lijsten `StagePlanningCodes` en `StagePlanningVolgnrs` bewaren de code per schijf). Na het opslaan en na het toepassen van een planningssjabloon hangt `PlanningSchijfAutoKoppeling` de schijven aan de taak of fase met dezelfde code (de n-de taak met die code voor verdieping n); een bestaande koppeling in die planning blijft ongemoeid.

**Per aannemer herwerkt naar 59e/59f (24/11/2026).** `#gl-v2-pl-aann` (`renderAann`/`aannChart` in `gl-v2-projecten-planning.js`, CSS `gl-v2-pa-*` onderaan `gl-v2-projecten-planning.css`) is geen tabellenlijst meer maar een Gantt gegroepeerd per uitvoerder: bovenaan een schakelaar `Bouwplanning (n) | Per aannemer` (`.gl-v2-segmented`) met uitleg; toolbar met het veld **Aannemers** (selectielijst onder het veld, `role=listbox` meerkeuze: zoekveld, MET TAKEN IN DEZE PLANNING met `.gl-v2-check`, kleur, aantal taken en periode; ZONDER TAKEN · n LEVERANCIERS (grijs, eerste 5 + "+ n andere"); voet Alles · Geen · Tonen (n)), `Per taak | 1 rij per aannemer`, schaal Dag/Week/Maand/Alles, schakelaars **Voorgaande taken van anderen tonen** (standaard aan) en **Enkel vanaf vandaag**, en Afdrukken. Per groep een samenvattingsbalk in de kleur van de aannemer (palet c1–c8, c0 = Geen uitvoerder) met de taken eronder: klaar = donker, bezig = wit met gouden kader en gedeeltelijke vulling, gepland = kleur (grijs bij Geen uitvoerder); voorgaande taken van een andere aannemer als gestippelde balk met pijl en cursieve rij. Contractchip uit `PlanningUitvoerderOptie.ContractStatus` (getekend / niet getekend / geen contract). **Geen uitvoerder** is een eigen groep (eerste 8 taken + "alles tonen") met **Toewijzen** (modal `#gl-v2-pl-vr`, soort `toewijzen`, met `gl-v2-select`) en **Kiezen** per taak (menu `#gl-v2-pl-aannmenu`); beide sturen per taak het commando `wijzig` met `uitvoerder` naar de planning van die taak (`planningId` via de naam van de planning) en laden daarna het globale overzicht opnieuw. **1 rij per aannemer (59f):** blokken = aaneensluitende taken (hiaat ≤ 5 dagen), klik op een blok opent Per taak voor die aannemer, een gouden zone (`.gl-v2-pa-ov`) toont waar ≥ 3 aannemers tegelijk werken. Niet gebouwd: **Sturen naar aannemer** (pdf per mail; er is nog geen verzendroute voor een planning), de groene melding "Schijf bereikt" bovenaan dit scherm en slepen van balken.

**Planning herwerkt naar 59i (24/11/2026), enkel jouw elementen.** `Projecten/Planning/IndexV2` + `gl-v2-projecten-planning.js`: (1) bovenaan links de plannings als `.gl-v2-segmented.gl-v2-pl-segpl` (Hoofdplanning, per bouwdeel met aantal eenheden, Globaal, Per aannemer) + knop **Planning**; rechts **Importeren**, **Sjablonen ▾** (gedeeld `.gl-v2-menu#gl-v2-pl-sjmenu`: Sjabloon, Projectsjabloon, Als sjabloon) en het tandwiel **Instellen** (`.gl-v2-icon-btn`). (2) De kop is een kolom: titel + ⋯ (naam wijzigen of verwijderen), regel **Geldt voor** ("50 eenheden · 18 appartementen · …" uit `PlanningEenheidOptie.TypeNaam`, **alle tonen**, groen vinkje "wijzigingen worden meteen bewaard") en kerncijfers op één lijn (`.gl-v2-pl-kpi`: start, einde, duur met balk tot vandaag, deadline met marge als chip, verletdagen in goud met "geen weerstation — kiezen"). (3) **Vraagt actie** (`.gl-v2-pl-va`, uit de eigen gegevens): taken voorbij hun einddatum en niet afgevinkt + schijven bereikt volgens de planning; **Afvinken tot vandaag…** en **Markeren…** openen de modal `#gl-v2-pl-vr` met `.gl-v2-check`-lijst (alles aangevinkt, jij kiest wat klopt) en passen sequentieel toe (commando `wijzig` voortgang 100, resp. `SchijfMarkeren`); vervangt de groene melding "schijf bereikt". (4) Bij het eerste openen van een planning staan de hoofdfases ingeklapt behalve wat vandaag loopt (`standaardInklappen`, onthouden per planning in `ui.inklapGedaan`); een ingeklapte fase toont een gouden "x niet afgevinkt". (5) Status per taak: te laat = gouden gestippeld rondje + gouden einddatum, loopt vandaag = groen kader; in de Gantt (`gl-v2-gantt.js`, rij-velden `late`, `now`, `coin`) gouden gearceerde resp. donkergroene balk en de schijf als genummerd muntje aan het einde van de balk (goud als verschuldigd); in de lijst blijft "⛁ 3 · 0/50" maar in goud. De legende, zoom, kritiek pad, verlet, volledig scherm en basis vastleggen staan op dezelfde plek.

**Projectsjabloon toepassen herwerkt naar 59g/59h (24/11/2026).** De modal `#gl-v2-pl-pj` (`IndexV2` van Planning) is breed (`modal-xl`, 1100 px) en heeft twee kolommen (`.gl-v2-pl-pj-body`, rechts 400 px): links vier genummerde stappen (1 beschrijf het gebouw + AI-knop, 2 projectsjabloon als `.gl-v2-radio-cards` met `Kern` "planning 9 fases · traject 7 fases · 14 schijven" uit `IProjectSjabloonService.Keuzes`, 3 het gebouw: bouwlagen-stapper `.gl-v2-pl-pj-stap`, Kelder en Dak als `.gl-v2-segmented.is-sm`, terrassen als `.gl-v2-pl-laag`-knoppen, 4 planning: `Eén planning voor het gebouw` / `Per eenheid (N)` + de toggle "In de hoofdplanning zetten"), rechts "Wat er gebeurt" met een kaart per onderdeel (Planning, Traject, Schijven met percentages en gouden regels onder het minimum), een regel "Blijft ongemoeid" en in de voet een samenvatting ("Maakt 1 planning, 1 traject en 13 schijven"). De kaarten worden in `pjToon` opgebouwd uit `ProjectSjabloonResultaat` (stappen beginnen met "Planning", "Traject" en "Schijven:"; opmerkingen met "blijft/al een/ongemoeid" gaan naar Blijft ongemoeid, de rest is een `gl-v2-notice-compact is-warning`). De verborgen velden `#gl-v2-pl-pj-verd/-kelder/-dak/-een` blijven de bron van waarheid; de knoppen tonen ze. **AI (59h):** wat de AI invulde en dat afwijkt van de standaard van het sjabloon krijgt `.is-ai` (blauw) en een `.gl-v2-pl-pj-aib`-label tot de gebruiker het wijzigt; `gl-v2-notice-compact` met **Ongedaan maken** zet de toestand van vóór het voorstel terug. Niet overgenomen: de duur per fase in de planningskaart (394 werkdagen, Bovenbouw 4 × 37 d; de service geeft enkel een zin terug) en de keuze **Beide** bij Dak (de engine kent één dakvorm).

**Projectsjablonen (stap 4, 20/11/2026; migratie `156_Projectsjablonen.sql` vóór app-start).** Tabel `ProjectSjabloon` (verwijzingen zonder foreign key naar een plannings-, traject- en schijvensjabloon, `StandaardVerdiepingen`/`StandaardKelder`/`StandaardDak`); `SchijfSjabloonSchijf` krijgt `VoorwaardeVariabele`/`VoorwaardeWaarde` (kelder ja/nee, dak hellend/plat; `SchijfSjabloonService.Bewaar` controleert elke combinatie op 100 %). Beheer: Instellingen › Projectsjablonen (`ProjectSjabloonAdminController`, gewoon formulier met POST `Opslaan`, zelfde recht `Settings.Planningssjablonen`). Toepassen: op de planningpagina de tabknop **Projectsjabloon** (modal `#gl-v2-pl-pj`; endpoints `ProjectSjablonen`, `ProjectSjabloonVoorbeeld`, `ProjectSjabloonToepassen` (vraagt ook schrijfrecht op `ProjectsInvoicing`) en `ProjectSjabloonAi` op `ProjectPlanningController`). `ProjectSjabloonService.Verwerk` vult enkel aan: traject als er geen is, planning(en) voor eenheden zonder planning (één voor alles of één per eenheid), schijven in betalingsgroepen met hoogstens één niet-gebruikte schijf; daarna `PlanningSchijfAutoKoppeling` en `PlanningTrajectKoppeling`. `ProjectSjabloonAiService` (CPMCore/Services/ProjectSjabloon, Anthropic via de sleutel en het model van PuntenSpraak, tool use) haalt uit een beschrijving enkel de antwoorden (verdiepingen, kelder, dak, één planning of per woning); het resultaat wordt begrensd en is een voorstel dat de gebruiker nakijkt.

**Bouwlagen, voorwaarden per taak en terrassen of luifels (22/11/2026; migratie `157_PlanningSjabloonTaakVoorwaarde.sql` vóór app-start).** Wij tellen zoals in Vlaanderen: gelijkvloers, 1ste verdieping, 2de verdieping; het gelijkvloers is geen verdieping maar telt wel als bouwlaag. De variabele `Verdiepingen` (in `SjabloonVariabelen`, `PlanningToepassingPlanning`, `ProjectSjabloonAntwoorden`) is het aantal **bouwlagen** (gelijkvloers + 2 verdiepingen = 3), de labels zeggen "Bouwlagen (gelijkvloers + verdiepingen)". Een per bouwlaag herhaald blok heet "<blok> gelijkvloers", "<blok> 1ste verdieping", "<blok> 2de verdieping" (`PlanningSjabloonUitrol.BouwlaagNaam`, ook voor de `{verdieping}`-plaatshouder van schijven). Alles van de ruwbouw zit in **één** herhaald blok: een taak heeft daarvoor een eigen **voorwaarde** (`PlanningSjabloonTaak.Voorwaarde`, lijst `variabele:waarde` gescheiden door komma's; `kelder:ja|nee`, `dak:hellend|plat`, `terras:ja|nee`, `laag:eerste|laatste|boven`; validatie in `PlanningSjabloonService.SchoneTaakVoorwaarde`; in de editor een keuzelijst "Komt voor" onder de code van de taak met vaste combinaties, `TAAK_VOORWAARDEN` in `gl-v2-instellingen-planningsjabloon.js`). Een blok heeft drie herhalingsstanden (`PlanningSjabloonBlok.Herhaling`, TINYINT, geen migratie nodig): 0 = niet herhaald, 1 = een fase per bouwlaag, **2 = één fase met de taken per bouwlaag erin** (`PlanningSjabloonUitrol.PerBouwlaagEenFase`; "Ruwbouw - Bovenbouw": de uitrol zet de bouwlaag achter de taaknaam en groepeert ze in een deelfase per bouwlaag (`UitgerolTaak.Subfase` → `PlanningSectie.ParentSectieId` in `SjabloonToepassen`; geen deelfase bij één bouwlaag), een taak met voorwaarde `laag:eenmalig` komt één keer na de bouwlagen, zonder bouwlaag in de naam; een `VORIGE:`-voorganger van zo'n taak wijst naar de bovenste bouwlaag). Extra taakvoorwaarden: `grond:ja|nee` (het gelijkvloers zonder kelder) en `laag:eenmalig`. De editor toont dit als keuzelijst "Herhaling per bouwlaag" (`HERHALINGEN` in `gl-v2-instellingen-planningsjabloon.js`). Een verwijzing naar een taak die op die bouwlaag niet bestaat (predallen op het gelijkvloers zonder kelder) valt weg. Een voorganger `VORIGE:CODE` is dezelfde taak in de **vorige bouwlaag** (`PlanningSjabloonUitrol.VorigePrefix`): zo wacht het metselwerk van een bouwlaag enkel op de afdek van de vorige (de afdek van een bouwlaag is de vloerplaat van de volgende) en niet op alle taken (zoals bij de blokvlag "volgt de vorige verdieping", die blijft bestaan). Met een kelder is de afdek van de kelder de vloerplaat van het gelijkvloers; zonder kelder is er een eigen taak `laag:eerste,kelder:nee`. Variabele **`Terrassen`** (lijst bouwlagen, 1 = gelijkvloers, 2 = 1ste verdieping, ...: de bouwlagen waarvan de afdek terrassen of luifels krijgt) en de voorwaarden `terras:ja` (op een taak, of nog steeds op een blok). In de schermen (projectsjabloon en sjabloon toepassen) staan hiervoor keuzeknoppen **GV · 1 · 2 …** (`.gl-v2-pl-laag`, `aria-pressed`, zelfde taal als `.gl-v2-pl-toggle`; helper `lagenHtml` in `gl-v2-projecten-planning.js`). `PlanningSjabloonUitrol.GebruiktVariabele` bepaalt of een sjabloon naar kelder, dak of terrassen vraagt (blok- én taakvoorwaarden). Terrassen sturen de schijven niet (geen schijfvoorwaarde `terras`).

**Planningssjablonen (stap 1, 17/11/2026; migratie `146_PlanningSjablonen.sql` vóór app-start).** Tabellen `PlanningSjabloon` → `PlanningSjabloonBlok` (wordt een fase; `Herhaling` 0 = altijd, 1 = per verdieping; `VolgtVorigeVerdieping`; `VoorwaardeVariabele`/`VoorwaardeWaarde` = kelder/ja of dak/hellend|plat) → `PlanningSjabloonTaak` (`Code`, duur, `Estafette` + `EstafetteWacht`) → `PlanningSjabloonVoorganger` (verwijst via `VoorgangerCode` naar een taak of blok van hetzelfde sjabloon). Rechtencode `Settings.Planningssjablonen` (BOCore `PermissionCatalog`, onder Automatisatie): maken en verwijderen; toepassen kan met het gewone planningsrecht.
`PlanningSjabloonUitrol.Rol(sjabloon, SjabloonVariabelen)` is zuivere logica: blokken met een voorwaarde vallen weg of blijven, een herhaald blok geeft "Naam verdieping n" (zonder suffix bij 1 verdieping). Een voorganger naar een herhaald blok kiest dezelfde verdieping als beide herhaald zijn, anders de laatste; een verwijzing naar een blok = al zijn taken; naar een blok dat niet meedoet = stilzwijgend overgeslagen; een onbekende code geeft een waarschuwing. `UitgerolTaak.Sleutel` (taak-id, of `id#verdieping`) is gelijk in elke uitrol, zodat de estafette "dezelfde taak" vindt.
`PlanningSjabloonService` (`IPlanningSjabloonService`): `Lijst`, `BewaarVanPlanning` (codes automatisch uit de namen, uniek in het sjabloon; deelfases worden zelfstandige blokken; voorgangers uit een andere planning vallen weg en worden geteld) en `Verwijder`. Toepassen is het commando `sjabloonToepassen` in `PlanningService.Voer` (`PlanningCommando.Toepassing`): per gekozen bouwdeel (in de gekozen volgorde) een `BouwPlanning` met fases, taken en koppelingen; met estafettevlag wacht een taak op dezelfde taak in het bouwdeel ervoor. Niet ongedaan te maken met een momentopname (zoals de planningcommando's); `PlanningUitkomst.Waarschuwingen` meldt overgeslagen voorgangers.
UI op de planningpagina: in de tabbalk de knoppen **Sjabloon**, **Als sjabloon** (met het sjabloonrecht) en **Instellen** (planning hernoemen of verwijderen), alle drie met tekst zodat ze vindbaar zijn; de knop **Sjabloon** (modal `#gl-v2-pl-sj-toepas`: sjabloon kiezen, per woning of gebouw een vinkje, verdiepingen/kelder/dak enkel als het sjabloon ze gebruikt, een rij "Alle gekozen" die de waarden overal invult, omhoog/omlaag voor de volgorde, verwijderen met bevestigingsmodal) en de knop **Als sjabloon** (modal `#gl-v2-pl-sj-bewaar`). `PlanningStaat.Sjablonen` voedt de keuzelijst. **Sjablooneditor (stap 1b, 17/11/2026; herwerkt 18/11/2026 naar design-handoff "CRM Planningssjablonen" 63a/63b; migratie `147_PlanningSjabloonBeheer.sql` vóór app-start).** Instellingen › Planningssjablonen (`PlanningSjabloonAdminController`, route `Instellingen/Planningssjablonen`, rechtencode `Settings.Planningssjablonen`, kaart onder Automatisatie, view-map geregistreerd in `CustomViewLocationExpander`).
- **Lijst (`IndexV2`, 63a):** infobalk (`.gl-v2-notice-compact`), kolommen naam + omschrijving, blokken, taken, duur (werkdagen van één woning; bij herhaalde blokken "· 2 verd."), reageert op, gebruikt in (projectnamen, "+n"), gewijzigd (datum · voornaam), status. Grid `gl-v2-auto-grid--pls`. Het ⋯-menu is het gedeelde `.gl-v2-menu#sj-lijst-menu`, gevuld in een capture-klik door `gl-v2-instellingen-sjablonen-lijst.js` (sinds 66 gedeeld door de lijsten van planning, schijven en projectsjablonen; een menu-item verschijnt enkel als de rij het bijhorende verborgen formulier `data-actie` heeft); de acties sturen verborgen formulieren door met `requestSubmit()` (dupliceren, (de)activeren, verwijderen met `data-bv-*`-bevestiging). Verwijderen kan enkel als `BouwPlanning.SjabloonId` nergens naar het sjabloon wijst; anders is het menu-item uitgeschakeld (`.is-disabled`) met uitleg.
- **Editor (`EditV2`, 63b):** twee kolommen, rechts sticky (380 px). Links: kop (naam, omschrijving, "Reageert op", Actief), werkbalk "Alles uitklappen/inklappen", blokken als `.gl-v2-section-card` (inklapbaar; kop met naam, code, aantal taken en duur, "Komt voor"-keuzelijst, toggle "Per verdieping", ⋯ met omhoog/omlaag/dupliceren met eigen codes/verwijderen) en **één regel per taak**: handvat (slepen binnen het blok), naam met de vaste code klein eronder, duur, voorgangers als chips (naam; code in de tooltip; klik opent de kiezer; rood als de code niet bestaat), start (dag n, **K** op het kritieke pad), estafette-knop met twee woningen, ⋯ (omhoog, omlaag, "Estafette + 1 werkdag wachten", wissen, verwijderen). Een blok verwijderen of een taak verwijderen vraagt altijd eerst `GlV2Bevestig` (afwijking van het ontwerp, dat een toast met Annuleren toont). Rechts: Voorbeeld (duur per blok als balken, totaal, ± maanden, kritiek pad), Proefdraaien (segmented 1-4 woningen, 1-3 verdiepingen, balk per woning en totaal met estafette), Controle (rood = blokkeert het opslaan, goud = aandachtspunt, groen = in orde) en een inklapbare "Hoe werkt dit?".
- **Voorganger kiezen:** Bootstrap-form-modal `#pls-pick` ("Voorganger voor …"), zoekveld, gegroepeerd per blok met "Hele blok …" bovenaan (niet het eigen blok), reeds gekozen voorgangers verborgen. Bij een bestaande voorganger staat bovenaan de keuze FS/SS/FF/SF (`.gl-v2-segmented.is-sm`), de wachttijd (mag negatief) en een zin ("Start samen met X, 3 werkdagen later").

**Instellingen › Sjablonen (design-handoff 66a–66d + 63, 20/11/2026, niet browsergetest).** Eén plek voor de vier sjabloonlijsten: de partial `Views/Shared/GlV2/_SjabloonTabs.cshtml` (model = actieve tab `project|planning|traject|schijven`; injecteert de vier services voor de tellers) toont `.gl-v2-sjtabs` (CSS `gl-v2-instellingen-sjabloontabs.css`, door elke lijstpagina in `PageStyle` te laden; op gsm 48 hoog, gouden lijn 3 px, scrollt horizontaal en plakt onder de topbar zoals 65c). Het zijn gewone links naar de vier bestaande pagina's (elk met eigen recht en route); de breadcrumb is Instellingen › Sjablonen › Projectsjablonen | Planning | Traject | Schijven (middenknoop "Sjablonen" wijst naar de projectsjablonen). De kaarten onder Automatisatie blijven bestaan.
- **Lijsten schijven (66a) en project (66c):** zelfde patroon als de planningslijst (`.gl-v2-auto-head`/`.gl-v2-auto-row`, `gl-v2-auto-grid--sjs|pjs`, ⋯-menu, verborgen formulieren). Schijven: naam + omschrijving (of grijs "geen omschrijving"), schijven (· n per verdieping), vast ("oplevering vast 5 %", `SchijfSjabloonService.VastTekst`), enkel bij ("plat dak (1), kelder (1)"), gebruikt in (projectsjablonen), gewijzigd (datum · voornaam), status. Project: planning, traject en schijven als klikbare `.gl-v2-sjs-lk` met kerncijfer ("2 blokken · 25 wd", "9 mijlpalen", "6 schijven"), standaardgebouw ("2 verd. · hellend dak · kelder"), gewijzigd, status; een leeg onderdeel toont "— overgeslagen". Een schijvensjabloon dat in een projectsjabloon zit, kan niet meer verwijderd worden (menu uitgeschakeld én `SchijfSjabloonService.Verwijder` weigert). Afwijking: "gebruikt in" bij projectsjablonen is "—" en de teller van projecten per sjabloon ontbreekt, want CPM bewaart nergens op welk project een projectsjabloon of schijvensjabloon is toegepast (enkel `BouwPlanning.SjabloonId` voor planningen).
- **Schijvensjabloon bewerken (66b, herwerkt 24/11/2026 naar "jouw scherm, werkend"):** bovenaan de sjabloontabs (`_SjabloonTabs`, Schijven actief). Twee kolommen zoals de planningseditor (links inhoud, rechts sticky 380 px; onder 1500 px onder elkaar). **Elke schijf heeft twee regels**: de rij (omschrijving, **Soort** = `.gl-v2-segmented.is-compact.is-fill` `Gewicht`/`Vast %`, waarde met suffix `×` of `%`, **Per verd.** = `.gl-v2-toggle-switch`, **Enkel bij** = gedeelde `.gl-v2-select`, Voorbeeld, ⋯) en daaronder **WACHT OP**: een `.gl-v2-select` met de bouwstaten ("Groep · Naam", leeg = *Nog geen bouwstaat*, trigger `is-warning` en cursief) + `.gl-v2-segmented.is-sm.is-compact` `gestart`/`voltooid` (uit zolang er geen bouwstaat is). Alle keuzelijsten zijn de gedeelde component (JS-markup zoals `_SelectList`, `GlV2Select.init(rijenEl)` na elke render; de maat volgt `--gl-v2-field-h` op de rij: 34 px, in de wacht-regel 30 px), geen native `<select>` en geen eigen wrapper; "Enkel bij" met een voorwaarde krijgt `.is-cond` op de trigger (groen vlak). Een rij die bij het voorbeeldgebouw niet voorkomt is `.is-uit` (grijs). Bovenaan de rekenregel (`.gl-v2-sjs-regel`: vast, "x % over gewicht n = y % per gewicht voor het gebouw rechts (n bouwlagen, zonder kelder, geen dak gekozen)", stappen van 5 %); kolom **Voorbeeld** per schijf (verdwijnt onder 1700 px); omschrijving toont tokens (`{verdieping}`) en het label *eindafrekening* op de laatste rij; sleepgreep (HTML5 drag, enkel muis) + ⋯ met Omhoog/Omlaag/Dupliceren/Verwijderen (verwijderen zit in ⋯ in plaats van een rode knop per rij; het geeft een toast, Annuleren laadt opnieuw). Rechts: Voorbeeld (bouwlagen 1-4 als `.gl-v2-segmented.is-sm`, kelder, **dak** (toevoeging: zonder dak-keuze zou een schijf "hellend dak" nooit zichtbaar zijn), constructiewaarde → alle schijven met % en €, totaal), Controle en Gebruikt in. Het uitrekenen gebeurt in JS en spiegelt `SchijfSjabloonUitrol.Rol` (wijzig je één, wijzig dan beide). **Code in planning** wordt gecontroleerd tegen `ISchijfSjabloonService.PlanningCodes()` (alle codes van blokken en taken van de actieve planningssjablonen; controller zet `ViewData["PlanningCodes"]`): groen "gevonden", rood "niet gevonden — bedoel je X?", goud bij een onleesbare code (`NIEUWE_TAAK_3`, kleine letters). Rood/goud blokkeert het opslaan niet. De **Controle** meldt ook "n schijven zonder bouwstaat" (goud). Een toast bij toevoegen, dupliceren en verwijderen. De "oude code" staat nog enkel in de wacht-regel van een schijf die er een heeft. Niet gebouwd uit het ontwerp: de goudmelding "bouwstaat staat niet in het planningssjabloon" (de editor kent de bouwstaten van het planningssjabloon niet; de koppeling loopt via de bouwstaat, niet via het sjabloon). Server-validatie (`Controleer`) blijft ongewijzigd. Afwijking: de controle zoekt in álle actieve planningssjablonen, want een schijvensjabloon hoort niet aan één planning (dat doet pas het projectsjabloon).
- **Projectsjabloon bewerken (66d):** gewoon formulier (POST `Opslaan`) met links kop (naam, omschrijving, **Actief in de kop**), Onderdelen als drie kaarten (`.gl-v2-pjs-deel`: keuzelijst, kerncijfers uit `Overzicht`, "n andere · of “geen planning”", **Openen**), gouden melding `#pjs-mismatch` als schijfcodes niet in de gekozen planning staan, en Standaard gebouw met stapper (min 1, zoals de server-validatie), keuzeknoppen Dak (Hellend/Plat/Beide = geen keuze) en Kelder (verborgen velden `StandaardVerdiepingen|StandaardDak|StandaardKelder` worden gepost). Rechts "Zo wordt het toegepast" voor die antwoorden: planning (fases · taken · wd + verloop per fase), traject (mijlpalen) en de uitgeschreven schijven. Data: GET `ProjectSjabloonAdmin/Overzicht` (`ProjectSjabloonService.Overzicht`, JSON camelCase) vanuit `gl-v2-instellingen-projectsjabloon.js`, 150 ms gedebounced, laatste antwoord wint. Koppelingen = trajectmijlpalen waarvan de code ook in de planning staat.
- **Gsm:** de editors hebben geen eigen mobiel ontwerp in de handoff (63/66 zijn desktop). Gedrag: tabs scrollen, lijstrijen tonen naam + status + ⋯, de schijftabel wordt per rij een kaart (omschrijving, code, soort + waarde, per verdieping, enkel bij), het voorbeeldpaneel komt onder de lijst. Nog niet beoordeeld op een echt toestel.
- **Voorbeeld en controle komen van de server:** POST `Proef` (`PlanningSjabloonService.Proef`) bouwt het document om met `Bouw()` (zelfde validatie als bij opslaan, tijdelijke id's), rolt het uit met `PlanningSjabloonUitrol` (kelder aan en het eerste daktype, zodat voorwaardelijke blokken meedoen) en rekent het door met de echte `PlanningCalculator` op een gewone werkweek (zonder feestdagen of verlet), voor 1 woning (blokken, start per taak, kritiek pad) en voor n woningen met estafette (`PlanningSjabloonProef`). De pagina vraagt na elke wijziging met 350 ms vertraging een nieuwe proef en ververst enkel de rechterkolom, de startcellen en de blokmeta (geen focusverlies). Rood: onbekende of dubbele code, voorganger naar zichzelf of het eigen blok, kring, ongeldige voorwaarde. Goud: taak zonder voorganger (behalve de allereerste).
- **Opslaan:** één JSON-document naar POST `Opslaan` ([FromBody] `PlanningSjabloonBewerk`, antiforgery in de header). `Bewaar` valideert (naam uniek, "Reageert op" bekend, plus alles van `Bouw`), vervangt blokken, taken en voorgangers volledig, zet `ModifiedDate`/`ModifiedByUserId` en antwoordt met `{ ok, sjabloonId, fouten[] }`; fouten staan in een `.gl-v2-inline-error` bovenaan. Codes ontstaan bij het aanmaken van een blok of taak (uit de naam, uniek) en blijven vast. "Reageert op" (`PlanningSjabloon.ReageertOp`) wordt voorlopig enkel bewaard en getoond; het automatisch voorstellen hoort bij stap 3/4.
- **Gebruik bijhouden:** `BouwPlanning.SjabloonId` wordt gezet door het commando `sjabloonToepassen`; oudere plannings hebben null. Nog niet: schijven, trajectkoppelingen, AI (stappen 2 tot 6, zie `E:\TFS\docs/archive/PLANNING_SJABLOON_OVERDRACHT.md`).md`).

**Nog niet gebouwd (ontwerp 59a/b/d).** Balken slepen (verschuiven, duur, afhankelijkheid trekken), werkkalender-paneel, sjablonen en "Fases uit het budget", importeren (MS Project-XML/Excel), exporteren (Excel/PDF A3), samenvoegen bij een conflict, trajectkoppeling vanuit de UI, tablet-/gsm-verfijning. Niet browser-getest in de echte app (enkel een statische render met headless Edge en 38 tests).

### Update 16/11/2026 (punt 14f, 14g, 14h): Projecten/DetailContract krijgt vier echte tabbladen

`DetailContractV2.cshtml` toont nu vier panelen in dezelfde pagina: **Contract**, **Facturen**, **Leverancier** en **Portaaltoegang**. Elk paneel is `.gl-v2-pcd-panel[data-tab-panel]` (flex-kolom met 16px tussenruimte, `[hidden]` verbergt). De tabbar (`.js-gl-v2-pcd-tab`, `data-tab`) wisselt enkel welk paneel zichtbaar is; de gekozen tab staat in de url-hash (`#facturen`), pijltjestoetsen wisselen van tab. Het tabcijfer bij Facturen is het aantal facturen, bij Portaaltoegang het aantal uitgenodigde personen. Eén tweede kolom (`.gl-v2-pcd-split`, 340px rechts vanaf 1100px) gebruiken Facturen en Leverancier.

- **Facturen (14f)**: vier KPI's (`.gl-v2-pcd-stats`), kaart Vraagt actie (vervallen goedgekeurde facturen, korting contant die binnen 7 dagen vervalt, facturen te controleren), tabel `.gl-v2-pcd-inv-*` met één status per factuur (Te controleren: nieuw, te keuren, verrijkt, vraagt aandacht, handmatig; Goedgekeurd: goedgekeurd en geboekt; Betaald). Afgekeurd en duplicaat tellen nergens mee en staan enkel onder Alles. Filter = `.gl-v2-segmented.is-sm`. Een rij opent de bestaande factuurpagina (`IncommingInvoiceDetail`); er is geen zijpaneel. Rechts `Tegenover het contract` (balk `.gl-v2-pcd-bar`) en `Waarborg`. Bedragen zijn excl. btw (`InvoicePrice`).
- **Leverancier (14g)**: `.gl-v2-notice-bar.is-info` met Leverancier bewerken (enkel met schrijfrecht `Suppliers`), Bedrijfsgegevens, Contactpersonen (tags Werf en Portaal), Interne notitie (= `Company.Opmerking`), In andere projecten (alle contracten van de leverancier).
- **Portaaltoegang (14h)**: tabel `.gl-v2-pcd-access-*` met status, toegang (Volledig/Beperkt) en laatste login; uitnodigen en intrekken posten naar `LeveranciersController.InviteContact/RevokeContactAccess` met `returnUrl` (`BackToSupplier`, enkel lokale urls) zodat je op dit tabblad blijft. Intrekken vraagt eerst de bevestigingsmodal (`GlV2/_BevestigModal`, `data-bv-titel` op het formulier).
- Data: `ProjectenController.FillSupplierTabs` vult `Model.Contacts` en `Model.OtherContracts` uit bestaande tabellen (contactpersonen, `UserGuestInvitation`, `UserCompanyAccess`, contracten).
- **Niet gebouwd (geen bron of opslag)**: factuurverloop in een zijpaneel, gemiddelde betaaltermijn en benutte korting (er is geen betaaldatum), inhoudingsplicht op de lijst, IBAN/BIC/Peppol/KBO-controles/historiek, contactpersoon-tags Contract/Facturen/Attesten, "Wat de leverancier ziet" per project, de activiteit in het portaal en de portaallink. De werfleider-kiezer van 14i bestaat al.
- **Vraagt actie is nu één gedeeld component** (16/11/2026): partial `Views/Shared/GlV2/_VraagtActie.cshtml` met model `GlV2VraagtActieVm`/`GlV2VraagtActieItem` (`Models/GlV2/GlV2VraagtActieVm.cs`), stijl `css/gl-v2-vraagt-actie.css` en gedrag `js/gl-v2-vraagt-actie.js` (werkt voor meerdere kaarten op één pagina). De CSS en JS komen uit `gl-v2-projecten-detail.css/js`; de klassenaam blijft `gl-v2-pd-att-*`. Gebruikt op Projecten/Detail, op het contract (per contract, dringend: niet getekend en bankwaarborg ontbreekt; aandacht: PID-attesten en werfleider) en op Facturen (dringend: vervallen factuur, korting contant binnen 2 dagen, inhoudingsplicht; aandacht: korting binnen 7 dagen, te controleren, inhoudingsplicht nog niet gecontroleerd). Een nieuwe pagina laadt de CSS in `PageStyle` en de JS in `PageScripts`; filterknoppen verschijnen enkel als de lijst minstens twee categorieën heeft. Is er niets open, dan toont het contract en Facturen de kaart niet (Projecten/Detail toont de groene regel).
- **Controles op Leverancier**: enkel inhoudingsplicht (laatste geslaagde controle uit `SupplierRetainmentCheck` via `IRetainmentCheckService`), met Nu controleren (`InhoudingsplichtController.CheckSupplier`, nu met `returnUrl`). KBO, btw (VIES), Peppol en BA-verzekering zijn bewust nog niet gebouwd.
- **Waarborg bij Facturen**: toont het afgesproken percentage en het bedrag dat echt is ingehouden (`BorgInhouden` op de facturen), niet prijs maal percentage als ingehouden bedrag.
- Help: `project-leverancier-facturen`, `project-leverancier-gegevens`, `project-leverancier-portaaltoegang` (kinderen van `project-leverancier-detail`).


## Update 17/11/2026 — klantnaam met mede-eigenaars + Klanten/EditProject keuzelijsten

- `ClientAccountBO.DisplayName` (BOCore) combineert eigenaar 1 en de mede-eigenaars: zelfde familienaam "Janssen Jan en Maria", anders "Janssen Jan en Peeters Els", 3 of meer "A, B en C". Zonder (geladen) mede-eigenaars blijft het de naam van eigenaar 1. `HasCoOwners` laat een view de aanspreking (Dhr./Mevr.) weglaten.
- `Klanten/EditProjectV2` en de rij-partials `_CoOwnerRowV2`/`_ProjectContactRowV2`: native `<select>` (aanspreking, type eigenaar, land, op naam van, welke eigenaar) vervangen door `GlV2/_SelectList`. `data-role` staat nu op de `.gl-v2-select`-wrapper; JS leest de waarde via `selValue()` (ook in `gl-v2-klanten-addclient.js` en `gl-v2-combo.js`, die native en gedeelde keuzelijsten aankunnen). Nieuwe rijen roepen `GlV2Select.init(rowEl)` aan.

### Instellingen › Bouwstaten (24/11/2026, migratie 158)
Lijst per groep (`BouwstaatAdmin/IndexV2`, kaarten met de `.gl-v2-auto-*`-rijen en kolommen `.gl-v2-auto-grid--bs` uit `gl-v2-instellingen-bouwstaten.css`) en een editor (`EditV2`, gewoon form met `GlV2Text`, `_SelectList` en `GlV2ToggleSwitch`). Rijklik en de bevestigingsmodal (`data-bv-*`) komen uit de shell, dus er is geen eigen JS. Recht = `Settings.Planningssjablonen`. De code ligt vast na het aanmaken; een gebruikte bouwstaat kan enkel inactief gezet worden. Service: `IBouwstaatService` / `BouwstaatService`.

## Update 30/11/2026 — Planning afdrukken (design-handoff 59d, aangevuld zoals in MS Project)

Knop **Afdrukken** (`.js-pl-print`: Gantt-werkbalk, gsm onder Meer) opent `#gl-v2-pl-af` (`.gl-v2-modal-form.gl-v2-pl-af-modal`, links de instellingen, rechts het voorbeeld per blad; < 1024px onder elkaar). Het hoofdscript stuurt het event `gl-v2-pl:afdrukken` met de open planning; de rest staat in `gl-v2-projecten-planning-afdruk.js` (keuzes in localStorage, behalve de periode).

- **Indeling:** `ServiceCore/Planning/PlanningAfdruk.cs` (zuivere functie op `PlanningStaat`, maten in mm): rijen, kolommen, tijdschaal (Passend, of vaste Dag/Week/Maand met meerdere bladen breed), paginering en de Gantt als SVG. Tests: `PlanningAfdrukTests`.
- **Document:** `Documents/GlV2/PlanningDocumentV2.cs` op `GlV2PdfDocumentBase` (compacte kop vanaf blad 1, A3/A4, liggend/staand). Rasterlijnen in de SVG als smalle vlakken: SVG-lijnen worden te donker getekend.
- **Opmaak volgens de mockup 59d** (kop met projectnaam, strook kerngegevens, omkaderde tabel, arcering, labels op vandaag en deadline, voet op één regel). Lees bij een ontwerppunt altijd de mockup zelf: `CRM Planning.html` is gebundeld, de opmaak zit in het `__bundler/template`-script (JSON).
- **Marges** instelbaar (3–40 mm) via `GlV2PdfDocumentBase.MargeLinksMm/MargeRechtsMm/KopBovenMm/InhoudBovenMm/VoetOnderMm`; de standaardwaarden voor andere documenten zijn niet veranderd.
- **Kop:** de volledige kop op elk blad (`FullHeaderOnEveryPage`): groot logo zonder bedrijfsnaam, zoals de andere documenten. Nieuw in de basis: `TitelBreedteMm` en `TitelMaxRegels` (standaard ongewijzigd), zodat een lange projectnaam op een smal blad niet overloopt.
- **Geen lege bladen:** een blad zonder balken wordt overgeslagen; bij een vaste schaal loopt de periode niet door tot de deadline. Kolom afwijking en legende basisplanning/verletdag enkel als er gegevens zijn.
- **Animaties:** het gedeelde `GlV2ProgressScreen` in het voorbeeldkader (`#gl-v2-pl-af-laad`) en over het venster bij **Download PDF** (`#gl-v2-pl-af-download`: fetch + blob, daarna de staat ok of warn). De eigen downloadlink stopt de bubbel, anders opent `pwa.js` de blob in een tab.
- **Server:** `ProjectPlanning/Afdruk` (PDF, `download=false` = inline) en `AfdrukVoorbeeld` (PNG per blad, hoogstens 12), leesrecht op de planning.
- **Help:** `HelpContent/projecten/planning-afdrukken.md` (screen `planning-index`).

## Update 01/12/2026 — Deadlinewaarschuwingen van de planning (E5)

Geen nieuwe pagina. **Migratie `177_PlanningDeadlineStatus.sql` vóór app-start.**

- **Regels** (`ServiceCore/Planning/PlanningDeadlines.cs`, zonder database): project = einde van alle plannings samen tegenover aanvangsdatum + uitvoeringstermijn; koper met eigen termijn = einde van de planning(en) van zijn eenheden, anders het projecteinde. Te laat = einde na de deadline; krap = 10 werkdagen marge of minder (`KrapTotEnMet`).
- **Bewaakt:** niet bij een opgeleverd of stopgezet project, niet zonder aanvangsdatum.
- **Stand** (`PlanningDeadlineStatus`): bijgewerkt na elke planningswijziging en dagelijks (`PlanningDeadlineHostedService`). Het dashboard leest enkel die tabel; projectdetail en planning rekenen live.
- **Dashboard:** meldingtype `Planning` in het bestaande meldingenpaneel (te laat = Actie vereist, krap = Op te lossen). Uitzondering op de regel van 7b: planningsmeldingen zijn ook in Actie vereist te snoozen. De sleutel bevat de tekst, dus een gewijzigd aantal dagen toont de melding opnieuw.
- **Projectdetail:** `.gl-v2-notice-compact` (`is-danger`/`is-warning`) onder de planningsregel, hoogstens 4 regels.
- **Mail:** enkel te laat, enkel naar de projectleider, één per project, enkel bij de dagelijkse controle; opnieuw als de marge slechter wordt of de deadline wijzigt. Uit te zetten met `Planning:DeadlineMail` = false (standaard uit in Development).

## Update 01/12/2026 — Dashboard projectleider: planning op de werfkaart (design-handoff 1d, "CRM Dashboards per rol")

Geen migratie bovenop 177.

- **Bron:** `PlanningService.Dashboard(projectIds)` rekent live per project (zelfde engine als projectdetail); de meldingen (E5) komen sindsdien uit dezelfde berekening. Opgeleverde/stopgezette projecten en gebruikers zonder leesrecht op de planning houden de oude voetregel, KPI en volgorde.
- **Werfkaart:** `GlV2/_ProjectPlanningRegel` (einde → deadline, chip `.gl-v2-project-marge` is-late/is-krap/is-ok, tijdsbalk van start tot het latere van einde en deadline, streepjes vandaag en deadline). Zonder planning/deadline een actielink. Mobiele rij: enkel de chip.
- **Marge:** werkdagen; goud bij minder dan 10, groen vanaf 10 (`PlanningDeadlines.KrapTotEnMet` = 9, geldt ook voor meldingen en planningpagina).
- **Fysiek:** `PlanningMarkerPct` = geplande stand vandaag (duur-gewogen uit de planning); zin eronder, "achter" vanaf 5 procentpunten. Fysiek zelf blijft `ProjectVoortgang`: twee verschillende meetwijzen.
- **Kaart is geen `<a>` meer:** `.gl-v2-project-open` ligt over de kaart; links binnen de kaart krijgen `z-index: 2`. Geldt ook voor Projecten/Index.
- **KPI:** `GlV2KpiItemVm.Url` maakt een kaart klikbaar; Achterstallig = niet-afgevinkte taken voorbij hun einde.
- **Rangschikken:** contextmenu `#mw-sort-menu` (marge standaard, eigen volgorde, naam, opleverdatum), keuze in cookie `gl_v2_werven_sort`; de knop Rangschikken enkel bij eigen volgorde.
- **Projectenlijst (Projecten/IndexV2, ook "Laad meer" en eigen projecten):** dezelfde termijnlijn, zonder de geplande stand bij Fysiek (`ProjectWerfCardVM.ToonGepland` = false). Laden via `PlanningKaartLader`; enkel projecten met een planning worden doorgerekend.

## Update 01/12/2026 — Planning aanpassen aan een beschrijving (projectsjabloon)

**Migratie `178_PlanningSjabloonTaak_Norm.sql` vóór app-start.**

- Taakrij in de sjablooneditor: veld **Norm** (m² per werkdag) met knop gebouw/laag.
- Projectsjabloonvenster, enkel gebouw met één planning: blok `#gl-v2-pl-pj-q-aanpas` (oppervlaktes per bouwlaag, knop, wijzigingen `.gl-v2-pl-pj-wz` met vinkje en reden, doorgerekende duur, uitklapbare takentabel). Nieuwe taken staan uit.
- De AI levert enkel wijzigingen (`PlanningAanpassingen`: weglaten, omvang %, duur zonder norm, volgorde, nieuwe taken); `PlanningSjabloonAanpasser` past ze toe op een kopie en weigert kringen; duren en einde komen uit de planningsmotor.
- De AI-aanvraag loopt als opdracht in het geheugen (`PlanningAanpassingOpdrachten`), de pagina vraagt elke 3 s de stand.
- Oppervlaktes en wijzigingen worden niet bij de bewaarde keuze van het project opgeslagen.

## Punten op plan: schermvullend plan met zwevende bediening (punt 70, 10/12/2026)

`Views/Projecten/Issues/PlanV2.cshtml` + `gl-v2-projecten-punten-plan.css/.js`. Het plan (`.gl-v2-pp-stage`) vult de inhoud; de hoogte zet de JS.
Alles zweeft erboven (`.gl-v2-pp-float`): plankiezer en filters linksboven (de statusfilter is ook de legende), smalle plannenstrook vanaf 1280px,
plannenpaneel, pin-kaart rechts, zoom rechtsonder. Onder 768px worden paneel, filters en pin-kaart bottom sheets en komt er een zwevende knop **Punt**.

- `GlV2ProjectMenuVm.Compact = true`: ook op brede schermen enkel de iconenbalk van het projectmenu, met een knop om het te openen.
- `PuntPlanViewer`-opties voor schermvullend gebruik: `bar:false`, `wheelZoom`, `mousePan`, `mouseDrag`, `onZoom`; API `zoomBy`, `fit`, `goto`. Zonder opties gedraagt de viewer zich zoals voordien.

Nieuw punt op het plan: `_PuntSnelV2.cshtml` + `gl-v2-punt-snel.css/.js` (`.gl-v2-qp-*`): zwevende kaart (computer), zijpaneel 360 (tablet), bottom sheet (gsm); keuzes als knopjes (`.gl-v2-qp-chip`, `.is-last` = goud "Laatst").
Planversies: banner `.gl-v2-pp-banner` (goud / `.is-blue`) en het venster `.gl-v2-po-*` (`gl-v2-punt-overzetten.css/.js`, ontwerp 70h-j).

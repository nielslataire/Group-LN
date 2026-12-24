<!-- LOVABLE:BEGIN -->
> [!IMPORTANT]
> This project is connected to [Lovable](https://lovable.dev). Avoid rewriting
> published git history — force pushing, or rebasing/amending/squashing commits
> that are already pushed — as it rewrites history on Lovable's side and the
> user will likely lose their project history.
>
> Commits you push to the connected branch sync back to Lovable and show up in
> the editor, so keep the branch in a working state.

## What Lovable manages

Rules outside this block are the project's own. Change the pieces below in
Lovable, not by hand. With the [Lovable MCP](https://mcp.lovable.dev)
connected, `send_message` asks Lovable to do it; otherwise ask the user to
use the editor.

- **Database.** Do not add or edit `supabase/migrations/` or `drizzle/`.
  Ask Lovable to change the schema.
- **Generated files.** Do not edit a file whose header says it is automatically
  generated.
- **AI gateway.** Keep model calls on Lovable's gateway, and keep
  `LOVABLE_API_KEY` out of browser code.
- **Connectors.** Lovable provides native connectors. `list_connectors` shows
  which are enabled; `get_connector_setup_url` only returns the dashboard link. When a
  connector is enabled, calls go through the connector gateway and need
  `LOVABLE_API_KEY`. When Lovable does not provide one, users can bring their
  own key and store it in Secrets.
- **Secrets.** Lovable manages them. Do not put secret values in the repo.
<!-- LOVABLE:END -->

## Projectregels

- Ontwerp-prototype voor bouwenconstructie.be; de opmaak wordt nadien overgezet naar een ASP.NET MVC-site. Waarom: houd markup semantisch (header/nav/main/section/article/address), styling in tokens en utilities, en JavaScript tot het strikte minimum (enkel het mobiele menu), zodat overzetten naar Razor-views eenvoudig blijft.
- Bedrijfsgegevens staan in `src/lib/site.ts`, projectinhoud in `src/lib/projects.ts`; componenten bevatten geen hard-coded contactgegevens. Waarom: één bron voor header, footer en pagina's.
- Nieuwe pagina's volgen de bestaande URL's van de site (`/Projects`, `/Projects/ProjectBySlug/<slug>`, `/References`, `/References/ReferenceBySlug/<slug>`, `/Contact`); wijkt een pad af, dan komt er een 301-redirect. Waarom: SEO-waarde behouden.
- Ontbrekende inhoud tonen met de component `Todo` ("[AAN TE VULLEN]"), nooit met verzonnen gegevens.

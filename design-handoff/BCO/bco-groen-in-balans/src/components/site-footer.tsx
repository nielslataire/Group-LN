import logo from "@/assets/logo-bco-wit.webp.asset.json";
import { Todo } from "@/components/todo";
import { site } from "@/lib/site";

export function SiteFooter() {
  return (
    <footer className="on-dark bg-primary text-primary-foreground">
      <div className="container-site grid gap-10 py-14 md:grid-cols-12 md:py-20">
        <div className="md:col-span-5">
          <img
            src={logo.url}
            alt="Bco, a part of Group LN"
            width={560}
            height={245}
            loading="lazy"
            className="h-14 w-auto"
          />
          <p className="mt-6 max-w-sm text-sm leading-relaxed text-primary-foreground/80">
            Aannemer in de residentiële sector. Wij bouwen nieuwbouwappartementen en -woningen in
            Oost- en West-Vlaanderen.
          </p>
        </div>

        <div className="md:col-span-4">
          <h2 className="eyebrow text-primary-foreground/70">Contact</h2>
          <address className="mt-4 space-y-1 text-sm not-italic leading-relaxed">
            <p>
              {site.street}
              <br />
              {site.postalCode} {site.city}
            </p>
            <p>
              <a href={site.phoneHref} className="inline-block py-1 underline-offset-4 hover:underline">
                {site.phoneDisplay}
              </a>
            </p>
            <p>
              <a href={`mailto:${site.email}`} className="inline-block py-1 underline-offset-4 hover:underline">
                {site.email}
              </a>
            </p>
          </address>
        </div>

        <div className="md:col-span-3">
          <h2 className="eyebrow text-primary-foreground/70">Volg ons</h2>
          <ul className="mt-4 space-y-1 text-sm">
            <li>
              <a href={site.groupLnUrl} className="inline-block py-1 underline-offset-4 hover:underline">
                groupln.be
              </a>
            </li>
            <li>
              <a href={site.facebookUrl} className="inline-block py-1 underline-offset-4 hover:underline">
                Facebook
              </a>
            </li>
            <li>
              <a href={site.linkedinUrl} className="inline-block py-1 underline-offset-4 hover:underline">
                LinkedIn
              </a>
            </li>
          </ul>
        </div>
      </div>

      <div className="border-t border-primary-foreground/20">
        <div className="container-site flex flex-col gap-2 py-6 text-xs text-primary-foreground/80 md:flex-row md:justify-between">
          <p>© {site.name}. Ondernemingsnummer: <Todo /></p>
          <p>Privacyverklaring: <Todo /></p>
        </div>
      </div>
    </footer>
  );
}

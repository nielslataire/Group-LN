import { createFileRoute, Link } from "@tanstack/react-router";
import { ArrowDown, ArrowUpRight, Mail, MapPin, Phone } from "lucide-react";

import { ResponsiveImage } from "@/components/responsive-image";
import { CubeLines } from "@/components/cube-lines";
import { OpeningVideo } from "@/components/opening-video";
import { Todo } from "@/components/todo";
import {
  overigeRealisaties,
  uitgelichteRealisaties,
  werven,
} from "@/lib/projects";
import { site } from "@/lib/site";

const title = "Bco | Aannemer nieuwbouw in Oost- en West-Vlaanderen";
const description =
  "Bco bouwt al meer dan 25 jaar nieuwbouwappartementen en -woningen in Oost- en West-Vlaanderen. Volg onze werven en bekijk onze realisaties.";

const structuredData = {
  "@context": "https://schema.org",
  "@type": "GeneralContractor",
  name: site.name,
  url: site.url,
  telephone: "+3292164950",
  email: site.email,
  parentOrganization: { "@type": "Organization", name: "Group LN", url: site.groupLnUrl },
  address: {
    "@type": "PostalAddress",
    streetAddress: site.street,
    postalCode: site.postalCode,
    addressLocality: site.city,
    addressCountry: "BE",
  },
  areaServed: ["Oost-Vlaanderen", "West-Vlaanderen"],
};

export const Route = createFileRoute("/")({
  head: () => ({
    meta: [
      { title },
      { name: "description", content: description },
      { property: "og:title", content: title },
      { property: "og:description", content: description },
      { property: "og:type", content: "website" },
      { name: "twitter:card", content: "summary_large_image" },
    ],
    links: [{ rel: "canonical", href: `${site.url}/` }],
    scripts: [{ type: "application/ld+json", children: JSON.stringify(structuredData) }],
  }),
  component: Index,
});

function Index() {
  return (
    <>
      <section aria-labelledby="hero-titel" className="home-opening on-dark flex flex-col text-primary-foreground">
        <div className="relative isolate flex min-h-0 flex-1 flex-col justify-end overflow-hidden">
        <OpeningVideo />
        <div aria-hidden="true" className="opening-shade absolute inset-0 -z-10" />
        <div className="container-site pb-8 pt-16 md:pb-12">
          <div className="joint max-w-3xl border-primary-foreground">
            <h1 id="hero-titel" className="opening-title font-display font-medium">
              <span className="block">Nieuwbouw</span>
              <span className="block">met Bco.</span>
            </h1>
            <p className="mt-5 max-w-md text-base leading-relaxed md:text-lg">Woningen en appartementen in Oost- en West-Vlaanderen.</p>
          </div>
        </div>
        </div>
        <div className="bg-primary">
          <div className="container-site flex min-h-16 flex-wrap items-center justify-between gap-x-6 md:min-h-20">
            <p className="text-xs md:text-sm">Verkaveling Keerstraat — Vlekkem</p>
            <Link to="/" hash="werven" className="inline-flex min-h-11 items-center gap-2 text-xs underline-offset-8 hover:underline md:gap-5 md:text-sm">
              Onze werven <ArrowDown aria-hidden="true" className="size-4" />
            </Link>
          </div>
        </div>
      </section>

      {/* Onze werven */}
      <section id="werven" aria-labelledby="werven-titel" className="py-16 md:py-28">
        <div className="container-site">
          <div className="grid gap-6 lg:grid-cols-12 lg:items-end">
            <div className="lg:col-span-7">
              <h2
                id="werven-titel"
                className="font-display text-3xl font-medium leading-tight tracking-tight text-primary md:text-5xl"
              >
                Onze werven
              </h2>
            </div>
            <p className="max-w-md leading-relaxed text-muted-foreground lg:col-span-5 lg:justify-self-end">
              Per werf ziet u in welke bouwfase wij zitten. De verkoop van de woningen en
              appartementen verloopt via Group LN.
            </p>
          </div>

          <ul className="mt-12 grid gap-x-8 gap-y-14 md:mt-16 md:grid-cols-2 lg:grid-cols-3">
            {werven.map((werf) => (
              <li key={werf.slug}>
                <article className="flex h-full flex-col">
                  <ResponsiveImage
                    photo={werf.photo}
                    sizes="(min-width: 1024px) 30vw, (min-width: 768px) 46vw, 100vw"
                    className="aspect-[4/3] w-full object-cover"
                  />
                  <p className="eyebrow mt-5 text-muted-foreground">{werf.place}</p>
                  <h3 className="mt-2 font-display text-2xl font-medium leading-tight"><Link to="/Projects/ProjectBySlug/$slug" params={{ slug: werf.slug }} className="text-primary underline-offset-4 hover:underline">{werf.name}</Link></h3>
                  <p className="mt-2 text-sm text-muted-foreground lg:min-h-10">
                    {werf.summary}
                    {werf.architect ? ` · Architect: ${werf.architect}` : ""}
                  </p>

                  <div className="mt-6 border-t border-primary/30 pt-5">
                    <p className="text-sm font-semibold">
                      Huidige bouwfase: <Todo />
                    </p>
                    <p className="mt-4 text-sm text-muted-foreground">
                      Laatste werfupdate: <Todo />
                    </p>
                  </div>

                  <a
                    href={site.groupLnUrl}
                    target="_blank"
                    rel="noopener"
                    className="mt-6 inline-flex min-h-11 items-center gap-1 self-start border-b border-primary text-sm font-semibold text-primary hover:border-b-2"
                  >
                    Aanbod bekijken op groupln.be
                    <ArrowUpRight aria-hidden="true" className="size-4" />
                    <span className="sr-only">
                      voor {werf.name} (opent in een nieuw venster)
                    </span>
                  </a>
                </article>
              </li>
            ))}
          </ul>
          <Link to="/Projects" className="mt-10 inline-flex min-h-12 items-center gap-4 border-b border-primary text-sm font-medium text-primary">Alle werven bekijken <ArrowUpRight aria-hidden="true" className="size-4" /></Link>
        </div>
      </section>

      <section id="over-bco" aria-labelledby="over-titel" className="green-plane on-dark py-20 md:py-36">
        <CubeLines className="-left-24 top-1/2 h-[135%] -translate-y-1/2" />
        <div className="container-site grid gap-8 md:grid-cols-2 md:gap-20">
          <h2 id="over-titel" className="font-display text-3xl font-medium tracking-tight md:text-5xl">Over Bco</h2>
          <div className="joint max-w-xl space-y-5 border-primary-foreground/50 leading-relaxed text-primary-foreground/90 md:text-lg">
            <p>Bco bouwt al meer dan 25 jaar nieuwbouwappartementen en woningen in Oost- en West-Vlaanderen. Wij maken deel uit van Group LN.</p>
            <p>Wij begeleiden de uitvoering en stemmen de werken af met de architect en de onderaannemers. Voor de verkoop van onze woningen en appartementen kunt u terecht bij Group LN.</p>
          </div>
        </div>
      </section>

      {/* Realisaties */}
      <section id="realisaties" aria-labelledby="realisaties-titel" className="py-16 md:py-28">
        <div className="container-site">
          <h2
            id="realisaties-titel"
            className="max-w-3xl font-display text-3xl font-medium leading-tight tracking-tight text-primary md:text-5xl"
          >
            Realisaties
          </h2>

          <ul className="mt-12 grid gap-x-8 gap-y-10 md:mt-16 md:grid-cols-12">
            {uitgelichteRealisaties.map((item, i) => (
              <li key={item.name} className={i === 0 || i === 3 ? "md:col-span-7" : "md:col-span-5"}>
                <figure>
                  <ResponsiveImage
                    photo={item.photo}
                    sizes="(min-width: 768px) 56vw, 100vw"
                    className="h-64 w-full object-cover md:h-[26rem]"
                  />
                  <figcaption className="mt-4 grid min-w-0 gap-2 border-b border-border pb-4 lg:grid-cols-[minmax(0,1fr)_auto] lg:items-baseline lg:gap-4">
                    <Link to="/References/ReferenceBySlug/$slug" params={{ slug: item.slug }} className="font-display text-xl font-medium leading-tight text-primary underline-offset-4 hover:underline">{item.name}</Link>
                    <span className="eyebrow text-muted-foreground">{item.place}</span>
                  </figcaption>
                </figure>
              </li>
            ))}
          </ul>

          <div className="mt-16 grid gap-8 lg:grid-cols-12">
            <h3 className="eyebrow text-primary lg:col-span-3">Andere realisaties</h3>
            <ul className="grid gap-x-8 sm:grid-cols-2 lg:col-span-9 lg:grid-cols-3">
              {overigeRealisaties.map((item) => (
                <li
                  key={item.name}
                  className="flex items-baseline justify-between gap-4 border-t border-border py-3 text-sm"
                >
                  <Link to="/References/ReferenceBySlug/$slug" params={{ slug: item.slug }} className="font-medium underline-offset-4 hover:text-primary hover:underline">{item.name}</Link>
                  <span className="text-muted-foreground">{item.place}</span>
                </li>
              ))}
            </ul>
          </div>
          <Link to="/References" className="mt-10 inline-flex min-h-12 items-center gap-4 border-b border-primary text-sm font-medium text-primary">Alle realisaties bekijken <ArrowUpRight aria-hidden="true" className="size-4" /></Link>
        </div>
      </section>

      {/* Doorverwijzing naar Group LN */}
      <section aria-labelledby="groupln-titel" className="bg-accent">
        <div className="container-site grid gap-6 py-14 md:grid-cols-12 md:items-center md:py-20">
          <div className="joint border-primary md:col-span-8">
            <h2 id="groupln-titel" className="font-display text-2xl font-medium leading-tight text-primary md:text-4xl">
              Woningen en appartementen te koop
            </h2>
            <p className="mt-3 max-w-xl leading-relaxed text-foreground/80">
              Het volledige aanbod, de plannen en de beschikbaarheid vindt u bij Group LN.
            </p>
          </div>
          <a
            href={site.groupLnUrl}
            target="_blank"
            rel="noopener"
            className="inline-flex min-h-12 items-center justify-center gap-2 bg-primary px-6 text-sm font-semibold text-primary-foreground hover:bg-primary/90 md:col-span-4 md:justify-self-end"
          >
            Naar het aanbod op groupln.be
            <ArrowUpRight aria-hidden="true" className="size-4" />
            <span className="sr-only">(opent in een nieuw venster)</span>
          </a>
        </div>
      </section>

      {/* Contact */}
      <section id="contact" aria-labelledby="contact-titel" className="py-16 md:py-28">
        <div className="container-site grid gap-12 lg:grid-cols-12">
          <div className="lg:col-span-6">
            <h2
              id="contact-titel"
              className="font-display text-3xl font-medium leading-tight tracking-tight text-primary md:text-5xl"
            >
              Contact
            </h2>
            <p className="mt-6 max-w-md leading-relaxed text-muted-foreground">
              Heeft u een vraag over een project? Bel ons of stuur een e-mail.
            </p>
            <Link to="/Contact" className="mt-6 inline-flex min-h-12 items-center gap-4 border-b border-primary text-sm font-medium text-primary">Naar de contactpagina <ArrowUpRight aria-hidden="true" className="size-4" /></Link>
          </div>

          <address className="not-italic lg:col-span-5 lg:col-start-8">
            <ul>
              <li className="border-t border-border py-6">
                <p className="eyebrow text-primary">Telefoon</p>
                <a
                  href={site.phoneHref}
                  className="mt-2 inline-flex min-h-11 items-center gap-3 font-display text-3xl text-primary underline-offset-4 hover:underline md:text-4xl"
                >
                  <Phone aria-hidden="true" className="size-5 text-primary" />
                  {site.phoneDisplay}
                </a>
                <p className="mt-1 text-sm text-muted-foreground">
                  Bereikbaar: <Todo />
                </p>
              </li>
              <li className="border-t border-border py-6">
                <p className="eyebrow text-primary">E-mail</p>
                <a
                  href={`mailto:${site.email}`}
                  className="mt-2 inline-flex min-h-11 items-center gap-3 text-lg font-medium break-all underline-offset-4 hover:text-primary hover:underline"
                >
                  <Mail aria-hidden="true" className="size-5 shrink-0 text-primary" />
                  {site.email}
                </a>
              </li>
              <li className="border-y border-border py-6">
                <p className="eyebrow text-primary">Adres</p>
                <a
                  href={site.mapsUrl}
                  target="_blank"
                  rel="noopener"
                  className="mt-2 inline-flex min-h-11 items-center gap-3 text-lg font-medium underline-offset-4 hover:text-primary hover:underline"
                >
                  <MapPin aria-hidden="true" className="size-5 shrink-0 text-primary" />
                  <span>
                    {site.street}, {site.postalCode} {site.city}
                  </span>
                  <span className="sr-only">(routebeschrijving, opent in een nieuw venster)</span>
                </a>
              </li>
            </ul>
          </address>
        </div>
      </section>
    </>
  );
}

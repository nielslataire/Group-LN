import { createFileRoute, Link } from "@tanstack/react-router";
import { ArrowUpRight } from "lucide-react";
import { PageIntro } from "@/components/page-intro";
import { ResponsiveImage } from "@/components/responsive-image";
import { overigeRealisaties, uitgelichteRealisaties } from "@/lib/projects";
import { pageMeta } from "@/lib/page-meta";

export const Route = createFileRoute("/References/")({
  head: () => pageMeta("Realisaties", "Ontdek gerealiseerde woningen en appartementen van Bco in Vlaanderen, van Merelbeke tot de kust.", "/References"),
  component: ReferencesPage,
});

function ReferencesPage() {
  return <>
    <PageIntro title="Realisaties" overlap><p>Een selectie van onze gerealiseerde woningen en appartementen in Vlaanderen.</p></PageIntro>
    <section aria-label="Uitgelichte realisaties" className="container-site relative -mt-16 pb-16 md:-mt-32 md:pb-24">
      <ul className="grid items-start gap-x-10 gap-y-12 md:grid-cols-12">
        {uitgelichteRealisaties.map((item, index) => <li key={item.slug} className={index % 3 === 0 ? "md:col-span-7" : "md:col-span-5 md:pt-20"}>
          <Link to="/References/ReferenceBySlug/$slug" params={{ slug: item.slug }} className="group block" aria-label={`Bekijk ${item.name}`}>
            <ResponsiveImage photo={item.photo} priority={index === 0} sizes="(min-width: 768px) 60vw, 100vw" className="aspect-[4/3] w-full object-cover" />
            <div className="mt-5 grid grid-cols-[minmax(0,1fr)_auto] gap-4 border-b border-border pb-5">
              <div className="min-w-0"><h2 className="text-2xl font-medium leading-tight tracking-tight text-primary underline-offset-4 group-hover:underline">{item.name}</h2><p className="mt-2 text-sm text-muted-foreground">{item.place}</p></div>
              <ArrowUpRight aria-hidden="true" className="size-5 shrink-0 text-primary" />
            </div>
          </Link>
        </li>)}
      </ul>
    </section>
    <section className="bg-accent py-14 md:py-20" aria-labelledby="andere-realisaties">
      <div className="container-site grid gap-8 lg:grid-cols-12">
        <h2 id="andere-realisaties" className="text-2xl font-medium tracking-tight text-primary lg:col-span-4">Andere realisaties</h2>
        <ul className="grid gap-x-8 md:grid-cols-2 lg:col-span-8">{overigeRealisaties.map(item => <li key={item.slug} className="border-t border-primary/30">
          <Link to="/References/ReferenceBySlug/$slug" params={{ slug: item.slug }} className="grid min-h-20 grid-cols-[minmax(0,1fr)_auto] items-center gap-4 py-4 text-primary underline-offset-4 hover:underline"><span className="min-w-0"><span className="block font-medium">{item.name}</span><span className="mt-1 block text-sm text-foreground/75">{item.place}</span></span><ArrowUpRight aria-hidden="true" className="size-4" /></Link>
        </li>)}</ul>
      </div>
    </section>
  </>;
}
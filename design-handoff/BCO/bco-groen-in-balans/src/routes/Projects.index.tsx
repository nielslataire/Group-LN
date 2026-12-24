import { createFileRoute, Link } from "@tanstack/react-router";
import { ArrowUpRight } from "lucide-react";
import { PageIntro } from "@/components/page-intro";
import { ResponsiveImage } from "@/components/responsive-image";
import { ProjectContact } from "@/components/project-contact";
import { Todo } from "@/components/todo";
import { werven } from "@/lib/projects";
import { pageMeta } from "@/lib/page-meta";

export const Route = createFileRoute("/Projects/")({
  head: () => pageMeta("Onze werven", "Bekijk de nieuwbouwprojecten van Bco in Oost- en West-Vlaanderen. Ontdek elke werf en het aanbod bij Group LN.", "/Projects"),
  component: ProjectsPage,
});

function ProjectsPage() {
  return <>
    <PageIntro title="Onze werven" overlap><p>Nieuwbouwwoningen en appartementen in uitvoering. Bekijk de projecten en volg de werken.</p></PageIntro>
    <section aria-label="Werven in uitvoering" className="container-site relative -mt-16 pb-16 md:-mt-32 md:pb-28">
      <ul className="grid gap-x-10 gap-y-14 md:grid-cols-2">
        {werven.map((werf, index) => <li key={werf.slug} className={index === 0 ? "md:col-span-2" : ""}>
          <article>
            <Link to="/Projects/ProjectBySlug/$slug" params={{ slug: werf.slug }} className="group block" aria-label={`Bekijk ${werf.name}`}>
              <ResponsiveImage photo={werf.photo} priority={index === 0} sizes={index === 0 ? "100vw" : "(min-width: 768px) 50vw, 100vw"} className={index === 0 ? "aspect-[4/3] w-full object-cover md:aspect-[2/1]" : "aspect-[4/3] w-full object-cover"} />
              <div className="mt-5 grid grid-cols-[minmax(0,1fr)_auto] gap-5">
                <div className="min-w-0"><p className="eyebrow text-muted-foreground">{werf.place}</p><h2 className="mt-2 text-2xl font-medium leading-tight tracking-tight text-primary underline-offset-4 group-hover:underline md:text-3xl">{werf.name}</h2></div>
                <ArrowUpRight aria-hidden="true" className="mt-6 size-6 shrink-0 text-primary" />
              </div>
            </Link>
            <div className="mt-4 border-t border-border pt-4 text-sm leading-relaxed text-muted-foreground"><p>{werf.summary}</p><p className="mt-2">Bouwfase: <Todo /></p></div>
          </article>
        </li>)}
      </ul>
    </section>
    <ProjectContact selling />
  </>;
}
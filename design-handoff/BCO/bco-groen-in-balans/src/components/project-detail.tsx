import { Link } from "@tanstack/react-router";
import { ArrowLeft } from "lucide-react";
import { CubeLines } from "@/components/cube-lines";
import { ProjectContact } from "@/components/project-contact";
import { ResponsiveImage } from "@/components/responsive-image";
import { Todo } from "@/components/todo";
import type { Realisatie, Werf } from "@/lib/projects";

export function ProjectDetail({ project, kind }: { project: Werf | Realisatie; kind: "werf" | "realisatie" }) {
  const isWerf = kind === "werf";
  return <>
    <div className="green-plane on-dark">
      <CubeLines className="-right-16 -top-10 h-[150%]" />
      <div className={`container-site pt-6 md:pt-10 ${project.photo ? "pb-28 md:pb-48" : "pb-14 md:pb-20"}`}>
        <Link to={isWerf ? "/Projects" : "/References"} className="inline-flex min-h-11 items-center gap-3 text-sm text-primary-foreground/85 underline-offset-4 hover:text-primary-foreground hover:underline"><ArrowLeft aria-hidden="true" className="size-4" />{isWerf ? "Alle werven" : "Alle realisaties"}</Link>
        <div className="mt-8 grid gap-5 md:mt-14 lg:grid-cols-12 lg:items-end">
          <h1 className="page-title lg:col-span-8">{project.name}</h1>
          <p className="text-primary-foreground/85 lg:col-span-4 lg:justify-self-end">{project.place}</p>
        </div>
      </div>
    </div>
    {project.photo ? <div className="container-site relative -mt-16 md:-mt-32"><ResponsiveImage photo={project.photo} priority sizes="100vw" className="aspect-[4/3] w-full object-cover md:aspect-[2/1]" /></div> : <div className="container-site pt-10"><p className="border-y border-border py-8 text-sm text-muted-foreground">Projectfoto’s: <Todo /></p></div>}
    <section className="container-site grid gap-12 py-14 md:py-24 lg:grid-cols-12" aria-labelledby="projectinformatie">
      <div className="lg:col-span-7">
        <h2 id="projectinformatie" className="text-2xl font-medium tracking-tight text-primary md:text-3xl">{isWerf ? "Over deze werf" : "Over deze realisatie"}</h2>
        {"summary" in project && <p className="mt-5 text-lg leading-relaxed">{project.summary} in {project.place}.</p>}
        <p className="mt-5 leading-relaxed text-muted-foreground">Projectbeschrijving: <Todo /></p>
        {isWerf && <div className="mt-12 border-t border-border pt-8"><h2 className="text-2xl font-medium tracking-tight text-primary">Werfvoortgang</h2><p className="mt-5 text-muted-foreground">Laatste update: <Todo /></p><p className="mt-3 text-muted-foreground">Werfverslag en voortgangsfoto’s: <Todo /></p></div>}
      </div>
      <dl className="joint self-start border-primary lg:col-span-4 lg:col-start-9">
        <div className="pb-5"><dt className="eyebrow text-primary">Locatie</dt><dd className="mt-2">{project.place}</dd></div>
        <div className="border-t border-border py-5"><dt className="eyebrow text-primary">{isWerf ? "Bouwfase" : "Oplevering"}</dt><dd className="mt-2"><Todo /></dd></div>
        <div className="border-t border-border pt-5"><dt className="eyebrow text-primary">Architect</dt><dd className="mt-2">{"architect" in project && project.architect ? project.architect : <Todo />}</dd></div>
      </dl>
    </section>
    <ProjectContact selling={isWerf} />
  </>;
}

import { createFileRoute, Link, notFound, type ErrorComponentProps } from "@tanstack/react-router";
import { ProjectDetail } from "@/components/project-detail";
import { overigeRealisaties, uitgelichteRealisaties } from "@/lib/projects";
import { pageMeta } from "@/lib/page-meta";

export const Route = createFileRoute("/References/ReferenceBySlug/$slug")({
  loader: ({ params }) => {
    const project = [...uitgelichteRealisaties, ...overigeRealisaties].find(item => item.slug === params.slug);
    if (!project) throw notFound();
    return project;
  },
  head: ({ loaderData }) => loaderData ? pageMeta(loaderData.name, `Bekijk ${loaderData.name} in ${loaderData.place}, een realisatie van Bco.`, `/References/ReferenceBySlug/${loaderData.slug}`, loaderData.photo?.large) : { meta: [{ title: "Realisatie niet gevonden | Bco" }, { name: "robots", content: "noindex" }] },
  component: ReferencePage,
  notFoundComponent: () => <div className="container-site py-24"><h1 className="page-title">Realisatie niet gevonden</h1><Link to="/References" className="mt-8 action-link">Alle realisaties</Link></div>,
  errorComponent: ({ error }: ErrorComponentProps) => <div className="container-site py-24"><h1 className="page-title">Deze realisatie kon niet geladen worden</h1><p className="mt-5">{error instanceof Error ? "Probeer het opnieuw via het overzicht." : "Ga terug naar het overzicht."}</p><Link to="/References" className="mt-8 action-link">Alle realisaties</Link></div>,
});

function ReferencePage() { return <ProjectDetail project={Route.useLoaderData()} kind="realisatie" />; }
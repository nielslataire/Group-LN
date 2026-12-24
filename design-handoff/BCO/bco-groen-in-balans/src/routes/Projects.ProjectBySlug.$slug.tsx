import { createFileRoute, Link, notFound, type ErrorComponentProps } from "@tanstack/react-router";
import { ProjectDetail } from "@/components/project-detail";
import { werven } from "@/lib/projects";
import { pageMeta } from "@/lib/page-meta";

export const Route = createFileRoute("/Projects/ProjectBySlug/$slug")({
  loader: ({ params }) => {
    const project = werven.find(item => item.slug === params.slug);
    if (!project) throw notFound();
    return project;
  },
  head: ({ loaderData }) => loaderData ? pageMeta(loaderData.name, `${loaderData.summary} in ${loaderData.place}. Bekijk deze werf van Bco en vind het verkoopaanbod bij Group LN.`, `/Projects/ProjectBySlug/${loaderData.slug}`, loaderData.photo.large) : { meta: [{ title: "Werf niet gevonden | Bco" }, { name: "robots", content: "noindex" }] },
  component: ProjectPage,
  notFoundComponent: () => <div className="container-site py-24"><h1 className="page-title">Werf niet gevonden</h1><Link to="/Projects" className="mt-8 action-link">Alle werven</Link></div>,
  errorComponent: ({ error }: ErrorComponentProps) => <div className="container-site py-24"><h1 className="page-title">Deze werf kon niet geladen worden</h1><p className="mt-5">{error instanceof Error ? "Probeer het opnieuw via het overzicht." : "Ga terug naar het overzicht."}</p><Link to="/Projects" className="mt-8 action-link">Alle werven</Link></div>,
});

function ProjectPage() { return <ProjectDetail project={Route.useLoaderData()} kind="werf" />; }
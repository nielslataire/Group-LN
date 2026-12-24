import { Link } from "@tanstack/react-router";
import { ArrowUpRight } from "lucide-react";
import { site } from "@/lib/site";

export function ProjectContact({ selling = false }: { selling?: boolean }) {
  return (
    <section className="bg-accent py-14 md:py-20" aria-labelledby="project-contact-titel">
      <div className="container-site grid gap-6 md:grid-cols-[minmax(0,1fr)_auto] md:items-center">
        <div className="joint border-primary">
          <h2 id="project-contact-titel" className="text-2xl font-medium tracking-tight text-primary md:text-3xl">{selling ? "Interesse in een nieuwbouwwoning?" : "Een vraag over dit project?"}</h2>
          <p className="mt-3 max-w-xl leading-relaxed text-foreground/80">{selling ? "Plannen, prijzen en beschikbaarheid vindt u bij Group LN." : "Neem contact op met Bco. Wij helpen u graag verder."}</p>
        </div>
        {selling ? (
          <a href={site.groupLnUrl} target="_blank" rel="noopener" className="action-link">Naar Group LN <ArrowUpRight aria-hidden="true" className="size-4" /><span className="sr-only">(opent in een nieuw venster)</span></a>
        ) : <Link to="/Contact" className="action-link">Contact opnemen <ArrowUpRight aria-hidden="true" className="size-4" /></Link>}
      </div>
    </section>
  );
}

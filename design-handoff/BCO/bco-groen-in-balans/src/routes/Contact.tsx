import { createFileRoute } from "@tanstack/react-router";
import { ArrowUpRight } from "lucide-react";
import { PageIntro } from "@/components/page-intro";
import { Todo } from "@/components/todo";
import { site } from "@/lib/site";
import { pageMeta } from "@/lib/page-meta";

export const Route = createFileRoute("/Contact")({
  head: () => pageMeta("Contact", "Neem contact op met Bco voor vragen over onze nieuwbouwprojecten. Bel +32 (0)9 216 49 50 of bezoek ons in Drongen.", "/Contact"),
  component: ContactPage,
});

function ContactPage() {
  const inputClass = "mt-2 min-h-12 w-full border border-input bg-background px-4 py-3 text-base";
  return <>
    <PageIntro title="Contact"><p>Heeft u een vraag over een werf of realisatie? Bel ons of stuur een e-mail.</p></PageIntro>
    <section aria-label="Contactgegevens en bericht" className="container-site grid gap-14 pb-16 md:pb-24 pt-14 md:pt-20 lg:grid-cols-12 lg:gap-20">
      <div className="min-w-0 lg:col-span-5">
        <address className="not-italic">
          <div className="border-t border-border py-6"><h2 className="eyebrow text-primary">Telefoon</h2><a href={site.phoneHref} className="mt-3 inline-flex min-h-11 text-2xl font-medium tracking-tight text-primary underline-offset-4 hover:underline sm:text-3xl">{site.phoneDisplay}</a></div>
          <div className="border-t border-border py-6"><h2 className="eyebrow text-primary">E-mail</h2><a href={`mailto:${site.email}`} className="mt-3 inline-flex min-h-11 max-w-full items-center break-all text-lg font-medium hover:text-primary">{site.email}</a></div>
          <div className="border-y border-border py-6"><h2 className="eyebrow text-primary">Ons kantoor</h2><p className="mt-3 text-lg leading-relaxed">{site.street}<br />{site.postalCode} {site.city}</p><a href={site.mapsUrl} target="_blank" rel="noopener" className="mt-4 inline-flex min-h-11 items-center gap-3 text-sm font-medium text-primary underline underline-offset-4">Routebeschrijving <ArrowUpRight aria-hidden="true" className="size-4" /><span className="sr-only">(opent in een nieuw venster)</span></a></div>
        </address>
        <p className="mt-5 text-sm text-muted-foreground">Openingsuren: <Todo /></p>
        <div className="mt-10 bg-accent p-6 md:p-8"><div className="joint border-primary"><h2 className="text-xl font-medium text-primary">Een woning kopen?</h2><p className="mt-3 text-sm leading-relaxed text-foreground/80">Voor plannen en beschikbaarheid kunt u terecht bij Group LN.</p><a href={site.groupLnUrl} target="_blank" rel="noopener" className="mt-3 inline-flex min-h-11 items-center gap-3 text-sm font-medium text-primary underline underline-offset-4">Aanbod op groupln.be <ArrowUpRight aria-hidden="true" className="size-4" /><span className="sr-only">(opent in een nieuw venster)</span></a></div></div>
      </div>
      <div className="min-w-0 lg:col-span-7">
        <h2 className="text-2xl font-medium tracking-tight text-primary md:text-3xl">Stuur ons een bericht</h2>
        <p id="formulier-uitleg" className="mt-4 text-sm leading-relaxed text-muted-foreground">Dit formulier is een ontwerp en verzendt nog geen berichten. Neem voorlopig telefonisch of per e-mail contact op.</p>
        <form aria-label="Contactformulier (ontwerp)" aria-describedby="formulier-uitleg" className="mt-8">
          <fieldset disabled className="grid min-w-0 gap-6">
            <legend className="sr-only">Contactformulier — verzending nog niet aangesloten</legend>
            <div className="grid gap-6 sm:grid-cols-2"><label className="min-w-0 text-sm font-medium" htmlFor="contact-naam">Uw naam<input id="contact-naam" name="name" autoComplete="name" required className={inputClass} /></label><label className="min-w-0 text-sm font-medium" htmlFor="contact-email">E-mailadres<input id="contact-email" name="email" type="email" autoComplete="email" required className={inputClass} /></label></div>
            <label className="text-sm font-medium" htmlFor="contact-telefoon">Telefoonnummer <span className="font-normal text-muted-foreground">(optioneel)</span><input id="contact-telefoon" name="phone" type="tel" autoComplete="tel" className={inputClass} /></label>
            <label className="text-sm font-medium" htmlFor="contact-project">Project <span className="font-normal text-muted-foreground">(optioneel)</span><input id="contact-project" name="project" className={inputClass} /></label>
            <label className="text-sm font-medium" htmlFor="contact-bericht">Uw bericht<textarea id="contact-bericht" name="message" required rows={6} className={`${inputClass} resize-y`} /></label>
            <p className="text-sm text-muted-foreground">Privacy-informatie: <Todo /></p>
            <button type="submit" disabled className="action-link justify-self-start opacity-60">Bericht verzenden — nog niet actief</button>
          </fieldset>
        </form>
      </div>
    </section>
  </>;
}
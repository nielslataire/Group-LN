import { Mail, Phone } from "lucide-react";

import { site } from "@/lib/site";

/** Altijd zichtbare belknop op mobiel. Puur HTML en CSS, geen script nodig. */
export function MobileCallBar() {
  return (
    <div className="fixed inset-x-0 bottom-0 z-50 flex border-t border-border bg-background pb-[env(safe-area-inset-bottom)] md:hidden">
      <a
        href={site.phoneHref}
        className="flex min-h-14 flex-1 items-center justify-center gap-2 bg-primary text-base font-semibold text-primary-foreground"
      >
        <Phone aria-hidden="true" className="size-5" />
        Bel {site.phoneDisplay}
      </a>
      <a
        href={`mailto:${site.email}`}
        className="flex min-h-14 w-16 items-center justify-center text-primary"
      >
        <Mail aria-hidden="true" className="size-5" />
        <span className="sr-only">Stuur een e-mail naar {site.email}</span>
      </a>
    </div>
  );
}

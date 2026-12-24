import { Link } from "@tanstack/react-router";
import { ArrowUpRight, Menu, Phone, X } from "lucide-react";
import { useState } from "react";

import logo from "@/assets/logo-bco-kleur.webp.asset.json";
import { site } from "@/lib/site";

const navItems = [
  { to: "/Projects", label: "Onze werven" },
  { to: "/References", label: "Realisaties" },
  { to: "/", hash: "over-bco", label: "Over Bco" },
  { to: "/Contact", label: "Contact" },
] as const;

export function SiteHeader() {
  const [open, setOpen] = useState(false);

  return (
    <header className="sticky top-0 z-40 border-b border-border bg-background">
      <div className="container-site flex h-16 items-center justify-between gap-6 md:h-20">
        <Link to="/" className="shrink-0" aria-label="Bco, naar de startpagina">
          <img
            src={logo.url}
            alt="Bco, a part of Group LN"
            width={560}
            height={245}
            className="h-11 w-auto md:h-14"
          />
        </Link>

        <nav aria-label="Hoofdnavigatie" className="hidden lg:block">
          <ul className="flex items-center gap-6 text-sm font-medium">
            {navItems.map((item) => (
              <li key={item.label}>
                <Link
                  to={item.to}
                  {...("hash" in item ? { hash: item.hash } : {})}
                  activeOptions={{ exact: true, includeHash: true }}
                  activeProps={{ className: "border-primary text-primary" }}
                  inactiveProps={{ className: "border-transparent" }}
                  className="inline-flex h-20 items-center border-b-2 hover:border-primary hover:text-primary"
                >
                  {item.label}
                </Link>
              </li>
            ))}
          </ul>
        </nav>

        <div className="hidden items-center gap-4 lg:flex">
          <a
            href={site.groupLnUrl}
            target="_blank"
            rel="noopener"
            className="inline-flex min-h-11 items-center gap-1 text-sm font-medium text-primary underline-offset-8 hover:underline"
          >
            Te koop via Group LN
            <ArrowUpRight aria-hidden="true" className="size-4" />
            <span className="sr-only">(opent in een nieuw venster)</span>
          </a>
          <a
            href={site.phoneHref}
            className="inline-flex min-h-11 items-center gap-2 bg-primary px-4 text-sm font-semibold text-primary-foreground hover:underline hover:underline-offset-4"
          >
            <Phone aria-hidden="true" className="size-4" />
            {site.phoneDisplay}
          </a>
        </div>

        <button
          type="button"
          className="inline-flex size-11 items-center justify-center border border-primary text-primary lg:hidden"
          aria-expanded={open}
          aria-controls="mobiel-menu"
          onClick={() => setOpen((v) => !v)}
        >
          {open ? <X aria-hidden="true" className="size-5" /> : <Menu aria-hidden="true" className="size-5" />}
          <span className="sr-only">{open ? "Menu sluiten" : "Menu openen"}</span>
        </button>
      </div>

      <nav
        id="mobiel-menu"
        aria-label="Mobiele navigatie"
        hidden={!open}
        className="border-t border-border bg-background lg:hidden"
      >
        <ul className="container-site divide-y divide-border py-2">
          {navItems.map((item) => (
            <li key={item.label}>
              <Link
                to={item.to}
                {...("hash" in item ? { hash: item.hash } : {})}
                onClick={() => setOpen(false)}
                className="flex min-h-12 items-center font-display text-2xl text-primary"
              >
                {item.label}
              </Link>
            </li>
          ))}
          <li>
            <a
              href={site.groupLnUrl}
              target="_blank"
              rel="noopener"
              className="flex min-h-12 items-center gap-1 text-sm font-semibold text-primary"
            >
              Te koop via Group LN
              <ArrowUpRight aria-hidden="true" className="size-4" />
              <span className="sr-only">(opent in een nieuw venster)</span>
            </a>
          </li>
        </ul>
      </nav>
    </header>
  );
}

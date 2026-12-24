import type { ReactNode } from "react";

import { CubeLines } from "@/components/cube-lines";

/** Groen titelvlak. Met `overlap` schuift het eerste beeld van de pagina over de onderrand. */
export function PageIntro({ title, children, overlap = false }: { title: string; children: ReactNode; overlap?: boolean }) {
  return (
    <div className="green-plane on-dark">
      <CubeLines className="-right-16 -top-10 h-[150%]" />
      <div className={`container-site grid gap-6 pt-14 md:pt-24 lg:grid-cols-12 lg:items-end ${overlap ? "pb-28 md:pb-48" : "pb-14 md:pb-24"}`}>
        <h1 className="page-title lg:col-span-7">{title}</h1>
        <div className="max-w-md leading-relaxed text-primary-foreground/85 lg:col-span-5 lg:justify-self-end">{children}</div>
      </div>
    </div>
  );
}

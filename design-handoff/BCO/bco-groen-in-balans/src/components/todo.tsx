import { TODO } from "@/lib/site";

/** Zichtbare markering voor inhoud die de klant nog moet aanleveren. */
export function Todo() {
  return <mark className="bg-lime/40 px-1 font-medium text-foreground">{TODO}</mark>;
}

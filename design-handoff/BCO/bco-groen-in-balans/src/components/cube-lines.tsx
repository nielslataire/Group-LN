/**
 * Lijntekening van de kubus uit het Bco-logo: zes buitenranden en drie voegen.
 * Louter decoratief, altijd binnen een groen vlak (position: relative; overflow: hidden).
 */
export function CubeLines({ className = "" }: { className?: string }) {
  return (
    <svg
      aria-hidden="true"
      focusable="false"
      viewBox="0 0 100 100"
      fill="none"
      stroke="currentColor"
      strokeWidth="0.35"
      className={`cube-lines pointer-events-none absolute -z-10 hidden md:block ${className}`}
    >
      <path d="M50 1 92.4 25.5v49L50 99 7.6 74.5v-49z" />
      <path d="M7.6 25.5 50 50l42.4-24.5M50 50v49" />
    </svg>
  );
}

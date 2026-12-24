import { useEffect, useRef, useState } from "react";
import { Pause, Play } from "lucide-react";
import video from "@/assets/keerstraat-loop.mp4.asset.json";
import { heroPhoto } from "@/lib/projects";
import { ResponsiveImage } from "@/components/responsive-image";

export function OpeningVideo() {
  const ref = useRef<HTMLVideoElement>(null);
  const [playing, setPlaying] = useState(false);

  useEffect(() => {
    const preference = window.matchMedia("(prefers-reduced-motion: reduce)");
    const sync = () => {
      if (preference.matches) ref.current?.pause();
      else void ref.current?.play().catch(() => setPlaying(false));
    };
    sync();
    preference.addEventListener("change", sync);
    return () => preference.removeEventListener("change", sync);
  }, []);

  return (
    <>
      <ResponsiveImage photo={heroPhoto} priority sizes="100vw" className="absolute inset-0 -z-20 h-full w-full object-cover object-[58%_center]" />
      <video
        ref={ref}
        src={video.url}
        poster={heroPhoto.large}
        width={1280}
        height={858}
        muted
        loop
        playsInline
        preload="none"
        aria-label="Projectbeeld Verkaveling Keerstraat"
        onPlay={() => setPlaying(true)}
        onPause={() => setPlaying(false)}
        className="absolute inset-0 -z-20 h-full w-full object-cover object-[58%_center]"
      />
      <button
        type="button"
        aria-label={playing ? "Video pauzeren" : "Video afspelen"}
        onClick={() => {
          if (playing) ref.current?.pause();
          else void ref.current?.play().catch(() => setPlaying(false));
        }}
        className="absolute right-5 top-5 flex size-11 items-center justify-center border border-primary-foreground/60 bg-foreground/40 text-primary-foreground hover:bg-foreground/70 md:right-10 md:top-8"
      >
        {playing ? <Pause aria-hidden="true" className="size-4" /> : <Play aria-hidden="true" className="size-4" />}
      </button>
    </>
  );
}
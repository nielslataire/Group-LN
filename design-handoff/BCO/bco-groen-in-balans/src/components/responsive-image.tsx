import type { Photo } from "@/lib/projects";

type Props = {
  photo: Photo;
  sizes: string;
  className?: string;
  /** Enkel voor het eerste beeld dat de bezoeker ziet. */
  priority?: boolean;
};

export function ResponsiveImage({ photo, sizes, className, priority = false }: Props) {
  return (
    <img
      src={photo.large}
      srcSet={`${photo.small} 640w, ${photo.large} ${photo.width}w`}
      sizes={sizes}
      width={photo.width}
      height={photo.height}
      alt={photo.alt}
      loading={priority ? "eager" : "lazy"}
      fetchPriority={priority ? "high" : "auto"}
      decoding="async"
      className={className}
    />
  );
}

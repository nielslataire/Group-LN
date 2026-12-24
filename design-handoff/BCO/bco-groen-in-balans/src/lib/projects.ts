import heroLg from "@/assets/hero-keerstraat-1280.webp.asset.json";
import heroSm from "@/assets/hero-keerstraat-640.webp.asset.json";
import keerstraatLg from "@/assets/werf-keerstraat-1280.webp.asset.json";
import keerstraatSm from "@/assets/werf-keerstraat-640.webp.asset.json";
import cauxydeLg from "@/assets/werf-cauxyde-1280.webp.asset.json";
import cauxydeSm from "@/assets/werf-cauxyde-640.webp.asset.json";
import rudderLg from "@/assets/werf-rudderstraat-1280.webp.asset.json";
import rudderSm from "@/assets/werf-rudderstraat-640.webp.asset.json";
import ketenhoekLg from "@/assets/realisatie-ketenhoekstraat-1280.webp.asset.json";
import ketenhoekSm from "@/assets/realisatie-ketenhoekstraat-640.webp.asset.json";
import kervijnLg from "@/assets/realisatie-kervijn-1280.webp.asset.json";
import kervijnSm from "@/assets/realisatie-kervijn-640.webp.asset.json";
import wonnegaardeLg from "@/assets/realisatie-wonnegaarde-1280.webp.asset.json";
import wonnegaardeSm from "@/assets/realisatie-wonnegaarde-640.webp.asset.json";
import sportstraatLg from "@/assets/realisatie-sportstraat-1280.webp.asset.json";
import sportstraatSm from "@/assets/realisatie-sportstraat-640.webp.asset.json";

export type Photo = {
  large: string;
  small: string;
  width: number;
  height: number;
  alt: string;
};

export const heroPhoto: Photo = {
  large: heroLg.url,
  small: heroSm.url,
  width: 1280,
  height: 859,
  alt: "Nieuwbouwwoningen van de Verkaveling Keerstraat in Vlekkem bij valavond, met lichte gevelsteen en houten accenten",
};

export type Werf = {
  slug: string;
  name: string;
  place: string;
  summary: string;
  architect?: string;
  photo: Photo;
};

// Bron: de huidige pagina "Woonprojecten" op bouwenconstructie.be.
export const werven: Werf[] = [
  {
    slug: "verkaveling-keerstraat-vlekkem",
    name: "Verkaveling Keerstraat",
    place: "Vlekkem (Erpe-Mere)",
    summary: "Vier nieuwbouwwoningen",
    architect: "TARCH Architectenbureau",
    photo: {
      large: keerstraatLg.url,
      small: keerstraatSm.url,
      width: 1280,
      height: 853,
      alt: "Vrijstaande nieuwbouwwoning met plat dak en tuin, Verkaveling Keerstraat in Vlekkem",
    },
  },
  {
    slug: "villa-cauxyde-koksijde",
    name: "Villa Cauxyde",
    place: "Koksijde",
    summary: "Twee nieuwbouwvilla's",
    architect: "TARCH Architectenbureau",
    photo: {
      large: cauxydeLg.url,
      small: cauxydeSm.url,
      width: 1280,
      height: 853,
      alt: "Moderne villa met houten gevelbekleding en grote glaspartijen, Villa Cauxyde in Koksijde",
    },
  },
  {
    slug: "renaat-de-rudderstraat-deinze",
    name: "Renaat De Rudderstraat",
    place: "Landegem (Deinze)",
    summary: "Drie nieuwbouwwoningen",
    photo: {
      large: rudderLg.url,
      small: rudderSm.url,
      width: 1280,
      height: 853,
      alt: "Drie nieuwbouwwoningen met witte gevels en houten lamellen aan de Renaat De Rudderstraat in Landegem",
    },
  },
];

export const bouwfasen = ["Start", "Ruwbouw", "Dak en gevel", "Afwerking", "Oplevering"];

export type Realisatie = { slug: string; name: string; place: string; photo?: Photo };

// Bron: de huidige pagina "Realisaties" op bouwenconstructie.be.
export const uitgelichteRealisaties: (Realisatie & { photo: Photo })[] = [
  {
    slug: "verkaveling-ketenhoekstraat-merelbeke",
    name: "Verkaveling Ketenhoekstraat",
    place: "Merelbeke",
    photo: {
      large: ketenhoekLg.url,
      small: ketenhoekSm.url,
      width: 1280,
      height: 853,
      alt: "Nieuwbouwwoningen rond een groene wadi, Verkaveling Ketenhoekstraat in Merelbeke",
    },
  },
  {
    slug: "parkdomein-kervijn-mariakerke-gent",
    name: "Parkdomein Kervijn",
    place: "Mariakerke (Gent)",
    photo: {
      large: kervijnLg.url,
      small: kervijnSm.url,
      width: 1200,
      height: 675,
      alt: "Gerenoveerde bakstenen woningen met tuin, Parkdomein Kervijn in Mariakerke",
    },
  },
  {
    slug: "wonnegaarde-otegem",
    name: "Wonnegaarde",
    place: "Otegem",
    photo: {
      large: wonnegaardeLg.url,
      small: wonnegaardeSm.url,
      width: 1280,
      height: 853,
      alt: "Appartementsgebouw Wonnegaarde in Otegem met lichte en donkere gevelsteen",
    },
  },
  {
    slug: "sportstraat-merelbeke",
    name: "Sportstraat",
    place: "Merelbeke",
    photo: {
      large: sportstraatLg.url,
      small: sportstraatSm.url,
      width: 1280,
      height: 853,
      alt: "Strakke nieuwbouwwoningen met witte gevels aan de Sportstraat in Merelbeke",
    },
  },
];

export const overigeRealisaties: Realisatie[] = [
  { slug: "locanda-maldegem", name: "Locanda", place: "Maldegem" },
  { slug: "elisabeth-maldegem", name: "Elisabeth", place: "Maldegem" },
  { slug: "zuidleie-beernem", name: "Zuidleie", place: "Beernem" },
  { slug: "de-vlaschaard-avelgem", name: "De Vlaschaard", place: "Avelgem" },
  { slug: "t-karveel-blankenberge", name: "'t Karveel", place: "Blankenberge" },
  { slug: "il-gallo-de-haan", name: "Il Gallo", place: "De Haan" },
  { slug: "de-vos-wenduine", name: "De Vos", place: "Wenduine" },
  { slug: "de-broderie-gits", name: "De Broderie", place: "Gits" },
  { slug: "palude-zulte", name: "Palude", place: "Zulte" },
  { slug: "floreale-gentbrugge", name: "Floreale", place: "Gentbrugge" },
  { slug: "casa-matta-gent", name: "Casa Matta", place: "Gent" },
  { slug: "zonneweelde-oostende", name: "Zonneweelde", place: "Oostende" },
];

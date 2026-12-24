#nullable disable
using System.Globalization;

namespace WWWCOPRO;

public class V4Media
{
    public V4Pic Pic { get; set; }
    public string Key { get; set; }
    public string Label { get; set; }
    public string ImageUrl { get; set; }
    public string Alt { get; set; }
}

public class V4Quote
{
    public string Text { get; set; }
    public string Person { get; set; }
}

public class V4Fact
{
    public string Label { get; set; }
    public string Value { get; set; }
}

public class V4Figure
{
    public V4Pic Pic { get; set; }
    public string ImageUrl { get; set; }
    public string Alt { get; set; }
    public string Text { get; set; }
}

public class V4Material
{
    public V4Pic Pic { get; set; }
    public string Title { get; set; }
    public string Text { get; set; }
    public string ImageUrl { get; set; }
    public string Alt { get; set; }
}

public class V4TitleText
{
    public string Title { get; set; }
    public string Text { get; set; }
}

public class V4Poi
{
    public string Category { get; set; }
    public string Name { get; set; }
    public double Lat { get; set; }
    public double Lng { get; set; }
    public string Distance { get; set; }
    public string Time { get; set; }
}

public class V4PoiCategory
{
    public string Id { get; set; }
    public string Label { get; set; }
    public string Icon { get; set; }
    public bool DefaultOn { get; set; }
}

public class V4Travel
{
    public string Destination { get; set; }
    public string Duration { get; set; }
}

public class V4Milestone
{
    public string DateText { get; set; }
    public string Title { get; set; }
// "done" | "now" | "next"
    public string Status { get; set; }
}

public class V4Doc
{
    public int Id { get; set; }
// De projectbrochure: opent het brochureformulier (zelfde mail met bijlage) i.p.v. het algemene documentformulier
    public bool IsBrochure { get; set; }
    public string Title { get; set; }
    public string Meta { get; set; }
    public string Url { get; set; }
}

public class V4Finish
{
// Kort label in de prijslijst ("Afgewerkt" / "Casco") en lang in de calculator.
    public string ShortLabel { get; set; }
    public string Label { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
}

// ───────────────────────── blokken ─────────────────────────
// Elk blok: Visible + MediaKey (welk linkerbeeld hoort erbij) + inhoud.

public class V4IntroBlock
{
    public V4IntroBlock()
    {
        Visible = true;
        MediaKey = "intro";
        Paragraphs = new List<String>();
        Facts = new List<V4Fact>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Eyebrow { get; set; }
    public string TitleLead { get; set; }
// Cursief groen tweede deel van de H1
    public string TitleEmphasis { get; set; }
    public List<string> Paragraphs { get; set; }
    public List<V4Fact> Facts { get; set; }
    public string PrimaryCtaLabel { get; set; } = "Ontvang plannen en prijzen";
    public string SecondaryCtaLabel { get; set; } = "Bekijk de prijzen";
}

public class V4StoryBlock
{
    public V4StoryBlock()
    {
        Visible = true;
        MediaKey = "story";
        Figures = new List<V4Figure>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; }
    public string Intro { get; set; }
    public List<V4Figure> Figures { get; set; }
    public bool ShowBrochureCta { get; set; } = true;
    public string BrochureEyebrow { get; set; } = "Brochure";
    public string BrochureTitle { get; set; } = "De brochure met alle materialen, afwerkingen en de volledige beschrijving.";
    public string BrochureText { get; set; } = "We sturen ze meteen naar je mailbox.";
    public string BrochureButton { get; set; } = "Vraag de brochure aan";
    public string BrochureSuccess { get; set; } = "✓ De brochure is onderweg naar je mailbox.";
}

public class V4ArchitectureBlock
{
    public V4ArchitectureBlock()
    {
        Visible = true;
        MediaKey = "architecture";
        Paragraphs = new List<String>();
        Materials = new List<V4Material>();
        Techniques = new List<V4TitleText>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Eyebrow { get; set; }
    public string Title { get; set; }
    public List<string> Paragraphs { get; set; }
    public List<V4Quote> Quotes { get; set; } = new();
    public List<V4Material> Materials { get; set; }
    public string ComfortTitle { get; set; }
    public string ComfortIntro { get; set; }
    public List<V4TitleText> Techniques { get; set; }
    public bool ShowSpecCta { get; set; } = true;
    public string SpecCtaTitle { get; set; }
    public string SpecCtaText { get; set; }
    public string SpecCtaLabel { get; set; }
    public string SpecCtaUrl { get; set; }
}

public class V4HomesBlock
{
    public V4HomesBlock()
    {
        Visible = true;
        MediaKey = "homes";
        ShowMap = true;
        ShowPriceList = true;
// Maandlastcalculator ("Wat betaal je per maand?" + "≈ … / maand" in de prijslijst) is voorlopig verborgen; op True zetten om ze terug te tonen
        ShowCalculator = false;
        ShowDocuments = false; // vervangen door het eigen blok "Documenten" (V4DocumentsBlock)
        Documents = new List<V4Doc>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; }
    public string Intro { get; set; }
// Luchtfoto onder de interactieve projectkaart
    public string AerialImageUrl { get; set; }
    public string AerialAlt { get; set; }
    public V4Pic AerialPic { get; set; }
    public bool ShowMap { get; set; }
    public bool ShowPriceList { get; set; }
// Prijzen tonen (verkoop zichtbaar); anders toont de lijst enkel beschikbaarheid en "op aanvraag"
    public bool ShowPrices { get; set; } = true;
    public string PriceListNote { get; set; }
    public string PriceListUpdated { get; set; }
    public bool ShowCalculator { get; set; }
    public string CalculatorTitle { get; set; } = "Wat betaal je per maand?";
    public string CalculatorIntro { get; set; } = "Kies een woning en stel de lening in naar jouw situatie.";
    public string CalculatorDisclaimer { get; set; } = "Indicatieve berekening, geen kredietaanbod. Excl. btw-, registratie- en notariskosten.";
    public int CalculatorDefaultDownPayment { get; set; } = 120000;
    public double CalculatorDefaultRate { get; set; } = 3.2;
    public int CalculatorDefaultYears { get; set; } = 25;
    public bool ShowDocuments { get; set; }
    public List<V4Doc> Documents { get; set; }
    public string SpecDocUrl { get; set; }
}

public class V4LocationBlock
{
    public V4LocationBlock()
    {
        Visible = true;
        MediaKey = "location";
        Guide = new List<V4TitleText>();
        Categories = new List<V4PoiCategory>();
        Pois = new List<V4Poi>();
        TravelTimes = new List<V4Travel>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; } = "Ligging";
    public string Intro { get; set; }
    public List<V4TitleText> Guide { get; set; }
    public bool ShowMap { get; set; } = true;
    public List<V4PoiCategory> Categories { get; set; }
    public List<V4Poi> Pois { get; set; }
    public List<V4Travel> TravelTimes { get; set; }
    public bool ShowCta { get; set; } = true;
    public string CtaTitle { get; set; }
    public string CtaText { get; set; }
}

public class V4BuildPhaseBlock
{
    public V4BuildPhaseBlock()
    {
        Visible = true;
        MediaKey = "buildphase";
        Milestones = new List<V4Milestone>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; } = "Bouwfase";
    public int ProgressPercent { get; set; }
    public List<V4Milestone> Milestones { get; set; }
// Uit zolang UpdatesPostUrl nergens aan een echte verzending gekoppeld is (anders toont het formulier een bevestiging zonder dat er iets bewaard wordt).
    public bool ShowUpdatesCta { get; set; } = false;
    public string UpdatesTitle { get; set; } = "Volg de werf";
    public string UpdatesText { get; set; } = "Ontvang maandelijks een korte update met foto's van de bouw.";
    public string UpdatesButton { get; set; } = "Hou mij op de hoogte";
    public string UpdatesSuccess { get; set; } = "✓ Je ontvangt de volgende werfupdate.";
}

public class V4BuyBlock
{
    public V4BuyBlock()
    {
        Visible = true;
        MediaKey = "buy";
        Steps = new List<V4TitleText>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; } = "Zo verloopt de aankoop";
    public List<V4TitleText> Steps { get; set; }
    public string CtaText { get; set; } = "De eerste stap is een vrijblijvend gesprek.";
    public string CtaLabel { get; set; } = "Vraag een kennismaking";
    public string CtaPrefilledMessage { get; set; } = "Ik wil graag een vrijblijvend kennismakingsgesprek.";
}

public class V4FaqBlock
{
    public V4FaqBlock()
    {
        Visible = true;
        MediaKey = "buy";
        Items = new List<V4TitleText>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; } = "Vragen";
// Title = vraag, Text = antwoord. Dezelfde tekst gaat ook naar de FAQPage JSON-LD.
    public List<V4TitleText> Items { get; set; }
    public string CtaText { get; set; } = "Staat je vraag er niet bij?";
    public string CtaLabel { get; set; } = "Stel je vraag";
}

public class V4ContactBlock
{
    public V4ContactBlock()
    {
        Visible = true;
        MediaKey = "contact";
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string TitleMany { get; set; } = "Welke woning wordt de jouwe?";
// Eigen titel uit CPMCore: vast, de titel past zich dan niet meer aan de gekozen woningen aan
    public string CustomTitle { get; set; }
    public string Intro { get; set; } = "Je ontvangt de brochure, plannen en prijslijst binnen één werkdag. Je contactpersoon belt je enkel als je dat wil.";
    public string ConsentText { get; set; } = "Ik ga akkoord dat Group LN mijn gegevens gebruikt om mij over dit project te contacteren.";
    public string SubmitLabel { get; set; } = "Verstuur aanvraag";
    public string ThanksTitle { get; set; } = "Bedankt, we hebben je aanvraag.";
    public string ThanksText { get; set; } = "De documenten zitten binnen één werkdag in je mailbox.";
    public string GeneralInfoLabel { get; set; } = "Algemene info";
}

// ───────────────────────── formatteren ─────────────────────────


/// <summary>Blok "Comfort en energie": titel, subtitel en puntjes; onderaan het blokje "Alle technische details" wanneer er een projectbrochure is.</summary>
public class V4ComfortBlock
{
    public V4ComfortBlock()
    {
        Visible = true;
        MediaKey = "comfort";
        Items = new List<V4TitleText>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; }
    public string Subtitle { get; set; }
    public List<V4TitleText> Items { get; set; }
    /// <summary>Projectbrochure (het lastenboek is dezelfde brochure): 0 = geen brochure, blokje "Alle technische details" niet tonen.</summary>
    public int SpecDocId { get; set; }
    public string SpecDocName { get; set; }
    public string SpecCtaTitle { get; set; } = "Alle technische details";
    public string SpecCtaText { get; set; } = "De projectbrochure beschrijft materialen, technieken en afwerking per woning.";
    public string SpecCtaLabel { get; set; } = "Projectbrochure";
}

/// <summary>Blok "Documenten": alle verkoopdocumenten van het project die niet aan een klant/eenheid hangen.</summary>
public class V4DocumentsBlock
{
    public V4DocumentsBlock()
    {
        Visible = true;
        MediaKey = "documents";
        Docs = new List<V4Doc>();
    }
    public bool Visible { get; set; }
    public string MediaKey { get; set; }
    public string Title { get; set; } = "Documenten";
    public List<V4Doc> Docs { get; set; }
}

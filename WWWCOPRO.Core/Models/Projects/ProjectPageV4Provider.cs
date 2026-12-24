#nullable disable
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using BOCore;

namespace WWWCOPRO;

/// <summary>Bouwt het ProjectPageV4Model uit de echte projectdata (zelfde bronnen als de oude site).</summary>
public static class ProjectPageV4Provider
{
    public static ProjectPageV4Model FromProject(ProjectBO data, IEnumerable<UnitWithDetailsBO> units, ProjectSalesSettingsBO settings,
        string imageBase, string canonicalUrl, ProjectWebsiteContent web = null, Dictionary<string, ProjectPictureInfo> picInfo = null,
        IEnumerable<ProjectDocBO> docs = null)
    {
        var nl = CultureInfo.GetCultureInfo("nl-BE");
        var gemeente = data.Postalcode != null ? data.Postalcode.Gemeente : "";
        var saleVisible = settings != null && settings.SaleVisible == true;

        var m = new ProjectPageV4Model
        {
            ProjectId = data.Id,
            Slug = data.Slug,
            Name = data.Name,
            Deelgemeente = gemeente,
            Gemeente = gemeente,
            Street = ((data.Street ?? "") + " " + (data.HouseNumber ?? "")).Trim(),
            StreetName = (data.Street ?? "").Trim(),
            Postcode = data.Postalcode != null ? data.Postalcode.Postcode : "",
            CanonicalUrl = canonicalUrl
        };

        ProjectPictureInfo Info(string name)
        {
            ProjectPictureInfo info = null;
            if (!string.IsNullOrWhiteSpace(name) && picInfo != null) picInfo.TryGetValue(name, out info);
            return info;
        }
        V4Pic MakePic(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            var info = Info(name);
            return new V4Pic { Base = imageBase, Name = name, Width = info?.Width ?? 0, Height = info?.Height ?? 0, HasVariants = info != null && info.HasVariants };
        }
        string AltFor(string name, string fallback)
        {
            var info = Info(name);
            return info != null && !string.IsNullOrWhiteSpace(info.AltText) ? info.AltText : fallback;
        }
        bool Allowed(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || picInfo == null) return false;
            var info = Info(name);
            return info != null && info.IsPublic;
        }

        // ── Linkerbeelden: publieke foto's uit de sectie "Galerij" ──
        var videoExts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".mp4", ".webm", ".mov", ".avi" };
        var gallery = picInfo == null ? new List<ProjectPictureInfo>()
            : picInfo.Values.Where(x => x.IsPublic && x.InGallery && x.Type != 3 && !videoExts.Contains(Path.GetExtension(x.Name)))
                .OrderBy(x => x.Type == 0 ? 0 : 1).ThenBy(x => x.SortOrder).ThenByDescending(x => x.Uploaded).ToList();
        var urls = gallery.Select(x => new
        {
            Pic = MakePic(x.Name),
            Url = imageBase + "pictures/" + x.Name,
            Alt = AltFor(x.Name, !string.IsNullOrWhiteSpace(x.Caption) ? x.Caption : data.Name)
        }).ToList();
        if (urls.Count > 0) m.OgImageUrl = urls[0].Pic.BestUrl(1280);
        var keys = new[] { "intro", "story", "architecture", "comfort", "homes", "documents", "location", "buildphase", "buy", "contact" };
        var labels = new[] { data.Name + ", " + gemeente, "Het project", "Architectuur", "Comfort en energie", "De woningen", "Documenten", "Ligging", "Bouwfase", "Kopen", "Contact" };
        for (var i = 0; i < keys.Length; i++)
        {
            var pic = urls.Count > 0 ? urls[i % urls.Count] : null;
            m.Media.Add(new V4Media { Key = keys[i], Label = labels[i], ImageUrl = pic != null ? pic.Url : "", Pic = pic?.Pic, Alt = pic != null ? pic.Alt : data.Name });
        }

        // ── Woningen ──
        foreach (var u in units.Where(x => x.Type != null && x.Type.Id == 2).OrderBy(x => x.Name))
        {
            var slpk = u.Rooms.FirstOrDefault(r => r.Type == RoomType.Slaapkamer);
            var lot = new V4Lot
            {
                Id = u.Id, Name = u.Name, Type = u.Type.Name ?? "Woning", BuildingLabel = UnitBuildingTypes.Label(u.BuildingType),
                LivingArea = (int)Math.Round(u.Surface ?? 0m, MidpointRounding.ToEven), LandArea = (int)Math.Round(u.GroundSurface ?? 0m, MidpointRounding.ToEven),
                Bedrooms = slpk != null ? slpk.Number : 0,
                HasPlan = u.Plan != null,
                Status = (u.ClientAccountId ?? 0) != 0 ? "Verkocht" : (u.IsOption ? "Optie" : "Beschikbaar")
            };
            if (lot.Status == "Beschikbaar" && saleVisible)
            {
                if (u.FinishingOptions != null && u.FinishingOptions.Count > 0)
                {
                    foreach (var fo in u.FinishingOptions.OrderBy(f => f.SortOrder))
                    {
                        var price = (u.LandValue ?? 0m) + fo.TotalValue;
                        if (price > 0) lot.Finishes.Add(new V4Finish { ShortLabel = fo.Name, Label = fo.Name, Price = price });
                    }
                }
                else if (u.TotalValue > 0) lot.Finishes.Add(new V4Finish { ShortLabel = "", Label = "", Price = u.TotalValue });
            }
            m.Lots.Add(lot);
        }

        // ── Projectkaart ──
        var hasAerial = web != null && Allowed(web.AerialImageName);
        var shapedLots = 0;
        if (hasAerial)
        {
            foreach (var lot in m.Lots)
                if (web.Shapes.TryGetValue(lot.Id, out var sh)) { lot.Polygon = sh.Polygon; lot.LabelX = sh.LabelX; lot.LabelY = sh.LabelY; shapedLots++; }
        }

        // ── Intro ──
        var hasWeb = web != null;
        {
            var b = m.Intro;
            b.Eyebrow = hasWeb && !string.IsNullOrWhiteSpace(web.Location) ? web.Location : gemeente;
            b.TitleLead = hasWeb && !string.IsNullOrWhiteSpace(web.Title) ? web.Title : data.Name;
            b.TitleEmphasis = hasWeb && !string.IsNullOrWhiteSpace(web.Subtitle) ? web.Subtitle
                : (hasWeb && !string.IsNullOrWhiteSpace(web.Title) ? "" : data.CommercialTitleNL);
            var introSource = hasWeb && !string.IsNullOrWhiteSpace(web.IntroText) ? System.Net.WebUtility.HtmlEncode(web.IntroText).Replace("\r\n", "\n") : data.CommercialTextNL;
            var plain = Regex.Replace(introSource ?? "", "<(br|/p|/div|/li)[^>]*>", "\n", RegexOptions.IgnoreCase);
            plain = System.Net.WebUtility.HtmlDecode(Regex.Replace(plain, "<[^>]+>", ""));
            foreach (var para in SplitParagraphs(plain)) b.Paragraphs.Add(para);
            if (m.Lots.Count > 0)
            {
                // Alles nog vrij: "5 woningen" i.p.v. "5 van 5" (dat leest als "nog niets verkocht")
                var vrijAantal = m.Lots.Count(l => l.Status == "Beschikbaar");
                b.Facts.Add(vrijAantal == m.Lots.Count
                    ? new V4Fact { Label = "Woningen", Value = m.Lots.Count.ToString() }
                    : new V4Fact { Label = "Beschikbaar", Value = vrijAantal + " van " + m.Lots.Count });
                if (saleVisible && m.MinPrice.HasValue) b.Facts.Add(new V4Fact { Label = "Vanaf", Value = V4Format.Eur(m.MinPrice.Value) });
                b.Facts.Add(new V4Fact { Label = "Oppervlakte", Value = V4Format.Range(m.Lots.Select(l => (decimal)l.LivingArea), " m²") });
            }
            if (hasWeb) b.Facts.AddRange(web.Kpis);
        }

        // ── Verhaal ──
        var storyHasContent = false;
        if (hasWeb)
        {
            m.Story.Title = web.StoryTitle;
            m.Story.Intro = web.StoryText;
            m.Story.ShowBrochureCta = web.ShowBrochure;
            foreach (var it in web.StoryItems)
                m.Story.Figures.Add(new V4Figure
                {
                    ImageUrl = Allowed(it.ImageUrl) ? imageBase + "pictures/" + it.ImageUrl : "",
                    Pic = Allowed(it.ImageUrl) ? MakePic(it.ImageUrl) : null,
                    Alt = AltFor(it.ImageUrl, !string.IsNullOrWhiteSpace(it.Text) ? it.Text : data.Name),
                    Text = it.Text
                });
            storyHasContent = !string.IsNullOrWhiteSpace(web.StoryTitle) || !string.IsNullOrWhiteSpace(web.StoryText) || web.StoryItems.Count > 0;
        }

        // ── Architectuur ──
        var archHasContent = false;
        if (hasWeb)
        {
            m.Architecture.Eyebrow = web.ArchEyebrow;
            m.Architecture.Title = web.ArchTitle;
            foreach (var para in SplitParagraphs(web.ArchText)) m.Architecture.Paragraphs.Add(para);
            m.Architecture.Quotes.AddRange(web.Quotes);
            foreach (var d in web.Details)
                m.Architecture.Materials.Add(new V4Material
                {
                    Title = d.Title, Text = d.Text,
                    ImageUrl = Allowed(d.ImageUrl) ? imageBase + "pictures/" + d.ImageUrl : "",
                    Pic = Allowed(d.ImageUrl) ? MakePic(d.ImageUrl) : null,
                    Alt = AltFor(d.ImageUrl, d.Title)
                });
            archHasContent = !string.IsNullOrWhiteSpace(web.ArchTitle) || !string.IsNullOrWhiteSpace(web.ArchText) ||
                             !string.IsNullOrWhiteSpace(web.ArchEyebrow) || web.Quotes.Count > 0 || web.Details.Count > 0;
        }

        // ── Comfort en energie + brochure ──
        var salesDocs = docs != null && saleVisible ? docs.ToList() : new List<ProjectDocBO>();
        var brochureDoc = salesDocs.FirstOrDefault(d => d.IsBrochure);
        var comfortHasContent = false;
        if (hasWeb)
        {
            m.Comfort.Title = web.ComfortTitle;
            m.Comfort.Subtitle = web.ComfortSubtitle;
            m.Comfort.Items.AddRange(web.ComfortItems);
            comfortHasContent = !string.IsNullOrWhiteSpace(web.ComfortTitle) || !string.IsNullOrWhiteSpace(web.ComfortSubtitle) || web.ComfortItems.Count > 0;
        }
        if (brochureDoc != null) { m.Comfort.SpecDocId = brochureDoc.Docid; m.Comfort.SpecDocName = brochureDoc.Name; }

        // ── Documenten ──
        foreach (var d in salesDocs)
            m.Documents.Docs.Add(new V4Doc { Id = d.Docid, IsBrochure = d.IsBrochure, Title = d.Name, Meta = d.DocDate.HasValue ? "van " + d.DocDate.Value.ToString("d MMMM yyyy", nl) : "" });

        // ── Ligging ──
        var locationHasContent = false;
        if (hasWeb)
        {
            var loc = m.Location;
            loc.Title = !string.IsNullOrWhiteSpace(web.LocationTitle) ? web.LocationTitle : "Ligging";
            loc.Intro = web.LocationText;
            loc.Guide.AddRange(web.GuideItems);
            loc.Pois.AddRange(web.Pois);
            loc.TravelTimes.AddRange(web.TravelTimes);
            var defs = new List<V4PoiCategory>
            {
                new() { Id = "school", Label = "Scholen", Icon = "S", DefaultOn = true },
                new() { Id = "shop", Label = "Winkels", Icon = "W", DefaultOn = true },
                new() { Id = "ov", Label = "Openbaar vervoer", Icon = "OV", DefaultOn = true },
                new() { Id = "groen", Label = "Groen", Icon = "G", DefaultOn = true },
                new() { Id = "sport", Label = "Sport", Icon = "Sp", DefaultOn = false }
            };
            loc.Categories.Clear();
            foreach (var d in defs) if (web.Pois.Any(x => x.Category == d.Id)) loc.Categories.Add(d);
            if (web.LocationLat.HasValue && web.LocationLng.HasValue)
                loc.Categories.Add(new V4PoiCategory { Id = "fiets", Label = "Fietsbereik", Icon = "◎", DefaultOn = false });
            loc.ShowMap = web.LocationLat.HasValue && web.LocationLng.HasValue;
            loc.ShowCta = true;
            var muni = !string.IsNullOrWhiteSpace(web.LocationMunicipality) ? web.LocationMunicipality : gemeente;
            loc.CtaTitle = string.IsNullOrWhiteSpace(muni) ? "Wil je weten of de buurt bij je past?" : "Wil je weten of " + V4Html.ProperName(muni) + " bij je past?";
            loc.CtaText = "We kennen de buurt en vertellen je er graag meer over.";
            if (web.LocationLat.HasValue && web.LocationLng.HasValue) { m.Lat = web.LocationLat.Value; m.Lng = web.LocationLng.Value; }
            locationHasContent = !string.IsNullOrWhiteSpace(web.LocationTitle) || !string.IsNullOrWhiteSpace(web.LocationText) ||
                                 web.GuideItems.Count > 0 || web.Pois.Count > 0 || web.TravelTimes.Count > 0 || web.LocationLat.HasValue;
        }

        // ── Volgorde + zichtbaarheid (CPMCore "Blokken op de pagina") ──
        var visibleFlags = new Dictionary<string, bool>
        {
            ["story"] = storyHasContent, ["architecture"] = archHasContent, ["comfort"] = comfortHasContent,
            ["faq"] = hasWeb && web.FaqItems.Count > 0, ["location"] = locationHasContent,
            ["homes"] = true, ["promo"] = true, ["documents"] = true, ["buy"] = true
        };
        var order = new List<string>();
        if (hasWeb && !string.IsNullOrWhiteSpace(web.BlocksJson))
        {
            try
            {
                using var doc = JsonDocument.Parse(web.BlocksJson);
                foreach (var it in doc.RootElement.EnumerateArray())
                {
                    var key = it.TryGetProperty("key", out var k) && k.ValueKind == JsonValueKind.String ? k.GetString() : null;
                    if (string.IsNullOrEmpty(key) || order.Contains(key)) continue;
                    order.Add(key);
                    if (visibleFlags.ContainsKey(key)) visibleFlags[key] = it.TryGetProperty("visible", out var v) && v.ValueKind == JsonValueKind.True;
                }
            }
            catch { /* onleesbare configuratie: standaardvolgorde */ }
        }
        foreach (var k in m.BlockOrder)
        {
            if (order.Contains(k)) continue;
            var homesAt = k == "promo" ? order.IndexOf("homes") : -1;
            if (homesAt >= 0) order.Insert(homesAt + 1, k); else order.Add(k);
        }
        m.BlockOrder = order;
        m.PromoBlockVisible = visibleFlags["promo"];

        m.Story.Visible = visibleFlags["story"] && storyHasContent;
        m.Architecture.Visible = visibleFlags["architecture"] && archHasContent;
        m.Comfort.Visible = visibleFlags["comfort"] && (comfortHasContent || m.Comfort.SpecDocId > 0);
        m.Documents.Visible = visibleFlags["documents"] && m.Documents.Docs.Count > 0;
        m.Location.Visible = visibleFlags["location"] && locationHasContent;
        m.BuildPhase.Visible = false;
        if (hasWeb) m.Faq.Items.AddRange(web.FaqItems);
        m.Faq.Visible = visibleFlags["faq"] && m.Faq.Items.Count > 0;

        {
            var h = m.Homes;
            h.Visible = m.Lots.Count > 0 && visibleFlags["homes"];
            h.Title = web != null && !string.IsNullOrWhiteSpace(web.HomesTitle) ? web.HomesTitle : "De woningen";
            h.Intro = web != null && !string.IsNullOrWhiteSpace(web.HomesIntro) ? web.HomesIntro : "Bekijk de beschikbare woningen, hun oppervlaktes en prijzen.";
            h.ShowMap = hasAerial && shapedLots > 0;
            if (hasAerial)
            {
                h.AerialImageUrl = imageBase + "pictures/" + web.AerialImageName;
                h.AerialPic = MakePic(web.AerialImageName);
                h.AerialAlt = AltFor(web.AerialImageName, "Luchtfoto van " + data.Name);
            }
            h.ShowPriceList = m.Lots.Count > 0;
            h.ShowPrices = saleVisible;
            h.ShowCalculator = false; // voorlopig verborgen
            h.ShowDocuments = false;
            h.PriceListNote = "Prijzen excl. btw, registratie- en notariskosten.";
        }
        if (!saleVisible) m.Intro.SecondaryCtaLabel = "Bekijk de woningen";

        if (hasWeb && web.BuySteps.Count > 0) m.Buy.Steps.AddRange(web.BuySteps); else m.Buy.Steps.AddRange(DefaultBuySteps());
        if (hasWeb && !string.IsNullOrWhiteSpace(web.BuyTitle)) m.Buy.Title = web.BuyTitle;
        if (hasWeb && !string.IsNullOrWhiteSpace(web.ContactTitle)) m.Contact.CustomTitle = web.ContactTitle.Trim();
        if (hasWeb && !string.IsNullOrWhiteSpace(web.ContactText)) m.Contact.Intro = web.ContactText.Trim();
        m.Buy.Visible = visibleFlags["buy"];
        return m;
    }

    private static IEnumerable<string> SplitParagraphs(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return Array.Empty<string>();
        return text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0);
    }

    private static IEnumerable<V4TitleText> DefaultBuySteps() => new[]
    {
        TT("Kennismaking", "Een gesprek over je wensen, budget en timing."),
        TT("Plannen & keuze", "Samen overlopen we plannen, lastenboek en prijs."),
        TT("Reservatie", "We houden je woning vrij terwijl je financiering rond raakt."),
        TT("Compromis & akte", "Wij begeleiden je tot bij de notaris."),
        TT("Afwerking kiezen", "Keuken, sanitair en vloeren bij onze partners."),
        TT("Sleutels", "Samen lopen we alles na. Welkom thuis.")
    };

    private static V4TitleText TT(string title, string text) => new() { Title = title, Text = text };
}

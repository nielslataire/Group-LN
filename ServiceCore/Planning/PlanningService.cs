using System.Data.Common;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;

namespace ServiceCore.Planning;

/// <summary>
/// Bouwplanning van een project: laden, wijzigen en doorrekenen. De pagina stuurt een <see cref="PlanningCommando"/> en krijgt de
/// volledig herberekende staat terug. De rekenregels staan in <see cref="PlanningCalculator"/>, de werkdagen in <see cref="WerkKalender"/>.
/// Een fase is een <see cref="PlanningSectie"/>, een taak een <see cref="PlanningTaak"/> (duur 0 = mijlpaal). Start en einde van een taak
/// worden na elke wijziging herberekend en in <c>Startdatum</c>/<c>Einddatum</c> bewaard, zodat traject en dashboards ze kunnen lezen.
/// </summary>
public partial class PlanningService : IPlanningService
{
    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-BE");
    private static readonly Regex VoorgangerRegex = new(@"^\s*(?:([^:;,]+?)\s*:\s*)?(\d+(?:\.\d+)*)\s*(FS|SS|FF|SF)?\s*([+-]\s*\d+)?\s*d?\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly cpmRunningContext _db;
    private readonly ITrajectRecalculationService? _traject;

    public PlanningService(cpmRunningContext db, ITrajectRecalculationService? traject = null)
    {
        _db = db;
        _traject = traject;
    }

    // ── Interne gegevens ──

    private sealed class Data
    {
        public required Project Project { get; init; }
        public ProjectPlanning? Kop { get; set; }
        public List<BouwPlanning> Planningen { get; set; } = new();
        public List<BouwPlanningEenheid> Eenheden { get; set; } = new();
        public List<PlanningSectie> Secties { get; set; } = new();
        public List<PlanningTaak> Taken { get; set; } = new();
        public List<PlanningAfhankelijkheid> Links { get; set; } = new();
        public required WerkKalender Kalender { get; init; }
        public bool HeeftWeerstation { get; init; }

        /// <summary>Id van de hoofdplanning; 0 zolang die nog niet in de database staat (dan zit elke fase er virtueel in).</summary>
        public int HoofdId => Planningen.FirstOrDefault(p => p.IsHoofd)?.Id ?? 0;

        public int PlanningVan(PlanningSectie s) => s.BouwPlanningId ?? HoofdId;

        public int PlanningVanTaak(PlanningTaak t)
        {
            var s = Secties.FirstOrDefault(x => x.Id == t.PlanningSectieId);
            return s == null ? HoofdId : PlanningVan(s);
        }

        /// <summary>Een geldige planning: de gevraagde als die bestaat, anders de hoofdplanning.</summary>
        public int Doel(int? planningId)
            => planningId is int p && p != 0 && Planningen.Any(x => x.Id == p) ? p : HoofdId;
    }

    private sealed class Knoop
    {
        public bool IsFase;
        public PlanningSectie? Sectie;
        public PlanningTaak? Taak;
        public Knoop? Ouder;
        public List<Knoop> Kinderen = new();
        public string Wbs = "";
        public int Niveau;
        public int Id => IsFase ? Sectie!.Id : Taak!.Id;
        public int Volgorde => IsFase ? Sectie!.Volgorde : Taak!.Volgorde;
        public string Sleutel => (IsFase ? "f" : "t") + Id;
    }

    private async Task<Data?> LaadData(int projectId)
    {
        var project = await _db.Project.FirstOrDefaultAsync(p => p.ProjectId == projectId);
        if (project == null) return null;

        var planningen = await _db.BouwPlanning.Where(b => b.ProjectId == projectId && b.IsActief)
            .OrderByDescending(b => b.IsHoofd).ThenBy(b => b.Volgorde).ThenBy(b => b.Id).ToListAsync();
        var planningIds = planningen.Select(b => b.Id).ToList();
        var eenheden = await _db.BouwPlanningEenheid.Where(e => planningIds.Contains(e.BouwPlanningId)).ToListAsync();
        var secties = await _db.PlanningSectie.Where(s => s.ProjectId == projectId && s.IsActief).ToListAsync();
        var sectieIds = secties.Select(s => s.Id).ToList();
        var taken = await _db.PlanningTaak.Where(t => sectieIds.Contains(t.PlanningSectieId)).ToListAsync();
        var taakIds = taken.Select(t => t.Id).ToList();
        var links = await _db.PlanningAfhankelijkheid.Where(l => taakIds.Contains(l.OpvolgerTaakId)).ToListAsync();
        var kop = await _db.ProjectPlanning.FirstOrDefaultAsync(k => k.ProjectId == projectId);

        return new Data
        {
            Project = project,
            Kop = kop,
            Planningen = planningen,
            Eenheden = eenheden,
            Secties = secties,
            Taken = taken,
            Links = links,
            Kalender = await LaadKalender(projectId, project.WheaterStationId),
            HeeftWeerstation = (project.WheaterStationId ?? 0) != 0,
        };
    }

    /// <summary>De uiterlijke einddatum van de bouwwerken: de aanvangsdatum van de bouwwerken plus de uitvoeringstermijn in werkdagen (met feestdagen, bouwverlof en weerverlet). Null zolang aanvangsdatum of termijn ontbreekt.</summary>
    internal static async Task<DateOnly?> UitvoeringsDeadline(cpmRunningContext db, Project project)
    {
        if (project.StartDateConstruction is not DateOnly sd || (project.ExecutionDays ?? 0) <= 0) return null;
        var kal = await LaadKalender(db, project.ProjectId, project.WheaterStationId);
        return kal.Voeg(sd, project.ExecutionDays!.Value);
    }

    /// <summary>Zelfde bronnen als <c>ProjectService.LaadWerkKalender</c>: feestdagen/bouwverlof van bedrijf + project en het verlet van het weerstation.</summary>
    private Task<WerkKalender> LaadKalender(int projectId, int? weerstationId) => LaadKalender(_db, projectId, weerstationId);

    internal static async Task<WerkKalender> LaadKalender(cpmRunningContext _db, int projectId, int? weerstationId)
    {
        var verlof = await _db.VacationDays.AsNoTracking()
            .Where(v => v.ProjectId == null || v.ProjectId == projectId)
            .Select(v => v.VacationDay).ToListAsync();
        var verlet = (weerstationId ?? 0) == 0
            ? new List<DateOnly>()
            : await _db.BadWeatherDays.AsNoTracking()
                .Where(b => b.WeatherstationId == weerstationId)
                .Select(b => b.Date).Distinct().ToListAsync();
        return new WerkKalender(verlof, verlet);
    }

    // ── Boom ──

    private static List<Knoop> BouwBoom(Data d, int planningId)
    {
        int Soort(Knoop k) => k.IsFase ? 1 : 0;

        List<Knoop> Kinderen(PlanningSectie? ouder, Knoop? ouderKnoop)
        {
            var lijst = new List<Knoop>();
            if (ouder != null)
                lijst.AddRange(d.Taken.Where(t => t.PlanningSectieId == ouder.Id).Select(t => new Knoop { Taak = t, Ouder = ouderKnoop }));
            lijst.AddRange(d.Secties.Where(s => s.ParentSectieId == ouder?.Id && (ouder != null || d.PlanningVan(s) == planningId)).Select(s => new Knoop { IsFase = true, Sectie = s, Ouder = ouderKnoop }));
            lijst = lijst.OrderBy(k => k.Volgorde).ThenBy(Soort).ThenBy(k => k.Id).ToList();
            foreach (var k in lijst.Where(k => k.IsFase)) k.Kinderen = Kinderen(k.Sectie, k);
            return lijst;
        }

        var wortels = Kinderen(null, null);

        void Nummer(List<Knoop> lijst, string voorvoegsel, int niveau)
        {
            for (var i = 0; i < lijst.Count; i++)
            {
                lijst[i].Wbs = voorvoegsel + (i + 1);
                lijst[i].Niveau = niveau;
                if (lijst[i].IsFase) Nummer(lijst[i].Kinderen, lijst[i].Wbs + ".", niveau + 1);
            }
        }
        Nummer(wortels, "", 0);
        return wortels;
    }

    private static IEnumerable<Knoop> Plat(IEnumerable<Knoop> lijst)
    {
        foreach (var k in lijst)
        {
            yield return k;
            if (k.IsFase)
                foreach (var kind in Plat(k.Kinderen)) yield return kind;
        }
    }

    /// <summary>De bomen van alle plannings van het project (de hoofdplanning, ook de virtuele met Id 0, staat er altijd in).</summary>
    private static Dictionary<int, List<Knoop>> BouwBomen(Data d)
    {
        var ids = new List<int> { d.HoofdId };
        ids.AddRange(d.Planningen.Where(p => !p.IsHoofd).Select(p => p.Id));
        return ids.Distinct().ToDictionary(id => id, id => BouwBoom(d, id));
    }

    /// <summary>Planning-id van het globale overzicht: alle plannings van het project samen, enkel lezen.</summary>
    public const int GlobaalId = -1;

    /// <summary>
    /// De boom van het globale overzicht: per planning één groep (een fase met de naam van de planning) met daaronder haar eigen fases en taken.
    /// De knopen zijn kopieën, zodat de nummering en het niveau van de echte bomen ongemoeid blijven. De WBS-nummers blijven die van de eigen planning.
    /// </summary>
    private static List<Knoop> GlobaleBoom(Data d, Doorgerekend dr)
    {
        static Knoop Kloon(Knoop k, Knoop? ouder, int niveau)
        {
            var n = new Knoop { IsFase = k.IsFase, Sectie = k.Sectie, Taak = k.Taak, Ouder = ouder, Wbs = k.Wbs, Niveau = niveau };
            foreach (var kind in k.Kinderen) n.Kinderen.Add(Kloon(kind, n, niveau + 1));
            return n;
        }

        var lijst = new List<Knoop>();
        var volgorde = dr.Bomen.Keys.OrderBy(id => id == d.HoofdId ? 0 : 1).ThenBy(id => d.Planningen.FirstOrDefault(p => p.Id == id)?.Volgorde ?? 0).ThenBy(id => id);
        foreach (var pid in volgorde)
        {
            var wortels = dr.Bomen[pid];
            if (wortels.Count == 0) continue;
            var bp = d.Planningen.FirstOrDefault(p => p.Id == pid);
            var kop = new Knoop
            {
                IsFase = true, Niveau = 0, Wbs = "",
                Sectie = new PlanningSectie { Id = -(pid + 1), Naam = bp == null || bp.IsHoofd ? "Hoofdplanning" : bp.Naam, Volgorde = lijst.Count },
            };
            foreach (var w in wortels) kop.Kinderen.Add(Kloon(w, kop, 1));
            lijst.Add(kop);
        }
        return lijst;
    }

    private static IEnumerable<Knoop> AllePlat(Dictionary<int, List<Knoop>> bomen) => bomen.Values.SelectMany(Plat);

    private static IEnumerable<Knoop> Taken(Knoop fase) => Plat(fase.Kinderen).Where(k => !k.IsFase);

    // ── Doorrekenen ──

    private sealed record Doorgerekend(PlanResultaat Resultaat, Dictionary<int, List<Knoop>> Bomen, bool MetVerlet, DateOnly ProjectStart);

    private static Doorgerekend Rekenen(Data d)
    {
        var bomen = BouwBomen(d);
        var metVerlet = d.Kop?.VerletMeetellen ?? true;
        var start = d.Project.StartDateConstruction ?? DateOnly.FromDateTime(DateTime.Today);
        var planTaken = new List<PlanTaak>();
        foreach (var (planningId, boom) in bomen.OrderBy(b => b.Key == d.HoofdId ? 0 : 1).ThenBy(b => b.Key))
        {
            var startVanaf = d.Planningen.FirstOrDefault(p => p.Id == planningId)?.StartDatum;
            var eerste = true;
            foreach (var k in Plat(boom).Where(k => !k.IsFase))
            {
                planTaken.Add(new PlanTaak(
                    k.Taak!.Id,
                    Math.Max(0, k.Taak.Duur),
                    d.Links.Where(l => l.OpvolgerTaakId == k.Taak.Id)
                           .Select(l => new PlanLink(l.VoorgangerTaakId, (PlanLinkType)l.Type, l.WachtDagen)).ToList(),
                    (PlanBeperking)k.Taak.BeperkingType,
                    k.Taak.BeperkingDatum,
                    k.Taak.Deadline,
                    k.Taak.WerkelijkStart,
                    k.Taak.IsAfgerond ? k.Taak.AfgerondOp : null,
                    k.Taak.IsAfgerond,
                    startVanaf,
                    eerste));
                eerste = false;
            }
        }

        var res = PlanningCalculator.Bereken(planTaken, start, d.Kalender, metVerlet);

        // Berekende datums bewaren (cache voor traject, dashboards en voortgang).
        foreach (var k in AllePlat(bomen).Where(k => !k.IsFase))
        {
            if (!res.Taken.TryGetValue(k.Taak!.Id, out var r)) continue;
            if (k.Taak.Startdatum != r.Start) k.Taak.Startdatum = r.Start;
            if (k.Taak.Einddatum != r.Einde) k.Taak.Einddatum = r.Einde;
        }
        return new Doorgerekend(res, bomen, metVerlet, start);
    }

    // ── Staat opbouwen ──

    public async Task<PlanningStaat> Laad(int projectId, int? planningId = null)
    {
        var d = await LaadData(projectId);
        if (d == null) return new PlanningStaat { ProjectId = projectId };
        var doel = planningId == GlobaalId ? GlobaalId : d.Doel(planningId);
        // Niets gevraagd en de hoofdplanning is leeg terwijl er wel een bouwdeel-planning is: toon die. De lege hoofdplanning is dan verborgen (zie HoofdplanningVerborgen).
        if ((planningId == null || planningId == 0) && HoofdplanningVerborgen(d)) doel = d.Planningen.Where(p => !p.IsHoofd).OrderBy(p => p.Volgorde).ThenBy(p => p.Id).First().Id;
        return await Bouw(d, Rekenen(d), doel);
    }

    /// <summary>De hoofdplanning heeft geen enkele fase en taak, en het project heeft wel een planning voor een bouwdeel: dan tonen we de lege hoofdplanning niet.</summary>
    private static bool HoofdplanningVerborgen(Data d)
        => d.Planningen.Any(p => !p.IsHoofd) && !d.Secties.Any(s => d.PlanningVan(s) == d.HoofdId) && !d.Taken.Any(t => d.PlanningVanTaak(t) == d.HoofdId);

    private static string? Iso(DateOnly? d) => d?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Dd(DateOnly d) => d.ToString("dd/MM/yyyy", Nl);

    private async Task<PlanningStaat> Bouw(Data d, Doorgerekend dr, int actief)
    {
        var res = dr.Resultaat;
        var kal = d.Kalender;
        var metVerlet = dr.MetVerlet;
        var globaal = actief == GlobaalId;
        var boom = globaal ? GlobaleBoom(d, dr) : dr.Bomen[actief];
        var actieveTaken = Plat(boom).Where(k => !k.IsFase).Select(k => k.Taak!).ToList();
        var actieveRes = actieveTaken.Where(t => res.Taken.ContainsKey(t.Id)).Select(t => res.Taken[t.Id]).ToList();
        DateOnly? planStart = actieveRes.Count > 0 ? actieveRes.Min(r => r.Start) : null;
        DateOnly? planEinde = actieveRes.Count > 0 ? actieveRes.Max(r => r.Einde) : null;

        var staat = new PlanningStaat
        {
            ProjectId = d.Project.ProjectId,
            Versie = d.Kop?.Versie ?? 0,
            HeeftPlanning = boom.Count > 0,
            ActiefPlanningId = actief,
        };

        // WBS per taak-id, voor de weergave van voorgangers: die van de getoonde planning, en die van de hoofdplanning met "H:" ervoor.
        var wbsPerTaak = Plat(boom).Where(k => !k.IsFase).ToDictionary(k => k.Taak!.Id, k => k.Wbs);
        foreach (var (pid, andereBoom) in dr.Bomen.Where(b => b.Key != actief))
        {
            var voorvoegsel = pid == d.HoofdId ? "H" : d.Planningen.FirstOrDefault(p => p.Id == pid)?.Naam;
            if (voorvoegsel == null) continue;
            foreach (var k in Plat(andereBoom).Where(k => !k.IsFase))
                wbsPerTaak[k.Taak!.Id] = voorvoegsel + ":" + k.Wbs;
        }

        // Estafettevoorstellen: dezelfde taak (naam, anders hetzelfde nummer) in elke andere bouwdeelplanning.
        var actiefIsBouwdeel = d.Planningen.Any(a => a.Id == actief && !a.IsHoofd);
        var andereTaken = actiefIsBouwdeel
            ? d.Planningen.Where(p => !p.IsHoofd && p.Id != actief).OrderBy(p => p.Volgorde)
                .Where(p => dr.Bomen.ContainsKey(p.Id))
                .Select(p => (Plan: p, Taken: Plat(dr.Bomen[p.Id]).Where(k => !k.IsFase).ToList())).ToList()
            : new List<(BouwPlanning Plan, List<Knoop> Taken)>();

        // Overzicht van alle plannings
        var eenheden = await (from u in _db.Units.AsNoTracking()
                              where u.ProjectId == d.Project.ProjectId
                              join g in _db.InvoicingPaymentGroup.AsNoTracking() on u.PaymentGroupId equals (int?)g.Id into gg
                              from g in gg.DefaultIfEmpty()
                              orderby u.Name
                              select new { u.Id, u.Name, Groep = g.Name, TypeNaam = u.Type.Name, u.Level }).ToListAsync();
        var eenheidNaam = eenheden.ToDictionary(e => e.Id, e => e.Name ?? "");
        var lijstPlannings = d.Planningen.Count > 0 ? d.Planningen : new List<BouwPlanning> { new() { Id = 0, Naam = "Hoofdplanning", IsHoofd = true } };
        foreach (var bp in lijstPlannings)
        {
            var info = new PlanningInfo
            {
                Id = bp.Id,
                Naam = bp.Naam,
                IsHoofd = bp.IsHoofd,
                Verborgen = bp.IsHoofd && HoofdplanningVerborgen(d),
                EenheidIds = d.Eenheden.Where(e => e.BouwPlanningId == bp.Id).Select(e => e.UnitId).ToList(),
                StartDatum = Iso(bp.StartDatum),
            };
            info.EenhedenTekst = info.EenheidIds.Count == 0 ? null : string.Join(", ", info.EenheidIds.Select(i => eenheidNaam.TryGetValue(i, out var nm) ? nm : "?"));
            if (dr.Bomen.TryGetValue(bp.Id, out var pb))
            {
                var ts = Plat(pb).Where(k => !k.IsFase && res.Taken.ContainsKey(k.Taak!.Id)).Select(k => res.Taken[k.Taak!.Id]).ToList();
                info.AantalTaken = ts.Count;
                if (ts.Count > 0) { info.Start = Iso(ts.Min(r => r.Start)); info.Einde = Iso(ts.Max(r => r.Einde)); }
            }
            staat.Planningen.Add(info);
        }
        foreach (var e in eenheden)
            staat.Eenheden.Add(new PlanningEenheidOptie
            {
                Id = e.Id, Naam = e.Name ?? "", GroepNaam = e.Groep, TypeNaam = e.TypeNaam, Verdieping = e.Level,
                PlanningId = d.Eenheden.FirstOrDefault(x => x.UnitId == e.Id)?.BouwPlanningId,
            });

        // Gekoppelde trajectmijlpalen (de koppeling staat aan de trajectkant: BronBinding = PlanningTaak/PlanningSectie).
        var koppelingen = await _db.Mijlpaal.AsNoTracking()
            .Where(m => m.Projecttraject.ProjectId == d.Project.ProjectId && (m.BronBinding == 4 || m.BronBinding == 5))
            .Select(m => new { m.Id, m.Naam, m.BronBinding, m.BronRefId, m.BronParam })
            .ToListAsync();
        List<PlanningMijlpaalLink> LinksVoor(int binding, int id) => koppelingen
            .Where(m => m.BronBinding == binding && (m.BronRefId ?? (int.TryParse((m.BronParam ?? "").Trim(), out var x) ? x : (int?)null)) == id)
            .Select(m => new PlanningMijlpaalLink { Id = m.Id, Naam = m.Naam }).ToList();

        var lots = await _db.ActivityGroup.AsNoTracking().ToDictionaryAsync(g => g.GroupId, g => g.Name);

        // Uitvoerders: bedrijven met een contract in dit project, plus alle die al ergens gekozen zijn.
        var contracten = await _db.Contract.AsNoTracking().Where(c => c.ProjectId == d.Project.ProjectId).Select(c => new { c.CompanyId, c.ContractSigned }).ToListAsync();
        var contractBedrijven = contracten.Select(c => c.CompanyId).Distinct().ToList();
        var gekozen = d.Secties.Where(s => s.UitvoerderCompanyId != null).Select(s => s.UitvoerderCompanyId!.Value)
            .Concat(d.Taken.Where(t => t.UitvoerderCompanyId != null).Select(t => t.UitvoerderCompanyId!.Value)).Distinct().ToList();
        var bedrijfIds = contractBedrijven.Concat(gekozen).Distinct().ToList();
        var bedrijfNamen = await _db.CompanyInfo.AsNoTracking().Where(c => bedrijfIds.Contains(c.CompanyId))
            .Select(c => new { c.CompanyId, c.BedrijfsNaam }).ToDictionaryAsync(c => c.CompanyId, c => c.BedrijfsNaam ?? "");
        // De keuzelijst bevat enkel aannemers met een contract in het project; de namen van reeds gekozen andere bedrijven blijven wel beschikbaar voor de weergave.
        foreach (var bid in contractBedrijven.Where(bedrijfNamen.ContainsKey).OrderBy(b => bedrijfNamen[b], StringComparer.CurrentCultureIgnoreCase))
            staat.Uitvoerders.Add(new PlanningUitvoerderOptie { Id = bid, Naam = bedrijfNamen[bid], InProject = contractBedrijven.Contains(bid), ContractStatus = contracten.Any(c => c.CompanyId == bid && c.ContractSigned == true) ? "getekend" : "niet getekend" });
        void ZetEffectief(PlanningRij rij, Knoop knoop)
        {
            int? eigen = knoop.IsFase ? knoop.Sectie!.UitvoerderCompanyId : knoop.Taak!.UitvoerderCompanyId;
            var effectief = eigen;
            for (var o = knoop.Ouder; effectief == null && o != null; o = o.Ouder) effectief = o.Sectie?.UitvoerderCompanyId;
            rij.UitvoerderEffectiefId = effectief;
            rij.UitvoerderGeerfd = eigen == null && effectief != null;
            rij.UitvoerderNaam = effectief != null && bedrijfNamen.TryGetValue(effectief.Value, out var nm) ? nm : null;
        }

        foreach (var k in Plat(boom))
        {
            var rij = new PlanningRij { Sleutel = k.Sleutel, Id = k.Id, Wbs = k.Wbs, Niveau = k.Niveau, OuderFaseId = k.Ouder?.Sectie?.Id };
            if (k.IsFase)
            {
                var s = k.Sectie!;
                var kinderen = Taken(k).Where(t => res.Taken.ContainsKey(t.Taak!.Id)).ToList();
                rij.Soort = "fase";
                rij.Naam = s.Naam;
                rij.TeltMee = s.TeltMeeVoorVoortgang;
                rij.UitvoerderId = s.UitvoerderCompanyId;
                ZetEffectief(rij, k);
                rij.LotId = s.ActivityGroupId;
                rij.LotNaam = s.ActivityGroupId is int lid && lots.TryGetValue(lid, out var ln) ? ln : null;
                rij.Mijlpalen = LinksVoor(5, s.Id);
                if (kinderen.Count > 0)
                {
                    var start = kinderen.Min(t => res.Taken[t.Taak!.Id].Start);
                    var einde = kinderen.Max(t => res.Taken[t.Taak!.Id].Einde);
                    rij.Start = Iso(start);
                    rij.Einde = Iso(einde);
                    rij.Duur = kal.Tel(start.AddDays(-1), einde, metVerlet);
                    var gewogen = kinderen.Where(t => t.Taak!.Duur > 0).ToList();
                    var totaal = gewogen.Sum(t => (decimal)t.Taak!.Duur);
                    rij.Voortgang = totaal > 0 ? (int)Math.Round(gewogen.Sum(t => t.Taak!.Duur * (decimal)t.Taak.VoortgangPct) / totaal, MidpointRounding.AwayFromZero) : 0;
                    rij.Afgerond = kinderen.All(t => t.Taak!.IsAfgerond);
                    rij.Kritiek = kinderen.Any(t => res.Taken[t.Taak!.Id].IsKritiek);
                    var bs = kinderen.Where(t => t.Taak!.BasisStart != null).Select(t => t.Taak!.BasisStart!.Value).ToList();
                    var be = kinderen.Where(t => t.Taak!.BasisEinde != null).Select(t => t.Taak!.BasisEinde!.Value).ToList();
                    if (bs.Count > 0 && be.Count > 0)
                    {
                        rij.BasisStart = Iso(bs.Min());
                        rij.BasisEinde = Iso(be.Max());
                        rij.Afwijking = Verschil(kal, be.Max(), einde, metVerlet);
                    }
                }
            }
            else
            {
                var t = k.Taak!;
                var r = res.Taken[t.Id];
                rij.Naam = t.Naam;
                rij.Duur = t.Duur;
                rij.IsMijlpaal = t.Duur == 0;
                rij.Start = Iso(r.Start);
                rij.Einde = Iso(r.Einde);
                rij.Voortgang = t.VoortgangPct;
                rij.Afgerond = t.IsAfgerond;
                rij.Kritiek = r.IsKritiek;
                rij.Speling = r.InCyclus ? null : r.Speling;
                foreach (var (plan, taken) in andereTaken)
                {
                    var match = taken.FirstOrDefault(x => string.Equals(x.Taak!.Naam, t.Naam, StringComparison.OrdinalIgnoreCase))
                                ?? taken.FirstOrDefault(x => x.Wbs == k.Wbs);
                    if (match != null) rij.EstafetteVoorstellen.Add(new PlanningEstafetteVoorstel { Planning = plan.Naam, Verwijzing = plan.Naam + ":" + match.Wbs, TaakId = match.Taak!.Id });
                }
                rij.Voorgangers = VoorgangersTekst(d.Links.Where(l => l.OpvolgerTaakId == t.Id), wbsPerTaak);
                rij.VoorgangerLinks = d.Links.Where(l => l.OpvolgerTaakId == t.Id && wbsPerTaak.ContainsKey(l.VoorgangerTaakId))
                    .Select(l => new PlanningLinkInfo { TaakId = l.VoorgangerTaakId, Type = ((PlanLinkType)l.Type).ToString(), Wacht = l.WachtDagen }).ToList();
                rij.BepalendeVoorganger = r.BepalendeVoorgangerId is int bv && wbsPerTaak.TryGetValue(bv, out var bw) ? bw : null;
                rij.VroegsteStart = Iso(r.VroegsteStart);
                rij.VroegsteDoor = r.VroegsteDoorId is int vd && wbsPerTaak.TryGetValue(vd, out var vw) ? vw : null;
                rij.Beperking = t.BeperkingType;
                rij.BeperkingDatum = Iso(t.BeperkingDatum);
                rij.Deadline = Iso(t.Deadline);
                rij.WerkelijkStart = Iso(t.WerkelijkStart);
                rij.WerkelijkEinde = Iso(t.AfgerondOp);
                rij.Notitie = t.Beschrijving;
                rij.VerantwoordelijkeId = t.VerantwoordelijkeUserId;
                rij.UitvoerderId = t.UitvoerderCompanyId;
                ZetEffectief(rij, k);
                rij.BasisStart = Iso(t.BasisStart);
                rij.BasisEinde = Iso(t.BasisEinde);
                if (t.BasisEinde is DateOnly bse) rij.Afwijking = Verschil(kal, bse, r.Einde, metVerlet);
                rij.Mijlpalen = LinksVoor(4, t.Id);
                foreach (var w in r.Waarschuwingen) rij.Waarschuwingen.Add(WaarschuwingTekst(w));
            }
            staat.Rijen.Add(rij);
        }

        if (!globaal) await VulSchijven(d, staat, actief);

        staat.Sjablonen = await PlanningSjabloonService.LijstVan(_db);

        // Keuzelijst voor het veld Voorgangers: alle fases en taken van alle plannings, met de tekst die je in het veld zou typen.
        var keuzeVolgorde = dr.Bomen.Keys
            .OrderBy(pid => pid == actief ? 0 : pid == d.HoofdId ? 1 : 2)
            .ThenBy(pid => d.Planningen.FirstOrDefault(p => p.Id == pid)?.Volgorde ?? 0);
        foreach (var pid in keuzeVolgorde)
        {
            var pl = d.Planningen.FirstOrDefault(p => p.Id == pid);
            var planningNaam = pl?.Naam ?? "Hoofdplanning";
            var voorvoegsel = pid == actief ? "" : pid == d.HoofdId ? "H:" : planningNaam + ":";
            foreach (var k in Plat(dr.Bomen[pid]))
                staat.Keuzes.Add(new PlanningKeuze
                {
                    Verwijzing = voorvoegsel + k.Wbs, PlanningId = pid, Planning = planningNaam, IsEigen = pid == actief,
                    Wbs = k.Wbs, Naam = k.IsFase ? k.Sectie!.Naam : k.Taak!.Naam, IsFase = k.IsFase, Niveau = k.Niveau,
                    TaakId = k.IsFase ? null : k.Taak!.Id,
                });
        }

        // Mijlpalen uit het Traject die aan de planning gekoppeld kunnen worden: vrije (handmatige) en die al aan de planning hangen.
        // Een mijlpaal die automatisch uit iets anders volgt (document, dossier, factuur …) blijft buiten de lijst: koppelen zou die bron overschrijven.
        var sectieTekst = Plat(boom).Where(k => k.IsFase).ToDictionary(k => k.Sectie!.Id, k => k.Wbs + " " + k.Sectie!.Naam);
        var taakTekst = Plat(boom).Where(k => !k.IsFase).ToDictionary(k => k.Taak!.Id, k => k.Wbs + " " + k.Taak!.Naam);
        // Mijlpalen van één woning of appartement staan in de lijst van de planning waartoe die eenheid hoort.
        var eenhedenActief = d.Eenheden.Where(e => e.BouwPlanningId == actief).Select(e => e.UnitId).ToList();
        var trajectMijlpalen = await _db.Mijlpaal.AsNoTracking()
            .Where(m => m.Projecttraject.ProjectId == d.Project.ProjectId && (m.UnitId == null || eenhedenActief.Contains(m.UnitId.Value)) && m.Status != 3
                        && (m.BronBinding == null || m.BronBinding == 0 || m.BronBinding == 4 || m.BronBinding == 5))
            .OrderBy(m => m.Volgorde)
            .Select(m => new { m.Id, m.Naam, m.UnitId, m.BronBinding, m.BronRefId, m.BronParam, FaseNaam = m.ProjecttrajectFase != null ? m.ProjecttrajectFase.Naam : null })
            .ToListAsync();
        foreach (var m in trajectMijlpalen)
        {
            var optie = new PlanningMijlpaalOptie { Id = m.Id, Naam = m.Naam ?? "", FaseNaam = m.FaseNaam, EenheidNaam = m.UnitId is int mu && eenheidNaam.TryGetValue(mu, out var mn) ? mn : null };
            var verwijst = m.BronRefId ?? (int.TryParse((m.BronParam ?? "").Trim(), out var px) ? px : (int?)null);
            if (m.BronBinding == 4 && verwijst is int tid && taakTekst.TryGetValue(tid, out var tt)) { optie.GekoppeldAanSleutel = "t" + tid; optie.GekoppeldAanTekst = tt; }
            else if (m.BronBinding == 5 && verwijst is int sid && sectieTekst.TryGetValue(sid, out var st)) { optie.GekoppeldAanSleutel = "f" + sid; optie.GekoppeldAanTekst = st; }
            staat.TrajectMijlpalen.Add(optie);
        }

        // Kop
        var kop = staat.Kop;
        kop.VerletMeetellen = metVerlet;
        kop.GeenWeerstation = !d.HeeftWeerstation;
        kop.GeenStartdatum = d.Project.StartDateConstruction == null;
        kop.ProjectStart = Iso(d.Project.StartDateConstruction);
        kop.Uitvoeringstermijn = d.Project.ExecutionDays;
        if (planStart is DateOnly ps && planEinde is DateOnly pe)
        {
            kop.Start = Iso(ps);
            kop.Einde = Iso(pe);
            kop.DuurWerkdagen = kal.Tel(ps.AddDays(-1), pe, metVerlet);
            kop.VerletDagen = kal.VerletDagen(ps, pe).Count();
        }
        var basisEinden = actieveTaken.Where(t => t.BasisEinde != null).Select(t => t.BasisEinde!.Value).ToList();
        if (basisEinden.Count > 0 && planEinde is DateOnly e2)
        {
            kop.BasisOp = d.Kop?.BasisVastgelegdOp?.ToString("dd/MM/yyyy", Nl);
            kop.BasisAfwijking = Verschil(kal, basisEinden.Max(), e2, metVerlet);
        }

        DateOnly? deadline = null;
        if (d.Project.StartDateConstruction is DateOnly sd && (d.Project.ExecutionDays ?? 0) > 0)
        {
            deadline = kal.Voeg(sd, d.Project.ExecutionDays!.Value);
            kop.Deadline = Iso(deadline);
            if (planEinde is DateOnly e3) kop.Marge = Verschil(kal, e3, deadline.Value, metVerlet);
        }

        // Nietwerkdagen rond de planning (voor de arcering in de Gantt)
        if (planStart is DateOnly s0 && planEinde is DateOnly e0)
        {
            var van = s0.AddDays(-14);
            var tot = e0.AddDays(60);
            staat.NietWerkdagen.AddRange(kal.VerlofDagen(van, tot).Select(x => new PlanningNietWerkdag { Datum = Iso(x)!, Soort = "verlof" }));
            if (metVerlet)
                staat.NietWerkdagen.AddRange(kal.VerletDagen(van, tot).Select(x => new PlanningNietWerkdag { Datum = Iso(x)!, Soort = "verlet" }));
        }

        // Meldingen
        if (staat.HeeftPlanning && planStart is DateOnly vs && planEinde is DateOnly ve)
            kop.VerlofOntbreektVanaf = JaarZonderVerlof(kal, Math.Max(vs.Year, DateTime.Today.Year), Math.Max(ve.Year, deadline?.Year ?? ve.Year));
        if (kop.VerlofOntbreektVanaf is int leeg)
            staat.Meldingen.Add(new PlanningMelding
            {
                Ernst = "warning",
                Titel = $"Geen feestdagen en bouwverlof voor {leeg}",
                Tekst = $"De verlofkalender is niet ingevuld vanaf {leeg}: het einde en de deadline staan te vroeg. Vul ze in bij Instellingen › Verlofdagen.",
                Kort = "einde en deadline staan te vroeg",
                Actie = "verlof",
            });
        if (kop.GeenStartdatum && staat.HeeftPlanning)
            staat.Meldingen.Add(new PlanningMelding { Ernst = "warning", Titel = "Geen aanvangsdatum", Tekst = "Vul de aanvangsdatum van het project in. Tot dan rekent de planning vanaf vandaag.", Kort = "de planning rekent vanaf vandaag", Actie = "project" });
        if (kop.GeenWeerstation && (d.Project.ExecutionDays ?? 0) > 0)
            staat.Meldingen.Add(new PlanningMelding { Ernst = "warning", Titel = "Geen weerstation", Tekst = "De werkdagen en de deadline rekenen zonder weerverlet. Kies een weerstation bij het project." });
        if (deadline is DateOnly dl && planEinde is DateOnly pe2 && pe2 > dl)
            staat.Meldingen.Add(new PlanningMelding
            {
                Ernst = "danger",
                Titel = $"Einde {Dd(pe2)} valt na de voorziene oplevering {Dd(dl)}",
                Tekst = $"{Dagen(kal.Tel(dl, pe2, metVerlet))} te laat.",
            });
        else if (deadline is DateOnly dk && planEinde is DateOnly pe3 && kop.Marge is int krap && krap <= PlanningDeadlines.KrapTotEnMet)
            staat.Meldingen.Add(new PlanningMelding
            {
                Ernst = "warning",
                Titel = $"Krappe marge voor de voorziene oplevering {Dd(dk)}",
                Tekst = $"Nog {Dagen(krap)} marge: het einde is {Dd(pe3)}.",
            });

        // Deadlines van het project en van de kopers met een eigen termijn (zelfde regels als het dashboard en de mail).
        var deadlines = await BerekenDeadlines(d, dr);
        if (Bewaakt(d.Project)) staat.Deadlines = deadlines;
        foreach (var k in deadlines.Where(x => x.ClientAccountId != null && (globaal || x.BouwPlanningId == null || x.BouwPlanningId == actief || d.HoofdId == actief)))
        {
            var teLaat = k.Ernst == PlanningDeadlineErnst.TeLaat;
            var welke = k.Plannings == null ? "" : $" ({k.Plannings})";
            staat.Meldingen.Add(new PlanningMelding
            {
                Ernst = "warning",
                Titel = teLaat
                    ? $"Einde {Dd(k.Einde)} valt na de voorziene oplevering van {k.Naam} ({Dd(k.Deadline)})"
                    : $"Krappe marge voor de oplevering van {k.Naam} ({Dd(k.Deadline)})",
                Tekst = teLaat
                    ? $"{Dagen(-k.Marge)} te laat volgens de afwijkende termijn van deze klant{welke}."
                    : $"Nog {Dagen(k.Marge)} marge: het einde is {Dd(k.Einde)}{welke}.",
            });
        }

        foreach (var rij in staat.Rijen.Where(r => r.Soort == "taak" && !globaal))
            foreach (var w in res.Taken[rij.Id].Waarschuwingen)
                staat.Meldingen.Add(new PlanningMelding
                {
                    Ernst = w.Type == PlanWaarschuwingType.GeenVoorganger ? "info" : "warning",
                    Titel = $"{rij.Wbs} {rij.Naam}",
                    Tekst = WaarschuwingTekst(w),
                    RijSleutel = rij.Sleutel,
                });

        staat.Lots = lots.OrderBy(l => l.Value).Select(l => new PlanningGebruiker { Id = l.Key.ToString(), Naam = l.Value }).ToList();
        staat.Gebruikers = await _db.Users.AsNoTracking().Where(u => u.IsActive)
            .OrderBy(u => u.Voornaam).ThenBy(u => u.Familienaam)
            .Select(u => new PlanningGebruiker { Id = u.UserId, Naam = (u.Voornaam + " " + u.Familienaam).Trim() })
            .ToListAsync();

        return staat;
    }

    /// <summary>Het eerste jaar in de reeks met minder dan 5 verlofdagen op een weekdag (België telt er alleen al aan feestdagen meer); null = alle jaren zijn ingevuld.</summary>
    private static int? JaarZonderVerlof(WerkKalender kal, int van, int tot)
    {
        for (var jaar = van; jaar <= tot; jaar++)
            if (kal.VerlofDagen(new DateOnly(jaar, 1, 1), new DateOnly(jaar, 12, 31)).Count() < 5) return jaar;
        return null;
    }

    // ── Deadlinewaarschuwingen (E5) ──

    /// <summary>Opgeleverde en stopgezette projecten worden niet meer bewaakt (dashboard, projectdetail en mail).</summary>
    private static bool Bewaakt(Project p) => p.DeliveryDate == null
        && p.StatusId != (int)BOCore.ProjectStatusType.Opgeleverd && p.StatusId != (int)BOCore.ProjectStatusType.Stopgezet;

    public async Task<List<PlanningDeadline>> Deadlines(int projectId)
    {
        var d = await LaadData(projectId);
        if (d == null || !Bewaakt(d.Project)) return new();
        return await BerekenDeadlines(d, Rekenen(d));
    }

    // ── Dashboard van de projectleider (design-handoff 1d) ──

    public async Task<List<PlanningDashboardProject>> Dashboard(IReadOnlyCollection<int> projectIds, DateOnly? vandaag = null)
    {
        var nu = vandaag ?? DateOnly.FromDateTime(DateTime.Today);
        var uit = new List<PlanningDashboardProject>();
        var ids = projectIds.Distinct().ToList();
        var projecten = await _db.Project.AsNoTracking().Where(p => ids.Contains(p.ProjectId)).ToListAsync();
        var metPlanning = (await _db.PlanningSectie.AsNoTracking().Where(s => ids.Contains(s.ProjectId) && s.IsActief)
            .Select(s => s.ProjectId).Distinct().ToListAsync()).ToHashSet();
        foreach (var project in projecten.Where(Bewaakt))
        {
            // Zonder planning valt er niets door te rekenen: geen reden om alles te laden.
            if (!metPlanning.Contains(project.ProjectId))
            {
                uit.Add(new PlanningDashboardProject { ProjectId = project.ProjectId, Start = project.StartDateConstruction });
                continue;
            }
            var d = await LaadData(project.ProjectId);
            if (d == null) continue;
            var dr = Rekenen(d);
            uit.Add(DashboardProject(d, dr, nu, await BerekenDeadlines(d, dr)));
            // Het doorrekenen zet datums op de geladen taken; die horen hier niet mee bewaard te worden.
            _db.ChangeTracker.Clear();
        }
        return uit;
    }

    private static PlanningDashboardProject DashboardProject(Data d, Doorgerekend dr, DateOnly vandaag, List<PlanningDeadline> deadlines)
    {
        var kal = d.Kalender;
        var taken = AllePlat(dr.Bomen).Where(k => !k.IsFase && dr.Resultaat.Taken.ContainsKey(k.Taak!.Id))
            .Select(k => (Taak: k.Taak!, Plan: dr.Resultaat.Taken[k.Taak!.Id])).ToList();
        var aanvang = d.Project.StartDateConstruction;
        var uit = new PlanningDashboardProject
        {
            ProjectId = d.Project.ProjectId,
            HeeftPlanning = taken.Count > 0,
            Start = aanvang ?? (taken.Count > 0 ? taken.Min(t => t.Plan.Start) : null),
            Einde = taken.Count > 0 ? taken.Max(t => t.Plan.Einde) : null,
            Deadline = aanvang is DateOnly a && (d.Project.ExecutionDays ?? 0) > 0 ? kal.Voeg(a, d.Project.ExecutionDays!.Value) : null,
            Deadlines = deadlines,
        };
        if (uit.Einde is DateOnly einde && uit.Deadline is DateOnly deadline)
            uit.Marge = PlanningDeadlines.Marge(kal, dr.MetVerlet, einde, deadline);

        // Zonder aanvangsdatum rekent de planning vanaf vandaag: dan is er niets achterstallig en niets te vergelijken.
        if (aanvang == null || taken.Count == 0) return uit;
        uit.Achterstallig = taken.Count(t => !t.Taak.IsAfgerond && t.Taak.VoortgangPct < 100 && t.Plan.Einde < vandaag);

        // Gewogen op duur, zoals de voortgang van een fase; mijlpalen (duur 0) tellen niet mee.
        var gewogen = taken.Where(t => t.Taak.Duur > 0).ToList();
        var totaal = gewogen.Sum(t => (decimal)t.Taak.Duur);
        if (totaal > 0 && vandaag >= taken.Min(t => t.Plan.Start))
        {
            var gedaan = gewogen.Sum(t =>
            {
                if (t.Plan.Einde < vandaag) return (decimal)t.Taak.Duur;
                if (t.Plan.Start >= vandaag) return 0m;
                var heel = Math.Max(1, kal.Tel(t.Plan.Start.AddDays(-1), t.Plan.Einde, dr.MetVerlet));
                var voorbij = kal.Tel(t.Plan.Start.AddDays(-1), vandaag.AddDays(-1), dr.MetVerlet);
                return t.Taak.Duur * Math.Min(1m, (decimal)voorbij / heel);
            });
            uit.GeplandPct = (int)Math.Round(gedaan / totaal * 100, MidpointRounding.AwayFromZero);
        }
        return uit;
    }

    private async Task<List<PlanningDeadline>> BerekenDeadlines(Data d, Doorgerekend dr)
    {
        // Zonder aanvangsdatum rekent de planning vanaf vandaag: dan valt er niets te bewaken.
        if (d.Project.StartDateConstruction is not DateOnly start) return new();
        var kal = d.Kalender;

        var plannings = new List<DeadlinePlanning>();
        foreach (var (pid, boom) in dr.Bomen)
        {
            var einden = Plat(boom).Where(k => !k.IsFase && dr.Resultaat.Taken.ContainsKey(k.Taak!.Id)).Select(k => dr.Resultaat.Taken[k.Taak!.Id].Einde).ToList();
            if (einden.Count == 0) continue;
            var bp = d.Planningen.FirstOrDefault(p => p.Id == pid);
            plannings.Add(new DeadlinePlanning(pid, bp?.Naam ?? "Hoofdplanning", pid == d.HoofdId, einden.Max(),
                d.Eenheden.Where(e => e.BouwPlanningId == pid).Select(e => e.UnitId).ToList()));
        }
        if (plannings.Count == 0) return new();

        DateOnly? projectDeadline = (d.Project.ExecutionDays ?? 0) > 0 ? kal.Voeg(start, d.Project.ExecutionDays!.Value) : null;

        // Kopers met een afwijkende uitvoeringstermijn of aanvangsdatum die nog niet opgeleverd zijn.
        var units = await _db.Units.AsNoTracking()
            .Where(u => u.ProjectId == d.Project.ProjectId && u.ClientAccountId != null)
            .Select(u => new { u.Id, KlantId = u.ClientAccountId!.Value }).ToListAsync();
        var klantIds = units.Select(u => u.KlantId).Distinct().ToList();
        var klanten = await _db.ClientAccount.AsNoTracking().Where(k => klantIds.Contains(k.Id) && k.DeliveryDate == null).ToListAsync();
        var eigen = new List<DeadlineKlant>();
        foreach (var kl in klanten)
        {
            var kStart = kl.StartDateConstruction ?? start;
            var kDagen = (kl.ExecutionDays ?? 0) > 0 ? kl.ExecutionDays!.Value : (d.Project.ExecutionDays ?? 0);
            var wijktAf = (kl.StartDateConstruction != null && kl.StartDateConstruction != start)
                          || ((kl.ExecutionDays ?? 0) > 0 && kl.ExecutionDays != d.Project.ExecutionDays);
            if (!wijktAf || kDagen <= 0) continue;
            eigen.Add(new DeadlineKlant(kl.Id, kl.Name ?? "", kal.Voeg(kStart, kDagen), units.Where(u => u.KlantId == kl.Id).Select(u => u.Id).ToList()));
        }

        var uit = PlanningDeadlines.Bereken(kal, dr.MetVerlet, projectDeadline, plannings, eigen);
        foreach (var x in uit) x.ProjectId = d.Project.ProjectId;
        return uit;
    }

    private static int Verschil(WerkKalender kal, DateOnly basis, DateOnly nu, bool metVerlet)
        => nu >= basis ? kal.Tel(basis, nu, metVerlet) : -kal.Tel(nu, basis, metVerlet);

    private static string Dagen(int n) => n == 1 ? "1 werkdag" : n + " werkdagen";

    private static string WaarschuwingTekst(PlanWaarschuwing w) => w.Type switch
    {
        PlanWaarschuwingType.DeadlineOverschreden => $"Einde na de deadline ({Dagen(w.Dagen)} te laat).",
        PlanWaarschuwingType.BeperkingOverschreden => $"Valt na de beperking ({Dagen(w.Dagen)} te laat).",
        PlanWaarschuwingType.GeenVoorganger => "Heeft geen voorganger en start op de eerste projectdag.",
        PlanWaarschuwingType.Cyclus => "Wacht op zichzelf (cyclus in de voorgangers).",
        _ => "",
    };

    private static string VoorgangersTekst(IEnumerable<PlanningAfhankelijkheid> links, Dictionary<int, string> wbs)
    {
        var delen = new List<string>();
        foreach (var l in links.OrderBy(l => wbs.TryGetValue(l.VoorgangerTaakId, out var w) ? w : ""))
        {
            if (!wbs.TryGetValue(l.VoorgangerTaakId, out var nummer)) continue;
            var type = (PlanLinkType)l.Type == PlanLinkType.FS ? "" : ((PlanLinkType)l.Type).ToString();
            var wacht = l.WachtDagen == 0 ? "" : (l.WachtDagen > 0 ? "+" : "-") + Math.Abs(l.WachtDagen) + "d";
            delen.Add(nummer + type + wacht);
        }
        return string.Join("; ", delen);
    }

    // ── Commando's ──

    public async Task<PlanningUitkomst> Voer(int projectId, PlanningCommando c, string? userId)
    {
        var d = await LaadData(projectId);
        if (d == null) return new PlanningUitkomst { Fout = "Project niet gevonden." };

        var huidigeVersie = d.Kop?.Versie ?? 0;
        if (c.Versie != huidigeVersie)
        {
            var nu = await Bouw(d, Rekenen(d), d.Doel(c.PlanningId));
            return new PlanningUitkomst
            {
                Conflict = true,
                Fout = "Iemand anders wijzigde de planning intussen. De pagina wordt herladen.",
                GewijzigdDoor = await GebruikerNaam(d.Kop?.ModifiedByUserId),
                GewijzigdOm = d.Kop?.ModifiedDate is DateTime om ? DateTime.SpecifyKind(om, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture) : null,
                Staat = nu,
            };
        }

        var voorSnap = Momentopname(d);
        var voor = d.Taken.ToDictionary(t => t.Id, t => (t.Startdatum, t.Einddatum));
        var voorEinde = d.Taken.Count > 0 ? d.Taken.Max(t => t.Einddatum) : null;
        var bewerkt = new HashSet<string>();
        var waarschuwingen = new List<string>();

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            if (d.Kop == null)
            {
                d.Kop = new ProjectPlanning { ProjectId = projectId, Versie = 0, CreatedDate = DateTime.UtcNow, VerletMeetellen = true };
                _db.ProjectPlanning.Add(d.Kop);
            }
            await ZorgVoorHoofdplanning(d);
            string? fout = c.Type switch
            {
                "taakToevoegen" => await TaakToevoegen(d, c, bewerkt),
                "faseToevoegen" => await FaseToevoegen(d, c, bewerkt),
                "wijzig" => await Wijzig(d, c, bewerkt),
                "verwijder" => await Verwijder(d, c),
                "verplaats" => await Verplaats(d, c, bewerkt),
                "verschuifFase" => VerschuifFase(d, c, bewerkt),
                "selectie" => await Selectie(d, c, bewerkt),
                "voorgangerToevoegen" => VoorgangerToevoegen(d, c, bewerkt),
                "voorgangerVerwijderen" => VoorgangerVerwijderen(d, c, bewerkt),
                "basisVastleggen" => BasisVastleggen(d),
                "verletMeetellen" => VerletMeetellen(d, c),
                "herstel" => await Herstel(d, c),
                "versieTerugzetten" => await VersieTerugzetten(d, c),
                "planningToevoegen" => await PlanningToevoegen(d, c, bewerkt),
                "planningWijzig" => await PlanningWijzig(d, c),
                "planningVerwijder" => await PlanningVerwijder(d, c),
                "sjabloonToepassen" => await SjabloonToepassen(d, c, bewerkt, waarschuwingen),
                "importeren" => await Importeren(d, c, bewerkt, waarschuwingen),
                _ => "Onbekende actie.",
            };
            if (fout != null) { await tx.RollbackAsync(); _db.ChangeTracker.Clear(); return new PlanningUitkomst { Fout = fout }; }

            // Opnieuw laden zodat de boom klopt met wat er net is bewaard, dan doorrekenen.
            await _db.SaveChangesAsync();
            d = (await LaadData(projectId))!;
            var dr = Rekenen(d);
            if (dr.Resultaat.Cyclus.Count > 0 && c.Type != "herstel" && c.Type != "versieTerugzetten")
            {
                var wbs = AllePlat(dr.Bomen).Where(k => !k.IsFase && dr.Resultaat.Cyclus.Contains(k.Taak!.Id)).Select(k => k.Wbs).ToList();
                await tx.RollbackAsync(); _db.ChangeTracker.Clear();
                return new PlanningUitkomst { Fout = $"Dat kan niet: de taken {string.Join(", ", wbs)} zouden op elkaar wachten (cyclus)." };
            }

            if (c.Proef)
            {
                var proefEinde = d.Taken.Count > 0 ? d.Taken.Max(t => t.Einddatum) : null;
                var proef = new PlanningUitkomst
                {
                    Ok = true,
                    Staat = await Bouw(d, dr, d.Doel(c.PlanningId)),
                    Verschoven = d.Taken.Where(t => voor.TryGetValue(t.Id, out var oud) && (oud.Startdatum != t.Startdatum || oud.Einddatum != t.Einddatum) && !bewerkt.Contains("t" + t.Id)).Select(t => "t" + t.Id).ToList(),
                    EindeDelta = voorEinde is DateOnly pv && proefEinde is DateOnly pn ? Verschil(d.Kalender, pv, pn, dr.MetVerlet) : 0,
                };
                // niets bewaren: ook wat het opbouwen van de stand schreef gaat mee terug
                await tx.RollbackAsync(); _db.ChangeTracker.Clear();
                return proef;
            }

            d.Kop ??= new ProjectPlanning { ProjectId = projectId, CreatedDate = DateTime.UtcNow };
            if (_db.Entry(d.Kop).State == EntityState.Detached) _db.ProjectPlanning.Add(d.Kop);
            d.Kop.Versie = huidigeVersie + 1;
            d.Kop.ModifiedDate = DateTime.UtcNow;
            d.Kop.ModifiedByUserId = userId;
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            await BewaarVersieAsync(projectId, voorSnap, c.Type, userId, voor.Count, voorEinde);
            await HerberekenTrajectAsync(projectId);

            // Plannings aanmaken, wijzigen of verwijderen is niet ongedaan te maken met een momentopname van de fases.
            var planningCommando = c.Type.StartsWith("planning", StringComparison.Ordinal) || c.Type == "sjabloonToepassen" || c.Type == "importeren";
            var nieuw = bewerkt.FirstOrDefault(b => b.StartsWith("p", StringComparison.Ordinal));
            int? nieuwId = nieuw != null && int.TryParse(nieuw[1..], out var np) ? np : null;
            var toon = c.Type == "planningVerwijder" ? d.HoofdId : d.Doel(nieuwId ?? c.PlanningId);
            var uitkomst = new PlanningUitkomst
            {
                Ok = true,
                Undo = planningCommando ? null : voorSnap,
                NieuwePlanningId = nieuwId,
                Waarschuwingen = waarschuwingen,
                Staat = await Bouw(d, dr, toon),
            };

            // Wat is er door deze wijziging verschoven?
            var verschoven = new List<string>();
            foreach (var t in d.Taken)
                if (voor.TryGetValue(t.Id, out var oud) && (oud.Startdatum != t.Startdatum || oud.Einddatum != t.Einddatum) && !bewerkt.Contains("t" + t.Id))
                    verschoven.Add("t" + t.Id);
            uitkomst.Verschoven = verschoven;
            var nuEinde = d.Taken.Count > 0 ? d.Taken.Max(t => t.Einddatum) : null;
            var delta = voorEinde is DateOnly ve && nuEinde is DateOnly ne ? Verschil(d.Kalender, ve, ne, dr.MetVerlet) : 0;
            if (verschoven.Count > 0 || delta != 0)
            {
                var delen = new List<string>();
                if (verschoven.Count > 0) delen.Add(verschoven.Count == 1 ? "1 andere taak verschoven" : $"{verschoven.Count} andere taken verschoven");
                if (delta != 0 && nuEinde is DateOnly ne2) delen.Add($"einde {(delta > 0 ? "+" : "−")}{Math.Abs(delta)} werkdag{(Math.Abs(delta) == 1 ? "" : "en")} ({Dd(ne2)})");
                uitkomst.Samenvatting = string.Join(" · ", delen);
            }
            await BewaarDeadlinesAsync(projectId, uitkomst.Staat!);
            return uitkomst;
        }
        catch
        {
            await tx.RollbackAsync();
            _db.ChangeTracker.Clear();
            throw;
        }
    }

    /// <summary>
    /// Gekoppelde trajectmijlpalen volgen de planning: na een wijziging herrekent het Traject zijn streefdata (en zet een mijlpaal op bereikt
    /// zodra haar taak afgerond is). Faalt dat, dan blijft de planning gewoon bewaard; het Traject herrekent ook zelf op de achtergrond.
    /// </summary>
    private async Task HerberekenTrajectAsync(int projectId)
    {
        if (_traject == null) return;
        try
        {
            var gekoppeld = await _db.Mijlpaal.AsNoTracking()
                .AnyAsync(m => m.Projecttraject.ProjectId == projectId && (m.BronBinding == 4 || m.BronBinding == 5));
            if (gekoppeld) await _traject.RecalculateProject(projectId, null);
        }
        catch
        {
            // bewust genegeerd: zie samenvatting
        }
    }

    /// <summary>
    /// Het dashboard volgt meteen na een wijziging. De mail vertrekt pas bij de dagelijkse controle, zodat je tijdens het werken geen mails uitlokt.
    /// Faalt dit, dan blijft de planning gewoon bewaard.
    /// </summary>
    private async Task BewaarDeadlinesAsync(int projectId, PlanningStaat staat)
    {
        try { await PlanningDeadlineService.Bewaar(_db, projectId, staat.Deadlines); }
        catch { _db.ChangeTracker.Clear(); }
    }

    private static int? VerwijstNaar(Mijlpaal m) => m.BronRefId ?? (int.TryParse((m.BronParam ?? "").Trim(), out var x) ? x : (int?)null);

    /// <summary>
    /// Het aantal hoofdeenheden (woning, appartement, commercieel) van een planning, minstens 1. Aan de hoofdplanning hangen meestal geen eenheden:
    /// ze staat dan voor het hele gebouw, dus tellen alle eenheden van het project mee die niet in een andere actieve planning zitten.
    /// </summary>
    private async Task<int> HoofdEenhedenVanPlanning(BouwPlanning planning)
    {
        var ids = await _db.BouwPlanningEenheid.AsNoTracking().Where(e => e.BouwPlanningId == planning.Id).Select(e => e.UnitId).ToListAsync();
        var eenheden = _db.Units.AsNoTracking().Where(u => u.ProjectId == planning.ProjectId);
        if (ids.Count == 0 && planning.IsHoofd)
        {
            var elders = await _db.BouwPlanning.AsNoTracking().Where(p => p.ProjectId == planning.ProjectId && p.IsActief && p.Id != planning.Id)
                .Join(_db.BouwPlanningEenheid.AsNoTracking(), p => p.Id, e => e.BouwPlanningId, (p, e) => e.UnitId).ToListAsync();
            eenheden = eenheden.Where(u => !elders.Contains(u.Id));
        }
        else eenheden = eenheden.Where(u => ids.Contains(u.Id));
        var groepen = await eenheden.Select(u => u.Type != null ? (int?)u.Type.GroupId : null).ToListAsync();
        return Math.Max(1, groepen.Count(g => g == null || g == 1 || g == 4));
    }

    public async Task<List<PlanningKoppelDoel>> KoppelDoelen(int projectId, int? unitId)
    {
        var plannings = await _db.BouwPlanning.AsNoTracking().Where(p => p.ProjectId == projectId && p.IsActief).OrderByDescending(p => p.IsHoofd).ThenBy(p => p.Volgorde).ThenBy(p => p.Id).ToListAsync();
        if (plannings.Count == 0) return new();
        var hoofd = plannings.FirstOrDefault(p => p.IsHoofd) ?? plannings[0];
        int? enkel = null;
        if (unitId is int uid)
            enkel = await _db.BouwPlanningEenheid.AsNoTracking().Where(e => e.UnitId == uid && plannings.Select(p => p.Id).Contains(e.BouwPlanningId)).Select(e => (int?)e.BouwPlanningId).FirstOrDefaultAsync();
        var secties = await _db.PlanningSectie.AsNoTracking().Where(s => s.ProjectId == projectId && s.IsActief).ToListAsync();
        var sectieIds = secties.Select(s => s.Id).ToList();
        var taken = await _db.PlanningTaak.AsNoTracking().Where(t => sectieIds.Contains(t.PlanningSectieId)).ToListAsync();
        var meer = plannings.Count > 1;
        var uit = new List<PlanningKoppelDoel>();
        foreach (var p in plannings)
        {
            if (enkel != null && p.Id != enkel) continue;
            var pn = meer ? p.Naam + " · " : "";
            // secties zonder planning horen bij de hoofdplanning
            foreach (var s in secties.Where(s => (s.BouwPlanningId ?? hoofd.Id) == p.Id).OrderBy(s => s.Volgorde).ThenBy(s => s.Id))
            {
                uit.Add(new PlanningKoppelDoel { Soort = "fase", Id = s.Id, Tekst = pn + "Fase · " + s.Naam });
                foreach (var t in taken.Where(t => t.PlanningSectieId == s.Id).OrderBy(t => t.Volgorde).ThenBy(t => t.Id))
                    uit.Add(new PlanningKoppelDoel { Soort = "taak", Id = t.Id, Tekst = pn + s.Naam + " · " + t.Naam });
            }
        }
        return uit;
    }

    public async Task<PlanningUitkomst> Koppel(int projectId, PlanningKoppelCommando c, string? userId)
    {
        if (c == null) return new PlanningUitkomst { Fout = "Geen koppeling opgegeven." };
        var isFase = c.Soort == "fase";
        var binding = isFase ? 5 : 4;

        var doelOk = isFase
            ? await _db.PlanningSectie.AnyAsync(s => s.Id == c.Id && s.ProjectId == projectId && s.IsActief)
            : await _db.PlanningTaak.AnyAsync(t => t.Id == c.Id && t.PlanningSectie.ProjectId == projectId && t.PlanningSectie.IsActief);
        if (!doelOk) return new PlanningUitkomst { Fout = isFase ? "De fase bestaat niet meer." : "De taak bestaat niet meer." };

        var ids = new[] { c.MijlpaalId, c.VorigeMijlpaalId }.Where(x => x != null).Select(x => x!.Value).Distinct().ToList();
        var mijlpalen = await _db.Mijlpaal.Where(m => ids.Contains(m.Id) && m.Projecttraject.ProjectId == projectId).ToListAsync();
        var nu = DateTime.UtcNow;

        // Eerst losmaken wat in de keuzelijst stond, maar enkel als het echt aan dit doel hing.
        if (c.VorigeMijlpaalId is int vid && vid != c.MijlpaalId)
        {
            var oud = mijlpalen.FirstOrDefault(m => m.Id == vid);
            if (oud != null && oud.BronBinding == binding && VerwijstNaar(oud) == c.Id)
            {
                oud.BronBinding = null; oud.BronRefId = null; oud.BronParam = null;
                oud.ModifiedByUserId = userId; oud.ModifiedDate = nu;
                _db.MijlpaalHistoriek.Add(new MijlpaalHistoriek
                {
                    MijlpaalId = oud.Id, Actie = (int)BOCore.MijlpaalHistoriekActie.Bijgewerkt, UserId = userId, Timestamp = nu,
                    Opmerking = "Koppeling met de planning losgemaakt",
                });
            }
        }

        if (c.MijlpaalId is int nid)
        {
            var m = mijlpalen.FirstOrDefault(x => x.Id == nid);
            if (m == null) return new PlanningUitkomst { Fout = "Deze mijlpaal hoort niet bij het Traject van dit project." };
            if (m.UnitId is int mUnit)
            {
                // Een mijlpaal van één woning mag enkel aan een taak of fase in de planning van die woning hangen (hoort ze in geen enkele planning, dan overal).
                var unitPlanning = await _db.BouwPlanningEenheid.AsNoTracking()
                    .Where(e => e.UnitId == mUnit && _db.BouwPlanning.Any(p => p.Id == e.BouwPlanningId && p.ProjectId == projectId && p.IsActief))
                    .Select(e => (int?)e.BouwPlanningId).FirstOrDefaultAsync();
                if (unitPlanning != null)
                {
                    var doelPlanning = isFase
                        ? await _db.PlanningSectie.Where(s => s.Id == c.Id).Select(s => s.BouwPlanningId).FirstOrDefaultAsync()
                        : await _db.PlanningTaak.Where(t => t.Id == c.Id).Select(t => t.PlanningSectie.BouwPlanningId).FirstOrDefaultAsync();
                    if (doelPlanning != unitPlanning)
                        return new PlanningUitkomst { Fout = "Deze mijlpaal hoort bij één woning of appartement. Kies een taak of fase in de planning van die eenheid." };
                }
            }
            var vrij = m.BronBinding == null || m.BronBinding == 0 || m.BronBinding == 4 || m.BronBinding == 5;
            if (!vrij)
                return new PlanningUitkomst { Fout = "Deze mijlpaal volgt al automatisch iets anders, bijvoorbeeld een document of een dossier. Haal die koppeling eerst weg in het Traject." };
            if (!(m.BronBinding == binding && VerwijstNaar(m) == c.Id))
            {
                m.BronBinding = binding; m.BronRefId = c.Id; m.BronParam = null;
                m.ModifiedByUserId = userId; m.ModifiedDate = nu;
                _db.MijlpaalHistoriek.Add(new MijlpaalHistoriek
                {
                    MijlpaalId = m.Id, Actie = (int)BOCore.MijlpaalHistoriekActie.Bijgewerkt, UserId = userId, Timestamp = nu,
                    Opmerking = isFase ? "Gekoppeld aan een fase van de planning" : "Gekoppeld aan een taak van de planning",
                });
            }
        }

        await _db.SaveChangesAsync();
        await HerberekenTrajectAsync(projectId);

        var d = await LaadData(projectId);
        if (d == null) return new PlanningUitkomst { Fout = "Project niet gevonden." };
        return new PlanningUitkomst { Ok = true, Staat = await Bouw(d, Rekenen(d), d.Doel(c.PlanningId)) };
    }

    // ── Betalingsschijven gekoppeld aan taken en fases ──

    private sealed record SchijfEenheid(int Id, int GroepId, bool Verkocht, bool HeeftWaarde);

    /// <summary>De eenheden van een planning: de gekozen eenheden, of voor de hoofdplanning alle eenheden zonder eigen planning.</summary>
    private async Task<List<SchijfEenheid>> EenhedenVan(Data d, int planningId)
    {
        // Een planning met eigen eenheden geldt enkel voor die eenheden. De hoofdplanning zonder eigen eenheden geldt voor alle eenheden zonder planning.
        var inPlanning = d.Eenheden.Where(e => e.BouwPlanningId == planningId).Select(e => e.UnitId).ToHashSet();
        var hoofdAlgemeen = planningId == d.HoofdId && inPlanning.Count == 0;
        var metPlanning = d.Eenheden.Select(e => e.UnitId).ToHashSet();
        // De groepskoppeling van de V2-pagina staat op UnitConstructionValue.PaymentGroupId; Units.PaymentGroupId is de oudere koppeling (enkel als terugval).
        var units = await _db.Units.AsNoTracking().Where(u => u.ProjectId == d.Project.ProjectId)
            .Select(u => new
            {
                u.Id, Legacy = u.PaymentGroupId, Verkocht = u.ClientAccountId != null,
                Cv = u.UnitConstructionValue.Where(c => c.PaymentGroupId != null).Select(c => new { Groep = c.PaymentGroupId.Value, Waarde = c.ValueSold > 0 }).ToList(),
            })
            .ToListAsync();
        var resultaat = new List<SchijfEenheid>();
        foreach (var u in units.Where(u => inPlanning.Contains(u.Id) || (hoofdAlgemeen && !metPlanning.Contains(u.Id))))
        {
            if (u.Cv.Count > 0)
                foreach (var g in u.Cv.GroupBy(c => c.Groep))
                    resultaat.Add(new SchijfEenheid(u.Id, g.Key, u.Verkocht, g.Any(c => c.Waarde)));
            else if (u.Legacy != null)
                resultaat.Add(new SchijfEenheid(u.Id, u.Legacy.Value, u.Verkocht, false));
        }
        return resultaat;
    }

    private async Task VulSchijven(Data d, PlanningStaat staat, int actief)
    {
        var eenheden = await EenhedenVan(d, actief);
        var groepIds = eenheden.Select(e => e.GroepId).Distinct().ToList();
        if (groepIds.Count == 0) return;
        var groepen = await _db.InvoicingPaymentGroup.AsNoTracking().Where(g => groepIds.Contains(g.Id)).ToDictionaryAsync(g => g.Id, g => g.Name);
        var stages = await _db.InvoicingPaymentStages.AsNoTracking().Where(s => groepIds.Contains(s.GroupId)).OrderBy(s => s.Id).ToListAsync();
        var stageIds = stages.Select(s => s.Id).ToList();
        var koppelingen = await _db.PlanningSchijfKoppeling.AsNoTracking().Where(k => k.BouwPlanningId == actief && stageIds.Contains(k.PaymentStageId)).ToListAsync();
        var bereikt = (await _db.UnitPaymentStageReached.AsNoTracking().Where(r => stageIds.Contains(r.PaymentStageId)).Select(r => new { r.PaymentStageId, r.UnitId }).ToListAsync())
            .Select(r => (r.PaymentStageId, r.UnitId)).ToHashSet();
        var gefactureerd = (await _db.InvoicesDetails.AsNoTracking().Where(x => x.LineType == "Stages" && x.PaymentStageId != null && stageIds.Contains(x.PaymentStageId.Value) && x.UnitId != null)
            .Select(x => new { S = x.PaymentStageId.Value, U = x.UnitId.Value }).ToListAsync()).Select(x => (x.S, x.U)).ToHashSet();

        var rijPerSleutel = staat.Rijen.ToDictionary(r => r.Sleutel);
        var volgnr = stages.GroupBy(s => s.GroupId).SelectMany(g => g.Select((s, i) => (s.Id, Nr: i + 1))).ToDictionary(x => x.Id, x => x.Nr);
        string Tekst(InvoicingPaymentStages s) => groepen[s.GroupId] + " · " + volgnr[s.Id] + ". " + s.Name + " (" + s.Percentage.ToString("0.##", Nl) + " %)";

        // Bouwstaten (migratie 158): een schijf met een bouwstaat en zonder eigen koppeling wacht op alle taken en fases van deze planning die die bouwstaat opleveren.
        var bouwstaten = await _db.Bouwstaat.AsNoTracking().ToDictionaryAsync(b => b.Id);
        var rijBouwstaat = new Dictionary<string, int>();
        foreach (var t in d.Taken.Where(t => t.BouwstaatId != null)) rijBouwstaat["t" + t.Id] = t.BouwstaatId!.Value;
        foreach (var f in d.Secties.Where(f => f.BouwstaatId != null)) rijBouwstaat["f" + f.Id] = f.BouwstaatId!.Value;

        var gekoppeld = new List<(InvoicingPaymentStages Stage, PlanningRij Rij, PlanningSchijfLink Link)>();
        foreach (var s in stages)
        {
            var optie = new PlanningSchijfOptie { StageId = s.Id, Tekst = Tekst(s) };
            var k = koppelingen.FirstOrDefault(x => x.PaymentStageId == s.Id);
            var sleutel = k == null ? null : k.TaakId != null ? "t" + k.TaakId : k.SectieId != null ? "f" + k.SectieId : null;
            PlanningRij? rij = null;
            var mede = new List<PlanningRij>();   // de andere taken die dezelfde bouwstaat opleveren: de schijf wacht ook op hen en toont zich bij hen
            var klaar = false;
            if (sleutel != null && rijPerSleutel.TryGetValue(sleutel, out var eigen)) { rij = eigen; klaar = eigen.Afgerond; }
            else if (k == null && s.BouwstaatId is int bid)
            {
                var lev = staat.Rijen.Where(r => rijBouwstaat.TryGetValue(r.Sleutel, out var b) && b == bid).ToList();
                if (bouwstaten.TryGetValue(bid, out var bs) && bs.PerBouwlaag)
                {
                    var nr = Math.Max(1, s.PlanningVolgnr ?? 1) - 1;
                    lev = nr < lev.Count ? new List<PlanningRij> { lev[nr] } : new List<PlanningRij>();
                }
                if (lev.Count > 0)
                {
                    rij = lev.OrderBy(r => r.Einde ?? "").Last();
                    mede = lev.Where(r => r != rij).ToList();
                    sleutel = rij.Sleutel;
                    klaar = lev.All(r => s.BouwstaatRegel == 1 ? BouwstaatGestart(r) : r.Afgerond);
                }
            }
            if (sleutel != null && rij != null)
            {
                optie.GekoppeldAanSleutel = sleutel; optie.GekoppeldAanTekst = rij.Wbs + " " + rij.Naam;
                var leden = eenheden.Where(e => e.GroepId == s.GroupId).ToList();
                bool Klaar(SchijfEenheid e) => s.Invoicable || bereikt.Contains((s.Id, e.Id)) || gefactureerd.Contains((s.Id, e.Id));
                var gedaan = leden.Count(Klaar);
                var kandidaten = leden.Where(e => !Klaar(e)).ToList();
                var markeerbaar = kandidaten.Count(e => e.Verkocht && e.HeeftWaarde);
                var link = new PlanningSchijfLink
                {
                    StageId = s.Id, Nummer = volgnr[s.Id], Naam = s.Name ?? "", Percentage = s.Percentage, GroepNaam = groepen[s.GroupId],
                    AantalEenheden = leden.Count, AantalBereikt = gedaan, TeMarkeren = markeerbaar, Overgeslagen = kandidaten.Count - markeerbaar,
                    KlaarOmTeMarkeren = klaar && markeerbaar > 0,
                    AllesBereikt = leden.Count > 0 && gedaan == leden.Count,
                };
                rij.Schijven.Add(link);
                gekoppeld.Add((s, rij, link));
                // Dezelfde schijf ook bij de andere leverende taken tonen (enkel voor het zicht; de taak in Mijn taken en het markeren hangen aan de laatste taak)
                foreach (var m in mede) m.Schijven.Add(link);
            }
            staat.SchijfOpties.Add(optie);
        }
        await SynchroniseerSchijfTaken(d, actief, gekoppeld);
    }

    /// <summary>Een rij is gestart als ze afgerond is, voortgang heeft of een werkelijke start kreeg (regel "gestart" van een schijf op een bouwstaat).</summary>
    private static bool BouwstaatGestart(PlanningRij r) => r.Afgerond || r.Voortgang > 0 || !string.IsNullOrEmpty(r.WerkelijkStart);

    private const string SchijfTaakBeheerder = "planning";

    /// <summary>
    /// Houdt de taken in Mijn taken gelijk met de planning: is een taak of fase met een schijf klaar en staat de schijf nog niet klaar voor facturatie,
    /// dan krijgt de projectleider één taak "Schijf X is bereikt". Staat de schijf klaar of is de taak weer open, dan verdwijnt die taak.
    /// Een taak die de projectleider zelf afvinkt komt niet terug zolang de situatie dezelfde blijft.
    /// </summary>
    private async Task SynchroniseerSchijfTaken(Data d, int actief, List<(InvoicingPaymentStages Stage, PlanningRij Rij, PlanningSchijfLink Link)> koppelingen)
    {
        var prefix = $"schijf:{actief}:";
        var projectId = d.Project.ProjectId;
        var bestaand = await _db.ProjectTaak.Where(t => t.ProjectId == projectId && t.BronSleutel != null && t.BronSleutel.StartsWith(prefix)).ToListAsync();
        int open = (int)BOCore.TaakStatus.Open, bezig = (int)BOCore.TaakStatus.Bezig, wacht = (int)BOCore.TaakStatus.Wachtend;
        int afgerond = (int)BOCore.TaakStatus.Afgerond, geannuleerd = (int)BOCore.TaakStatus.Geannuleerd;
        bool Loopt(ProjectTaak t) => t.Status == open || t.Status == bezig || t.Status == wacht;
        var nu = DateTime.UtcNow;
        var wijzigingen = false;

        // Sluiten wat niet meer nodig is
        foreach (var t in bestaand.Where(Loopt))
        {
            var k = koppelingen.FirstOrDefault(x => prefix + x.Stage.Id == t.BronSleutel);
            if (k.Link != null && k.Link.KlaarOmTeMarkeren) continue;
            t.Status = k.Link != null && k.Link.AllesBereikt ? afgerond : geannuleerd;
            t.AfgewerktOp = nu; t.ModifiedDate = nu; t.ModifiedByUserId = SchijfTaakBeheerder;
            wijzigingen = true;
        }

        // Aanmaken wat nog ontbreekt
        var planningNaam = d.Planningen.FirstOrDefault(p => p.Id == actief)?.Naam ?? "Hoofdplanning";

        // Project.AspNetUserId is de login-id (Users.UserId); Mijn taken zoekt op het nummer (Users.Id) van de gebruiker.
        string? beheerder = null;
        if (!string.IsNullOrWhiteSpace(d.Project.AspNetUserId))
        {
            var uid = await _db.Users.AsNoTracking().Where(u => u.UserId == d.Project.AspNetUserId).Select(u => (int?)u.Id).FirstOrDefaultAsync();
            if (uid != null) beheerder = uid.Value.ToString();
        }
        // Eerder aangemaakte taken die op de login-id staan, herstellen
        foreach (var t in bestaand.Where(t => Loopt(t) && t.ToegewezenAanUserId != beheerder && t.ToegewezenAanUserId == d.Project.AspNetUserId))
        { t.ToegewezenAanUserId = beheerder; t.ToegewezenAanRol = beheerder == null ? (int)BOCore.InterneRol.Projectleider : null; wijzigingen = true; }

        foreach (var (stage, rij, link) in koppelingen.Where(k => k.Link.KlaarOmTeMarkeren))
        {
            var sleutel = prefix + stage.Id;
            var eerdere = bestaand.Where(t => t.BronSleutel == sleutel).ToList();
            if (eerdere.Any(Loopt)) continue;
            // Zelf afgevinkt door de projectleider: niet opnieuw aanmaken
            if (eerdere.Any(t => t.Status == afgerond && t.ModifiedByUserId != SchijfTaakBeheerder)) continue;
            var titel = $"Schijf {link.Nummer} is bereikt: klaarzetten voor facturatie? ({link.GroepNaam})";
            _db.ProjectTaak.Add(new ProjectTaak
            {
                ProjectId = projectId, BronSleutel = sleutel,
                Titel = titel.Length > 200 ? titel[..200] : titel,
                Omschrijving = $"{rij.Wbs} {rij.Naam} is klaar in {planningNaam}. Open de planning of Betalingsschijven en zet schijf \"{link.Naam}\" ({link.Percentage.ToString("0.##", Nl)} %) klaar voor {link.TeMarkeren} " + (link.TeMarkeren == 1 ? "eenheid." : "eenheden."),
                Status = open, Prioriteit = (int)BOCore.TaakPrioriteit.Normaal,
                ToegewezenAanUserId = beheerder,
                ToegewezenAanRol = beheerder == null ? (int)BOCore.InterneRol.Projectleider : null,
                Vervaldatum = DateOnly.FromDateTime(DateTime.Today),
                Herkomst = (int)BOCore.TaakHerkomst.Systeem, CreatedByUserId = SchijfTaakBeheerder, CreatedDate = nu,
            });
            wijzigingen = true;
        }
        if (wijzigingen) await _db.SaveChangesAsync();
    }

    public async Task<PlanningUitkomst> KoppelSchijf(int projectId, PlanningSchijfKoppelCommando c, string? userId)
    {
        if (c == null) return new PlanningUitkomst { Fout = "Geen koppeling opgegeven." };
        var d = await LaadData(projectId);
        if (d == null) return new PlanningUitkomst { Fout = "Project niet gevonden." };
        var planningId = d.Doel(c.PlanningId);
        var isFase = c.Soort == "fase";
        var sectie = isFase ? d.Secties.FirstOrDefault(s => s.Id == c.Id) : null;
        var taak = isFase ? null : d.Taken.FirstOrDefault(t => t.Id == c.Id);
        if (isFase ? sectie == null : taak == null) return new PlanningUitkomst { Fout = isFase ? "De fase bestaat niet meer." : "De taak bestaat niet meer." };

        // Opruimen: verweesde koppelingen van deze planning (taak of fase bestaat niet meer).
        var bestaand = await _db.PlanningSchijfKoppeling.Where(k => k.BouwPlanningId == planningId).ToListAsync();
        foreach (var k in bestaand.Where(k => (k.TaakId != null && d.Taken.All(t => t.Id != k.TaakId)) || (k.SectieId != null && d.Secties.All(s => s.Id != k.SectieId))).ToList())
        { _db.PlanningSchijfKoppeling.Remove(k); bestaand.Remove(k); }

        bool Dit(PlanningSchijfKoppeling k) => isFase ? k.SectieId == c.Id : k.TaakId == c.Id;
        if (c.VorigeStageId is int vid && vid != c.StageId)
            foreach (var k in bestaand.Where(k => k.PaymentStageId == vid && Dit(k)).ToList()) { _db.PlanningSchijfKoppeling.Remove(k); bestaand.Remove(k); }

        if (c.StageId is int sid)
        {
            var eenheden = await EenhedenVan(d, planningId);
            var stage = await _db.InvoicingPaymentStages.AsNoTracking().FirstOrDefaultAsync(s => s.Id == sid);
            if (stage == null || eenheden.All(e => e.GroepId != stage.GroupId))
                return new PlanningUitkomst { Fout = "Deze schijf hoort niet bij een betalingsgroep van de eenheden van deze planning." };
            var huidig = bestaand.FirstOrDefault(k => k.PaymentStageId == sid);
            if (huidig == null)
                _db.PlanningSchijfKoppeling.Add(new PlanningSchijfKoppeling { PaymentStageId = sid, BouwPlanningId = planningId, TaakId = taak?.Id, SectieId = sectie?.Id });
            else { huidig.TaakId = taak?.Id; huidig.SectieId = sectie?.Id; }   // een schijf hangt per planning aan één plek: verplaatsen
        }
        await _db.SaveChangesAsync();
        return new PlanningUitkomst { Ok = true, Staat = await Bouw(d, Rekenen(d), planningId) };
    }

    public async Task<PlanningUitkomst> MarkeerSchijf(int projectId, PlanningSchijfMarkeerCommando c, string? userId)
    {
        if (c == null) return new PlanningUitkomst { Fout = "Geen schijf opgegeven." };
        var d = await LaadData(projectId);
        if (d == null) return new PlanningUitkomst { Fout = "Project niet gevonden." };
        var planningId = d.Doel(c.PlanningId);
        var stage = await _db.InvoicingPaymentStages.AsNoTracking().FirstOrDefaultAsync(s => s.Id == c.StageId);
        var koppeling = stage == null ? null : await _db.PlanningSchijfKoppeling.AsNoTracking().FirstOrDefaultAsync(k => k.BouwPlanningId == planningId && k.PaymentStageId == c.StageId);
        if (stage == null || koppeling == null) return new PlanningUitkomst { Fout = "Deze schijf is niet aan deze planning gekoppeld." };

        var eenheden = (await EenhedenVan(d, planningId)).Where(e => e.GroepId == stage.GroupId).ToList();
        var ids = eenheden.Select(e => e.Id).ToList();
        int? actor = int.TryParse(userId, out var a) ? a : null;
        var rijen = await _db.UnitPaymentStageReached.Where(r => r.PaymentStageId == c.StageId && ids.Contains(r.UnitId)).ToListAsync();
        var gefactureerd = (await _db.InvoicesDetails.AsNoTracking().Where(x => x.LineType == "Stages" && x.PaymentStageId == c.StageId && x.UnitId != null && ids.Contains(x.UnitId.Value))
            .Select(x => x.UnitId.Value).ToListAsync()).ToHashSet();

        if (c.Terugzetten)
        {
            _db.UnitPaymentStageReached.RemoveRange(rijen.Where(r => !gefactureerd.Contains(r.UnitId)));
        }
        else
        {
            if (stage.Invoicable) return new PlanningUitkomst { Fout = "Deze schijf is voor de hele groep al factureerbaar gezet." };
            var al = rijen.Select(r => r.UnitId).ToHashSet();
            var nu = DateTime.Now;
            foreach (var e in eenheden.Where(e => e.Verkocht && e.HeeftWaarde && !al.Contains(e.Id) && !gefactureerd.Contains(e.Id)))
                _db.UnitPaymentStageReached.Add(new UnitPaymentStageReached { UnitId = e.Id, PaymentStageId = c.StageId, ReachedDate = DateOnly.FromDateTime(nu), ReachedByUserId = actor, CreatedAt = nu });
        }
        await _db.SaveChangesAsync();
        return new PlanningUitkomst { Ok = true, Staat = await Bouw(d, Rekenen(d), planningId) };
    }

    private static string? BasisVastleggen(Data d)
    {
        var dr = Rekenen(d);
        foreach (var k in AllePlat(dr.Bomen).Where(k => !k.IsFase))
        {
            k.Taak!.BasisStart = k.Taak.Startdatum;
            k.Taak.BasisEinde = k.Taak.Einddatum;
        }
        if (d.Kop != null) d.Kop.BasisVastgelegdOp = DateTime.UtcNow;
        return null;
    }

    private static string? VerletMeetellen(Data d, PlanningCommando c)
    {
        var aan = c.Velden != null && c.Velden.TryGetValue("aan", out var e) && e.ValueKind == JsonValueKind.True;
        if (d.Kop != null) d.Kop.VerletMeetellen = aan;
        return null;
    }

    // ── Plaatsen en nummeren ──

    private static List<Knoop> Broers(Data d, PlanningSectie? ouder, int planningId)
    {
        var tmp = BouwBoom(d, planningId);
        if (ouder == null) return tmp;
        return Plat(tmp).FirstOrDefault(k => k.IsFase && k.Sectie!.Id == ouder.Id)?.Kinderen ?? new List<Knoop>();
    }

    private static void ZetVolgorde(List<Knoop> lijst)
    {
        for (var i = 0; i < lijst.Count; i++)
        {
            if (lijst[i].IsFase) lijst[i].Sectie!.Volgorde = (i + 1) * 10;
            else lijst[i].Taak!.Volgorde = (i + 1) * 10;
        }
    }

    /// <summary>Zet een item (al toegevoegd aan <paramref name="d"/>) op de gevraagde plaats binnen zijn bovenliggende fase.</summary>
    private static void Plaats(Data d, PlanningSectie? ouder, int planningId, bool isFase, int id, int? naId, string? naSoort)
    {
        var lijst = Broers(d, ouder, planningId);
        var item = lijst.FirstOrDefault(k => k.IsFase == isFase && k.Id == id);
        if (item == null) return;
        lijst.Remove(item);
        var index = lijst.Count;
        if (naId is int n)
        {
            var na = lijst.FindIndex(k => k.Id == n && k.IsFase == (naSoort == "fase"));
            if (na >= 0) index = na + 1;
        }
        lijst.Insert(index, item);
        ZetVolgorde(lijst);
    }

    // ── Velden toepassen ──

    private static bool TryDatum(JsonElement e, out DateOnly? datum, out string? fout)
    {
        datum = null; fout = null;
        if (e.ValueKind == JsonValueKind.Null) return true;
        if (e.ValueKind == JsonValueKind.String)
        {
            var s = e.GetString();
            if (string.IsNullOrWhiteSpace(s)) return true;
            if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)) { datum = dt; return true; }
        }
        fout = "Ongeldige datum.";
        return false;
    }

    private static bool TryInt(JsonElement e, out int? waarde)
    {
        waarde = null;
        if (e.ValueKind == JsonValueKind.Null) return true;
        if (e.ValueKind == JsonValueKind.Number && e.TryGetInt32(out var i)) { waarde = i; return true; }
        if (e.ValueKind == JsonValueKind.String && int.TryParse(e.GetString(), out var j)) { waarde = j; return true; }
        return false;
    }

    private string? ZetTaakVelden(Data d, PlanningTaak t, Dictionary<string, JsonElement> v, bool nieuw)
    {
        if (v.TryGetValue("naam", out var naam))
        {
            var s = (naam.ValueKind == JsonValueKind.String ? naam.GetString() : null)?.Trim();
            if (string.IsNullOrEmpty(s)) return "Geef de taak een naam.";
            t.Naam = s.Length > 300 ? s[..300] : s;
        }
        if (v.TryGetValue("duur", out var duur))
        {
            if (!TryInt(duur, out var n) || n is null || n < 0 || n > 2000) return "De duur moet een aantal werkdagen zijn tussen 0 en 2000.";
            t.Duur = n.Value;
        }
        if (v.TryGetValue("notitie", out var notitie))
        {
            var s = notitie.ValueKind == JsonValueKind.String ? notitie.GetString() : null;
            t.Beschrijving = string.IsNullOrWhiteSpace(s) ? null : (s!.Length > 1000 ? s[..1000] : s);
        }
        if (v.TryGetValue("uitvoerder", out var uitv))
        {
            if (!TryInt(uitv, out var uid)) return "Ongeldige uitvoerder.";
            t.UitvoerderCompanyId = uid is > 0 ? uid : null;
        }
        if (v.TryGetValue("verantwoordelijke", out var wie))
            t.VerantwoordelijkeUserId = wie.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(wie.GetString()) ? wie.GetString() : null;

        if (v.TryGetValue("beperking", out var bep))
        {
            if (!TryInt(bep, out var b) || b is null || b < 0 || b > 6) return "Ongeldige beperking.";
            t.BeperkingType = (byte)b.Value;
        }
        if (v.TryGetValue("beperkingDatum", out var bd))
        {
            if (!TryDatum(bd, out var dat, out var f)) return f;
            t.BeperkingDatum = dat;
        }
        if (t.BeperkingType != 0 && t.BeperkingDatum == null) return "Kies een datum bij de beperking.";
        if (t.BeperkingType == 0) t.BeperkingDatum = null;

        if (v.TryGetValue("deadline", out var dl))
        {
            if (!TryDatum(dl, out var dat, out var f)) return f;
            t.Deadline = dat;
        }
        if (v.TryGetValue("werkelijkStart", out var ws))
        {
            if (!TryDatum(ws, out var dat, out var f)) return f;
            t.WerkelijkStart = dat;
        }
        if (v.TryGetValue("werkelijkEinde", out var we))
        {
            if (!TryDatum(we, out var dat, out var f)) return f;
            t.AfgerondOp = dat;
            t.IsAfgerond = dat != null;
            if (dat != null) t.VoortgangPct = 100;
            else if (t.VoortgangPct == 100) t.VoortgangPct = 99;
        }
        if (v.TryGetValue("voortgang", out var vg))
        {
            if (!TryInt(vg, out var p) || p is null || p < 0 || p > 100) return "De voortgang moet tussen 0 en 100 liggen.";
            t.VoortgangPct = p.Value;
            var vandaag = DateOnly.FromDateTime(DateTime.Today);
            if (p == 100)
            {
                t.IsAfgerond = true;
                t.AfgerondOp ??= vandaag;
                t.WerkelijkStart ??= t.Startdatum ?? vandaag;
            }
            else
            {
                t.IsAfgerond = false;
                t.AfgerondOp = null;
                if (p > 0) t.WerkelijkStart ??= t.Startdatum ?? vandaag;
            }
        }
        return null;
    }

    private static string? ZetFaseVelden(PlanningSectie s, Dictionary<string, JsonElement> v)
    {
        if (v.TryGetValue("naam", out var naam))
        {
            var n = (naam.ValueKind == JsonValueKind.String ? naam.GetString() : null)?.Trim();
            if (string.IsNullOrEmpty(n)) return "Geef de fase een naam.";
            s.Naam = n.Length > 200 ? n[..200] : n;
        }
        if (v.TryGetValue("uitvoerder", out var uitv))
        {
            if (!TryInt(uitv, out var uid)) return "Ongeldige uitvoerder.";
            s.UitvoerderCompanyId = uid is > 0 ? uid : null;
        }
        if (v.TryGetValue("lotId", out var lot))
        {
            if (!TryInt(lot, out var id)) return "Ongeldig budgetlot.";
            s.ActivityGroupId = id;
            if (id == null) s.TeltMeeVoorVoortgang = false;
        }
        if (v.TryGetValue("teltMee", out var tm))
        {
            var aan = tm.ValueKind == JsonValueKind.True;
            if (aan && s.ActivityGroupId == null) return "Kies eerst een budgetlot om de voortgang te laten meetellen.";
            s.TeltMeeVoorVoortgang = aan;
        }
        return null;
    }

    // ── Voorgangers ──

    /// <summary>Leest "5.1FS+3d; 4.2SS; 2.8" en geeft per voorganger de taak, het type en de wachttijd. Een verwijzing naar een fase telt voor al haar taken.</summary>
    private static string? ParseVoorgangers(string? tekst, Data d, int? eigenTaakId, int planningId, out List<(int Taak, byte Type, int Wacht)> uit)
    {
        uit = new List<(int, byte, int)>();
        if (string.IsNullOrWhiteSpace(tekst)) return null;
        var perWbs = Plat(BouwBoom(d, planningId)).ToDictionary(k => k.Wbs, k => k);
        // "H:3.1" verwijst naar de hoofdplanning, "Woning 1:3.2" naar een andere planning (estafette).
        Dictionary<string, Knoop> WbsVan(int pid) => Plat(BouwBoom(d, pid)).ToDictionary(k => k.Wbs, k => k);

        foreach (var deel in tekst.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var m = VoorgangerRegex.Match(deel);
            if (!m.Success) return $"“{deel.Trim()}” is geen geldige voorganger. Typ bv. 5.1, 5.1SS of 5.1FS+3d.";
            var nummer = m.Groups[2].Value;
            Knoop? knoop;
            if (m.Groups[1].Success)
            {
                var voor = m.Groups[1].Value.Trim();
                if (voor.Equals("H", StringComparison.OrdinalIgnoreCase))
                {
                    if (planningId == d.HoofdId) return "“H:” verwijst naar de hoofdplanning en kan enkel in een bouwdeelplanning.";
                    if (!WbsVan(d.HoofdId).TryGetValue(nummer, out knoop)) return $"Taak H:{nummer} bestaat niet in de hoofdplanning.";
                }
                else
                {
                    var doel = d.Planningen.FirstOrDefault(p => !p.IsHoofd && p.Naam.Equals(voor, StringComparison.OrdinalIgnoreCase));
                    if (doel == null) return $"Er is geen planning “{voor}”. Typ de naam van een planning, gevolgd door een dubbelpunt en het taaknummer, bv. {(d.Planningen.FirstOrDefault(p => !p.IsHoofd)?.Naam ?? "Woning 1")}:3.2.";
                    if (doel.Id == planningId) return $"“{voor}” is deze planning zelf. Typ gewoon het nummer, bv. {nummer}.";
                    if (!WbsVan(doel.Id).TryGetValue(nummer, out knoop)) return $"Taak {nummer} bestaat niet in {doel.Naam}.";
                }
            }
            else if (!perWbs.TryGetValue(nummer, out knoop)) return $"Taak {nummer} bestaat niet.";
            var type = m.Groups[3].Success ? (byte)Enum.Parse<PlanLinkType>(m.Groups[3].Value.ToUpperInvariant()) : (byte)PlanLinkType.FS;
            var wacht = m.Groups[4].Success ? int.Parse(m.Groups[4].Value.Replace(" ", "")) : 0;
            var bronnen = knoop.IsFase ? Taken(knoop).Select(k => k.Taak!.Id) : new[] { knoop.Taak!.Id };
            foreach (var id in bronnen)
            {
                if (id == eigenTaakId) return "Een taak kan niet op zichzelf wachten.";
                if (!uit.Any(x => x.Taak == id)) uit.Add((id, type, wacht));
            }
        }
        return null;
    }

    /// <summary>Vervangt alle voorgangers van de taak: uit dezelfde planning, de hoofdplanning en andere plannings (estafette) staan allemaal in het veld.</summary>
    private void ZetVoorgangers(int opvolgerId, List<(int Taak, byte Type, int Wacht)> nieuw, Data d, int planningId)
    {
        foreach (var l in d.Links.Where(l => l.OpvolgerTaakId == opvolgerId).ToList())
        {
            _db.PlanningAfhankelijkheid.Remove(l);
            d.Links.Remove(l);
        }
        foreach (var (taak, type, wacht) in nieuw)
        {
            var l = new PlanningAfhankelijkheid { VoorgangerTaakId = taak, OpvolgerTaakId = opvolgerId, Type = type, WachtDagen = wacht };
            _db.PlanningAfhankelijkheid.Add(l);
            d.Links.Add(l);
        }
    }

    /// <summary>
    /// Eén voorganger erbij of aangepast, de andere blijven (velden: voorganger = taak-id, type = FS, SS, FF of SF, wacht = werkdagen, optioneel). Wacht de
    /// taak al op die voorganger, dan verandert het type; zonder veld wacht blijft de wachttijd. Een kring wordt na het doorrekenen geweigerd.
    /// </summary>
    private string? VoorgangerToevoegen(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        var opvolger = d.Taken.FirstOrDefault(t => t.Id == c.Id);
        if (opvolger == null) return "De taak bestaat niet meer.";
        if (c.Velden == null || !c.Velden.TryGetValue("voorganger", out var vv) || !TryInt(vv, out var vid) || vid is not int voorgangerId) return "Geen voorganger opgegeven.";
        if (voorgangerId == opvolger.Id) return "Een taak kan niet op zichzelf wachten.";
        if (d.Taken.All(t => t.Id != voorgangerId)) return "De voorganger bestaat niet meer.";
        var tekst = c.Velden.TryGetValue("type", out var tv) && tv.ValueKind == JsonValueKind.String ? tv.GetString() : "FS";
        if (!Enum.TryParse<PlanLinkType>(tekst, true, out var type) || !Enum.IsDefined(type)) return "Onbekend soort voorganger.";

        int? wacht = null;
        if (c.Velden.TryGetValue("wacht", out var wv) && (!TryInt(wv, out wacht) || wacht is not int w || Math.Abs(w) > 2000)) return "De wachttijd is een aantal werkdagen (negatief = overlap).";

        var link = d.Links.FirstOrDefault(l => l.OpvolgerTaakId == opvolger.Id && l.VoorgangerTaakId == voorgangerId);
        if (link == null)
        {
            link = new PlanningAfhankelijkheid { VoorgangerTaakId = voorgangerId, OpvolgerTaakId = opvolger.Id };
            _db.PlanningAfhankelijkheid.Add(link);
            d.Links.Add(link);
        }
        link.Type = (byte)type;
        if (wacht is int dagen) link.WachtDagen = dagen;
        bewerkt.Add("t" + opvolger.Id);
        return null;
    }

    /// <summary>Haalt één voorganger weg (velden: voorganger = taak-id); de andere blijven.</summary>
    private string? VoorgangerVerwijderen(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        if (c.Velden == null || !c.Velden.TryGetValue("voorganger", out var vv) || !TryInt(vv, out var vid) || vid is not int voorgangerId) return "Geen voorganger opgegeven.";
        var links = d.Links.Where(l => l.OpvolgerTaakId == c.Id && l.VoorgangerTaakId == voorgangerId).ToList();
        if (links.Count == 0) return "Die voorganger is er niet meer.";
        foreach (var l in links) { _db.PlanningAfhankelijkheid.Remove(l); d.Links.Remove(l); }
        bewerkt.Add("t" + c.Id);
        return null;
    }

    // ── Commando-uitvoering ──

    private async Task<string?> TaakToevoegen(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        var v = c.Velden ?? new Dictionary<string, JsonElement>();
        var sectie = c.SectieId is int sid ? d.Secties.FirstOrDefault(s => s.Id == sid) : null;
        var planningId = sectie != null ? d.PlanningVan(sectie) : d.Doel(c.PlanningId);
        if (sectie == null)
        {
            // Zonder fase: de laatste fase van het hoogste niveau van deze planning, of een nieuwe "Fase 1".
            sectie = d.Secties.Where(s => s.ParentSectieId == null && d.PlanningVan(s) == planningId).OrderByDescending(s => s.Volgorde).FirstOrDefault();
            if (sectie == null)
            {
                sectie = new PlanningSectie { ProjectId = d.Project.ProjectId, Naam = "Fase 1", Volgorde = 10, IsActief = true, BouwPlanningId = planningId };
                _db.PlanningSectie.Add(sectie);
                await _db.SaveChangesAsync();
                d.Secties.Add(sectie);
            }
        }

        string? voorFout = null;
        List<(int Taak, byte Type, int Wacht)> voorgangers = new();
        if (v.TryGetValue("voorgangers", out var vg) && vg.ValueKind == JsonValueKind.String)
            voorFout = ParseVoorgangers(vg.GetString(), d, null, planningId, out voorgangers);
        if (voorFout != null) return voorFout;

        var taak = new PlanningTaak { PlanningSectieId = sectie.Id, Naam = "", Duur = 1, Volgorde = int.MaxValue / 2 };
        var fout = ZetTaakVelden(d, taak, v, true);
        if (fout != null) return fout;
        if (string.IsNullOrWhiteSpace(taak.Naam)) return "Geef de taak een naam.";

        _db.PlanningTaak.Add(taak);
        await _db.SaveChangesAsync();
        d.Taken.Add(taak);
        ZetVoorgangers(taak.Id, voorgangers, d, planningId);
        await _db.SaveChangesAsync();
        Plaats(d, sectie, planningId, false, taak.Id, c.NaId, c.NaSoort);
        bewerkt.Add("t" + taak.Id);
        return null;
    }

    private async Task<string?> FaseToevoegen(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        var v = c.Velden ?? new Dictionary<string, JsonElement>();
        var ouder = c.SectieId is int pid ? d.Secties.FirstOrDefault(s => s.Id == pid) : null;
        if (c.SectieId != null && ouder == null) return "De bovenliggende fase bestaat niet.";
        var planningId = ouder != null ? d.PlanningVan(ouder) : d.Doel(c.PlanningId);

        List<(int Taak, byte Type, int Wacht)> startNa = new();
        var fout = ParseVoorgangers(c.StartNa, d, null, planningId, out startNa);
        if (fout != null) return fout;

        var sectie = new PlanningSectie { ProjectId = d.Project.ProjectId, Naam = "", ParentSectieId = ouder?.Id, Volgorde = int.MaxValue / 2, IsActief = true, BouwPlanningId = planningId };
        fout = ZetFaseVelden(sectie, v);
        if (fout != null) return fout;
        if (string.IsNullOrWhiteSpace(sectie.Naam)) return "Geef de fase een naam.";

        _db.PlanningSectie.Add(sectie);
        await _db.SaveChangesAsync();
        d.Secties.Add(sectie);
        Plaats(d, ouder, planningId, true, sectie.Id, c.NaId, c.NaSoort);
        bewerkt.Add("f" + sectie.Id);

        // Een fase is een groep: ze bestaat uit taken. De eerste taak (optioneel) krijgt de "start na"-voorgangers.
        var eerste = (c.EersteTaakNaam ?? "").Trim();
        if (eerste.Length > 0 || startNa.Count > 0)
        {
            var taak = new PlanningTaak { PlanningSectieId = sectie.Id, Naam = eerste.Length > 0 ? eerste : "Eerste taak", Duur = Math.Clamp(c.EersteTaakDuur ?? 1, 0, 2000), Volgorde = 10 };
            _db.PlanningTaak.Add(taak);
            await _db.SaveChangesAsync();
            d.Taken.Add(taak);
            ZetVoorgangers(taak.Id, startNa, d, planningId);
            bewerkt.Add("t" + taak.Id);
        }
        return null;
    }

    private async Task<string?> Wijzig(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        var v = c.Velden ?? new Dictionary<string, JsonElement>();
        if (c.Id is not int id) return "Geen rij opgegeven.";

        if (c.Soort == "fase")
        {
            var s = d.Secties.FirstOrDefault(x => x.Id == id);
            if (s == null) return "De fase bestaat niet meer.";
            bewerkt.Add("f" + id);
            return ZetFaseVelden(s, v);
        }

        var t = d.Taken.FirstOrDefault(x => x.Id == id);
        if (t == null) return "De taak bestaat niet meer.";
        bewerkt.Add("t" + id);

        List<(int Taak, byte Type, int Wacht)>? voorgangers = null;
        if (v.TryGetValue("voorgangers", out var vg))
        {
            var fout = ParseVoorgangers(vg.ValueKind == JsonValueKind.String ? vg.GetString() : null, d, id, d.PlanningVanTaak(t), out var lijst);
            if (fout != null) return fout;
            voorgangers = lijst;
        }
        var f = ZetTaakVelden(d, t, v, false);
        if (f != null) return f;
        if (voorgangers != null) ZetVoorgangers(id, voorgangers, d, d.PlanningVanTaak(t));
        await Task.CompletedTask;
        return null;
    }

    private async Task<string?> Verwijder(Data d, PlanningCommando c)
    {
        if (c.Items == null || c.Items.Count == 0) return "Niets om te verwijderen.";

        var teVerwijderenSecties = new HashSet<int>();
        var teVerwijderenTaken = new HashSet<int>();

        void VoegFaseToe(int id)
        {
            if (!teVerwijderenSecties.Add(id)) return;
            foreach (var t in d.Taken.Where(t => t.PlanningSectieId == id)) teVerwijderenTaken.Add(t.Id);
            foreach (var kind in d.Secties.Where(s => s.ParentSectieId == id)) VoegFaseToe(kind.Id);
        }
        foreach (var item in c.Items)
        {
            if (item.Soort == "fase") VoegFaseToe(item.Id);
            else teVerwijderenTaken.Add(item.Id);
        }

        var links = d.Links.Where(l => teVerwijderenTaken.Contains(l.VoorgangerTaakId) || teVerwijderenTaken.Contains(l.OpvolgerTaakId)).ToList();
        // Links waarvan de opvolger buiten de selectie valt, staan niet in d.Links: aanvullen uit de database.
        var extra = await _db.PlanningAfhankelijkheid.Where(l => teVerwijderenTaken.Contains(l.VoorgangerTaakId) || teVerwijderenTaken.Contains(l.OpvolgerTaakId)).ToListAsync();
        _db.PlanningAfhankelijkheid.RemoveRange(extra.Union(links));
        await _db.SaveChangesAsync();

        _db.PlanningTaak.RemoveRange(d.Taken.Where(t => teVerwijderenTaken.Contains(t.Id)));
        await _db.SaveChangesAsync();

        // Fases: diepste eerst (de FK naar de bovenliggende fase kent geen cascade).
        int Diepte(PlanningSectie s) { var n = 0; var p = s.ParentSectieId; while (p != null) { n++; p = d.Secties.FirstOrDefault(x => x.Id == p)?.ParentSectieId; } return n; }
        foreach (var s in d.Secties.Where(s => teVerwijderenSecties.Contains(s.Id)).OrderByDescending(Diepte).ToList())
        {
            _db.PlanningSectie.Remove(s);
            await _db.SaveChangesAsync();
        }
        return null;
    }

    /// <summary>
    /// Een hele fase een aantal werkdagen verschuiven (velden: dagen, negatief = vroeger). Enkel wat de fase op haar plaats houdt wordt aangepast: de taken
    /// zonder voorganger binnen de fase krijgen "niet eerder beginnen dan" (een vastgepinde taak blijft vastgepind, op de nieuwe datum), en wie al een
    /// datumbeperking had schuift mee. De andere taken volgen hun voorgangers. Afgeronde taken blijven staan.
    /// </summary>
    private static string? VerschuifFase(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        if (c.Id is not int id) return "Geen fase opgegeven.";
        if (c.Velden == null || !c.Velden.TryGetValue("dagen", out var veld) || !TryInt(veld, out var dagen) || dagen is not int k || Math.Abs(k) > 2000) return "Geef aan hoeveel werkdagen de fase verschuift.";
        var dr = Rekenen(d);
        var fase = AllePlat(dr.Bomen).FirstOrDefault(x => x.IsFase && x.Id == id);
        if (fase == null) return "De fase bestaat niet meer.";
        var taken = Taken(fase).Select(x => x.Taak!).Where(t => !t.IsAfgerond && dr.Resultaat.Taken.ContainsKey(t.Id)).ToList();
        if (taken.Count == 0) return "Deze fase heeft geen taken meer die kunnen verschuiven.";
        if (k == 0) return null;
        bewerkt.Add(fase.Sleutel);
        Verschuif(d, dr, taken, k);
        return null;
    }

    /// <summary>Schuift een verzameling taken samen op: enkel wat ze op hun plaats houdt wordt aangepast, de onderlinge opvolgers volgen vanzelf.</summary>
    private static void Verschuif(Data d, Doorgerekend dr, List<PlanningTaak> taken, int k)
    {
        var binnen = taken.Select(t => t.Id).ToHashSet();
        foreach (var t in taken)
        {
            var type = (PlanBeperking)t.BeperkingType;
            var heeftDatum = type is PlanBeperking.MoetBeginnenOp or PlanBeperking.NietEerderBeginnenDan or PlanBeperking.NietEerderEindigenDan or PlanBeperking.MoetEindigenOp;
            var volgtBinnenDeFase = d.Links.Any(l => l.OpvolgerTaakId == t.Id && binnen.Contains(l.VoorgangerTaakId));
            if (heeftDatum && t.BeperkingDatum is DateOnly datum && (volgtBinnenDeFase || type != PlanBeperking.NietEerderBeginnenDan))
                t.BeperkingDatum = d.Kalender.Voeg(datum, k, dr.MetVerlet);
            else if (!volgtBinnenDeFase)
            {
                t.BeperkingType = (byte)PlanBeperking.NietEerderBeginnenDan;
                t.BeperkingDatum = d.Kalender.Voeg(dr.Resultaat.Taken[t.Id].Start, k, dr.MetVerlet);
            }
        }
    }

    private async Task<string?> Verplaats(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        if (c.Id is not int id) return "Geen rij opgegeven.";
        var isFase = c.Soort == "fase";
        var bomen = BouwBomen(d);
        var boom = bomen.Values.FirstOrDefault(b => Plat(b).Any(k => k.IsFase == isFase && k.Id == id)) ?? new List<Knoop>();
        var knoop = Plat(boom).FirstOrDefault(k => k.IsFase == isFase && k.Id == id);
        if (knoop == null) return "De rij bestaat niet meer.";
        bewerkt.Add(knoop.Sleutel);

        var lijst = knoop.Ouder == null ? boom : knoop.Ouder.Kinderen;
        var index = lijst.IndexOf(knoop);

        switch (c.Actie)
        {
            case "omhoog":
                if (index <= 0) return null;
                lijst.RemoveAt(index); lijst.Insert(index - 1, knoop);
                ZetVolgorde(lijst);
                break;
            case "omlaag":
                if (index >= lijst.Count - 1) return null;
                lijst.RemoveAt(index); lijst.Insert(index + 1, knoop);
                ZetVolgorde(lijst);
                break;
            case "inspringen":
            {
                // De rij erboven moet een fase zijn: de rij komt achteraan in die fase.
                var boven = index > 0 ? lijst[index - 1] : null;
                if (boven == null || !boven.IsFase) return "Inspringen kan enkel onder een fase. Zet eerst een fase boven deze rij.";
                if (isFase) knoop.Sectie!.ParentSectieId = boven.Sectie!.Id;
                else knoop.Taak!.PlanningSectieId = boven.Sectie!.Id;
                lijst.RemoveAt(index);
                ZetVolgorde(lijst);
                boven.Kinderen.Add(knoop);
                ZetVolgorde(boven.Kinderen);
                break;
            }
            case "uitspringen":
            {
                var ouder = knoop.Ouder;
                if (ouder == null) return null;
                var grootouder = ouder.Ouder;
                if (!isFase && grootouder == null)
                    return "Een taak hoort altijd in een fase. Gebruik Uitspringen op een deelfase of verplaats de taak naar een andere fase.";
                // Naar het niveau van de bovenliggende fase, direct erna. Een taak kan enkel in een fase landen.
                if (isFase) knoop.Sectie!.ParentSectieId = grootouder?.Sectie?.Id;
                else knoop.Taak!.PlanningSectieId = grootouder!.Sectie!.Id;
                ouder.Kinderen.Remove(knoop);
                ZetVolgorde(ouder.Kinderen);
                var doel = grootouder == null ? boom : grootouder.Kinderen;
                doel.Insert(doel.IndexOf(ouder) + 1, knoop);
                ZetVolgorde(doel);
                break;
            }
            case "naar":
            {
                // Slepen naar een willekeurige plaats: SectieId = de fase waarin de rij komt (leeg = hoogste niveau, enkel voor fases),
                // NaId/NaSoort = na welke rij in die fase (leeg = achteraan, NaSoort "begin" = vooraan).
                Knoop? nieuweOuder = null;
                if (c.SectieId is int oid)
                {
                    nieuweOuder = Plat(boom).FirstOrDefault(k => k.IsFase && k.Id == oid);
                    if (nieuweOuder == null) return "De doelfase bestaat niet meer in deze planning.";
                }
                if (nieuweOuder == null && !isFase) return "Een taak hoort altijd in een fase.";
                for (var o = nieuweOuder; o != null; o = o.Ouder)
                    if (o == knoop) return "Een fase kan niet in zichzelf verplaatst worden.";
                var doelLijst = nieuweOuder == null ? boom : nieuweOuder.Kinderen;
                lijst.Remove(knoop);
                ZetVolgorde(lijst);
                var pos = doelLijst.Count;
                if (c.NaSoort == "begin") pos = 0;
                else if (c.NaId is int naId)
                {
                    var referentie = doelLijst.FirstOrDefault(k => k.Id == naId && k.IsFase == (c.NaSoort == "fase"));
                    if (referentie == null) return "De rij waarna je plaatst bestaat niet meer.";
                    pos = doelLijst.IndexOf(referentie) + 1;
                }
                doelLijst.Insert(pos, knoop);
                if (isFase) knoop.Sectie!.ParentSectieId = nieuweOuder?.Sectie!.Id;
                else knoop.Taak!.PlanningSectieId = nieuweOuder!.Sectie!.Id;
                ZetVolgorde(doelLijst);
                break;
            }
            default:
                return "Onbekende verplaatsing.";
        }
        await Task.CompletedTask;
        return null;
    }

    // ── Plannings beheren ──

    /// <summary>Schrijfacties werken altijd op een echte hoofdplanning: bestaat die nog niet, dan wordt ze nu aangemaakt en nemen de bestaande fases ze over.</summary>
    private async Task ZorgVoorHoofdplanning(Data d)
    {
        if (d.Planningen.Any(p => p.IsHoofd)) return;
        var hoofd = new BouwPlanning { ProjectId = d.Project.ProjectId, Naam = "Hoofdplanning", IsHoofd = true, Volgorde = 0, IsActief = true, CreatedDate = DateTime.UtcNow };
        _db.BouwPlanning.Add(hoofd);
        await _db.SaveChangesAsync();
        d.Planningen.Insert(0, hoofd);
        foreach (var s in d.Secties.Where(s => s.BouwPlanningId == null)) s.BouwPlanningId = hoofd.Id;
        await _db.SaveChangesAsync();
    }

    private static string? PlanningVelden(BouwPlanning bp, Dictionary<string, JsonElement> v)
    {
        if (v.TryGetValue("naam", out var naam))
        {
            var n = (naam.ValueKind == JsonValueKind.String ? naam.GetString() : null)?.Trim();
            if (string.IsNullOrEmpty(n)) return "Geef de planning een naam.";
            bp.Naam = n.Length > 200 ? n[..200] : n;
        }
        if (v.TryGetValue("startDatum", out var sd))
        {
            if (!TryDatum(sd, out var dat, out var f)) return f;
            bp.StartDatum = dat;
        }
        return null;
    }

    /// <summary>Leest "eenheden" (een lijst eenheid-id's) uit de velden; null als het veld ontbreekt.</summary>
    private static List<int>? LeesEenheden(Dictionary<string, JsonElement>? v, out string? fout)
    {
        fout = null;
        if (v == null || !v.TryGetValue("eenheden", out var el)) return null;
        var lijst = new List<int>();
        if (el.ValueKind == JsonValueKind.Array)
            foreach (var x in el.EnumerateArray())
            {
                if (x.ValueKind == JsonValueKind.Number && x.TryGetInt32(out var n)) lijst.Add(n);
                else if (x.ValueKind == JsonValueKind.String && int.TryParse(x.GetString(), out var n2)) lijst.Add(n2);
                else { fout = "Ongeldige eenheid."; return null; }
            }
        else if (el.ValueKind != JsonValueKind.Null) { fout = "Ongeldige eenheden."; return null; }
        return lijst;
    }

    /// <summary>De eenheden moeten bij dit project horen en mogen nog in geen andere planning zitten.</summary>
    private async Task<string?> ControleerEenheden(Data d, BouwPlanning bp, List<int> ids)
    {
        if (ids.Count == 0) return null;
        if (ids.Distinct().Count() != ids.Count) return "Een eenheid staat twee keer in de lijst.";
        var geldig = await _db.Units.CountAsync(u => ids.Contains(u.Id) && u.ProjectId == d.Project.ProjectId);
        if (geldig != ids.Count) return "Een gekozen eenheid hoort niet bij dit project.";
        if (d.Eenheden.Any(e => ids.Contains(e.UnitId) && e.BouwPlanningId != bp.Id)) return "Een gekozen eenheid zit al in een andere planning.";
        return null;
    }

    /// <summary>Zet de eenheden van een (al bewaarde) planning op exact deze lijst.</summary>
    private async Task ZetEenheden(Data d, BouwPlanning bp, List<int> ids)
    {
        foreach (var weg in d.Eenheden.Where(e => e.BouwPlanningId == bp.Id && !ids.Contains(e.UnitId)).ToList()) { _db.BouwPlanningEenheid.Remove(weg); d.Eenheden.Remove(weg); }
        foreach (var id in ids.Where(i => !d.Eenheden.Any(e => e.BouwPlanningId == bp.Id && e.UnitId == i)))
        {
            var nieuw = new BouwPlanningEenheid { BouwPlanningId = bp.Id, UnitId = id };
            _db.BouwPlanningEenheid.Add(nieuw); d.Eenheden.Add(nieuw);
        }
        await _db.SaveChangesAsync();
    }

    private async Task<string?> PlanningToevoegen(Data d, PlanningCommando c, HashSet<string> bewerkt)
    {
        var bp = new BouwPlanning
        {
            ProjectId = d.Project.ProjectId, Naam = "", IsHoofd = false, IsActief = true, CreatedDate = DateTime.UtcNow,
            Volgorde = (d.Planningen.Count == 0 ? 0 : d.Planningen.Max(p => p.Volgorde)) + 10,
        };
        var fout = PlanningVelden(bp, c.Velden ?? new Dictionary<string, JsonElement>());
        if (fout != null) return fout;
        if (string.IsNullOrWhiteSpace(bp.Naam)) return "Geef de planning een naam.";
        fout = ControleerNaam(d, bp);
        if (fout != null) return fout;
        var eenheden = LeesEenheden(c.Velden, out fout);
        if (fout != null) return fout;
        fout = await ControleerEenheden(d, bp, eenheden ?? new List<int>());
        if (fout != null) return fout;

        _db.BouwPlanning.Add(bp);
        await _db.SaveChangesAsync();
        d.Planningen.Add(bp);
        if (eenheden is { Count: > 0 }) await ZetEenheden(d, bp, eenheden);
        bewerkt.Add("p" + bp.Id);
        return null;
    }

    private async Task<string?> PlanningWijzig(Data d, PlanningCommando c)
    {
        var bp = d.Planningen.FirstOrDefault(p => p.Id == (c.PlanningId is null or 0 ? d.HoofdId : c.PlanningId));
        if (bp == null) return "De planning bestaat niet meer.";
        var fout = PlanningVelden(bp, c.Velden ?? new Dictionary<string, JsonElement>());
        if (fout != null) return fout;
        fout = ControleerNaam(d, bp);
        if (fout != null) return fout;
        var eenheden = LeesEenheden(c.Velden, out fout);
        if (fout != null) return fout;
        if (eenheden != null)
        {
            fout = await ControleerEenheden(d, bp, eenheden);
            if (fout != null) return fout;
            await ZetEenheden(d, bp, eenheden);
        }
        else await _db.SaveChangesAsync();
        return null;
    }

    /// <summary>De naam van een bouwplanning moet bruikbaar zijn als verwijzing in het veld Voorgangers en uniek zijn.</summary>
    private static string? ControleerNaam(Data d, BouwPlanning bp)
    {
        if (!bp.IsHoofd)
        {
            if (bp.Naam.IndexOfAny(new[] { ':', ';', ',' }) >= 0) return "Een planningsnaam mag geen dubbelpunt, puntkomma of komma bevatten: je gebruikt de naam om in het veld Voorgangers naar de planning te verwijzen.";
            if (bp.Naam.Equals("H", StringComparison.OrdinalIgnoreCase)) return "De naam “H” is gereserveerd voor de hoofdplanning.";
            if (d.Planningen.Any(p => p.Id != bp.Id && !p.IsHoofd && p.Naam.Equals(bp.Naam, StringComparison.OrdinalIgnoreCase))) return "Er bestaat al een planning met deze naam.";
        }
        return null;
    }

    /// <summary>
    /// Rolt een sjabloon uit tot een planning per gekozen rij (in de gekozen volgorde): een bestaande planning die het sjabloon vult of vervangt,
    /// of een nieuwe planning voor een of meer eenheden zonder planning. Taken met de estafettevlag wachten op dezelfde taak
    /// in de planning ervoor. Niet ongedaan te maken met een momentopname; verwijder de planningen om terug te keren.
    /// </summary>
    private async Task<string?> SjabloonToepassen(Data d, PlanningCommando c, HashSet<string> bewerkt, List<string> waarschuwingen)
    {
        var t = c.Toepassing;
        if (t == null || t.Planningen.Count == 0) return "Kies minstens één planning of woning.";
        var sjabloon = await _db.PlanningSjabloon.Include(s => s.Blokken).ThenInclude(b => b.Taken).ThenInclude(x => x.Voorgangers)
            .FirstOrDefaultAsync(s => s.Id == t.SjabloonId && s.IsActief);
        if (sjabloon == null) return "Het sjabloon bestaat niet meer.";
        if (sjabloon.Blokken.Count == 0) return "Dit sjabloon is leeg.";

        // Elke rij omzetten naar: de bestaande planning (of null) en de naam voor een nieuwe planning.
        var rijen = new List<(PlanningToepassingPlanning B, BouwPlanning? Bestaand, string Naam)>();
        var gebruikteEenheden = new HashSet<int>();
        var bestaandeIds = new HashSet<int>();
        foreach (var b in t.Planningen)
        {
            if (b.Hoofdplanning || (b.PlanningId is int pid0 && pid0 != 0))
            {
                var bestaand = b.Hoofdplanning ? d.Planningen.FirstOrDefault(p => p.IsHoofd) : d.Planningen.FirstOrDefault(p => p.Id == b.PlanningId);
                if (bestaand == null) return "Een gekozen planning bestaat niet meer.";
                // De hoofdplanning wordt nooit vervangen: wat er al staat blijft, het sjabloon komt erachter.
                if (bestaand.IsHoofd && b.Vervang && d.Taken.Any(x => d.Secties.Any(s => s.Id == x.PlanningSectieId && d.PlanningVan(s) == bestaand.Id)))
                    return "De hoofdplanning heeft al taken en kan niet door een sjabloon vervangen worden.";
                if (!bestaandeIds.Add(bestaand.Id)) return $"{bestaand.Naam} staat twee keer in de lijst.";
                if (!bestaand.IsHoofd && !b.Vervang && d.Taken.Any(x => d.Secties.Any(s => s.Id == x.PlanningSectieId && d.PlanningVan(s) == bestaand.Id)))
                    return $"{bestaand.Naam} heeft al taken. Bevestig dat het sjabloon die mag vervangen.";
                rijen.Add((b, bestaand, bestaand.Naam));
            }
            else
            {
                if (b.EenheidIds.Count == 0) return "Kies bij een nieuwe planning minstens één woning of gebouw.";
                if (b.EenheidIds.Any(i => !gebruikteEenheden.Add(i))) return "Een woning of gebouw staat twee keer in de lijst.";
                var eenheden = await _db.Units.AsNoTracking().Where(u => b.EenheidIds.Contains(u.Id) && u.ProjectId == d.Project.ProjectId).ToListAsync();
                if (eenheden.Count != b.EenheidIds.Count) return "Een gekozen woning of gebouw hoort niet bij dit project.";
                if (d.Eenheden.Any(e => b.EenheidIds.Contains(e.UnitId))) return "Een gekozen woning of gebouw zit al in een planning.";
                var eerste = eenheden.OrderBy(u => b.EenheidIds.IndexOf(u.Id)).First();
                var naam = !string.IsNullOrWhiteSpace(b.Naam) ? b.Naam.Trim() : (eerste.Name ?? "").Trim() + (eenheden.Count > 1 ? " e.a." : "");
                var fout = ControleerNaam(d, new BouwPlanning { Naam = naam });
                if (fout != null) return string.IsNullOrWhiteSpace(naam) ? "Een gekozen woning heeft geen naam." : $"{fout} (planning “{naam}”)";
                if (rijen.Any(r => r.Bestaand == null && r.Naam.Equals(naam, StringComparison.OrdinalIgnoreCase))) return $"Er komen twee plannings met de naam {naam}.";
                rijen.Add((b, null, naam));
            }
        }

        var volgorde = (d.Planningen.Count == 0 ? 0 : d.Planningen.Max(p => p.Volgorde)) + 10;
        Dictionary<string, int>? vorigeTaken = null;
        var eersteNieuw = true;
        foreach (var (b, bestaand, naam) in rijen)
        {
            DateOnly? start = null;
            if (!string.IsNullOrWhiteSpace(b.StartDatum))
            {
                if (!DateOnly.TryParse(b.StartDatum, out var sd)) return $"Ongeldige startdatum bij {naam}.";
                start = sd;
            }
            var bp = bestaand;
            var achteraan = 0;   // hoofdplanning met inhoud: nieuwe fases na de laatste bestaande
            if (bp != null)
            {
                var wortels = d.Secties.Where(s => s.ParentSectieId == null && d.PlanningVan(s) == bp.Id).ToList();
                if (bp.IsHoofd && wortels.Count > 0) achteraan = wortels.Max(w => w.Volgorde);
                else if (wortels.Count > 0)
                {
                    // Bestaande planning: haal de fases en taken weg en vul ze met het sjabloon.
                    var fout = await Verwijder(d, new PlanningCommando { Items = wortels.Select(w => new PlanningItemRef { Soort = "fase", Id = w.Id }).ToList() });
                    if (fout != null) return fout;
                }
                if (achteraan == 0)
                {
                    bp.SjabloonId = sjabloon.Id;
                    if (start != null) bp.StartDatum = start;
                }
                await _db.SaveChangesAsync();
            }
            else
            {
                bp = new BouwPlanning { ProjectId = d.Project.ProjectId, Naam = naam, IsHoofd = false, StartDatum = start, Volgorde = volgorde, IsActief = true, SjabloonId = sjabloon.Id, CreatedDate = DateTime.UtcNow };
                volgorde += 10;
                _db.BouwPlanning.Add(bp);
                await _db.SaveChangesAsync();
                d.Planningen.Add(bp);
                await ZetEenheden(d, bp, b.EenheidIds);
            }
            if (eersteNieuw) { bewerkt.Add("p" + bp.Id); eersteNieuw = false; }

            // Taken met "dagen per eenheid" duren dagen × het aantal hoofdeenheden (woning, appartement, commercieel) van deze planning
            var aantalEenheden = await HoofdEenhedenVanPlanning(bp);
            var variabelen = new SjabloonVariabelen(Math.Max(1, b.Verdiepingen), b.Kelder, b.Dak, b.Terrassen, GevelAfwerkingen.Schoon(b.Gevelafwerkingen), aantalEenheden, b.Oppervlaktes.Where(x => x > 0).ToList());
            var (gebruikt, geweigerd) = t.Aanpassingen == null ? (sjabloon, new List<string>()) : PlanningSjabloonAanpasser.Pas(sjabloon, t.Aanpassingen, variabelen);
            foreach (var w in geweigerd) waarschuwingen.Add($"{naam}: {w}");
            var uit = PlanningSjabloonUitrol.Rol(gebruikt, variabelen);
            foreach (var w in uit.Waarschuwingen) waarschuwingen.Add($"{naam}: {w}");

            var taakIdPerSleutel = new Dictionary<string, int>();
            var uitTaken = new List<(UitgerolTaak Uit, PlanningTaak Taak)>();
            var faseVolgorde = achteraan + 10;
            foreach (var f in uit.Fases)
            {
                var sectie = new PlanningSectie { ProjectId = d.Project.ProjectId, Naam = f.Naam, Code = f.Code, Volgorde = faseVolgorde, IsActief = true, BouwPlanningId = bp.Id };
                faseVolgorde += 10;
                _db.PlanningSectie.Add(sectie);
                await _db.SaveChangesAsync();
                d.Secties.Add(sectie);
                var tv = 10;
                var faseTaken = new List<(UitgerolTaak Uit, PlanningTaak Taak)>();
                // Een tussenniveau (bv. per bouwlaag in "Ruwbouw - Bovenbouw"): de taken met dezelfde subfase komen samen in een deelfase van de fase.
                PlanningSectie? sub = null; string? subNaam = null; var stv = 10;
                foreach (var ut in f.Taken)
                {
                    var doel = sectie; int taakVolgorde;
                    if (ut.Subfase != null)
                    {
                        if (sub == null || subNaam != ut.Subfase)
                        {
                            sub = new PlanningSectie { ProjectId = d.Project.ProjectId, Naam = ut.Subfase, ParentSectieId = sectie.Id, Volgorde = tv, IsActief = true, BouwPlanningId = bp.Id };
                            tv += 10; subNaam = ut.Subfase; stv = 10;
                            _db.PlanningSectie.Add(sub);
                            await _db.SaveChangesAsync();
                            d.Secties.Add(sub);
                        }
                        doel = sub; taakVolgorde = stv; stv += 10;
                    }
                    else { sub = null; subNaam = null; taakVolgorde = tv; tv += 10; }
                    var taak = new PlanningTaak { PlanningSectieId = doel.Id, Naam = ut.Naam, Code = string.IsNullOrWhiteSpace(ut.Code) ? null : ut.Code.Trim(), Beschrijving = ut.Beschrijving, Duur = ut.Duur, Volgorde = taakVolgorde, BouwstaatId = ut.BouwstaatId, ActivityId = ut.ActivityId };
                    _db.PlanningTaak.Add(taak);
                    uitTaken.Add((ut, taak));
                    faseTaken.Add((ut, taak));
                }
                await _db.SaveChangesAsync();
                foreach (var (ut, taak) in faseTaken) { taakIdPerSleutel[ut.Sleutel] = taak.Id; d.Taken.Add(taak); }
            }

            foreach (var (ut, taak) in uitTaken)
            {
                foreach (var (sleutel, type, wacht) in ut.Voorgangers)
                    if (taakIdPerSleutel.TryGetValue(sleutel, out var vid))
                        _db.PlanningAfhankelijkheid.Add(new PlanningAfhankelijkheid { VoorgangerTaakId = vid, OpvolgerTaakId = taak.Id, Type = type, WachtDagen = wacht });
                // Estafette: dezelfde taak in het vorige bouwdeel moet klaar zijn.
                if (ut.Estafette && vorigeTaken != null && vorigeTaken.TryGetValue(ut.Sleutel, out var vorigId))
                    _db.PlanningAfhankelijkheid.Add(new PlanningAfhankelijkheid { VoorgangerTaakId = vorigId, OpvolgerTaakId = taak.Id, Type = (byte)PlanLinkType.FS, WachtDagen = ut.EstafetteWacht });
            }
            await _db.SaveChangesAsync();
            vorigeTaken = taakIdPerSleutel;
        }
        // Trajectmijlpalen met dezelfde code hangen nu aan de nieuwe taken en fases
        var gekoppeld = await PlanningTrajectKoppeling.KoppelOpCode(_db, d.Project.ProjectId);
        if (gekoppeld > 0) waarschuwingen.Add($"{gekoppeld} trajectmijlpaal{(gekoppeld == 1 ? "" : "en")} met dezelfde code zijn aan de planning gekoppeld.");
        var schijven = await PlanningSchijfAutoKoppeling.KoppelOpCode(_db, d.Project.ProjectId);
        if (schijven > 0) waarschuwingen.Add($"{schijven} betalingsschijf{(schijven == 1 ? "" : "ven")} met dezelfde code {(schijven == 1 ? "is" : "zijn")} aan de planning gekoppeld.");
        return null;
    }

    /// <summary>
    /// Zet de regels van een ingelezen MS Project-bestand om in fases, taken en voorgangers: in een nieuwe planning, of achteraan in
    /// (of in plaats van de inhoud van) een bestaande planning. Valt de import in een kring, dan gebeurt er niets (de transactie draait terug).
    /// </summary>
    private async Task<string?> Importeren(Data d, PlanningCommando c, HashSet<string> bewerkt, List<string> waarschuwingen)
    {
        var imp = c.Import;
        if (imp == null || imp.Rijen.Count == 0) return "Er is niets om te importeren.";
        if (imp.Rijen.Count > MsProjectXmlParser.MaxRijen) return $"Een import mag hoogstens {MsProjectXmlParser.MaxRijen} regels hebben.";
        if (imp.Rijen.Any(r => string.IsNullOrWhiteSpace(r.Naam))) return "Een regel heeft geen naam.";
        if (imp.Rijen.Select(r => r.Uid).Distinct().Count() != imp.Rijen.Count) return "Het bestand bevat regels met hetzelfde nummer.";
        if (!imp.Rijen.Any(r => r.Soort != "fase")) return "Er staan geen taken in dit bestand.";

        // Een resource mag enkel aan een bedrijf met een contract in dit project gekoppeld worden; andere koppelingen worden genegeerd.
        var toegestaan = await _db.Contract.AsNoTracking().Where(k => k.ProjectId == d.Project.ProjectId).Select(k => k.CompanyId).Distinct().ToListAsync();
        foreach (var sleutel in imp.Uitvoerders.Where(kv => !toegestaan.Contains(kv.Value)).Select(kv => kv.Key).ToList()) imp.Uitvoerders.Remove(sleutel);

        DateOnly? nieuweStart = null;
        if (imp.StartModus == "nieuw")
        {
            if (!DateOnly.TryParse(imp.StartDatum, CultureInfo.InvariantCulture, out var sd)) return "Geef een geldige nieuwe startdatum.";
            nieuweStart = sd;
        }
        else if (imp.StartModus == "bestand" && DateOnly.TryParse(imp.BestandStart, CultureInfo.InvariantCulture, out var bs)) nieuweStart = bs;

        BouwPlanning bp;
        if (imp.Nieuw)
        {
            bp = new BouwPlanning
            {
                ProjectId = d.Project.ProjectId, Naam = (imp.Naam ?? "").Trim(), IsHoofd = false, IsActief = true, CreatedDate = DateTime.UtcNow,
                Volgorde = (d.Planningen.Count == 0 ? 0 : d.Planningen.Max(p => p.Volgorde)) + 10, StartDatum = nieuweStart,
            };
            if (bp.Naam.Length > 200) bp.Naam = bp.Naam[..200];
            if (string.IsNullOrWhiteSpace(bp.Naam)) return "Geef de planning een naam.";
            var naamFout = ControleerNaam(d, bp);
            if (naamFout != null) return naamFout;
            var eenheidFout = await ControleerEenheden(d, bp, imp.EenheidIds);
            if (eenheidFout != null) return eenheidFout;
            _db.BouwPlanning.Add(bp);
            await _db.SaveChangesAsync();
            d.Planningen.Add(bp);
            if (imp.EenheidIds.Count > 0) await ZetEenheden(d, bp, imp.EenheidIds);
            bewerkt.Add("p" + bp.Id);
        }
        else
        {
            var gevonden = d.Planningen.FirstOrDefault(p => p.Id == (c.PlanningId is null or 0 ? d.HoofdId : c.PlanningId));
            if (gevonden == null) return "De planning bestaat niet meer.";
            bp = gevonden;
            if (imp.Modus == "vervangen")
            {
                var wortels = d.Secties.Where(s => s.ParentSectieId == null && d.PlanningVan(s) == bp.Id).ToList();
                if (wortels.Count > 0)
                {
                    var fout = await Verwijder(d, new PlanningCommando { Items = wortels.Select(w => new PlanningItemRef { Soort = "fase", Id = w.Id }).ToList() });
                    if (fout != null) return fout;
                }
            }
            if (nieuweStart != null && imp.StartModus == "nieuw") bp.StartDatum = nieuweStart;
            await _db.SaveChangesAsync();
            if (imp.EenheidIds.Count > 0)
            {
                var eenheidFout = await ControleerEenheden(d, bp, imp.EenheidIds);
                if (eenheidFout != null) return eenheidFout;
                await ZetEenheden(d, bp, imp.EenheidIds);
            }
        }

        static DateOnly? Dat(string? s) => DateOnly.TryParse(s, CultureInfo.InvariantCulture, out var x) ? x : null;
        var rootVolgorde = d.Secties.Where(s => s.ParentSectieId == null && d.PlanningVan(s) == bp.Id).Select(s => s.Volgorde).DefaultIfEmpty(0).Max() + 10;
        var open = new List<(int Niveau, int Uid, PlanningSectie Sectie)>();    // de fases waarin we nu zitten
        PlanningSectie? standaardFase = null;
        var taakPerUid = new Dictionary<int, PlanningTaak>();
        var eersteTaakVanFase = new Dictionary<int, PlanningTaak>();             // uid van de fase → haar eerste taak
        var nieuweTaken = new List<PlanningTaak>();

        foreach (var r in imp.Rijen)
        {
            while (open.Count > 0 && open[^1].Niveau >= r.Niveau) open.RemoveAt(open.Count - 1);
            var ouder = open.Count > 0 ? open[^1].Sectie : null;
            if (r.Soort == "fase")
            {
                var sectie = new PlanningSectie
                {
                    ProjectId = d.Project.ProjectId, Naam = r.Naam.Length > 300 ? r.Naam[..300] : r.Naam, IsActief = true, BouwPlanningId = bp.Id,
                    ParentSectieId = ouder?.Id,
                    Volgorde = ouder == null ? rootVolgorde : d.Secties.Where(s => s.ParentSectieId == ouder.Id).Select(s => s.Volgorde).DefaultIfEmpty(0).Max() + 10,
                };
                if (ouder == null) rootVolgorde += 10;
                _db.PlanningSectie.Add(sectie);
                await _db.SaveChangesAsync();
                d.Secties.Add(sectie);
                open.Add((r.Niveau, r.Uid, sectie));
                continue;
            }

            var doel = ouder;
            if (doel == null)
            {
                if (standaardFase == null)
                {
                    standaardFase = new PlanningSectie { ProjectId = d.Project.ProjectId, Naam = "Taken", IsActief = true, BouwPlanningId = bp.Id, Volgorde = rootVolgorde };
                    rootVolgorde += 10;
                    _db.PlanningSectie.Add(standaardFase);
                    await _db.SaveChangesAsync();
                    d.Secties.Add(standaardFase);
                }
                doel = standaardFase;
            }
            var taak = new PlanningTaak
            {
                PlanningSectieId = doel.Id, Naam = r.Naam.Length > 300 ? r.Naam[..300] : r.Naam, Beschrijving = r.Notitie,
                Duur = r.Soort == "mijlpaal" ? 0 : Math.Clamp(r.Duur, 0, 3650),
                Volgorde = d.Taken.Where(t => t.PlanningSectieId == doel.Id).Select(t => t.Volgorde).DefaultIfEmpty(0).Max() + 10,
                VoortgangPct = Math.Clamp(r.Voortgang, 0, 100),
                BeperkingType = r.Beperking <= 6 ? r.Beperking : (byte)0, BeperkingDatum = Dat(r.BeperkingDatum),
                Deadline = Dat(r.Deadline), WerkelijkStart = Dat(r.WerkelijkStart),
                BasisStart = Dat(r.BasisStart), BasisEinde = Dat(r.BasisEinde),
            };
            if (taak.BeperkingType != 0 && taak.BeperkingDatum == null) taak.BeperkingType = 0;
            // Uitvoerder: de eerste resource met een koppeling; alle andere namen komen als tekst in de notitie.
            if (r.Resources.Count > 0)
            {
                var niet = new List<string>();
                foreach (var rn in r.Resources)
                {
                    if (taak.UitvoerderCompanyId == null && imp.Uitvoerders.TryGetValue(rn, out var cid) && cid > 0) taak.UitvoerderCompanyId = cid;
                    else if (!(imp.Uitvoerders.TryGetValue(rn, out var cid2) && cid2 > 0 && cid2 == taak.UitvoerderCompanyId)) niet.Add(rn);
                }
                if (niet.Count > 0)
                {
                    var tekst = "Uitvoerder (uit MS Project): " + string.Join(", ", niet);
                    taak.Beschrijving = string.IsNullOrWhiteSpace(taak.Beschrijving) ? tekst : taak.Beschrijving + "\n" + tekst;
                    if (taak.Beschrijving.Length > 1000) taak.Beschrijving = taak.Beschrijving[..1000];
                }
            }
            if (taak.VoortgangPct >= 100) { taak.IsAfgerond = true; taak.AfgerondOp = Dat(r.WerkelijkEinde) ?? Dat(r.Einde); }
            _db.PlanningTaak.Add(taak);
            await _db.SaveChangesAsync();
            d.Taken.Add(taak);
            taakPerUid[r.Uid] = taak;
            nieuweTaken.Add(taak);
            foreach (var (_, uid, _) in open) eersteTaakVanFase.TryAdd(uid, taak);
        }

        // Voorgangers. Een fase als opvolger geldt voor haar eerste taak (de parser zet de voorganger bij de fase).
        foreach (var r in imp.Rijen)
        {
            if (r.Voorgangers.Count == 0) continue;
            var opvolger = taakPerUid.TryGetValue(r.Uid, out var t0) ? t0 : (eersteTaakVanFase.TryGetValue(r.Uid, out var t1) ? t1 : null);
            if (opvolger == null) continue;
            foreach (var v in r.Voorgangers)
            {
                if (!taakPerUid.TryGetValue(v.Uid, out var voor) || voor.Id == opvolger.Id) continue;
                var type = v.Type switch { "SS" => PlanLinkType.SS, "FF" => PlanLinkType.FF, "SF" => PlanLinkType.SF, _ => PlanLinkType.FS };
                _db.PlanningAfhankelijkheid.Add(new PlanningAfhankelijkheid { VoorgangerTaakId = voor.Id, OpvolgerTaakId = opvolger.Id, Type = (byte)type, WachtDagen = Math.Clamp(v.Wacht, -3650, 3650) });
            }
        }
        await _db.SaveChangesAsync();
        foreach (var taak in nieuweTaken) bewerkt.Add("t" + taak.Id);
        var aandacht = imp.Rijen.Count(r => r.Status == "waarschuwing");
        if (aandacht > 0) waarschuwingen.Add(aandacht == 1 ? "1 regel had een aandachtspunt, zie het voorbeeld." : $"{aandacht} regels hadden een aandachtspunt, zie het voorbeeld.");
        return null;
    }

    private async Task<string?> PlanningVerwijder(Data d, PlanningCommando c)
    {
        var bp = d.Planningen.FirstOrDefault(p => p.Id == c.PlanningId);
        if (bp == null) return "De planning bestaat niet meer.";
        if (bp.IsHoofd) return "De hoofdplanning kan niet verwijderd worden. Verwijder eventueel de fases en taken erin.";

        var wortels = d.Secties.Where(s => s.ParentSectieId == null && d.PlanningVan(s) == bp.Id).ToList();
        if (wortels.Count > 0)
        {
            var fout = await Verwijder(d, new PlanningCommando { Items = wortels.Select(w => new PlanningItemRef { Soort = "fase", Id = w.Id }).ToList() });
            if (fout != null) return fout;
        }
        _db.BouwPlanning.Remove(bp);
        await _db.SaveChangesAsync();
        d.Planningen.Remove(bp);
        return null;
    }

    // ── Momentopname (ongedaan maken) ──

    private sealed record SnapSectie(int Id, string Naam, int? Ouder, int Volgorde, int? Lot, bool TeltMee, int Planning = 0, int? Uitvoerder = null);
    private sealed record SnapTaak(int Id, int Sectie, string Naam, string? Besch, int Duur, int Volgorde, byte Beperking, DateOnly? BD, DateOnly? Deadline,
        DateOnly? WStart, DateOnly? AfgerondOp, bool IsAfgerond, int Voortgang, string? Wie, DateOnly? BasisStart, DateOnly? BasisEinde, int? Uitvoerder = null);
    private sealed record SnapLink(int Voor, int Op, byte Type, int Wacht);
    /// <summary>Een planning (tabblad) met haar naam, startdatum en eenheden, zodat een verwijderde planning volledig terugkomt.</summary>
    private sealed record SnapPlanning(int Id, string Naam, bool Hoofd, int Volgorde, DateOnly? Start, int? Groep, int? Sjabloon, List<int> Eenheden);
    /// <summary><see cref="P"/> ontbreekt in oudere momentopnames: dan blijven de plannings zoals ze zijn.</summary>
    private sealed record Snap(List<SnapSectie> S, List<SnapTaak> T, List<SnapLink> L, bool Verlet, DateTime? BasisOp, List<SnapPlanning>? P = null);

    private static string Momentopname(Data d)
    {
        var snap = new Snap(
            d.Secties.Select(s => new SnapSectie(s.Id, s.Naam, s.ParentSectieId, s.Volgorde, s.ActivityGroupId, s.TeltMeeVoorVoortgang, d.PlanningVan(s), s.UitvoerderCompanyId)).ToList(),
            d.Taken.Select(t => new SnapTaak(t.Id, t.PlanningSectieId, t.Naam, t.Beschrijving, t.Duur, t.Volgorde, t.BeperkingType, t.BeperkingDatum, t.Deadline,
                t.WerkelijkStart, t.AfgerondOp, t.IsAfgerond, t.VoortgangPct, t.VerantwoordelijkeUserId, t.BasisStart, t.BasisEinde, t.UitvoerderCompanyId)).ToList(),
            d.Links.Select(l => new SnapLink(l.VoorgangerTaakId, l.OpvolgerTaakId, l.Type, l.WachtDagen)).ToList(),
            d.Kop?.VerletMeetellen ?? true,
            d.Kop?.BasisVastgelegdOp,
            d.Planningen.Select(p => new SnapPlanning(p.Id, p.Naam, p.IsHoofd, p.Volgorde, p.StartDatum, p.PaymentGroupId, p.SjabloonId,
                d.Eenheden.Where(e => e.BouwPlanningId == p.Id).Select(e => e.UnitId).ToList())).ToList());
        return JsonSerializer.Serialize(snap, Json);
    }

    private async Task<string?> Herstel(Data d, PlanningCommando c)
    {
        if (string.IsNullOrWhiteSpace(c.Momentopname)) return "Er is niets om ongedaan te maken.";
        Snap? snap;
        try { snap = JsonSerializer.Deserialize<Snap>(c.Momentopname, Json); }
        catch (JsonException) { return "De momentopname is ongeldig."; }
        if (snap == null) return "De momentopname is ongeldig.";

        // 1. alle afhankelijkheden weg (worden op het einde opnieuw aangemaakt)
        var taakIds = d.Taken.Select(t => t.Id).ToList();
        var bestaandeLinks = await _db.PlanningAfhankelijkheid.Where(l => taakIds.Contains(l.OpvolgerTaakId) || taakIds.Contains(l.VoorgangerTaakId)).ToListAsync();
        _db.PlanningAfhankelijkheid.RemoveRange(bestaandeLinks);
        await _db.SaveChangesAsync();
        d.Links.Clear();

        // 1b. plannings (tabbladen): bestaande bijwerken, verwijderde opnieuw aanmaken, met hun eenheden
        var planningMap = new Dictionary<int, int>();
        if (snap.P != null)
        {
            foreach (var sp in snap.P.OrderByDescending(p => p.Hoofd).ThenBy(p => p.Volgorde))
            {
                var bp = d.Planningen.FirstOrDefault(x => x.Id == sp.Id) ?? (sp.Hoofd ? d.Planningen.FirstOrDefault(x => x.IsHoofd) : null);
                if (bp == null)
                {
                    bp = new BouwPlanning { ProjectId = d.Project.ProjectId, IsHoofd = false, IsActief = true, CreatedDate = DateTime.UtcNow };
                    _db.BouwPlanning.Add(bp);
                    d.Planningen.Add(bp);
                }
                bp.Naam = sp.Naam;
                bp.Volgorde = sp.Volgorde;
                bp.StartDatum = sp.Start;
                bp.PaymentGroupId = sp.Groep;
                bp.SjabloonId = sp.Sjabloon;
                await _db.SaveChangesAsync();
                planningMap[sp.Id] = bp.Id;
            }
            // Eenheden: eerst alle koppelingen van het project weg, dan die van toen terug. Een eenheid kan maar in één planning zitten;
            // een eenheid die intussen niet meer bestaat, valt weg.
            var actieveIds = d.Planningen.Select(p => p.Id).ToList();
            _db.BouwPlanningEenheid.RemoveRange(await _db.BouwPlanningEenheid.Where(e => actieveIds.Contains(e.BouwPlanningId)).ToListAsync());
            await _db.SaveChangesAsync();
            d.Eenheden.Clear();
            var bezet = (await _db.BouwPlanningEenheid.Where(e => e.BouwPlanning.ProjectId == d.Project.ProjectId).Select(e => e.UnitId).ToListAsync()).ToHashSet();
            var bestaandeUnits = (await _db.Units.Where(u => u.ProjectId == d.Project.ProjectId).Select(u => u.Id).ToListAsync()).ToHashSet();
            foreach (var sp in snap.P)
                foreach (var unit in sp.Eenheden)
                    if (bestaandeUnits.Contains(unit) && bezet.Add(unit))
                    {
                        var e = new BouwPlanningEenheid { BouwPlanningId = planningMap[sp.Id], UnitId = unit };
                        _db.BouwPlanningEenheid.Add(e);
                        d.Eenheden.Add(e);
                    }
            await _db.SaveChangesAsync();
        }

        // 2. fases: ouders vóór kinderen
        int Diepte(SnapSectie s) { var n = 0; var p = s.Ouder; while (p != null) { n++; p = snap.S.FirstOrDefault(x => x.Id == p)?.Ouder; if (n > 50) break; } return n; }
        var sectieMap = new Dictionary<int, int>();
        var bestaandS = d.Secties.ToDictionary(s => s.Id);
        foreach (var ss in snap.S.OrderBy(Diepte))
        {
            if (!bestaandS.TryGetValue(ss.Id, out var s))
            {
                s = new PlanningSectie { ProjectId = d.Project.ProjectId, IsActief = true };
                _db.PlanningSectie.Add(s);
                d.Secties.Add(s);
            }
            s.Naam = ss.Naam;
            s.Volgorde = ss.Volgorde;
            s.ActivityGroupId = ss.Lot;
            s.TeltMeeVoorVoortgang = ss.TeltMee;
            s.UitvoerderCompanyId = ss.Uitvoerder;
            // Een planning die intussen verwijderd is, valt terug op de hoofdplanning.
            s.BouwPlanningId = planningMap.TryGetValue(ss.Planning, out var np) ? np
                : d.Planningen.Any(x => x.Id == ss.Planning) ? ss.Planning : (d.HoofdId != 0 ? d.HoofdId : null);
            s.ParentSectieId = ss.Ouder is int o && sectieMap.TryGetValue(o, out var nieuwOuder) ? nieuwOuder : null;
            await _db.SaveChangesAsync();
            sectieMap[ss.Id] = s.Id;
        }

        // 3. taken
        var taakMap = new Dictionary<int, int>();
        var bestaandT = d.Taken.ToDictionary(t => t.Id);
        foreach (var st in snap.T)
        {
            if (!sectieMap.TryGetValue(st.Sectie, out var sid)) continue;
            if (!bestaandT.TryGetValue(st.Id, out var t))
            {
                t = new PlanningTaak { PlanningSectieId = sid, Naam = st.Naam };
                _db.PlanningTaak.Add(t);
                d.Taken.Add(t);
            }
            t.PlanningSectieId = sid;
            t.Naam = st.Naam; t.Beschrijving = st.Besch; t.Duur = st.Duur; t.Volgorde = st.Volgorde;
            t.BeperkingType = st.Beperking; t.BeperkingDatum = st.BD; t.Deadline = st.Deadline;
            t.WerkelijkStart = st.WStart; t.AfgerondOp = st.AfgerondOp; t.IsAfgerond = st.IsAfgerond; t.VoortgangPct = st.Voortgang;
            t.VerantwoordelijkeUserId = st.Wie; t.BasisStart = st.BasisStart; t.BasisEinde = st.BasisEinde; t.UitvoerderCompanyId = st.Uitvoerder;
            await _db.SaveChangesAsync();
            taakMap[st.Id] = t.Id;
        }

        // 4. wat niet in de momentopname staat, verdwijnt (taken eerst, dan fases van diep naar ondiep)
        var teBehoudenT = taakMap.Values.ToHashSet();
        _db.PlanningTaak.RemoveRange(d.Taken.Where(t => !teBehoudenT.Contains(t.Id)));
        await _db.SaveChangesAsync();
        var teBehoudenS = sectieMap.Values.ToHashSet();
        int DiepteDb(PlanningSectie s) { var n = 0; var p = s.ParentSectieId; while (p != null) { n++; p = d.Secties.FirstOrDefault(x => x.Id == p)?.ParentSectieId; if (n > 50) break; } return n; }
        foreach (var s in d.Secties.Where(s => !teBehoudenS.Contains(s.Id)).OrderByDescending(DiepteDb).ToList())
        {
            _db.PlanningSectie.Remove(s);
            await _db.SaveChangesAsync();
        }

        // 5. afhankelijkheden terug
        foreach (var sl in snap.L)
        {
            if (!taakMap.TryGetValue(sl.Voor, out var voor) || !taakMap.TryGetValue(sl.Op, out var op)) continue;
            var l = new PlanningAfhankelijkheid { VoorgangerTaakId = voor, OpvolgerTaakId = op, Type = sl.Type, WachtDagen = sl.Wacht };
            _db.PlanningAfhankelijkheid.Add(l);
        }

        // 6. mijlpalen die naar een heraangemaakte taak/fase wezen, volgen het nieuwe id
        foreach (var (oud, nieuw) in taakMap.Where(kv => kv.Key != kv.Value))
            foreach (var m in await _db.Mijlpaal.Where(m => m.BronBinding == 4 && m.BronRefId == oud && m.Projecttraject.ProjectId == d.Project.ProjectId).ToListAsync())
                m.BronRefId = nieuw;
        foreach (var (oud, nieuw) in sectieMap.Where(kv => kv.Key != kv.Value))
            foreach (var m in await _db.Mijlpaal.Where(m => m.BronBinding == 5 && m.BronRefId == oud && m.Projecttraject.ProjectId == d.Project.ProjectId).ToListAsync())
                m.BronRefId = nieuw;

        // 7. plannings die er toen nog niet waren, verdwijnen (hun fases en taken zijn in stap 4 al weg); de hoofdplanning blijft altijd
        if (snap.P != null)
        {
            var teBehoudenP = planningMap.Values.ToHashSet();
            foreach (var bp in d.Planningen.Where(p => !p.IsHoofd && !teBehoudenP.Contains(p.Id)).ToList())
            {
                _db.BouwPlanning.Remove(bp);
                d.Planningen.Remove(bp);
            }
        }

        if (d.Kop != null) { d.Kop.VerletMeetellen = snap.Verlet; d.Kop.BasisVastgelegdOp = snap.BasisOp; }
        await _db.SaveChangesAsync();
        return null;
    }

    // ── Vorige versies (migratie 183) ──

    /// <summary>Na deze commando's begint altijd een nieuwe versie, ook binnen het half uur: het zijn grote of moeilijk te herstellen ingrepen.</summary>
    private static readonly HashSet<string> AltijdNieuweVersie = new(StringComparer.Ordinal)
        { "importeren", "sjabloonToepassen", "verwijder", "planningVerwijder", "versieTerugzetten", "basisVastleggen" };

    private const int VersieKwartier = 30;   // minuten (een half uur)
    private const int MaxVersies = 150;

    /// <summary>
    /// Bewaart de stand van vóór een wijziging. Opeenvolgende wijzigingen van dezelfde gebruiker binnen een half uur vormen één versie
    /// (de stand van vóór de eerste), zodat niet elke versleepte balk een versie wordt. Na de transactie en met rechtstreekse SQL:
    /// faalt dit (bv. migratie 183 nog niet gedraaid), dan blijft de wijziging gewoon bewaard.
    /// </summary>
    private async Task BewaarVersieAsync(int projectId, string momentopname, string type, string? userId, int aantalTaken, DateOnly? einde)
    {
        try
        {
            var nu = DateTime.UtcNow;
            if (!AltijdNieuweVersie.Contains(type))
            {
                var laatste = await _db.PlanningVersie.AsNoTracking().Where(v => v.ProjectId == projectId).OrderByDescending(v => v.Id)
                    .Select(v => new { v.Id, v.UserId, v.LaatstGewijzigd, v.Aanleiding }).FirstOrDefaultAsync();
                if (laatste != null && laatste.UserId == userId && laatste.LaatstGewijzigd > nu.AddMinutes(-VersieKwartier)
                    && !AltijdNieuweVersie.Contains(laatste.Aanleiding ?? ""))
                {
                    await _db.Database.ExecuteSqlInterpolatedAsync($"UPDATE dbo.PlanningVersie SET LaatstGewijzigd = {nu} WHERE Id = {laatste.Id}");
                    return;
                }
            }
            await _db.Database.ExecuteSqlInterpolatedAsync($@"INSERT INTO dbo.PlanningVersie (ProjectId, CreatedDate, UserId, Aanleiding, AantalTaken, Einde, Momentopname, LaatstGewijzigd)
VALUES ({projectId}, {nu}, {userId}, {type}, {aantalTaken}, {(einde is DateOnly e ? e.ToDateTime(TimeOnly.MinValue) : (DateTime?)null)}, {momentopname}, {nu})");
            await _db.Database.ExecuteSqlInterpolatedAsync($@"DELETE FROM dbo.PlanningVersie WHERE ProjectId = {projectId}
AND Id NOT IN (SELECT TOP ({MaxVersies}) Id FROM dbo.PlanningVersie WHERE ProjectId = {projectId} ORDER BY Id DESC)");
        }
        catch
        {
            // bewust genegeerd: zie samenvatting
        }
    }

    private async Task<string?> VersieTerugzetten(Data d, PlanningCommando c)
    {
        if (c.Id is not int id) return "Kies een versie.";
        string? snap;
        try
        {
            snap = await _db.PlanningVersie.AsNoTracking().Where(v => v.Id == id && v.ProjectId == d.Project.ProjectId).Select(v => v.Momentopname).FirstOrDefaultAsync();
        }
        catch (DbException)
        {
            return "Vorige versies zijn nog niet beschikbaar: migratie 183 moet nog gedraaid worden.";
        }
        if (snap == null) return "Die versie bestaat niet meer.";
        c.Momentopname = snap;
        return await Herstel(d, c);
    }

    private static string AanleidingTekst(string? type) => type switch
    {
        "taakToevoegen" => "Taak toegevoegd",
        "faseToevoegen" => "Fase toegevoegd",
        "wijzig" => "Gewijzigd",
        "verwijder" => "Verwijderd",
        "verplaats" or "verschuifFase" => "Verplaatst",
        "selectie" => "Selectie gewijzigd",
        "voorgangerToevoegen" or "voorgangerVerwijderen" => "Voorgangers gewijzigd",
        "basisVastleggen" => "Basislijn vastgelegd",
        "verletMeetellen" => "Verlet aan of uit",
        "herstel" => "Ongedaan gemaakt",
        "versieTerugzetten" => "Vorige versie teruggezet",
        "planningToevoegen" => "Planning toegevoegd",
        "planningWijzig" => "Planning gewijzigd",
        "planningVerwijder" => "Planning verwijderd",
        "sjabloonToepassen" => "Sjabloon toegepast",
        "importeren" => "Planning geïmporteerd",
        _ => "Gewijzigd",
    };

    /// <summary>
    /// De naam van wie de planning bewaarde. ModifiedByUserId (en de gebruiker in een versie) is de aanmeld-id: claim CpmClaims.UserId = Users.Id
    /// als tekst, niet de gebruikerscode Users.UserId waarmee de keuzelijst Gebruikers werkt.
    /// </summary>
    private async Task<string?> GebruikerNaam(string? aanmeldId)
    {
        if (!int.TryParse(aanmeldId, out var id)) return null;
        var g = await _db.Users.AsNoTracking().Where(u => u.Id == id).Select(u => new { u.Voornaam, u.Familienaam }).FirstOrDefaultAsync();
        var naam = g == null ? "" : ((g.Voornaam ?? "") + " " + (g.Familienaam ?? "")).Trim();
        return naam.Length > 0 ? naam : null;
    }

    public async Task<bool> VersieVerwijderen(int projectId, int versieId)
    {
        try
        {
            return await _db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM dbo.PlanningVersie WHERE Id = {versieId} AND ProjectId = {projectId}") > 0;
        }
        catch (DbException)
        {
            return false;
        }
    }
    public async Task<PlanningVersiesAntwoord> Versies(int projectId, int overslaan = 0, int aantal = 20)
    {
        overslaan = Math.Max(0, overslaan);
        aantal = Math.Clamp(aantal, 0, MaxVersies);
        List<PlanningVersie> rijen;
        int totaal;
        try
        {
            var basis = _db.PlanningVersie.AsNoTracking().Where(v => v.ProjectId == projectId);
            totaal = await basis.CountAsync();
            rijen = await basis.OrderByDescending(v => v.Id).Skip(overslaan).Take(aantal)
                .Select(v => new PlanningVersie { Id = v.Id, CreatedDate = v.CreatedDate, LaatstGewijzigd = v.LaatstGewijzigd, UserId = v.UserId, Aanleiding = v.Aanleiding, AantalTaken = v.AantalTaken, Einde = v.Einde })
                .ToListAsync();
        }
        catch (DbException)
        {
            return new PlanningVersiesAntwoord { Beschikbaar = false, Max = MaxVersies };
        }

        // De huidige stand, zoals een versie ze zou bewaren: alle taken van alle plannings en het laatste einde.
        var sectieIds = _db.PlanningSectie.AsNoTracking().Where(s => s.ProjectId == projectId && s.IsActief).Select(s => s.Id);
        var taken = _db.PlanningTaak.AsNoTracking().Where(t => sectieIds.Contains(t.PlanningSectieId));
        var huidigAantal = await taken.CountAsync();
        var huidigEinde = await taken.MaxAsync(t => t.Einddatum);

        // De gebruiker in een versie is de aanmeld-id (claim CpmClaims.UserId = Users.Id als tekst), niet de gebruikerscode Users.UserId.
        var ids = rijen.Select(r => int.TryParse(r.UserId, out var x) ? x : (int?)null).Where(x => x != null).Select(x => x!.Value).Distinct().ToList();
        var gebruikers = await _db.Users.AsNoTracking().Where(u => ids.Contains(u.Id))
            .Select(u => new { u.Id, u.Voornaam, u.Familienaam }).ToListAsync();
        var namen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var g in gebruikers)
        {
            var naam = ((g.Voornaam ?? "") + " " + (g.Familienaam ?? "")).Trim();
            if (naam.Length > 0) namen[g.Id.ToString(CultureInfo.InvariantCulture)] = naam;
        }
        static string Utc(DateTime d) => DateTime.SpecifyKind(d, DateTimeKind.Utc).ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
        return new PlanningVersiesAntwoord
        {
            Beschikbaar = true,
            Totaal = totaal,
            Max = MaxVersies,
            HuidigAantalTaken = huidigAantal,
            HuidigEinde = huidigEinde?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Versies = rijen.Select(r => new PlanningVersieInfo
            {
                Id = r.Id,
                Op = Utc(r.CreatedDate),
                Tot = Utc(r.LaatstGewijzigd),
                Naam = r.UserId != null && namen.TryGetValue(r.UserId, out var n) ? n : null,
                Soort = r.Aanleiding,
                Aanleiding = AanleidingTekst(r.Aanleiding),
                AantalTaken = r.AantalTaken,
                Einde = r.Einde?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            }).ToList(),
        };
    }
}
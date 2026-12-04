using DALCore.Models;
using FacadeCore;
using Microsoft.EntityFrameworkCore;

namespace ServiceCore.Planning;

/// <summary>
/// Projectsjablonen (migratie 156): beheer en toepassen. Toepassen vult enkel aan wat nog leeg is: een traject als het project er nog geen heeft,
/// een planning voor eenheden zonder planning, schijven in betalingsgroepen zonder (gebruikte) schijven. Wat al bestaat, blijft ongemoeid.
/// </summary>
public sealed class ProjectSjabloonService : IProjectSjabloonService
{
    private readonly cpmRunningContext _db;
    private readonly IPlanningService _planning;
    private readonly ITrajectInstantiationService _traject;
    private readonly ISchijfSjabloonService _schijven;
    private readonly ITrajectRecalculationService? _herreken;

    public ProjectSjabloonService(cpmRunningContext db, IPlanningService planning, ITrajectInstantiationService traject, ISchijfSjabloonService schijven, ITrajectRecalculationService? herreken = null)
    {
        _db = db; _planning = planning; _traject = traject; _schijven = schijven; _herreken = herreken;
    }

    // ── beheer ──

    public async Task<List<ProjectSjabloonBeheerRij>> BeheerLijst()
    {
        var lijst = await _db.ProjectSjabloon.AsNoTracking().OrderBy(s => s.Naam).ToListAsync();
        var planningen = await _db.PlanningSjabloon.AsNoTracking().Include(s => s.Blokken).ThenInclude(b => b.Taken).ThenInclude(t => t.Voorgangers).ToDictionaryAsync(s => s.Id);
        var trajecten = await _db.TrajectSjabloon.AsNoTracking().Include(s => s.Fases).ThenInclude(f => f.Mijlpalen).ToDictionaryAsync(s => s.Id);
        var schijven = await _db.SchijfSjabloon.AsNoTracking().Include(s => s.Schijven).ToDictionaryAsync(s => s.Id);
        var gebruikerIds = lijst.Select(s => s.ModifiedByUserId ?? s.CreatedByUserId).Where(i => !string.IsNullOrEmpty(i)).Distinct().ToList();
        var namen = gebruikerIds.Count == 0 ? new Dictionary<string, string>()
            : (await _db.AspNetUsers1.AsNoTracking().Where(u => gebruikerIds.Contains(u.Id)).Select(u => new { u.Id, u.Forename, u.Name }).ToListAsync())
                .ToDictionary(u => u.Id, u => string.IsNullOrWhiteSpace(u.Forename) ? (u.Name ?? "") : u.Forename);
        return lijst.Select(s =>
        {
            var r = new ProjectSjabloonBeheerRij
            {
                Id = s.Id, Naam = s.Naam, Beschrijving = s.Beschrijving, IsActief = s.IsActief, GewijzigdOp = s.ModifiedDate ?? s.CreatedDate,
                StandaardGebouw = GebouwTekst(s.StandaardVerdiepingen, s.StandaardKelder, s.StandaardDak),
            };
            var door = s.ModifiedByUserId ?? s.CreatedByUserId;
            if (door != null && namen.TryGetValue(door, out var dn)) r.GewijzigdDoor = dn;
            if (s.PlanningSjabloonId is int p && planningen.TryGetValue(p, out var pl))
            {
                r.PlanningId = p; r.PlanningNaam = pl.Naam;
                var wd = 0; try { wd = PlanningSjabloonProef.Rekenen(pl, 1, Math.Max(1, s.StandaardVerdiepingen)).Werkdagen; } catch { /* een kapot sjabloon blijft in de lijst staan */ }
                r.PlanningKern = $"{pl.Blokken.Count} {(pl.Blokken.Count == 1 ? "blok" : "blokken")}{(wd > 0 ? " · " + wd + " wd" : "")}";
            }
            if (s.TrajectSjabloonId is int t && trajecten.TryGetValue(t, out var tr))
            {
                r.TrajectId = t; r.TrajectNaam = tr.Naam;
                var n = tr.Fases.Sum(f => f.Mijlpalen.Count);
                r.TrajectKern = $"{n} {(n == 1 ? "mijlpaal" : "mijlpalen")}";
            }
            if (s.SchijfSjabloonId is int c && schijven.TryGetValue(c, out var sc))
            {
                r.SchijvenId = c; r.SchijvenNaam = sc.Naam;
                r.SchijvenKern = $"{sc.Schijven.Count} {(sc.Schijven.Count == 1 ? "schijf" : "schijven")}";
            }
            return r;
        }).ToList();
    }

    /// <summary>"2 verd. · hellend dak · kelder": het standaardgebouw in woorden.</summary>
    private static string GebouwTekst(int verdiepingen, bool kelder, string? dak)
    {
        var delen = new List<string> { $"{Math.Max(1, verdiepingen)} verd." };
        if (dak == "hellend") delen.Add("hellend dak"); else if (dak == "plat") delen.Add("plat dak");
        if (kelder) delen.Add("kelder");
        return string.Join(" · ", delen);
    }

    public async Task<ProjectSjabloonOverzicht> Overzicht(int? planningId, int? trajectId, int? schijfId, int verdiepingen, bool kelder, string? dak)
    {
        verdiepingen = Math.Max(1, Math.Min(verdiepingen, 20));
        var uit = new ProjectSjabloonOverzicht();
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (planningId is int pid)
        {
            var pl = await _db.PlanningSjabloon.AsNoTracking().Include(x => x.Blokken).ThenInclude(b => b.Taken).ThenInclude(t => t.Voorgangers).FirstOrDefaultAsync(x => x.Id == pid);
            if (pl != null)
            {
                var proef = PlanningSjabloonProef.Rekenen(pl, 1, verdiepingen);
                // Blokken die niet voor dit gebouw gelden, vallen weg
                bool Geldt(PlanningSjabloonBlok b)
                {
                    var v = (b.VoorwaardeVariabele ?? "").ToLowerInvariant(); var w = (b.VoorwaardeWaarde ?? "").ToLowerInvariant();
                    if (v == "kelder") return kelder == (w == "ja");
                    if (v == "dak") return dak == null || dak == w;
                    return true;
                }
                var blokken = pl.Blokken.Where(Geldt).ToList();
                foreach (var b in pl.Blokken)
                {
                    if (!string.IsNullOrWhiteSpace(b.Code)) codes.Add(b.Code!);
                    foreach (var t in b.Taken) if (!string.IsNullOrWhiteSpace(t.Code)) codes.Add(t.Code!);
                }
                var verloop = string.Join(" · ", proef.Blokken.Where(x => blokken.Any(b => string.Equals(b.Code, x.Code, StringComparison.OrdinalIgnoreCase))).Select(x => $"{x.Naam} {x.Duur} wd"));
                uit.Planning = new ProjectSjabloonOverzichtPlanning
                {
                    Naam = pl.Naam, Blokken = pl.Blokken.Count, Taken = pl.Blokken.Sum(b => b.Taken.Count), Werkdagen = proef.Werkdagen,
                    PerVerdieping = pl.Blokken.Any(b => b.Herhaling >= 1), Fases = blokken.Count, Verloop = verloop,
                };
            }
        }
        if (trajectId is int tid)
        {
            var tr = await _db.TrajectSjabloon.AsNoTracking().Include(x => x.Fases).ThenInclude(f => f.Mijlpalen).FirstOrDefaultAsync(x => x.Id == tid);
            if (tr != null)
            {
                var mijl = tr.Fases.SelectMany(f => f.Mijlpalen).ToList();
                uit.Traject = new ProjectSjabloonOverzichtTraject
                {
                    Naam = tr.Naam, Mijlpalen = mijl.Count, Omschrijving = tr.Omschrijving,
                    Koppelingen = mijl.Count(m => !string.IsNullOrWhiteSpace(m.Code) && codes.Contains(m.Code)),
                };
            }
        }
        if (schijfId is int sid)
        {
            var sc = await _db.SchijfSjabloon.AsNoTracking().Include(x => x.Schijven).FirstOrDefaultAsync(x => x.Id == sid);
            if (sc != null)
            {
                var voorbeeld = await _schijven.Voorbeeld(sid, verdiepingen, kelder, dak);
                var rij = sc.Schijven.OrderBy(x => x.Volgorde).ThenBy(x => x.Id).ToList();
                var nietIn = uit.Planning == null ? new List<string>()
                    : rij.Select(x => (x.PlanningCode ?? "").Trim()).Where(c => c.Length > 0 && !codes.Contains(c)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                var perVerd = rij.Count(x => x.PerVerdieping);
                var metVoorwaarde = rij.Count(x => !string.IsNullOrWhiteSpace(x.VoorwaardeVariabele));
                uit.Schijven = new ProjectSjabloonOverzichtSchijven
                {
                    Naam = sc.Naam, Aantal = rij.Count, Vast = VastKort(rij),
                    Toelichting = string.Join(", ", new[] { perVerd > 0 ? $"{perVerd} per verdieping" : "", metVoorwaarde > 0 ? $"{metVoorwaarde} enkel met kelder of dak" : "" }.Where(x => x.Length > 0)),
                    CodesNietInPlanning = nietIn, Voorstel = voorbeeld?.Schijven ?? new List<SchijfVoorstel>(), Totaal = voorbeeld?.Totaal ?? 0m,
                };
                if (nietIn.Count > 0)
                    uit.Meldingen.Add($"{string.Join(" en ", nietIn)} uit {sc.Naam} {(nietIn.Count == 1 ? "vindt" : "vinden")} geen taak in {uit.Planning!.Naam}: die schijven komen er zonder koppeling aan de planning.");
            }
        }
        return uit;
    }

    private static string VastKort(List<SchijfSjabloonSchijf> rij)
    {
        var vast = rij.Where(x => x.VastPercentage != null).ToList();
        if (vast.Count == 0) return "";
        var som = vast.Sum(x => x.VastPercentage!.Value);
        var laatste = rij.Count > 0 && rij[^1].VastPercentage != null;
        return $"vast {som.ToString("0.##", System.Globalization.CultureInfo.GetCultureInfo("nl-BE"))} %{(laatste ? " oplevering" : "")}";
    }

    public async Task<List<ProjectSjabloonKeuze>> Keuzes()
    {
        var lijst = await _db.ProjectSjabloon.AsNoTracking().Where(s => s.IsActief).OrderBy(s => s.Naam).ToListAsync();
        var planning = await _db.PlanningSjabloon.AsNoTracking().Select(p => new { p.Id, N = p.Blokken.Count }).ToDictionaryAsync(x => x.Id, x => x.N);
        var traject = await _db.TrajectSjabloon.AsNoTracking().Select(p => new { p.Id, N = p.Fases.Count }).ToDictionaryAsync(x => x.Id, x => x.N);
        var schijven = await _db.SchijfSjabloon.AsNoTracking().Select(p => new { p.Id, N = p.Schijven.Count }).ToDictionaryAsync(x => x.Id, x => x.N);
        var planIds = lijst.Where(s => s.PlanningSjabloonId != null).Select(s => s.PlanningSjabloonId!.Value).Distinct().ToList();
        var plannen = await _db.PlanningSjabloon.AsNoTracking().Include(p => p.Blokken).ThenInclude(b => b.Taken).Where(p => planIds.Contains(p.Id)).ToListAsync();
        var metGevel = plannen.Where(p => PlanningSjabloonUitrol.GebruiktVariabele(p, "gevel")).Select(p => p.Id).ToHashSet();
        var gebouwen = plannen.Where(p => p.Blokken.Any(b => b.Herhaling >= 1)).Select(p => p.Id).ToHashSet();   // blokken per bouwlaag = een gebouw
        return lijst.Select(s =>
        {
            var delen = new List<string>();
            if (s.PlanningSjabloonId is int p && planning.TryGetValue(p, out var np)) delen.Add($"planning {np} {(np == 1 ? "fase" : "fases")}");
            if (s.TrajectSjabloonId is int t && traject.TryGetValue(t, out var nt)) delen.Add($"traject {nt} {(nt == 1 ? "fase" : "fases")}");
            if (s.SchijfSjabloonId is int c && schijven.TryGetValue(c, out var nc)) delen.Add($"{nc} {(nc == 1 ? "schijf" : "schijven")}");
            return new ProjectSjabloonKeuze { Id = s.Id, Naam = s.Naam, Beschrijving = s.Beschrijving, Verdiepingen = Math.Max(1, s.StandaardVerdiepingen), Kelder = s.StandaardKelder, Dak = s.StandaardDak, WoningenStartNa = s.PlanningSjabloonProjectId == null ? null : s.WoningenStartNa, HeeftGevel = s.PlanningSjabloonId is int gp && metGevel.Contains(gp), IsGebouw = s.PlanningSjabloonId is int gb && gebouwen.Contains(gb), Kern = delen.Count == 0 ? null : string.Join(" · ", delen) };
        }).ToList();
    }

    public async Task<ProjectSjabloonOpties> Opties() => new()
    {
        Planning = await _db.PlanningSjabloon.AsNoTracking().Where(s => s.IsActief).OrderBy(s => s.Naam).Select(s => new SjabloonOptie { Id = s.Id, Naam = s.Naam }).ToListAsync(),
        Traject = await _db.TrajectSjabloon.AsNoTracking().Where(s => s.IsActief).OrderBy(s => s.Naam).Select(s => new SjabloonOptie { Id = s.Id, Naam = s.Naam }).ToListAsync(),
        Schijven = await _db.SchijfSjabloon.AsNoTracking().Where(s => s.IsActief).OrderBy(s => s.Naam).Select(s => new SjabloonOptie { Id = s.Id, Naam = s.Naam }).ToListAsync(),
    };

    public async Task<ProjectSjabloonBewerk?> Haal(int id)
    {
        var s = await _db.ProjectSjabloon.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return null;
        return new ProjectSjabloonBewerk
        {
            Id = s.Id, Naam = s.Naam, Beschrijving = s.Beschrijving, PlanningSjabloonId = s.PlanningSjabloonId, TrajectSjabloonId = s.TrajectSjabloonId,
            SchijfSjabloonId = s.SchijfSjabloonId, SchijfSjabloonBijgebouwId = s.SchijfSjabloonBijgebouwId, PlanningSjabloonProjectId = s.PlanningSjabloonProjectId, WoningenStartNa = s.WoningenStartNa, StandaardVerdiepingen = s.StandaardVerdiepingen, StandaardKelder = s.StandaardKelder, StandaardDak = s.StandaardDak, IsActief = s.IsActief,
        };
    }

    public async Task<ProjectSjabloonBewerkUitkomst> Bewaar(ProjectSjabloonBewerk s, string? userId)
    {
        var fouten = new List<string>();
        var naam = (s.Naam ?? "").Trim();
        if (naam.Length == 0) fouten.Add("Geef het sjabloon een naam.");
        if (naam.Length > 200) fouten.Add("De naam is te lang.");
        if (s.PlanningSjabloonId == null && s.PlanningSjabloonProjectId == null && s.TrajectSjabloonId == null && s.SchijfSjabloonId == null) fouten.Add("Kies minstens één sjabloon: planning, traject of schijven.");
        if (s.StandaardVerdiepingen < 1 || s.StandaardVerdiepingen > 20) fouten.Add("Het standaard aantal verdiepingen ligt tussen 1 en 20.");
        var dak = string.IsNullOrWhiteSpace(s.StandaardDak) ? null : s.StandaardDak.Trim().ToLowerInvariant();
        if (dak != null && dak is not ("hellend" or "plat")) fouten.Add("Het dak is hellend of plat.");
        if (s.PlanningSjabloonId is int p && !await _db.PlanningSjabloon.AnyAsync(x => x.Id == p)) fouten.Add("Het gekozen planningssjabloon bestaat niet meer.");
        if (s.PlanningSjabloonProjectId is int pp && !await _db.PlanningSjabloon.AnyAsync(x => x.Id == pp)) fouten.Add("Het gekozen planningssjabloon voor het project zelf bestaat niet meer.");
        var startNa = string.IsNullOrWhiteSpace(s.WoningenStartNa) ? null : s.WoningenStartNa.Trim().ToUpperInvariant();
        if (startNa != null && !await _db.Bouwstaat.AnyAsync(x => x.Code == startNa)) fouten.Add("De bouwstaat waarna de woningen starten bestaat niet.");
        if (s.TrajectSjabloonId is int t && !await _db.TrajectSjabloon.AnyAsync(x => x.Id == t)) fouten.Add("Het gekozen trajectsjabloon bestaat niet meer.");
        if (s.SchijfSjabloonId is int c && !await _db.SchijfSjabloon.AnyAsync(x => x.Id == c)) fouten.Add("Het gekozen schijvensjabloon bestaat niet meer.");
        if (s.SchijfSjabloonBijgebouwId is int cb && !await _db.SchijfSjabloon.AnyAsync(x => x.Id == cb)) fouten.Add("Het gekozen schijvensjabloon voor parkings en bergingen bestaat niet meer.");
        if (fouten.Count == 0 && await _db.ProjectSjabloon.AnyAsync(x => x.Id != s.Id && x.Naam == naam)) fouten.Add("Er bestaat al een projectsjabloon met deze naam.");
        if (fouten.Count > 0) return new ProjectSjabloonBewerkUitkomst { Fouten = fouten };

        ProjectSjabloon e;
        if (s.Id > 0)
        {
            e = await _db.ProjectSjabloon.FirstOrDefaultAsync(x => x.Id == s.Id) ?? throw new InvalidOperationException("Het sjabloon bestaat niet meer.");
            e.ModifiedDate = DateTime.UtcNow; e.ModifiedByUserId = userId;
        }
        else
        {
            e = new ProjectSjabloon { CreatedDate = DateTime.UtcNow, CreatedByUserId = userId };
            _db.ProjectSjabloon.Add(e);
        }
        e.Naam = naam; e.Beschrijving = string.IsNullOrWhiteSpace(s.Beschrijving) ? null : s.Beschrijving.Trim();
        e.PlanningSjabloonId = s.PlanningSjabloonId; e.TrajectSjabloonId = s.TrajectSjabloonId; e.SchijfSjabloonId = s.SchijfSjabloonId; e.SchijfSjabloonBijgebouwId = s.SchijfSjabloonBijgebouwId;
        e.PlanningSjabloonProjectId = s.PlanningSjabloonProjectId; e.WoningenStartNa = startNa;
        e.StandaardVerdiepingen = s.StandaardVerdiepingen; e.StandaardKelder = s.StandaardKelder; e.StandaardDak = dak; e.IsActief = s.IsActief;
        await _db.SaveChangesAsync();
        return new ProjectSjabloonBewerkUitkomst { Ok = true, Id = e.Id };
    }

    public async Task<string?> Verwijder(int id)
    {
        var s = await _db.ProjectSjabloon.FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return "Het sjabloon bestaat niet meer.";
        _db.ProjectSjabloon.Remove(s);
        await _db.SaveChangesAsync();
        return null;
    }

    public async Task<string?> ZetActief(int id, bool actief, string? userId)
    {
        var s = await _db.ProjectSjabloon.FirstOrDefaultAsync(x => x.Id == id);
        if (s == null) return "Het sjabloon bestaat niet meer.";
        s.IsActief = actief; s.ModifiedDate = DateTime.UtcNow; s.ModifiedByUserId = userId;
        await _db.SaveChangesAsync();
        return null;
    }

    /// <summary>Maakt het traject van het project aan en laat de "dak dicht"-mijlpaal van het andere dak weg als het dak gekozen is. Fouten komen als opmerking in het resultaat.</summary>
    private async Task TrajectAanmaken(int projectId, int trajectSjabloonId, string trajectNaam, ProjectSjabloonAntwoorden a, ProjectSjabloonResultaat res, string? userId)
    {
        try
        {
            await _traject.Instantiate(new BOCore.TrajectInstantiatieBO { ProjectId = projectId, TrajectSjabloonId = trajectSjabloonId }, userId);
            res.Stappen.Add($"Traject “{trajectNaam}” aangemaakt.");
            // Is het dak gekozen, dan verdwijnt de "dak dicht"-mijlpaal van het andere dak (bij elke woning); zonder keuze blijven beide staan.
            if (a.Dak is "plat" or "hellend")
            {
                var weg = a.Dak == "plat" ? "DAK_HELLEND_DICHT" : "DAK_PLAT_DICHT";
                var ids = await _db.Mijlpaal.Where(m => m.Projecttraject.ProjectId == projectId && m.Code == weg).Select(m => m.Id).ToListAsync();
                if (ids.Count > 0)
                {
                    _db.ProjectDossierMijlpaal.RemoveRange(await _db.ProjectDossierMijlpaal.Where(x => ids.Contains(x.MijlpaalId)).ToListAsync());
                    _db.Mijlpaal.RemoveRange(await _db.Mijlpaal.Where(m => ids.Contains(m.Id)).ToListAsync());
                    await _db.SaveChangesAsync();
                    res.Stappen.Add($"{ids.Count} mijlpaal{(ids.Count == 1 ? "" : "en")} voor het {(a.Dak == "plat" ? "hellende" : "platte")} dak weggelaten.");
                }
            }
        }
        catch (Exception ex) { res.Opmerkingen.Add("Het traject kon niet aangemaakt worden: " + ex.Message); }
    }

    // ── De keuze op het project (E1) ──

    public async Task<ProjectSjabloonProjectKeuze> ProjectKeuze(int projectId)
    {
        var uit = new ProjectSjabloonProjectKeuze();
        var p = await _db.Project.AsNoTracking().Where(x => x.ProjectId == projectId).Select(x => new { x.ProjectSjabloonId, x.ProjectSjabloonAntwoorden }).FirstOrDefaultAsync();
        if (p == null) return uit;
        uit.SjabloonId = p.ProjectSjabloonId;
        if (p.ProjectSjabloonId is int sid) uit.SjabloonNaam = await _db.ProjectSjabloon.AsNoTracking().Where(x => x.Id == sid).Select(x => x.Naam).FirstOrDefaultAsync();
        if (!string.IsNullOrWhiteSpace(p.ProjectSjabloonAntwoorden))
        {
            try { uit.Antwoorden = System.Text.Json.JsonSerializer.Deserialize<ProjectSjabloonAntwoorden>(p.ProjectSjabloonAntwoorden, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new(); }
            catch { uit.Antwoorden = new(); }
        }
        uit.HeeftTraject = await _db.Projecttraject.AsNoTracking().AnyAsync(t => t.ProjectId == projectId);
        uit.HeeftPlanning = await _db.PlanningSectie.AsNoTracking().AnyAsync(s => s.ProjectId == projectId && s.IsActief);
        uit.HeeftSchijven = await _db.InvoicingPaymentGroup.AsNoTracking().AnyAsync(g => g.ProjectId == projectId && g.InvoicingPaymentStages.Count > 1);
        return uit;
    }

    public async Task<ProjectSjabloonResultaat> BewaarProjectKeuze(int projectId, int? sjabloonId, ProjectSjabloonAntwoorden? antwoorden, bool maakTraject, string? userId)
    {
        var res = new ProjectSjabloonResultaat();
        var project = await _db.Project.FirstOrDefaultAsync(p => p.ProjectId == projectId);
        if (project == null) { res.Fout = "Het project bestaat niet meer."; return res; }
        if (sjabloonId == null)
        {
            project.ProjectSjabloonId = null; project.ProjectSjabloonAntwoorden = null;
            await _db.SaveChangesAsync();
            res.Ok = true; return res;
        }
        var sj = await _db.ProjectSjabloon.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sjabloonId && x.IsActief);
        if (sj == null) { res.Fout = "Het projectsjabloon bestaat niet meer of is inactief."; return res; }
        var a = Schoon(antwoorden);
        project.ProjectSjabloonId = sj.Id;
        project.ProjectSjabloonAntwoorden = System.Text.Json.JsonSerializer.Serialize(a);
        await _db.SaveChangesAsync();
        res.Stappen.Add($"Projectsjabloon “{sj.Naam}” bewaard op het project.");
        if (maakTraject && sj.TrajectSjabloonId is int tid)
        {
            var naam = await _db.TrajectSjabloon.AsNoTracking().Where(x => x.Id == tid).Select(x => x.Naam).FirstOrDefaultAsync();
            if (naam == null) res.Opmerkingen.Add("Het trajectsjabloon van dit projectsjabloon bestaat niet meer: er komt geen traject.");
            else if (await _db.Projecttraject.AnyAsync(t => t.ProjectId == projectId)) res.Opmerkingen.Add("Het project heeft al een traject: dat blijft ongewijzigd.");
            else await TrajectAanmaken(projectId, tid, naam, a, res, userId);
        }
        res.Ok = true;
        return res;
    }

    // ── AI: anonieme context en controle ──

    public async Task<ProjectSjabloonAiContext> AiContext(int projectId)
    {
        var ctx = new ProjectSjabloonAiContext();
        var project = await _db.Project.AsNoTracking().Where(p => p.ProjectId == projectId).Select(p => new { p.ExecutionDays }).FirstOrDefaultAsync();
        ctx.MaxWerkdagen = project?.ExecutionDays is > 0 ? project.ExecutionDays : null;
        ctx.AantalEenheden = await _db.Units.AsNoTracking().CountAsync(u => u.ProjectId == projectId);
        ctx.HeeftPlanning = await _db.PlanningSectie.AsNoTracking().AnyAsync(s => s.ProjectId == projectId && s.IsActief);
        ctx.HeeftTraject = await _db.Projecttraject.AsNoTracking().AnyAsync(t => t.ProjectId == projectId);
        ctx.HeeftSchijven = await _db.InvoicingPaymentStages.AsNoTracking().AnyAsync(s => s.Group.ProjectId == projectId);

        var rijen = await BeheerLijst();
        var planningen = await _db.PlanningSjabloon.AsNoTracking().Include(s => s.Blokken).ThenInclude(b => b.Taken).ToDictionaryAsync(s => s.Id);
        foreach (var r in rijen.Where(x => x.IsActief))
        {
            var k = new ProjectSjabloonAiKeuze { Id = r.Id, Naam = r.Naam, Beschrijving = r.Beschrijving, Planning = null, Traject = r.TrajectKern, Schijven = r.SchijvenKern };
            var sj = await _db.ProjectSjabloon.AsNoTracking().FirstAsync(x => x.Id == r.Id);
            k.Bouwlagen = Math.Max(1, sj.StandaardVerdiepingen); k.Kelder = sj.StandaardKelder; k.Dak = sj.StandaardDak;
            if (sj.PlanningSjabloonId is int pid && planningen.TryGetValue(pid, out var pl))
            {
                bool Heeft(string v) => PlanningSjabloonUitrol.GebruiktVariabele(pl, v);
                k.HeeftBouwlagen = pl.Blokken.Any(b => b.Herhaling >= 1);
                k.HeeftKelder = Heeft("kelder"); k.HeeftDak = Heeft("dak"); k.HeeftTerras = Heeft("terras"); k.HeeftGevel = Heeft("gevel");
                k.Planning = r.PlanningKern + ": " + string.Join(", ", pl.Blokken.OrderBy(b => b.Volgorde).Select(b => b.Naam));
            }
            ctx.Keuzes.Add(k);
        }
        return ctx;
    }

    public async Task<string?> Controle(int projectId, int sjabloonId, ProjectSjabloonAntwoorden antwoorden)
    {
        var sj = await _db.ProjectSjabloon.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sjabloonId && x.IsActief);
        if (sj?.PlanningSjabloonId is not int pid) return null;
        var pl = await _db.PlanningSjabloon.AsNoTracking().Include(x => x.Blokken).ThenInclude(b => b.Taken).ThenInclude(t => t.Voorgangers).FirstOrDefaultAsync(x => x.Id == pid);
        if (pl == null) return null;
        var a = Schoon(antwoorden);
        var eenheden = await _db.Units.AsNoTracking().CountAsync(u => u.ProjectId == projectId);
        var woningen = a.EenPlanningVoorAlles ? 1 : Math.Clamp(Math.Max(1, eenheden), 1, 20);
        // "Dagen per eenheid": bij één planning voor het gebouw telt het aantal hoofdeenheden, anders één eenheid per planning
        var soorten = await _db.Units.AsNoTracking().Where(u => u.ProjectId == projectId).Select(u => new { Groep = u.Type != null ? (int?)u.Type.GroupId : null, u.Surface }).ToListAsync();
        var hoofdEenheden = soorten.Count(u => u.Groep == null || u.Groep == 1 || u.Groep == 4);
        var gemiddelde = soorten.Where(u => (u.Groep == null || u.Groep == 1 || u.Groep == 4) && u.Surface > 0).Select(u => u.Surface!.Value).DefaultIfEmpty(0m).Average();
        var variabelen = new SjabloonVariabelen(a.Verdiepingen, a.Kelder, a.Dak, a.Terrassen, a.Gevelafwerkingen, a.EenPlanningVoorAlles ? Math.Max(1, hoofdEenheden) : 1,
            a.EenPlanningVoorAlles ? a.Oppervlaktes : Woningoppervlaktes(new[] { ((int?)null, (decimal?)gemiddelde) }, a.Verdiepingen));
        var proef = PlanningSjabloonProef.Rekenen(a.Aanpassingen == null ? pl : PlanningSjabloonAanpasser.Pas(pl, a.Aanpassingen, variabelen).Sjabloon, woningen, variabelen);
        var wd = woningen > 1 ? proef.WerkdagenAlle : proef.Werkdagen;
        if (wd <= 0) return null;
        var max = await _db.Project.AsNoTracking().Where(p => p.ProjectId == projectId).Select(p => p.ExecutionDays).FirstOrDefaultAsync();
        var tekst = woningen > 1 ? $"Alle {woningen} woningen samen, met de estafette, duren ongeveer {wd} werkdagen." : $"Dit bouwdeel duurt ongeveer {wd} werkdagen.";
        if (max is > 0)
            tekst += wd <= max
                ? $" De uitvoeringstermijn van het project is {max} werkdagen: dat past, met {max - wd} werkdagen marge."
                : $" De uitvoeringstermijn van het project is {max} werkdagen: dit plan zit er {wd - max} werkdagen boven.";
        else tekst += " Het project heeft nog geen uitvoeringstermijn om tegen te vergelijken.";
        return tekst + " (Berekend met de werkkalender, zonder weerverlet; de startdatum volgt later.)";
    }

    // ── toepassen ──

    /// <summary>De gekozen groepen (enkel eenheden zonder planning, elke eenheid hoogstens één keer, in de volgorde van de lijst); wat in geen groep staat krijgt een eigen planning.</summary>
    private static List<List<(int Id, string Name)>> ZelfIndeling(List<(int Id, string Name)> vrij, List<List<int>> groepen)
    {
        var rest = vrij.ToDictionary(u => u.Id);
        var uit = new List<List<(int Id, string Name)>>();
        foreach (var g in groepen)
        {
            var leden = new List<(int Id, string Name)>();
            foreach (var id in g) if (rest.Remove(id, out var u)) leden.Add(u);
            if (leden.Count > 0) uit.Add(leden.OrderBy(u => vrij.FindIndex(v => v.Id == u.Id)).ToList());
        }
        foreach (var u in vrij) if (rest.ContainsKey(u.Id)) uit.Add(new List<(int Id, string Name)> { u });
        return uit;
    }

    // ── Aanpassen aan een beschrijving ──

    /// <summary>Opslag bovenop de privé-oppervlakte voor gemene delen en muren, als eerste schatting van de bruto vloeroppervlakte.</summary>
    private const double GemeneDelen = 1.15;

    /// <summary>
    /// De bruto vloeroppervlakte per bouwlaag (gelijkvloers eerst) uit de eenheden en hun verdieping (0 = gelijkvloers). Een eenheid zonder verdieping telt
    /// gelijk verdeeld mee, een hogere verdieping dan het aantal bouwlagen bij de bovenste. Blijft er een bouwlaag zonder eenheid (de verdiepingen zijn niet
    /// ingevuld, of het zijn woningen over meerdere lagen), dan wordt alles gelijk verdeeld.
    /// </summary>
    /// <summary>Liggen er eenheden hoger dan het gekozen aantal bouwlagen, dan telt de bovenste laag meerdere verdiepingen samen: de m² per verdieping, om dat te tonen.</summary>
    public static List<PlanningLaagDeel> SamengevoegdeLagen(IEnumerable<(int Verdieping, double M2)> eenheden, int bouwlagen)
    {
        var top = Math.Max(1, bouwlagen) - 1;
        var delen = eenheden.Where(e => e.Verdieping >= top && e.M2 > 0).GroupBy(e => e.Verdieping).OrderBy(g => g.Key)
            .Select(g => new PlanningLaagDeel { Verdieping = g.Key, M2 = Math.Round(g.Sum(e => e.M2) * GemeneDelen) }).ToList();
        return delen.Count > 1 ? delen : new List<PlanningLaagDeel>();
    }

    internal static List<double> PerBouwlaag(IEnumerable<(int? Verdieping, double M2)> eenheden, int bouwlagen)
    {
        var n = Math.Max(1, bouwlagen);
        var lijst = eenheden.ToList();
        var lagen = new double[n];
        foreach (var (verdieping, m2) in lijst.Where(e => e.Verdieping != null))
            lagen[Math.Clamp(verdieping!.Value, 0, n - 1)] += m2;
        var zonder = lijst.Where(e => e.Verdieping == null).Sum(e => e.M2) / n;
        if (lagen.Any(m2 => m2 <= 0)) return Enumerable.Repeat(Math.Round(lijst.Sum(e => e.M2) * GemeneDelen / n), n).ToList();
        return lagen.Select(m2 => Math.Round((m2 + zonder) * GemeneDelen)).ToList();
    }

    /// <summary>
    /// Voor een planning per woning (of per groep woningen): de bruto vloeroppervlakte per bouwlaag uit de oppervlaktes van die woningen, gelijk verdeeld
    /// over de bouwlagen. Zo tellen de normen ook voor woningen. Mist een woning haar oppervlakte, dan blijft de lijst leeg en gelden de vaste duren;
    /// bergingen en parkings tellen niet mee.
    /// </summary>
    private static List<double> Woningoppervlaktes(IEnumerable<(int? Groep, decimal? M2)> eenheden, int bouwlagen)
    {
        var woningen = eenheden.Where(u => u.Groep == null || u.Groep == 1 || u.Groep == 4).ToList();
        if (woningen.Count == 0 || woningen.Any(u => u.M2 is not > 0m)) return new List<double>();
        var n = Math.Max(1, bouwlagen);
        return Enumerable.Repeat(Math.Round(woningen.Sum(u => (double)u.M2!.Value) * GemeneDelen / n), n).ToList();
    }

    private async Task<(PlanningSjabloon? Sjabloon, ProjectSjabloonAntwoorden Antwoorden, SjabloonVariabelen Variabelen, List<double> Eenheden, int Bijgebouwen, int? Max)> Gebouw(int projectId, int sjabloonId, ProjectSjabloonAntwoorden antwoorden)
    {
        var a = Schoon(antwoorden);
        var sj = await _db.ProjectSjabloon.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sjabloonId && x.IsActief);
        var pl = sj?.PlanningSjabloonId is int pid
            ? await _db.PlanningSjabloon.AsNoTracking().Include(x => x.Blokken).ThenInclude(b => b.Taken).ThenInclude(t => t.Voorgangers).FirstOrDefaultAsync(x => x.Id == pid)
            : null;
        var units = await _db.Units.AsNoTracking().Where(u => u.ProjectId == projectId)
            .Select(u => new { Groep = u.Type != null ? (int?)u.Type.GroupId : null, u.Surface, u.Level }).ToListAsync();
        var hoofd = units.Where(u => u.Groep == null || u.Groep == 1 || u.Groep == 4).ToList();
        var opp = hoofd.Where(u => u.Surface > 0).Select(u => (double)u.Surface!.Value).ToList();
        if (a.Oppervlaktes.Count == 0 && opp.Count > 0)
            a.Oppervlaktes = PerBouwlaag(hoofd.Where(u => u.Surface > 0).Select(u => (u.Level, (double)u.Surface!.Value)), a.Verdiepingen);
        var v = new SjabloonVariabelen(a.Verdiepingen, a.Kelder, a.Dak, a.Terrassen, a.Gevelafwerkingen, Math.Max(1, hoofd.Count), a.Oppervlaktes);
        var max = await _db.Project.AsNoTracking().Where(p => p.ProjectId == projectId).Select(p => p.ExecutionDays).FirstOrDefaultAsync();
        return (pl, a, v, opp, units.Count - hoofd.Count, max is > 0 ? max : null);
    }

    public async Task<PlanningAanpassingContext> AanpassingContext(int projectId, int sjabloonId, ProjectSjabloonAntwoorden antwoorden)
    {
        var (pl, a, v, opp, bij, max) = await Gebouw(projectId, sjabloonId, antwoorden);
        if (pl == null) return new PlanningAanpassingContext { Fout = "Dit projectsjabloon heeft geen planningssjabloon." };
        var ctx = new PlanningAanpassingContext { Ok = true, Antwoorden = a, Oppervlaktes = a.Oppervlaktes, Eenheden = opp, AantalBijgebouwen = bij, MaxWerkdagen = max };
        foreach (var b in pl.Blokken.OrderBy(b => b.Volgorde).Where(b => !string.IsNullOrWhiteSpace(b.Code))) ctx.Blokken.TryAdd(b.Code!, b.Naam ?? "");
        var taken = pl.Blokken.SelectMany(b => b.Taken.Select(t => (Blok: b, Taak: t))).Where(x => !string.IsNullOrWhiteSpace(x.Taak.Code))
            .GroupBy(x => x.Taak.Code!, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
        foreach (var g in PlanningSjabloonUitrol.Rol(pl, v).Fases.SelectMany(f => f.Taken).Where(t => t.Code != null).GroupBy(t => t.Code!, StringComparer.OrdinalIgnoreCase))
        {
            if (!taken.TryGetValue(g.Key, out var x)) continue;
            ctx.Taken.Add(new PlanningAanpassingTaak
            {
                Code = x.Taak.Code!, Naam = x.Taak.Naam ?? "", Fase = x.Blok.Naam ?? "", Duur = string.Join(", ", g.Select(t => t.Duur)),
                HeeftNorm = x.Taak.NormM2PerDag is > 0m && a.Oppervlaktes.Count > 0,
                Voorgangers = string.Join(", ", x.Taak.Voorgangers.Select(p => p.VoorgangerCode + (p.Type == 0 ? "" : " " + (PlanLinkType)p.Type) + (p.WachtDagen == 0 ? "" : " +" + p.WachtDagen))),
            });
        }
        return ctx;
    }

    public async Task<PlanningAanpassingBerekening> Doorrekenen(int projectId, int sjabloonId, ProjectSjabloonAntwoorden antwoorden)
    {
        var (pl, a, v, _, _, max) = await Gebouw(projectId, sjabloonId, antwoorden);
        if (pl == null) return new PlanningAanpassingBerekening { Fout = "Dit projectsjabloon heeft geen planningssjabloon." };
        // Vergelijken met het sjabloon zoals het zonder oppervlaktes toegepast zou worden.
        var gewoon = v with { Oppervlaktes = null };
        var (aangepast, geweigerd) = PlanningSjabloonAanpasser.Pas(pl, a.Aanpassingen, v);
        var lagen = await _db.Units.AsNoTracking().Where(u => u.ProjectId == projectId && (u.Type == null || u.Type.GroupId == 1 || u.Type.GroupId == 4) && u.Surface > 0 && u.Level != null)
            .Select(u => new { u.Level, u.Surface }).ToListAsync();
        var samen = SamengevoegdeLagen(lagen.Select(u => (u.Level!.Value, (double)u.Surface!.Value)), a.Verdiepingen);
        var res = new PlanningAanpassingBerekening
        {
            SamengevoegdeLagen = samen,
            Ok = true, MaxWerkdagen = max, Geweigerd = geweigerd, Oppervlaktes = a.Oppervlaktes,
            WerkdagenSjabloon = PlanningSjabloonProef.Rekenen(pl, 1, gewoon).Werkdagen,
            Werkdagen = PlanningSjabloonProef.Rekenen(aangepast, 1, v).Werkdagen,
        };
        var oud = PlanningSjabloonUitrol.Rol(pl, gewoon).Fases.SelectMany(f => f.Taken.Select(t => (f.Naam, Taak: t))).ToList();
        var nieuw = PlanningSjabloonUitrol.Rol(aangepast, v).Fases.SelectMany(f => f.Taken.Select(t => (f.Naam, Taak: t))).ToDictionary(x => x.Taak.Sleutel);
        foreach (var (fase, t) in oud)
            res.Rijen.Add(new PlanningAanpassingRij { Fase = fase, Naam = t.Naam, Oud = t.Duur, Nieuw = nieuw.Remove(t.Sleutel, out var n) ? n.Taak.Duur : null });
        foreach (var (fase, t) in nieuw.Values) res.Rijen.Add(new PlanningAanpassingRij { Fase = fase, Naam = t.Naam, Nieuw = t.Duur });
        return res;
    }

    private static ProjectSjabloonAntwoorden Schoon(ProjectSjabloonAntwoorden a)
    {
        var dak = string.IsNullOrWhiteSpace(a?.Dak) ? null : a.Dak.Trim().ToLowerInvariant();
        return new ProjectSjabloonAntwoorden
        {
            Verdiepingen = Math.Max(1, Math.Min(a?.Verdiepingen ?? 1, 20)), Kelder = a?.Kelder ?? false,
            Dak = dak is "hellend" or "plat" ? dak : null, EenPlanningVoorAlles = a?.EenPlanningVoorAlles ?? false,
            Terrassen = (a?.Terrassen ?? new List<int>()).Where(t => t >= 1).Distinct().OrderBy(t => t).Take(20).ToList(),
            Gevelafwerkingen = GevelAfwerkingen.Schoon(a?.Gevelafwerkingen),
            Oppervlaktes = (a?.Oppervlaktes ?? new List<double>()).Where(x => x > 0).Select(x => Math.Min(x, 100000)).Take(20).ToList(),
            Aanpassingen = a?.Aanpassingen,
            InHoofdplanning = a?.InHoofdplanning ?? false,
            GroepGrootte = Math.Max(0, Math.Min(a?.GroepGrootte ?? 0, 200)),
            VervangPlanning = a?.VervangPlanning ?? false,
            Groepen = (a?.Groepen ?? new List<List<int>>()).Where(g => g != null && g.Count > 0).Take(500).Select(g => g.Distinct().ToList()).ToList(),
            WoningenStartNa = string.IsNullOrWhiteSpace(a?.WoningenStartNa) ? null : a.WoningenStartNa.Trim().ToUpperInvariant(),
        };
    }

    /// <summary>
    /// Betalingsgroepen waarvan alle eenheden een parking of berging zijn: eenheden met een type buiten de typegroepen woning (1) en commercieel (4), zoals de documentenmodule ze ook onderscheidt.
    /// Een groep met ook maar één woning, een commerciële ruimte of een eenheid zonder type telt als gewone groep.
    /// </summary>
    private async Task<HashSet<int>> BijgebouwGroepen(int projectId)
    {
        // De groepskoppeling van de V2-pagina staat op UnitConstructionValue.PaymentGroupId; Units.PaymentGroupId is de oudere koppeling (enkel als terugval)
        var rijen = await _db.Units.AsNoTracking().Where(u => u.ProjectId == projectId)
            .Select(u => new { Legacy = u.PaymentGroupId, Cv = u.UnitConstructionValue.Where(c => c.PaymentGroupId != null).Select(c => c.PaymentGroupId!.Value).ToList(), TypeGroep = u.Type != null ? (int?)u.Type.GroupId : null }).ToListAsync();
        var eenheden = rijen.SelectMany(r => (r.Cv.Count > 0 ? r.Cv : (r.Legacy is int l ? new List<int> { l } : new List<int>())).Select(g => new { Groep = g, r.TypeGroep })).ToList();
        return eenheden.GroupBy(e => e.Groep).Where(g => g.All(e => e.TypeGroep is int t && t != 1 && t != 4)).Select(g => g.Key).ToHashSet();
    }

    /// <summary>Verwijdert alle plannings naast de hoofdplanning en de fases en taken van de hoofdplanning (via de planningcommando's, zodat links en koppelingen netjes opgeruimd worden).</summary>
    private async Task<string?> VerwijderBestaandePlanning(int projectId, string? userId)
    {
        var staat = await _planning.Laad(projectId, 0);
        var ids = await _db.BouwPlanning.AsNoTracking().Where(b => b.ProjectId == projectId && b.IsActief && !b.IsHoofd).Select(b => b.Id).ToListAsync();
        foreach (var id in ids)
        {
            var uit = await _planning.Voer(projectId, new PlanningCommando { Type = "planningVerwijder", PlanningId = id, Versie = staat.Versie }, userId);
            if (!uit.Ok) return uit.Fout;
            staat = uit.Staat;
        }
        var hoofdId = await _db.BouwPlanning.AsNoTracking().Where(b => b.ProjectId == projectId && b.IsHoofd && b.IsActief).Select(b => (int?)b.Id).FirstOrDefaultAsync();
        var wortels = await _db.PlanningSectie.AsNoTracking()
            .Where(s => s.ProjectId == projectId && s.IsActief && s.ParentSectieId == null && (s.BouwPlanningId == null || (hoofdId != null && s.BouwPlanningId == hoofdId)))
            .Select(s => s.Id).ToListAsync();
        if (wortels.Count > 0)
        {
            var uit = await _planning.Voer(projectId, new PlanningCommando { Type = "verwijder", PlanningId = 0, Versie = staat.Versie, Items = wortels.Select(w => new PlanningItemRef { Soort = "fase", Id = w }).ToList() }, userId);
            if (!uit.Ok) return uit.Fout;
        }
        return null;
    }

    private static string Lijstje(IEnumerable<string> namen, int max = 5)
    {
        var l = namen.ToList();
        return string.Join(", ", l.Take(max)) + (l.Count > max ? $" en {l.Count - max} andere" : "");
    }

    public Task<ProjectSjabloonResultaat> Voorbeeld(int projectId, int sjabloonId, ProjectSjabloonAntwoorden antwoorden)
        => Verwerk(projectId, sjabloonId, antwoorden, uitvoeren: false, userId: null);

    public Task<ProjectSjabloonResultaat> Toepassen(int projectId, int sjabloonId, ProjectSjabloonAntwoorden antwoorden, string? userId)
        => Verwerk(projectId, sjabloonId, antwoorden, uitvoeren: true, userId);

    private async Task<ProjectSjabloonResultaat> Verwerk(int projectId, int sjabloonId, ProjectSjabloonAntwoorden antwoorden, bool uitvoeren, string? userId)
    {
        var res = new ProjectSjabloonResultaat();
        var sj = await _db.ProjectSjabloon.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sjabloonId && x.IsActief);
        if (sj == null) { res.Fout = "Het projectsjabloon bestaat niet meer of is inactief."; return res; }
        if (!await _db.Project.AnyAsync(p => p.ProjectId == projectId)) { res.Fout = "Het project bestaat niet meer."; return res; }
        var a = Schoon(antwoorden);
        // Startmoment van de woningen: het antwoord van de gebruiker, anders de standaard van het sjabloon ("GEEN" = meteen)
        var startNa = a.WoningenStartNa == null ? (string.IsNullOrEmpty(sj.WoningenStartNa) ? null : sj.WoningenStartNa) : (a.WoningenStartNa == "GEEN" ? null : a.WoningenStartNa);

        // ── bestaande planning eerst weg (enkel op vraag): uitvoeren = echt verwijderen, voorbeeld = doen alsof ze weg is
        var vervang = a.VervangPlanning && (sj.PlanningSjabloonId != null || sj.PlanningSjabloonProjectId != null);
        if (vervang)
        {
            var bestaand = await _db.BouwPlanning.AsNoTracking().CountAsync(b => b.ProjectId == projectId && b.IsActief && !b.IsHoofd);
            var hoofdIdVervang = await _db.BouwPlanning.AsNoTracking().Where(b => b.ProjectId == projectId && b.IsHoofd && b.IsActief).Select(b => (int?)b.Id).FirstOrDefaultAsync();
            var hoofdFases = await _db.PlanningSectie.CountAsync(s => s.ProjectId == projectId && s.IsActief && s.ParentSectieId == null && (s.BouwPlanningId == null || (hoofdIdVervang != null && s.BouwPlanningId == hoofdIdVervang)));
            if (bestaand > 0 || hoofdFases > 0)
            {
                var wat = (bestaand > 0 ? $"{bestaand} {(bestaand == 1 ? "planning" : "plannings")}" : "") + (bestaand > 0 && hoofdFases > 0 ? " en " : "") + (hoofdFases > 0 ? $"de {hoofdFases} {(hoofdFases == 1 ? "fase" : "fases")} van de hoofdplanning" : "");
                if (!uitvoeren) res.Stappen.Add($"Eerst verwijderd: {wat} (met alle taken). Dit kan je niet ongedaan maken.");
                else
                {
                    var fout = await VerwijderBestaandePlanning(projectId, userId);
                    if (fout != null) { res.Fout = "De bestaande planning kon niet verwijderd worden: " + fout; return res; }
                    res.Stappen.Add($"Eerst verwijderd: {wat}.");
                }
            }
        }

        // ── planning van het project zelf (hoofdplanning, bv. de wegenis): enkel als de hoofdplanning nog leeg is
        DateOnly? woningenStart = null;
        if (sj.PlanningSjabloonProjectId is int projectPlanningId)
        {
            var projNaam = await _db.PlanningSjabloon.AsNoTracking().Where(x => x.Id == projectPlanningId).Select(x => x.Naam).FirstOrDefaultAsync();
            if (projNaam == null) res.Opmerkingen.Add("Het planningssjabloon voor het project zelf bestaat niet meer: er komt geen planning voor het project.");
            else
            {
                // De hoofdplanning wordt pas bij de eerste schrijfactie aangemaakt: bestaat ze nog niet, dan is ze leeg (tenzij er losse fasen zonder planning zijn).
                var hp = await _db.BouwPlanning.AsNoTracking().Where(b => b.ProjectId == projectId && b.IsHoofd && b.IsActief).Select(b => new { b.Id }).FirstOrDefaultAsync();
                var hpId = hp?.Id;
                var hpLeeg = (vervang && !uitvoeren) || !await _db.PlanningSectie.AnyAsync(s => s.ProjectId == projectId && s.IsActief && (s.BouwPlanningId == null || (hpId != null && s.BouwPlanningId == hpId)));
                if (!hpLeeg) res.Opmerkingen.Add($"De hoofdplanning heeft al fasen of taken: de planning voor het project zelf ({projNaam}) is niet toegepast.");
                else if (!uitvoeren) res.Stappen.Add($"Planning “{projNaam}” komt in de hoofdplanning (voor het project zelf)." + (string.IsNullOrEmpty(startNa) ? "" : " De woningen starten daarna: zie de startdatum van hun planning."));
                else
                {
                    if (hpId == null)
                    {
                        var nieuweHoofd = new BouwPlanning { ProjectId = projectId, Naam = "Hoofdplanning", IsHoofd = true, Volgorde = 0, IsActief = true, CreatedDate = DateTime.UtcNow };
                        _db.BouwPlanning.Add(nieuweHoofd);
                        await _db.SaveChangesAsync();
                        hpId = nieuweHoofd.Id;
                    }
                    var staat0 = await _planning.Laad(projectId, 0);
                    var uit0 = await _planning.Voer(projectId, new PlanningCommando
                    {
                        Type = "sjabloonToepassen", PlanningId = 0, Versie = staat0.Versie,
                        Toepassing = new PlanningSjabloonToepassing { SjabloonId = projectPlanningId, Planningen = new List<PlanningToepassingPlanning> { new() { PlanningId = hpId, Verdiepingen = 1 } } },
                    }, userId);
                    if (!uit0.Ok) { res.Fout = "De planning voor het project zelf kon niet gemaakt worden: " + uit0.Fout; return res; }
                    res.Stappen.Add($"Planning “{projNaam}” toegepast in de hoofdplanning.");
                    foreach (var w in uit0.Waarschuwingen ?? new List<string>()) res.Opmerkingen.Add(w);

                    // De woningen starten de dag na de laatste taak die de gekozen bouwstaat oplevert (bv. na de verharding van de wegenis)
                    if (!string.IsNullOrEmpty(startNa))
                    {
                        var bsId = await _db.Bouwstaat.AsNoTracking().Where(b => b.Code == startNa && b.ProjectId == null).Select(b => (int?)b.Id).FirstOrDefaultAsync();
                        var staat1 = await _planning.Laad(projectId, hpId);
                        var taakIds = staat1.Rijen.Where(r => r.Soort == "taak").Select(r => r.Id).ToList();
                        var levert = bsId == null ? new HashSet<int>() : (await _db.PlanningTaak.AsNoTracking().Where(t => taakIds.Contains(t.Id) && t.BouwstaatId == bsId).Select(t => t.Id).ToListAsync()).ToHashSet();
                        var einden = staat1.Rijen.Where(r => r.Soort == "taak" && levert.Contains(r.Id) && r.Einde != null)
                            .Select(r => DateOnly.TryParse(r.Einde, System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : (DateOnly?)null)
                            .Where(d => d != null).Select(d => d!.Value).ToList();
                        if (einden.Count == 0) res.Opmerkingen.Add("Geen taak in de planning van het project levert de bouwstaat waarna de woningen starten: de woningen starten op de aanvangsdatum van de bouwwerken.");
                        else
                        {
                            woningenStart = new WerkKalender().OpOfNa(einden.Max().AddDays(1));   // de eerstvolgende werkdag (verlof en verlet vangt de planning zelf op)
                            res.Stappen.Add($"De woningen starten op {woningenStart:dd/MM/yyyy}, de dag na “{startNa}” in de planning van het project. Je kan de startdatum per planning aanpassen.");
                        }
                    }
                }
            }
        }

        // ── planning: eenheden zonder planning
        if (sj.PlanningSjabloonId is int planningSjabloonId)
        {
            var planningIds = vervang && !uitvoeren ? new List<int>() : await _db.BouwPlanning.AsNoTracking().Where(b => b.ProjectId == projectId && b.IsActief).Select(b => b.Id).ToListAsync();
            var metPlanning = (await _db.BouwPlanningEenheid.AsNoTracking().Where(e => planningIds.Contains(e.BouwPlanningId)).Select(e => e.UnitId).ToListAsync()).ToHashSet();
        var eenheden = (await _db.Units.AsNoTracking().Where(u => u.ProjectId == projectId).OrderBy(u => u.Name).Select(u => new { u.Id, u.Name, Groep = u.Type != null ? (int?)u.Type.GroupId : null, u.Surface }).ToListAsync())
                .Where(u => !metPlanning.Contains(u.Id)).ToList();
            List<double> M2Van(IEnumerable<int> ids) { var set = ids.ToHashSet(); return Woningoppervlaktes(eenheden.Where(u => set.Contains(u.Id)).Select(u => (u.Groep, u.Surface)), a.Verdiepingen); }
            var planningNaam = await _db.PlanningSjabloon.AsNoTracking().Where(x => x.Id == planningSjabloonId).Select(x => x.Naam).FirstOrDefaultAsync();
            if (planningNaam == null) res.Opmerkingen.Add("Het planningssjabloon van dit projectsjabloon bestaat niet meer: er komt geen planning.");
            else if (eenheden.Count == 0) res.Opmerkingen.Add("Er zijn geen eenheden zonder planning (of er zijn nog geen eenheden): er komt geen nieuwe planning.");
            else
            {
                // In de hoofdplanning kan enkel als die nog leeg is (geen fasen); anders een aparte planning.
                if (a.EenPlanningVoorAlles && a.InHoofdplanning) await _planning.Laad(projectId, 0);   // zorgt dat de hoofdplanning bestaat
                var hoofd = a.EenPlanningVoorAlles && a.InHoofdplanning
                    ? await _db.BouwPlanning.AsNoTracking().Where(b => b.ProjectId == projectId && b.IsHoofd && b.IsActief).Select(b => new { b.Id }).FirstOrDefaultAsync()
                    : null;
                // Verwijderde (inactieve) fasen tellen niet mee: de hoofdplanning is dan voor de gebruiker leeg.
                var hoofdLeeg = hoofd != null && ((vervang && !uitvoeren) || !await _db.PlanningSectie.AnyAsync(s => s.ProjectId == projectId && s.IsActief && (s.BouwPlanningId == hoofd.Id || s.BouwPlanningId == null)));
                var inHoofd = hoofd != null && hoofdLeeg;
                if (a.EenPlanningVoorAlles && a.InHoofdplanning && !inHoofd)
                    res.Opmerkingen.Add(hoofd == null
                        ? "Er is nog geen hoofdplanning voor dit project: de planning komt in een aparte planning."
                        : "De hoofdplanning heeft al fasen of taken: de planning komt in een aparte planning.");
                var rijen = inHoofd
                    ? new List<PlanningToepassingPlanning> { new() { PlanningId = hoofd!.Id, Verdiepingen = a.Verdiepingen, Kelder = a.Kelder, Dak = a.Dak, Terrassen = a.Terrassen, Gevelafwerkingen = a.Gevelafwerkingen, Oppervlaktes = a.Oppervlaktes } }
                    : a.EenPlanningVoorAlles
                    ? new List<PlanningToepassingPlanning> { new() { EenheidIds = eenheden.Select(u => u.Id).ToList(), Verdiepingen = a.Verdiepingen, Kelder = a.Kelder, Dak = a.Dak, Terrassen = a.Terrassen, Gevelafwerkingen = a.Gevelafwerkingen, Oppervlaktes = a.Oppervlaktes } }
                    : a.Groepen.Count > 0
                    ? ZelfIndeling(eenheden.Select(u => (u.Id, u.Name ?? "")).ToList(), a.Groepen).Select(g => new PlanningToepassingPlanning
                    {
                        EenheidIds = g.Select(u => u.Id).ToList(), Verdiepingen = a.Verdiepingen, Kelder = a.Kelder, Dak = a.Dak, Terrassen = a.Terrassen, Gevelafwerkingen = a.Gevelafwerkingen, Oppervlaktes = M2Van(g.Select(u => u.Id)),
                        Naam = g.Count == 1 ? g[0].Name.Trim() : $"{g[0].Name.Trim()} t/m {g[^1].Name.Trim()}",
                    }).ToList()
                    : a.GroepGrootte >= 2
                    ? eenheden.Chunk(a.GroepGrootte).Select(g => new PlanningToepassingPlanning
                    {
                        EenheidIds = g.Select(u => u.Id).ToList(), Verdiepingen = a.Verdiepingen, Kelder = a.Kelder, Dak = a.Dak, Terrassen = a.Terrassen, Gevelafwerkingen = a.Gevelafwerkingen, Oppervlaktes = M2Van(g.Select(u => u.Id)),
                        Naam = g.Length == 1 ? (g[0].Name ?? "").Trim() : $"{(g[0].Name ?? "").Trim()} t/m {(g[^1].Name ?? "").Trim()}",
                    }).ToList()
                    : eenheden.Select(u => new PlanningToepassingPlanning { EenheidIds = new List<int> { u.Id }, Verdiepingen = a.Verdiepingen, Kelder = a.Kelder, Dak = a.Dak, Terrassen = a.Terrassen, Gevelafwerkingen = a.Gevelafwerkingen, Oppervlaktes = M2Van(new[] { u.Id }) }).ToList();
                if (woningenStart != null && !inHoofd) foreach (var r in rijen) r.StartDatum = woningenStart.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
                var tekst = inHoofd ? $"in de hoofdplanning, voor {eenheden.Count} {(eenheden.Count == 1 ? "eenheid" : "eenheden")} ({Lijstje(eenheden.Select(u => u.Name ?? ""))})"
                          : a.Groepen.Count > 0 && rijen.Count > 0 && !a.EenPlanningVoorAlles ? $"{rijen.Count} {(rijen.Count == 1 ? "planning" : "plannings")} volgens jouw indeling, samen {eenheden.Count} eenheden ({Lijstje(rijen.Select(r => r.Naam ?? ""))})"
                          : a.GroepGrootte >= 2 && rijen.Count > 0 && !a.EenPlanningVoorAlles ? $"{rijen.Count} {(rijen.Count == 1 ? "planning" : "plannings")} van elk maximaal {a.GroepGrootte} eenheden, samen {eenheden.Count} ({Lijstje(rijen.Select(r => r.Naam ?? ""))})"
                          : a.EenPlanningVoorAlles ? $"één planning voor {eenheden.Count} {(eenheden.Count == 1 ? "eenheid" : "eenheden")} ({Lijstje(eenheden.Select(u => u.Name ?? ""))})"
                                                   : $"een planning voor elk van de {eenheden.Count} {(eenheden.Count == 1 ? "eenheid" : "eenheden")} zonder planning ({Lijstje(eenheden.Select(u => u.Name ?? ""))})";
                if (!uitvoeren) res.Stappen.Add($"Planning “{planningNaam}”: {tekst}.");
                else
                {
                    var staat = await _planning.Laad(projectId, 0);
                    var uit = await _planning.Voer(projectId, new PlanningCommando
                    {
                        Type = "sjabloonToepassen", PlanningId = 0, Versie = staat.Versie,
                        Toepassing = new PlanningSjabloonToepassing { SjabloonId = planningSjabloonId, Planningen = rijen, Aanpassingen = a.EenPlanningVoorAlles ? a.Aanpassingen : null },
                    }, userId);
                    if (!uit.Ok) { res.Fout = "De planning kon niet gemaakt worden: " + uit.Fout; return res; }
                    res.Stappen.Add($"Planning “{planningNaam}” toegepast: {tekst}.");
                    foreach (var w in uit.Waarschuwingen ?? new List<string>()) res.Opmerkingen.Add(w);
                }
            }
        }

        // ── traject
        if (sj.TrajectSjabloonId is int trajectSjabloonId)
        {
            var trajectNaam = await _db.TrajectSjabloon.AsNoTracking().Where(x => x.Id == trajectSjabloonId).Select(x => x.Naam).FirstOrDefaultAsync();
            if (trajectNaam == null) res.Opmerkingen.Add("Het trajectsjabloon van dit projectsjabloon bestaat niet meer: er komt geen traject.");
            else if (await _db.Projecttraject.AnyAsync(t => t.ProjectId == projectId)) res.Opmerkingen.Add("Het project heeft al een traject: dat blijft ongewijzigd.");
            else if (!uitvoeren) res.Stappen.Add($"Traject “{trajectNaam}” wordt aangemaakt.");
            else await TrajectAanmaken(projectId, trajectSjabloonId, trajectNaam, a, res, userId);
        }

        // ── schijven: betalingsgroepen zonder (gebruikte) schijven.
        // Een groep met enkel parkings en bergingen krijgt het schijvensjabloon voor bijgebouwen (als dat gekozen is), alle andere groepen het gewone.
        if (sj.SchijfSjabloonId is int || sj.SchijfSjabloonBijgebouwId is int)
        {
            var hoofd = sj.SchijfSjabloonId is int hid ? await _schijven.Voorbeeld(hid, a.Verdiepingen, a.Kelder, a.Dak) : null;
            var bij = sj.SchijfSjabloonBijgebouwId is int bid ? await _schijven.Voorbeeld(bid, a.Verdiepingen, a.Kelder, a.Dak) : null;
            if (sj.SchijfSjabloonId != null && hoofd == null) res.Opmerkingen.Add("Het schijvensjabloon van dit projectsjabloon bestaat niet meer of is leeg: er komen geen schijven voor de gewone groepen.");
            if (sj.SchijfSjabloonBijgebouwId != null && bij == null) res.Opmerkingen.Add("Het schijvensjabloon voor parkings en bergingen bestaat niet meer of is leeg: die groepen krijgen het gewone schijvensjabloon.");
            if (hoofd != null) res.Schijven = hoofd.Schijven;
            foreach (var w in (hoofd?.Waarschuwingen ?? new List<string>()).Concat(bij?.Waarschuwingen ?? new List<string>())) res.Opmerkingen.Add(w);

            var groepen = await _db.InvoicingPaymentGroup.Include(g => g.InvoicingPaymentStages).Where(g => g.ProjectId == projectId).OrderBy(g => g.Name).ToListAsync();
            var stageIds = groepen.SelectMany(g => g.InvoicingPaymentStages.Select(s => s.Id)).ToList();
            var bereikt = (await _db.UnitPaymentStageReached.AsNoTracking().Where(r => stageIds.Contains(r.PaymentStageId)).Select(r => r.PaymentStageId).ToListAsync()).ToHashSet();
            var gefactureerd = (await _db.InvoicesDetails.AsNoTracking().Where(x => x.PaymentStageId != null && stageIds.Contains(x.PaymentStageId.Value)).Select(x => x.PaymentStageId!.Value).ToListAsync()).ToHashSet();
            bool Leeg(InvoicingPaymentGroup g) => g.InvoicingPaymentStages.Count <= 1 && !g.InvoicingPaymentStages.Any(s => bereikt.Contains(s.Id) || gefactureerd.Contains(s.Id));
            var bijgebouwGroepen = await BijgebouwGroepen(projectId);

            if (groepen.Count == 0) res.Opmerkingen.Add("Er zijn nog geen betalingsgroepen: de schijven kan je later toepassen.");
            else
            {
                // Per groep wat ongemoeid blijft en waarom, en waarom het aantal schijven verschilt van het sjabloon
                foreach (var g in groepen.Where(x => !Leeg(x)))
                {
                    var n = g.InvoicingPaymentStages.Count;
                    var br = g.InvoicingPaymentStages.Count(s => bereikt.Contains(s.Id)); var gf = g.InvoicingPaymentStages.Count(s => gefactureerd.Contains(s.Id));
                    var voorstelGroep = bijgebouwGroepen.Contains(g.Id) && bij != null ? bij : hoofd;
                    var tekst = $"Groep “{g.Name}” blijft ongemoeid: ze heeft al {n} {(n == 1 ? "schijf" : "schijven")}" + (br > 0 ? $", waarvan {br} bereikt" : "") + (gf > 0 ? $" en {gf} gefactureerd" : "");
                    if (voorstelGroep != null && n != voorstelGroep.Schijven.Count) tekst += $"; het sjabloon zou er {voorstelGroep.Schijven.Count} zetten voor deze keuzes (kelder, dak, bouwlagen)";
                    res.Opmerkingen.Add(tekst + ". Wil je de schijven van het sjabloon, verwijder dan eerst de schijven van deze groep.");
                }

                // Per lege groep het voorstel dat erbij hoort
                var toe = new List<(InvoicingPaymentGroup Groep, SchijfVoorbeeld Voorstel, bool Bijgebouw)>();
                foreach (var g in groepen.Where(Leeg))
                {
                    var isBij = bijgebouwGroepen.Contains(g.Id) && bij != null;
                    var v = isBij ? bij : hoofd;
                    if (v == null) { res.Opmerkingen.Add($"Voor “{g.Name}” is er geen schijvensjabloon gekozen: er komen geen schijven."); continue; }
                    if (Math.Abs(v.Totaal - 100m) > 0.005m) { res.Opmerkingen.Add($"De schijven voor “{g.Name}” komen samen op {v.Totaal:0.##} % uit in plaats van 100 %: ze zijn niet toegepast. Pas het schijvensjabloon aan."); continue; }
                    toe.Add((g, v, isBij));
                }
                if (toe.Count == 0) { if (groepen.Any(Leeg)) { /* opmerkingen staan er al */ } else res.Opmerkingen.Add("Geen betalingsgroep zonder schijven: er zijn geen schijven toegepast."); }
                else
                {
                    foreach (var deel in toe.GroupBy(x => x.Bijgebouw))
                    {
                        var namen = Lijstje(deel.Select(x => x.Groep.Name ?? ""));
                        var aantal = deel.First().Voorstel.Schijven.Count;
                        res.Stappen.Add(uitvoeren
                            ? $"Schijven: {aantal} schijven gezet in {namen}{(deel.Key ? " (parkings en bergingen)" : "")}."
                            : $"Schijven: {aantal} schijven in {namen}{(deel.Key ? " (parkings en bergingen)" : "")}.");
                    }
                    if (uitvoeren)
                    {
                        foreach (var (g, v, _) in toe)
                        {
                            _db.InvoicingPaymentStages.RemoveRange(g.InvoicingPaymentStages.ToList());
                            foreach (var s in v.Schijven)
                                g.InvoicingPaymentStages.Add(new InvoicingPaymentStages { Name = s.Naam, Percentage = s.Percentage, Invoicable = false, PlanningCode = s.PlanningCode, PlanningVolgnr = s.PlanningVolgnr, BouwstaatId = s.BouwstaatId, BouwstaatRegel = s.BouwstaatRegel });
                        }
                        await _db.SaveChangesAsync();
                    }
                }
            }
        }

        // Codes uit de sjablonen: schijven en mijlpalen hangen nu aan de taken en fases van de planning
        if (uitvoeren)
        {
            var schijfKoppelingen = await PlanningSchijfAutoKoppeling.KoppelOpCode(_db, projectId);
            if (schijfKoppelingen > 0) res.Stappen.Add($"{schijfKoppelingen} {(schijfKoppelingen == 1 ? "schijf hangt" : "schijven hangen")} nu aan een taak of fase in de planning.");
            await PlanningTrajectKoppeling.KoppelOpCode(_db, projectId);
            // Het traject herrekent meteen: streefdata uit de planning, en bereikte mijlpalen en datums uit de klantaccounts (compromis, akte, oplevering).
            // Zonder dit blijft het traject tot de volgende herberekening op de rekendata uit de ankers staan.
            if (_herreken != null && await _db.Projecttraject.AnyAsync(t => t.ProjectId == projectId))
            {
                try { await _herreken.RecalculateProject(projectId, null); }
                catch { res.Opmerkingen.Add("Het traject kon niet meteen herrekend worden; dat gebeurt later vanzelf."); }
            }
        }

        if (res.Stappen.Count == 0 && res.Opmerkingen.Count == 0) res.Opmerkingen.Add("Er valt niets toe te passen.");
        res.Ok = true;
        return res;
    }
}

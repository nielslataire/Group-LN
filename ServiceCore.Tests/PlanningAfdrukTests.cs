using System.Xml.Linq;
using FacadeCore;
using ServiceCore.Planning;
using Xunit;

/// <summary>Afdruk van de planning: welke rijen en kolommen op welk blad komen en hoe de tijdschaal gekozen wordt.</summary>
public class PlanningAfdrukTests
{
    private static readonly DateOnly Vandaag = new(2026, 12, 1);

    private static PlanningStaat Staat(int fases = 2, int takenPerFase = 3, int dagenPerTaak = 10)
    {
        var s = new PlanningStaat { HeeftPlanning = true };
        var d = new DateOnly(2026, 11, 16);
        var id = 0; int? vorige = null;
        for (var f = 1; f <= fases; f++)
        {
            var fase = new PlanningRij { Id = ++id, Soort = "fase", Wbs = f.ToString(), Naam = "Fase " + f, Start = d.ToString("yyyy-MM-dd") };
            s.Rijen.Add(fase);
            for (var t = 1; t <= takenPerFase; t++)
            {
                var e = d.AddDays(dagenPerTaak - 1);
                var r = new PlanningRij { Id = ++id, Soort = "taak", Wbs = $"{f}.{t}", Niveau = 1, Naam = $"Taak {f}.{t}", Duur = dagenPerTaak, Start = d.ToString("yyyy-MM-dd"), Einde = e.ToString("yyyy-MM-dd") };
                if (vorige is int v) r.VoorgangerLinks.Add(new PlanningLinkInfo { TaakId = v });
                s.Rijen.Add(r); vorige = r.Id; d = e.AddDays(1);
            }
            fase.Einde = d.AddDays(-1).ToString("yyyy-MM-dd");
        }
        return s;
    }

    [Fact]
    public void Een_kleine_planning_past_op_een_blad_A3_liggend_met_alle_rijen_en_geldige_svg()
    {
        var m = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties(), Vandaag);

        var blad = Assert.Single(m.Paginas);
        Assert.Equal((420f, 297f), (m.PaginaBreedte, m.PaginaHoogte));
        Assert.Equal(8, blad.Rijen.Count);
        Assert.True(blad.MetGegevens);
        Assert.Equal(new[] { "wbs", "duur", "start", "einde", "pct" }, m.Kolommen.Select(k => k.Sleutel));   // zonder basisplanning geen kolom afwijking
        Assert.All(blad.Rijen, r => Assert.Equal(m.Kolommen.Count, r.Cellen.Count));
        Assert.Empty(m.Meldingen);
        XDocument.Parse(blad.Svg);                                   // gooit als de SVG niet geldig is
        // de breedtes samen blijven binnen de zijmarges van het blad
        Assert.True(m.NaamBreedte + m.Kolommen.Sum(k => k.Breedte) + m.GanttBreedte <= 420f - 36f);
        // passend: de tijdschaal loopt nooit buiten de grafiek
        Assert.All(blad.Onder, v => Assert.True(v.X + v.Breedte <= m.GanttBreedte + 0.01f));
    }

    [Fact]
    public void Veel_rijen_worden_verdeeld_en_geen_fase_staat_alleen_onderaan()
    {
        var s = Staat(fases: 30, takenPerFase: 6, dagenPerTaak: 2);
        var m = PlanningAfdruk.Maak(s, new PlanningAfdrukOpties(), Vandaag);

        Assert.True(m.Paginas.Count > 1);
        Assert.Equal(s.Rijen.Count, m.Paginas.Sum(p => p.Rijen.Count));
        Assert.All(m.Paginas.SkipLast(1), p => Assert.False(p.Rijen[^1].IsFase));
        Assert.Single(m.Paginas.Where(p => p.MetGegevens));
        Assert.Contains(m.Meldingen, x => x.Contains("meerdere bladen"));
    }

    [Fact]
    public void Over_meerdere_bladen_naast_elkaar_staan_op_elk_blad_enkel_de_regels_van_die_periode()
    {
        var s = Staat();
        var m = PlanningAfdruk.Maak(s, new PlanningAfdrukOpties { Schaal = "dag" }, Vandaag);

        Assert.All(m.Paginas, p => Assert.True(p.Rijen.Count < s.Rijen.Count));
        // Elke regel komt nog ergens voor.
        Assert.Equal(s.Rijen.Select(r => r.Naam).OrderBy(n => n), m.Paginas.SelectMany(p => p.Rijen.Select(r => r.Naam)).Distinct().OrderBy(n => n));
    }

    [Fact]
    public void Een_vaste_dagschaal_gebruikt_bladen_naast_elkaar_die_op_een_maandag_beginnen()
    {
        var m = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties { Schaal = "dag" }, Vandaag);

        Assert.True(m.Paginas.Count > 1);
        Assert.All(m.Paginas, p => Assert.Equal(DayOfWeek.Monday, p.Van.DayOfWeek));
        for (var i = 1; i < m.Paginas.Count; i++) Assert.Equal(m.Paginas[i - 1].Tot.AddDays(1), m.Paginas[i].Van);
        Assert.True(m.Paginas[^1].Tot >= new DateOnly(2027, 1, 14));   // het einde van de laatste taak staat erop
    }

    [Fact]
    public void Een_periode_en_enkel_fases_beperken_de_rijen()
    {
        var eigen = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties { Periode = "eigen", Van = "2026-11-16", Tot = "2026-11-27" }, Vandaag);
        Assert.Equal(new[] { "Fase 1", "Taak 1.1", "Taak 1.2" }, eigen.Paginas.Single().Rijen.Select(r => r.Naam));

        var fases = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties { Detail = "fases" }, Vandaag);
        Assert.Equal(new[] { "Fase 1", "Fase 2" }, fases.Paginas.Single().Rijen.Select(r => r.Naam));

        var leeg = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties { Periode = "eigen", Van = "2030-01-01", Tot = "2030-02-01" }, Vandaag);
        Assert.Empty(leeg.Paginas);
        Assert.Contains(leeg.Meldingen, x => x.Contains("geen taken"));
    }

    [Fact]
    public void Marges_bepalen_de_breedte_en_het_aantal_regels_en_blijven_binnen_hun_grenzen()
    {
        var smal = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties { MargeLinks = 5, MargeRechts = 5 }, Vandaag);
        var ruim = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties { MargeLinks = 30, MargeRechts = 30 }, Vandaag);
        Assert.Equal(410f, smal.InhoudBreedte);
        Assert.Equal(360f, ruim.InhoudBreedte);
        Assert.True(smal.GanttBreedte > ruim.GanttBreedte);

        // meer wit boven en onder = minder plaats voor regels
        var veel = Staat(fases: 6, takenPerFase: 6, dagenPerTaak: 2);
        var weinigWit = PlanningAfdruk.Maak(veel, new PlanningAfdrukOpties { MargeBoven = 3, MargeOnder = 3 }, Vandaag);
        var veelWit = PlanningAfdruk.Maak(veel, new PlanningAfdrukOpties { MargeBoven = 30, MargeOnder = 30 }, Vandaag);
        Assert.True(weinigWit.RijHoogte > veelWit.RijHoogte || veelWit.Paginas.Count > weinigWit.Paginas.Count);

        // onzinnige waarden worden binnen 3 en 40 mm getrokken
        Assert.Equal(3f, PlanningAfdrukOpties.Marge(-10));
        Assert.Equal(40f, PlanningAfdrukOpties.Marge(500));
        Assert.Equal(3f, PlanningAfdrukOpties.Marge(float.NaN));
    }

    [Fact]
    public void De_uitvoerder_staat_naast_de_balk_en_vandaag_heeft_een_plaats()
    {
        var s = Staat();
        s.Rijen[1].UitvoerderNaam = "Metser BV";
        var blad = PlanningAfdruk.Maak(s, new PlanningAfdrukOpties(), Vandaag).Paginas.Single();
        Assert.Equal("Metser BV", Assert.Single(blad.Labels).Tekst);
        Assert.NotNull(blad.VandaagX);
        Assert.Empty(PlanningAfdruk.Maak(s, new PlanningAfdrukOpties { Labels = false }, Vandaag).Paginas.Single().Labels);
    }

    [Fact]
    public void Met_een_basisplanning_komt_de_afwijking_mee()
    {
        var s = Staat();
        s.Rijen[1].BasisStart = s.Rijen[1].Start; s.Rijen[1].BasisEinde = s.Rijen[1].Einde; s.Rijen[1].Afwijking = 0;
        var m = PlanningAfdruk.Maak(s, new PlanningAfdrukOpties(), Vandaag);
        Assert.True(m.HeeftBasis);
        Assert.Contains(m.Kolommen, k => k.Sleutel == "afw");
    }

    [Theory]
    [InlineData("dag")]
    [InlineData("week")]
    public void Bij_een_vaste_schaal_zijn_er_geen_bladen_zonder_balken_ook_niet_voor_een_verre_deadline(string schaal)
    {
        var s = Staat(fases: 12, takenPerFase: 6, dagenPerTaak: 5);   // lang en veel regels: meerdere bladen in beide richtingen
        s.Kop.Deadline = "2029-06-01";
        var m = PlanningAfdruk.Maak(s, new PlanningAfdrukOpties { Schaal = schaal }, Vandaag);

        Assert.NotEmpty(m.Paginas);
        var einde = s.Rijen.Max(r => DateOnly.Parse(r.Einde!));
        Assert.All(m.Paginas, p => Assert.True(p.Van <= einde));
        Assert.All(m.Paginas, p => Assert.Contains(p.Rijen, r => s.Rijen.Any(x => x.Naam == r.Naam && DateOnly.Parse(x.Start!) <= p.Tot && DateOnly.Parse(x.Einde!) >= p.Van)));
        Assert.Single(m.Paginas.Where(p => p.MetGegevens));
        // elke taak staat op minstens een blad met haar balk
        Assert.All(s.Rijen, x => Assert.Contains(m.Paginas, p => p.Rijen.Any(r => r.Naam == x.Naam) && DateOnly.Parse(x.Start!) <= p.Tot && DateOnly.Parse(x.Einde!) >= p.Van));
    }

    [Fact]
    public void Op_A4_staand_vallen_kolommen_weg_met_een_melding_zodat_de_grafiek_leesbaar_blijft()
    {
        var m = PlanningAfdruk.Maak(Staat(), new PlanningAfdrukOpties { Papier = "A4", Liggend = false, Kolommen = "wbs,duur,start,einde,voorg,pct,uitvoerder,afw" }, Vandaag);

        Assert.Equal((210f, 297f), (m.PaginaBreedte, m.PaginaHoogte));
        Assert.True(m.GanttBreedte >= 80f);
        Assert.DoesNotContain(m.Kolommen, k => k.Sleutel == "uitvoerder");
        Assert.Contains(m.Meldingen, x => x.StartsWith("Niet alle kolommen"));
    }
}

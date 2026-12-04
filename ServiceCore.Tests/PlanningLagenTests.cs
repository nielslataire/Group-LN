using ServiceCore.Planning;
using Xunit;

public class PlanningLagenTests
{
    [Fact]
    public void Liggen_er_eenheden_hoger_dan_de_gekozen_bouwlagen_dan_toont_de_bovenste_laag_waaruit_ze_bestaat()
    {
        var eenheden = new (int, double)[] { (0, 318), (1, 400), (2, 300), (2, 125), (3, 338) };

        var delen = ProjectSjabloonService.SamengevoegdeLagen(eenheden, 3);

        Assert.Equal(new[] { 2, 3 }, delen.Select(d => d.Verdieping));
        Assert.Equal(new[] { 489d, 389d }, delen.Select(d => d.M2));
        Assert.Empty(ProjectSjabloonService.SamengevoegdeLagen(eenheden, 4));
    }
}

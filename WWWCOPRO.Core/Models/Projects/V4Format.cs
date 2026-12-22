using System.Globalization;

namespace WWWCOPRO;

public static class V4Format
{
    private static readonly CultureInfo Nl = CultureInfo.GetCultureInfo("nl-BE");

    public static string Inv(double value, string fmt = "0.##") => value.ToString(fmt, CultureInfo.InvariantCulture);

    public static string Eur(decimal value) => "€ " + Math.Round(value, 0).ToString("#,##0", Nl);

    public static string Num(decimal value) => Math.Round(value, 0).ToString("#,##0", Nl);

    public static string Range(IEnumerable<decimal> values, string suffix = "")
    {
        var list = values.ToList();
        if (list.Count == 0) return "—";
        var lo = list.Min();
        var hi = list.Max();
        return lo == hi ? Num(lo) + suffix : Num(lo) + "–" + Num(hi) + suffix;
    }

    /// <summary>Annuïteit: lening · r / (1 − (1+r)^−n)</summary>
    public static decimal MonthlyPayment(decimal price, decimal downPayment, double ratePct, int years)
    {
        var loan = Math.Max(0m, price - downPayment);
        if (loan == 0m) return 0m;
        var r = ratePct / 100.0 / 12.0;
        var n = years * 12;
        if (r == 0) return loan / n;
        return (decimal)((double)loan * r / (1 - Math.Pow(1 + r, -n)));
    }
}

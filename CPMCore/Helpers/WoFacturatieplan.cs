using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DALCore.Models;
using Microsoft.EntityFrameworkCore;

namespace CPMCore.Helpers;

/// <summary>Welk deel van een wijzigingsopdracht nu te factureren is volgens haar facturatieplan. Gedeeld door de
/// Facturatie-pagina van een project en het boekhouddashboard, zodat beide dezelfde lijst tonen.</summary>
public static class WoFacturatieplan
{
    /// <summary>Een vrijgekomen stuk van een WO-lijn. Termijn is null voor een WO zonder plan (alles na ondertekening).</summary>
    public sealed record Deel(ChangeOrderPaymentTerm? Termijn, decimal Percentage, decimal Bedrag);

    /// <summary>De termijnen die echt iets vragen, in volgorde.</summary>
    public static List<ChangeOrderPaymentTerm> Termijnen(ChangeOrder order) => order.ChangeOrderPaymentTerm
        .Where(t => (t.Percentage ?? 0m) > 0m || (t.FixedAmount ?? 0m) > 0m)
        .OrderBy(t => t.SortOrder).ThenBy(t => t.Id).ToList();

    /// <summary>Per termijn of hij vrijgekomen is: bij ondertekening, bij een bereikte schijf van een eenheid van de klant
    /// (schijf-breed factureerbaar of per eenheid aangeduid; zonder schijf = de laatste van de betalingsgroep) of manueel.
    /// Vraagt orders met hun ChangeOrderPaymentTerm.</summary>
    public static async Task<Dictionary<int, bool>> TermijnTriggersAsync(cpmRunningContext db, IReadOnlyCollection<ChangeOrder> orders, CancellationToken ct)
    {
        var result = new Dictionary<int, bool>();
        if (orders.Count == 0) return result;

        var projectIds = orders.Select(o => o.ProjectId).Distinct().ToList();
        var clientIds = orders.Select(o => o.ClientAccountId).Distinct().ToList();
        var units = await db.Units.AsNoTracking()
            .Where(u => projectIds.Contains(u.ProjectId) && u.ClientAccountId.HasValue && clientIds.Contains(u.ClientAccountId.Value))
            .Select(u => new
            {
                u.Id,
                u.ProjectId,
                ClientAccountId = u.ClientAccountId!.Value,
                GroupIds = u.UnitConstructionValue.Where(v => v.PaymentGroupId.HasValue).Select(v => v.PaymentGroupId!.Value).ToList(),
            })
            .ToListAsync(ct);
        var groupIds = units.SelectMany(u => u.GroupIds).Distinct().ToList();
        var stages = await db.InvoicingPaymentStages.AsNoTracking()
            .Where(s => groupIds.Contains(s.GroupId))
            .Select(s => new { s.Id, s.GroupId, s.Invoicable })
            .ToListAsync(ct);
        var unitIds = units.Select(u => u.Id).ToList();
        var reached = (await db.UnitPaymentStageReached.AsNoTracking()
                .Where(r => unitIds.Contains(r.UnitId))
                .Select(r => new { r.UnitId, r.PaymentStageId })
                .ToListAsync(ct))
            .Select(r => (r.UnitId, r.PaymentStageId)).ToHashSet();

        bool StageReachedFor(ChangeOrder order, int? stageId)
        {
            foreach (var u in units.Where(x => x.ProjectId == order.ProjectId && x.ClientAccountId == order.ClientAccountId))
            {
                if (stageId.HasValue)
                {
                    var st = stages.FirstOrDefault(s => s.Id == stageId.Value);
                    if (st is null || !u.GroupIds.Contains(st.GroupId)) continue;
                    if (st.Invoicable || reached.Contains((u.Id, st.Id))) return true;
                }
                else
                {
                    foreach (var groupId in u.GroupIds)
                    {
                        var last = stages.Where(s => s.GroupId == groupId).OrderBy(s => s.Id).LastOrDefault();
                        if (last != null && (last.Invoicable || reached.Contains((u.Id, last.Id)))) return true;
                    }
                }
            }
            return false;
        }

        foreach (var order in orders)
            foreach (var t in order.ChangeOrderPaymentTerm)
                result[t.Id] = order.DateAgreement.HasValue && t.TriggerType switch
                {
                    1 => true,
                    2 => StageReachedFor(order, t.TriggerStageId),
                    3 => t.ReleasedAt.HasValue,
                    _ => false,
                };
        return result;
    }

    /// <summary>De nu te factureren delen van één WO-lijn: nooit meer dan wat er nog openstaat.</summary>
    public static IEnumerable<Deel> OpenDelen(
        int detailId, decimal lijnTotaal, decimal alGefactureerd, decimal woTotaal,
        IReadOnlyList<ChangeOrderPaymentTerm> termijnen, IReadOnlySet<(int TermId, int DetailId)> gefactureerdeTermijnen,
        IReadOnlyDictionary<int, bool> triggers)
    {
        var rest = Math.Round(lijnTotaal - alGefactureerd, 2, MidpointRounding.AwayFromZero);
        if (rest <= 0m) yield break;

        if (termijnen.Count == 0)
        {
            yield return new Deel(null, 100m, rest);
            yield break;
        }

        foreach (var t in termijnen)
        {
            if (rest <= 0m) yield break;
            if (gefactureerdeTermijnen.Contains((t.Id, detailId))) continue;
            if (!triggers.GetValueOrDefault(t.Id)) continue;

            var pct = t.Percentage ?? (woTotaal != 0m ? Math.Round((t.FixedAmount ?? 0m) / woTotaal * 100m, 4, MidpointRounding.AwayFromZero) : 0m);
            var bedrag = Math.Min(rest, Math.Round(lijnTotaal * pct / 100m, 2, MidpointRounding.AwayFromZero));
            if (bedrag <= 0m) continue;
            rest -= bedrag;
            yield return new Deel(t, pct, bedrag);
        }
    }

    /// <summary>Welke (termijn, WO-lijn)-paren al op een niet-geannuleerde factuur staan.</summary>
    public static async Task<HashSet<(int TermId, int DetailId)>> GefactureerdeTermijnenAsync(cpmRunningContext db, List<int> termIds, CancellationToken ct)
        => (await db.InvoicesDetails.AsNoTracking()
                .Where(d => d.ChangeOrderPaymentTermId.HasValue && d.ChangeOrderDetailId.HasValue
                            && termIds.Contains(d.ChangeOrderPaymentTermId.Value) && d.Invoice.StatusId != 7)
                .Select(d => new { TermId = d.ChangeOrderPaymentTermId!.Value, DetailId = d.ChangeOrderDetailId!.Value })
                .ToListAsync(ct))
            .Select(x => (x.TermId, x.DetailId)).ToHashSet();
}

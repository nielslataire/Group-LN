using DALCore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceCore.IncomingInvoices
{
    /// <summary>Wat een leverancier in het dossier van één facturatiebedrijf gewoonlijk geboekt krijgt (uit de Octopus-synchronisatie).</summary>
    public sealed record BoekingsGeschiedenis(string? Rekening, int RekeningAantal, IReadOnlyList<string> BtwCodes, int AantalRegels)
    {
        public static readonly BoekingsGeschiedenis Leeg = new(null, 0, Array.Empty<string>(), 0);
    }

    public static class BoekingsGeschiedenisLezer
    {
        private const int MaxRegels = 60;

        /// <summary>Meest gebruikte rekening en btw-codes (meest gebruikte eerst) van deze leverancier in het dossier van dit facturatiebedrijf.</summary>
        public static async Task<BoekingsGeschiedenis> LeesAsync(cpmRunningContext db, int issuerCompanyId, int? companyId, CancellationToken ct = default)
        {
            if (!companyId.HasValue) return BoekingsGeschiedenis.Leeg;

            var regels = await db.Set<OctopusBoekingsRegel>().AsNoTracking()
                .Where(r => r.IssuerCompanyId == issuerCompanyId && r.CompanyId == companyId && r.BaseAmount != 0m)
                .OrderByDescending(r => r.DocumentDate)
                .Take(MaxRegels)
                .Select(r => new { r.AccountKey, r.VatCodeKey, r.DocumentDate })
                .ToListAsync(ct);
            if (regels.Count == 0) return BoekingsGeschiedenis.Leeg;

            var rekening = regels.GroupBy(r => r.AccountKey)
                .Select(g => new { Rek = g.Key, N = g.Count(), Laatste = g.Max(x => x.DocumentDate) })
                .OrderByDescending(x => x.N).ThenByDescending(x => x.Laatste).First();
            var codes = regels.Where(r => !string.IsNullOrWhiteSpace(r.VatCodeKey))
                .GroupBy(r => r.VatCodeKey!.Trim())
                .OrderByDescending(g => g.Count()).ThenByDescending(g => g.Max(x => x.DocumentDate))
                .Select(g => g.Key).ToList();
            return new BoekingsGeschiedenis(rekening.Rek.ToString(), rekening.N, codes, regels.Count);
        }
    }
}

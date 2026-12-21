using DALCore.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceCore.IncomingInvoices
{
    /// <summary>Zoekt de bestaande leverancier (CompanyInfo) bij een btw-nummer van een factuur.</summary>
    public static class SupplierCompanyLookup
    {
        /// <summary>Enkel de cijfers van een btw-nummer ("BE 0123.456.789" => "0123456789").</summary>
        public static string Cijfers(string btw)
        {
            if (string.IsNullOrWhiteSpace(btw)) return null;
            var d = new string(btw.Where(char.IsDigit).ToArray());
            if (d.Length > 10) d = d.Substring(d.Length - 10);
            return d.Length >= 9 ? d.PadLeft(10, '0') : null;
        }

        /// <summary>Geeft het Id van de leverancier met dit btw-nummer, of null als er geen (of meerdere) is.</summary>
        public static async Task<int?> FindCompanyIdAsync(cpmRunningContext db, string vatNumber, CancellationToken ct = default)
        {
            var doel = Cijfers(vatNumber);
            if (doel == null) return null;

            var kandidaten = await db.CompanyInfo
                .AsNoTracking()
                .Where(c => c.VatNumber != null && c.VatNumber != "")
                .Select(c => new { Id = c.CompanyId, c.VatNumber })
                .ToListAsync(ct);

            var treffers = kandidaten.Where(c => Cijfers(c.VatNumber) == doel).Select(c => c.Id).ToList();
            return treffers.Count == 1 ? treffers[0] : (int?)null;
        }
    }
}

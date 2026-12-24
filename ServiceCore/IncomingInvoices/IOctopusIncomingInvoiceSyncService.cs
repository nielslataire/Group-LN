using FacadeCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceCore.IncomingInvoices
{
    public interface IOctopusIncomingInvoiceSyncService
    {
        Task<IncomingInvoiceSyncResultVm> SyncAsync(int issuerCompanyId, DateTime? modifiedSinceOverride = null, CancellationToken ct = default);

        /// <summary>
        /// Haalt enkel de boekingsregels (rekening, btw-code) van de aankoopboekingen vanaf een datum op en bewaart ze per dossier,
        /// zodat CPM kan leren. Maakt geen facturen aan, haalt geen bijlagen op en start geen verrijking.
        /// </summary>
        Task<BoekingsGeschiedenisSyncResult> SyncBoekingsGeschiedenisAsync(int issuerCompanyId, DateOnly vanaf, CancellationToken ct = default);
    }

    public sealed class BoekingsGeschiedenisSyncResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public int Boekingen { get; set; }
        public int Regels { get; set; }
        public int Leveranciers { get; set; }
    }
}

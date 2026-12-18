using Voltix.Model;
using Voltix.DTO;

namespace Voltix.Services
{
    public interface IInvoiceService
    {
        public Task<Invoice?> GenerateInvoiceAsync(string meterNumber, int ownerId);
        public Task<List<Invoice>> GenerateDailyDueInvoiceAsync(int ownerId);
        public Task<List<InvoiceSummaryDto>> GenerateDailyDueInvoicesWithDetailsAsync(int ownerId);
        public Task<int> PublishTodayInvoiceAsync(int ownerId);
        Task<List<Invoice>> GetPendingCashInvoicesAsync(int ownerId);

        Task<List<CashHistoryDto>> GetPaidCashInvoicesAsync(int ownerId);

        Task<List<Invoice>> GetOnlinePaymentInvoicesAsync(int ownerId);
        // Byesajjel Payment cash la el BAQI (mish el total), kello b transaction wahde
        Task<CashCollectResultDto> MarkCashInvoiceAsPaidAsync(int invoiceId, string? notes, int ownerId);

        Task<List<PaymentRecordDto>> GetStripePaymentsAsync(int ownerId);

    }
}

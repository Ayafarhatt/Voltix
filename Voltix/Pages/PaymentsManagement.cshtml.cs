using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Pages
{
    public class PaymentsManagementModel : OwnerPageModel
    {
        private readonly IInvoiceService _invoiceService;

        public PaymentsManagementModel(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        public List<Invoice> PendingCashInvoices { get; set; } = new();
        public List<CashHistoryDto> PaidCashInvoices { get; set; } = new();
        public List<Invoice> OnlineInvoices { get; set; } = new();
        public List<PaymentRecordDto> StripePayments { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            PendingCashInvoices = await _invoiceService.GetPendingCashInvoicesAsync(CurrentOwnerId);
            PaidCashInvoices = await _invoiceService.GetPaidCashInvoicesAsync(CurrentOwnerId);
            OnlineInvoices = await _invoiceService.GetOnlinePaymentInvoicesAsync(CurrentOwnerId);
            StripePayments = await _invoiceService.GetStripePaymentsAsync(CurrentOwnerId);
        }

        public async Task<IActionResult> OnPostMarkAsPaidAsync(int invoiceId, string? notes)
        {
            var result = await _invoiceService.MarkCashInvoiceAsPaidAsync(invoiceId, notes, CurrentOwnerId);

            if (result.Success)
            {
                SuccessMessage = $"Invoice #{invoiceId} marked as PAID: ${result.Amount:F2} collected in cash.";
            }
            else
            {
                ErrorMessage = $"Could not update Invoice #{invoiceId}. {result.Error}";
            }

            return RedirectToPage();
        }
    }
}

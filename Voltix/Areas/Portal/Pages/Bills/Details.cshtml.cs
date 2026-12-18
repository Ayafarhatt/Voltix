using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages.Bills
{
    public class DetailsModel : SubscriberPageModel
    {
        public const decimal MinOnlineAmount = StripePaymentService.MinOnlineAmount;

        private readonly ISubscriberPortalService _portalService;
        private readonly IStripePaymentService _stripePayments;

        public DetailsModel(ISubscriberPortalService portalService, IStripePaymentService stripePayments)
        {
            _portalService = portalService;
            _stripePayments = stripePayments;
        }

        public BillDetailsDto Bill { get; set; } = default!;

        // string + InvariantCulture: ma nkhaaf men fasle "," aw "." bel culture taba3 el server
        [BindProperty]
        public string? Amount { get; set; }

        [TempData]
        public string? PayError { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var bill = await _portalService.GetBillDetailsAsync(SubscriberId, id);
            if (bill == null)
                return NotFound();

            Bill = bill;
            return Page();
        }

        public async Task<IActionResult> OnPostPayAsync(int id)
        {
            if (!decimal.TryParse(Amount, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount))
            {
                PayError = "Enter a valid amount.";
                return RedirectToPage(new { id });
            }

            // SubscriberId w OwnerId men el login, w el service byetsha77a2 men el baqi el 7aali
            var successUrl = Url.Page("/Bills/PaymentSuccess", null, new { area = "Portal", id }, Request.Scheme)!;
            var cancelUrl = Url.Page("/Bills/PaymentCancelled", null, new { area = "Portal", id }, Request.Scheme)!;

            var result = await _stripePayments.CreateCheckoutSessionAsync(SubscriberId, OwnerId, id, amount, successUrl, cancelUrl);
            if (!result.Success)
            {
                PayError = result.Error;
                return RedirectToPage(new { id });
            }

            return Redirect(result.Url!);
        }
    }
}

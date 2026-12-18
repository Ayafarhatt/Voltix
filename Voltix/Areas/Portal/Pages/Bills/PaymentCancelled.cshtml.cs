using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages.Bills
{
    public class PaymentCancelledModel : SubscriberPageModel
    {
        private readonly ISubscriberPortalService _portalService;

        public PaymentCancelledModel(ISubscriberPortalService portalService)
        {
            _portalService = portalService;
        }

        public BillDetailsDto Bill { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var bill = await _portalService.GetBillDetailsAsync(SubscriberId, id);
            if (bill == null)
                return NotFound();

            Bill = bill;
            return Page();
        }
    }
}

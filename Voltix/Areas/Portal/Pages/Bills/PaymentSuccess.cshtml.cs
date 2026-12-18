using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages.Bills
{
    // Ma3loumati bas: el daf3a btetsajjal bel webhook, mish hon
    public class PaymentSuccessModel : SubscriberPageModel
    {
        private readonly ISubscriberPortalService _portalService;

        public PaymentSuccessModel(ISubscriberPortalService portalService)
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

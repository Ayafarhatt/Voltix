using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages.Bills
{
    public class IndexModel : SubscriberPageModel
    {
        private readonly ISubscriberPortalService _portalService;

        public IndexModel(ISubscriberPortalService portalService)
        {
            _portalService = portalService;
        }

        [BindProperty(SupportsGet = true)]
        public BillFilter Filter { get; set; } = BillFilter.All;

        public List<BillListItemDto> Bills { get; set; } = new();

        public async Task OnGetAsync()
        {
            Bills = await _portalService.GetBillsAsync(SubscriberId, Filter);
        }
    }
}
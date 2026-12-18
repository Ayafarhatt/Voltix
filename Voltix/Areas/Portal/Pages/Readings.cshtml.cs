using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public class ReadingsModel : SubscriberPageModel
    {
        private const int PageSize = 20;
        private const int ChartPoints = 30;
        private readonly ISubscriberPortalService _portalService;

        public ReadingsModel(ISubscriberPortalService portalService)
        {
            _portalService = portalService;
        }

        [BindProperty(SupportsGet = true)]
        public int PageNumber { get; set; } = 1;

        public PagedResult<ReadingListItemDto> Readings { get; set; } = new();
        public ReadingChartDto Chart { get; set; } = new();

        public async Task OnGetAsync()
        {
            Readings = await _portalService.GetReadingsAsync(SubscriberId, PageNumber, PageSize);
            Chart = await _portalService.GetReadingChartAsync(SubscriberId, ChartPoints);
        }
    }
}
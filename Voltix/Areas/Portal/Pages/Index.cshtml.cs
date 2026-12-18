using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public class IndexModel : SubscriberPageModel
    {
        private const int ChartPoints = 10;
        private readonly ISubscriberPortalService _portalService;
        private readonly IAnnouncementService _announcements;
        private readonly IUsageAlertService _usageAlerts;

        public IndexModel(ISubscriberPortalService portalService, IAnnouncementService announcements, IUsageAlertService usageAlerts)
        {
            _portalService = portalService;
            _announcements = announcements;
            _usageAlerts = usageAlerts;
        }

        public SubscriberDashboardDto Dashboard { get; set; } = new();
        public ReadingChartDto Chart { get; set; } = new();
        public List<Announcement> Announcements { get; set; } = new();
        public List<UsageAlert> UsageAlerts { get; set; } = new();

        // "Got it": bas la tanbihat el moushtarik el logged-in
        public async Task<IActionResult> OnPostDismissAlertAsync(int id)
        {
            await _usageAlerts.DismissAsync(SubscriberId, id);

            return Request.Headers["X-Requested-With"] == "fetch"
                ? new NoContentResult()
                : RedirectToPage();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var dashboard = await _portalService.GetDashboardAsync(SubscriberId);
            if (dashboard == null)
                return RedirectToPage("/Access", new { area = "Portal" });

            Dashboard = dashboard;
            Chart = await _portalService.GetReadingChartAsync(SubscriberId, ChartPoints);
            Announcements = await _announcements.GetActiveAsync(OwnerId);
            UsageAlerts = await _usageAlerts.GetRecentForSubscriberAsync(SubscriberId);
            return Page();
        }
    }
}
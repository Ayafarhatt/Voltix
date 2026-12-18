using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Pages
{
    public class IndexModel : OwnerPageModel
    {
        private readonly IOwnerDashboardService _dashboardService;
        private readonly IUsageAlertService _usageAlerts;

        public IndexModel(IOwnerDashboardService dashboardService, IUsageAlertService usageAlerts)
        {
            _dashboardService = dashboardService;
            _usageAlerts = usageAlerts;
        }

        public OwnerDashboardDto Dashboard { get; set; } = new();

        public async Task OnGetAsync()
        {
            Dashboard = await _dashboardService.GetDashboardAsync(CurrentOwnerId);
        }

        // "Reviewed": bas la tanbihat moushtarikin el owner el logged-in
        public async Task<IActionResult> OnPostReviewAlertAsync(int id)
        {
            await _usageAlerts.MarkReviewedAsync(CurrentOwnerId, id);

            return Request.Headers["X-Requested-With"] == "fetch"
                ? new NoContentResult()
                : RedirectToPage();
        }
    }
}
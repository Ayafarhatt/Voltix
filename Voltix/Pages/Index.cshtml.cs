using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Pages
{
    public class IndexModel : OwnerPageModel
    {
        private readonly IOwnerDashboardService _dashboardService;

        public IndexModel(IOwnerDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public OwnerDashboardDto Dashboard { get; set; } = new();

        public async Task OnGetAsync()
        {
            Dashboard = await _dashboardService.GetDashboardAsync(CurrentOwnerId);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public class SupportModel : SubscriberPageModel
    {
        private readonly IIssueService _issues;

        public SupportModel(IIssueService issues)
        {
            _issues = issues;
        }

        [BindProperty]
        public ReportIssueDto Input { get; set; } = new();

        public List<IssueReport> Reports { get; set; } = new();

        public async Task OnGetAsync()
        {
            Reports = await _issues.GetMineAsync(SubscriberId);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Reports = await _issues.GetMineAsync(SubscriberId);
                return Page();
            }

            try
            {
                await _issues.CreateAsync(SubscriberId, OwnerId, Input);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                Reports = await _issues.GetMineAsync(SubscriberId);
                return Page();
            }

            TempData["PortalMessage"] = "Thanks, your report was sent to your generator owner.";
            return RedirectToPage();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Pages
{
    public class IssuesModel : OwnerPageModel
    {
        private readonly IIssueService _service;

        public IssuesModel(IIssueService service)
        {
            _service = service;
        }

        [BindProperty(SupportsGet = true)]
        public IssueFilter Filter { get; set; } = IssueFilter.Open;

        public List<IssueListItemDto> Issues { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            Issues = await _service.GetForOwnerAsync(CurrentOwnerId, Filter);
        }

        public async Task<IActionResult> OnPostReplyAsync(int id, string? reply)
        {
            if (string.IsNullOrWhiteSpace(reply))
            {
                ErrorMessage = "Write a reply first, or use \"Mark resolved\".";
            }
            else if (await _service.ReplyAsync(CurrentOwnerId, id, reply, resolve: false))
            {
                SuccessMessage = "Reply sent.";
            }
            else
            {
                ErrorMessage = "That report was not found.";
            }

            return RedirectToPage(new { filter = Filter });
        }

        public async Task<IActionResult> OnPostResolveAsync(int id, string? reply)
        {
            if (await _service.ReplyAsync(CurrentOwnerId, id, reply, resolve: true))
                SuccessMessage = "Marked as resolved.";
            else
                ErrorMessage = "That report was not found.";

            return RedirectToPage(new { filter = Filter });
        }
    }
}
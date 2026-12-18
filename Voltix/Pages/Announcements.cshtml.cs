using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Pages
{
    public class AnnouncementsModel : OwnerPageModel
    {
        private readonly IAnnouncementService _service;

        public AnnouncementsModel(IAnnouncementService service)
        {
            _service = service;
        }

        [BindProperty]
        public CreateAnnouncementDto Input { get; set; } = new();

        public List<Announcement> Items { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        public async Task OnGetAsync()
        {
            Items = await _service.GetForOwnerAsync(CurrentOwnerId);
        }

        public async Task<IActionResult> OnPostCreateAsync()
        {
            if (!ModelState.IsValid)
            {
                Items = await _service.GetForOwnerAsync(CurrentOwnerId);
                return Page();
            }

            await _service.CreateAsync(CurrentOwnerId, Input);
            SuccessMessage = "Announcement posted. Your subscribers can see it now.";
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostResolveAsync(int id)
        {
            await _service.ResolveAsync(CurrentOwnerId, id);
            SuccessMessage = "Announcement closed. It is no longer shown to subscribers.";
            return RedirectToPage();
        }
    }
}
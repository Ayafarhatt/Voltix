using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public class ProfileModel : SubscriberPageModel
    {
        private readonly ISubscriberAccountService _accountService;

        public ProfileModel(ISubscriberAccountService accountService)
        {
            _accountService = accountService;
        }

        public Subscriber Info { get; set; } = default!;

        [BindProperty]
        public SubscriberAccountUpdateDto Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (!await LoadAsync())
                return RedirectToPage("/Login", new { area = "Portal" });

            Input.Email = Info.Email ?? string.Empty;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!await LoadAsync())
                return RedirectToPage("/Login", new { area = "Portal" });

            if (!ModelState.IsValid)
                return Page();

            var (success, error) = await _accountService.UpdateAccountAsync(SubscriberId, Input);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, error);
                return Page();
            }

            TempData["PortalMessage"] = "Your account was updated.";
            return RedirectToPage();
        }

        private async Task<bool> LoadAsync()
        {
            var subscriber = await _accountService.GetProfileAsync(SubscriberId);
            if (subscriber == null) return false;
            Info = subscriber;
            return true;
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public class SetupAccountModel : SubscriberPageModel
    {
        private readonly ISubscriberAccountService _accountService;

        public SetupAccountModel(ISubscriberAccountService accountService)
        {
            _accountService = accountService;
        }

        protected override bool RequiresCompletedAccount => false;

        [BindProperty]
        public SubscriberSetupAccountDto Input { get; set; } = new();

        public bool HasAccount { get; set; }

        public async Task OnGetAsync()
        {
            var subscriber = await _accountService.GetProfileAsync(SubscriberId);
            HasAccount = subscriber?.PasswordHash != null;
            Input.Email = subscriber?.Email ?? string.Empty;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var subscriber = await _accountService.GetProfileAsync(SubscriberId);
            HasAccount = subscriber?.PasswordHash != null;

            if (!ModelState.IsValid)
                return Page();

            var (success, error) = await _accountService.SetCredentialsAsync(SubscriberId, Input.Email, Input.Password);
            if (!success)
            {
                ModelState.AddModelError("Input.Email", error);
                return Page();
            }

            TempData["PortalMessage"] = "Your account is ready. Next time, log in with your email and password.";
            return RedirectToPage("/Index", new { area = "Portal" });
        }
    }
}

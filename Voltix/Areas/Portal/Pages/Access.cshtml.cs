using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public class AccessModel : PageModel
    {
        private readonly ISubscriberAccessService _accessService;

        public AccessModel(ISubscriberAccessService accessService)
        {
            _accessService = accessService;
        }

        [BindProperty(SupportsGet = true)]
        public string? Token { get; set; }

        public bool IsValid { get; set; }
        public string SubscriberName { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(Token))
            {
                var existing = await HttpContext.AuthenticateAsync(SubscriberClaims.Scheme);
                return existing.Succeeded
                    ? RedirectToPage("/Index", new { area = "Portal" })
                    : RedirectToPage("/Login", new { area = "Portal" });
            }

            var subscriber = await _accessService.ValidateTokenAsync(Token);
            if (subscriber == null)
            {
                IsValid = false;
                return Page();
            }

            IsValid = true;
            SubscriberName = subscriber.FirstName;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var subscriber = await _accessService.RedeemTokenAsync(Token ?? string.Empty);
            if (subscriber == null)
            {
                IsValid = false;
                return Page();
            }

            await HttpContext.SignInAsync(
                SubscriberClaims.Scheme,
                SubscriberClaims.CreatePrincipal(subscriber),
                new AuthenticationProperties { IsPersistent = true });

            return RedirectToPage("/SetupAccount", new { area = "Portal" });
        }
    }
}

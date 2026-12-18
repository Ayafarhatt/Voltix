using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ISubscriberAccountService _accountService;

        public LoginModel(ISubscriberAccountService accountService)
        {
            _accountService = accountService;
        }

        [BindProperty]
        public SubscriberLoginDto Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var existing = await HttpContext.AuthenticateAsync(SubscriberClaims.Scheme);
            if (existing.Succeeded)
                return RedirectToPage("/Index", new { area = "Portal" });

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var subscriber = await _accountService.AuthenticateAsync(Input.Email, Input.Password);
            if (subscriber == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return Page();
            }

            await HttpContext.SignInAsync(
                SubscriberClaims.Scheme,
                SubscriberClaims.CreatePrincipal(subscriber),
                new AuthenticationProperties { IsPersistent = true });

            if (!string.IsNullOrEmpty(ReturnUrl)
                && Url.IsLocalUrl(ReturnUrl)
                && ReturnUrl.StartsWith("/Portal", StringComparison.OrdinalIgnoreCase))
            {
                return LocalRedirect(ReturnUrl);
            }

            return RedirectToPage("/Index", new { area = "Portal" });
        }
    }
}

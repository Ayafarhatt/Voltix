using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    [EnableRateLimiting("LoginIp")]
    public class LoginModel : PageModel
    {
        private const string Scope = "subscriber";

        private readonly ISubscriberAccountService _accountService;
        private readonly ILoginThrottle _throttle;

        public LoginModel(ISubscriberAccountService accountService, ILoginThrottle throttle)
        {
            _accountService = accountService;
            _throttle = throttle;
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

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (_throttle.IsLockedOut(Scope, Input.Email, ip))
            {
                ModelState.AddModelError(string.Empty, "Too many attempts. Please try again in a few minutes.");
                return Page();
            }

            var subscriber = await _accountService.AuthenticateAsync(Input.Email, Input.Password);
            if (subscriber == null)
            {
                _throttle.RegisterFailure(Scope, Input.Email, ip);
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return Page();
            }

            _throttle.Reset(Scope, Input.Email, ip);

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

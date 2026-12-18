using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;
using Voltix.Services;
using Voltix.ViewModels;

namespace Voltix.Pages
{
    [EnableRateLimiting("LoginIp")]
    public class LoginModel : PageModel
    {
        private const string Scope = "owner";

        private readonly IAuthService _authService;
        private readonly ILoginThrottle _throttle;

        public LoginModel(IAuthService authService, ILoginThrottle throttle)
        {
            _authService = authService;
            _throttle = throttle;
        }

        [BindProperty]
        public LoginDto Input { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (_throttle.IsLockedOut(Scope, Input.Email, ip))
            {
                ErrorMessage = "Too many attempts. Please try again in a few minutes.";
                return Page();
            }

            var owner = await _authService.AuthenticateAsync(Input.Email, Input.Password);

            if (owner == null)
            {
                _throttle.RegisterFailure(Scope, Input.Email, ip);
                ErrorMessage = "Invalid email or password!";
                return Page();
            }

            _throttle.Reset(Scope, Input.Email, ip);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, owner.Id.ToString()),
                new Claim(ClaimTypes.Name, owner.Email),
                new Claim(ClaimTypes.Role, "Owner")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties { IsPersistent = true });

            return RedirectToPage("/Index");
        }
    }
}
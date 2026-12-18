using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Voltix.Areas.Portal.Pages
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            return RedirectToPage("/Index", new { area = "Portal" });
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await HttpContext.SignOutAsync("SubscriberAuth");
            return RedirectToPage("/Login", new { area = "Portal" });
        }
        }
    }
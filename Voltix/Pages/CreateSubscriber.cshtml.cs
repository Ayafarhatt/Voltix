using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Pages
{
    public class CreateSubscriberModel : OwnerPageModel
    {
        private readonly ISubscriberService _subscriberService;

        public CreateSubscriberModel(ISubscriberService subscriberService)
        {
            _subscriberService = subscriberService;
        }

        [BindProperty]
        public CreateSubscriberBinding Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var ownerId))
                return RedirectToPage("/Login");

            try
            {
                await _subscriberService.AddSubscriberAsync(ownerId, Input);
                return RedirectToPage("./CreateSubscriber");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Input.MeterNumber", ex.Message);
                return Page();
            }
        }
    }
}
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Pages
{
    public class EditSubscriberModel : OwnerPageModel
    {
        private readonly ISubscriberService _subscriberService;

        public EditSubscriberModel(ISubscriberService subscriberService)
        {
            _subscriberService = subscriberService;
        }

        [BindProperty]
        public EditSubscriberBinding Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var ownerId))
                return RedirectToPage("/Login");

            var subscriber = await _subscriberService.GetSubscriberByIdAsync(ownerId, id);
            if (subscriber == null)
                return RedirectToPage("./SubscribersList");

            Input = new EditSubscriberBinding
            {
                Id = subscriber.Id,
                FirstName = subscriber.FirstName,
                FatherName = subscriber.FatherName,
                LastName = subscriber.LastName,
                PhoneNumber = subscriber.PhoneNumber,
                MeterNumber = subscriber.MeterNumber,
                Amperage = subscriber.Amperage
            };
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var ownerId))
                return RedirectToPage("/Login");

            try
            {
                await _subscriberService.UpdateSubscriberAsync(ownerId, Input);
                return RedirectToPage("./SubscribersList");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Input.MeterNumber", ex.Message);
                return Page();
            }
        }
    }
}
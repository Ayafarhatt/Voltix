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
        private readonly IDeviceKeyService _deviceKeyService;

        public EditSubscriberModel(ISubscriberService subscriberService, IDeviceKeyService deviceKeyService)
        {
            _subscriberService = subscriberService;
            _deviceKeyService = deviceKeyService;
        }

        [BindProperty]
        public EditSubscriberBinding Input { get; set; } = new();

        public DeviceKeyStatusDto DeviceKey { get; set; } = new();

        // Bas bel jawab taba3 "Generate": byenhasar marra wahde, ma byetkhazzan wala bel TempData
        public string? NewDeviceKey { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var ownerId))
                return RedirectToPage("/Login");

            if (!await LoadAsync(ownerId, id))
                return RedirectToPage("./SubscribersList");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var ownerId))
                return RedirectToPage("/Login");

            if (!ModelState.IsValid)
            {
                DeviceKey = await _deviceKeyService.GetStatusAsync(ownerId, Input.Id);
                return Page();
            }

            try
            {
                await _subscriberService.UpdateSubscriberAsync(ownerId, Input);
                return RedirectToPage("./SubscribersList");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("Input.MeterNumber", ex.Message);
                DeviceKey = await _deviceKeyService.GetStatusAsync(ownerId, Input.Id);
                return Page();
            }
        }

        // Generate / Regenerate: el key el adim byebtel fawran
        public async Task<IActionResult> OnPostGenerateKeyAsync(int id)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var ownerId))
                return RedirectToPage("/Login");

            try
            {
                NewDeviceKey = await _deviceKeyService.GenerateAsync(ownerId, id);
            }
            catch (InvalidOperationException)
            {
                return RedirectToPage("./SubscribersList");
            }

            await LoadAsync(ownerId, id);
            ModelState.Clear();   // el form el asli yeb2a men el DB, mish men el post

            Response.Headers.CacheControl = "no-store";
            return Page();
        }

        private async Task<bool> LoadAsync(int ownerId, int id)
        {
            var subscriber = await _subscriberService.GetSubscriberByIdAsync(ownerId, id);
            if (subscriber == null)
                return false;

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
            DeviceKey = await _deviceKeyService.GetStatusAsync(ownerId, id);
            return true;
        }
    }
}

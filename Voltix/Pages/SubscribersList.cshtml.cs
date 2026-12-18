using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Pages
{
    public class SubscribersListModel : OwnerPageModel
    {
        private readonly ISubscriberService _subscriberService;
        private readonly ISubscriberAccessService _accessService;

        public SubscribersListModel(ISubscriberService subscriberService,
                                    ISubscriberAccessService accessService)
        {
            _subscriberService = subscriberService;
            _accessService = accessService;
        }

        public List<Subscriber> Subscribers { get; set; } = new List<Subscriber>();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [TempData] public string? GeneratedLink { get; set; }
        [TempData] public string? GeneratedFor { get; set; }
        [TempData] public string? GeneratedWhatsApp { get; set; }
        [TempData] public string? LinkMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (!TryGetOwnerId(out var ownerId))
                return RedirectToPage("/Login");

            Subscribers = await _subscriberService.GetAllSubscribersAsync(ownerId, SearchTerm);
            return Page();
        }

        public async Task<IActionResult> OnPostToggleStatusAsync(int id, string? searchTerm)
        {
            if (!TryGetOwnerId(out var ownerId))
                return RedirectToPage("/Login");

            await _subscriberService.ToggleSubscriberStatusAsync(ownerId, id);
            return RedirectToPage(new { SearchTerm = searchTerm });
        }

        public async Task<IActionResult> OnPostGenerateLinkAsync(int id, string? searchTerm)
        {
            if (!TryGetOwnerId(out var ownerId))
                return RedirectToPage("/Login");

            try
            {
                var token = await _accessService.GenerateTokenAsync(ownerId, id);

                GeneratedLink = Url.Page("/Access", null,
                    new { area = "Portal", token }, Request.Scheme);
                var subscriber = await _subscriberService.GetSubscriberByIdAsync(ownerId, id);
                if (subscriber != null)
                {
                    GeneratedFor = $"{subscriber.FirstName} {subscriber.LastName}";
                    GeneratedWhatsApp = ToWhatsAppNumber(subscriber.PhoneNumber);
                }
            }
            catch (InvalidOperationException)
            {
                LinkMessage = "Could not generate a link. Make sure the subscriber is active.";
            }

            return RedirectToPage(new { SearchTerm = searchTerm });
        }

        public async Task<IActionResult> OnPostRevokeLinkAsync(int id, string? searchTerm)
        {
            if (!TryGetOwnerId(out var ownerId))
                return RedirectToPage("/Login");

            await _accessService.RevokeAllAsync(ownerId, id);
            LinkMessage = "Unused portal links for this subscriber were revoked.";
            return RedirectToPage(new { SearchTerm = searchTerm });
        }

        private bool TryGetOwnerId(out int ownerId)
        {
            var ownerIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(ownerIdString, out ownerId);
        }

        // 03123456 -> 9613123456
        private static string ToWhatsAppNumber(string phone)
        {
            var digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.StartsWith("961")) return digits;
            if (digits.StartsWith("0")) digits = digits.Substring(1);
            return "961" + digits;
        }
    }
}
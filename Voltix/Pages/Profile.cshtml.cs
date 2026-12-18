using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Voltix.DTO;
using Voltix.Services;
using Voltix.ViewModels;

namespace Voltix.Pages
{
    [Authorize] 
    public class ProfileModel : OwnerPageModel
    {
        private readonly IOwnerService _ownerService;

        public ProfileModel(IOwnerService ownerService)
        {
            _ownerService = ownerService;
        }

        [BindProperty]
        public UpdateProfileDto Input { get; set; } = new();

        [TempData]
        public string? SuccessMessage { get; set; }

        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var ownerIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerIdString) || !int.TryParse(ownerIdString, out int ownerId))
            {
                return RedirectToPage("/Login");
            }

            var owner = await _ownerService.GetByIdAsync(ownerId);
            if (owner == null)
            {
                return NotFound();
            }

            Input = new UpdateProfileDto
            {
                Name = owner.Name,
                GeneratorName = owner.GeneratorName,
                Email = owner.Email
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var ownerIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(ownerIdString) || !int.TryParse(ownerIdString, out int ownerId))
            {
                return RedirectToPage("/Login");
            }

            var result = await _ownerService.UpdateProfileAsync(ownerId, Input);

            if (!result.Success)
            {
                ErrorMessage = result.ErrorMessage;
                return Page();
            }

            SuccessMessage = "Profile updated successfully!";
            return RedirectToPage();
        }
    }
}
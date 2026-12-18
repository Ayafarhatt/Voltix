using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Services;

namespace Voltix.Pages
{
    public class AddManualReadingModel : OwnerPageModel
    {
        private readonly IMeterReadingService _meterReadingService;
        public AddManualReadingModel(IMeterReadingService meterReadingService)
        {
            _meterReadingService = meterReadingService;
        }
        [BindProperty]
        public ManualMeterReadingDto Input { get; set; } = new();
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            try
            {
                await _meterReadingService.AddMeterReadingAsync(Input, CurrentOwnerId);
                TempData["Success"] = "Reading recorded successfully!";
                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}

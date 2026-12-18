using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Pages
{
    public class TariffsModel : OwnerPageModel
    {
        private readonly ITariffService _tariffService;

        public TariffsModel(ITariffService tariffService)
        {
            _tariffService = tariffService;
        }

        public CreateTariffDto NewTariff { get; set; } = new CreateTariffDto();
        public decimal GlobalRatePerKwh { get; set; }
        public List<Tariff> ExistingTariffs { get; set; } = new List<Tariff>();

        public string? SuccessMessage { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            await LoadTariffsAsync();
        }

        
        public async Task<IActionResult> OnPostSaveAmperageAsync(CreateTariffDto newTariff)
        {
            if (!ModelState.IsValid)
            {
                await LoadTariffsAsync();
                NewTariff = newTariff; 
                return Page();
            }

            try
            {
                await _tariffService.SaveTariffAsync(newTariff, CurrentOwnerId);
                SuccessMessage = $"Tariff pricing for {newTariff.Amperage}A saved successfully!";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error saving tariff: {ex.Message}";
            }

            await LoadTariffsAsync();
            return Page();
        }

        
        public async Task<IActionResult> OnPostUpdateGlobalRateAsync(decimal globalRatePerKwh)
        {
            if (globalRatePerKwh <= 0)
            {
                ErrorMessage = "Please enter a valid rate per kWh greater than 0.";
                await LoadTariffsAsync();
                return Page();
            }

            try
            {
                await _tariffService.UpdateGlobalRateAsync(globalRatePerKwh, CurrentOwnerId);
                SuccessMessage = $"Global Rate updated to ${globalRatePerKwh:F2} / kWh for all active tariffs!";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error updating global rate: {ex.Message}";
            }

            await LoadTariffsAsync();
            return Page();
        }

        private async Task LoadTariffsAsync()
        {
            ExistingTariffs = await _tariffService.GetActiveTariffsAsync(CurrentOwnerId);
            if (ExistingTariffs.Any())
            {
                GlobalRatePerKwh = ExistingTariffs.First().RatePerKwh;
            }
        }
    }
}
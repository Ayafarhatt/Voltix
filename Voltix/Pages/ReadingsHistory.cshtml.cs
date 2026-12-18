using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Pages
{
    public class ReadingsHistoryModel : OwnerPageModel
    {
        private readonly IMeterReadingService _meterReadingService;
        public ReadingsHistoryModel(IMeterReadingService meterReadingService)
        {
            _meterReadingService = meterReadingService;
        }
        public List<MeterReading> Readings { get; set; } = new();
        [BindProperty(SupportsGet = true)]
        public string? MeterNumberFilter {  get; set; }
        public async Task OnGet()
        {
            Readings= await _meterReadingService.GetReadingHistoryAsync(MeterNumberFilter, CurrentOwnerId);
        }
    }
}

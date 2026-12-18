using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface IMeterReadingService
    {
        public Task<bool> AddMeterReadingAsync(ManualMeterReadingDto dto, int ownerId);
        public Task<List<MeterReading>>GetReadingHistoryAsync(string? meterNumber, int ownerId);
    }
}

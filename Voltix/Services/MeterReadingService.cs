using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class MeterReadingService : IMeterReadingService
    {
        private readonly AppDbContext _context;
        private readonly IRealtimeNotifier _notifier;
        public MeterReadingService(AppDbContext context, IRealtimeNotifier notifier)
        {
            _context = context;
            _notifier = notifier;
        }
        public async Task<bool> AddMeterReadingAsync(ManualMeterReadingDto dto, int ownerId)
        {
            var subscriber =await _context.Subscribers.FirstOrDefaultAsync(s => s.OwnerId == ownerId && s.MeterNumber ==dto.MeterNumber && s.isActive);
            if (subscriber == null)
            {
                throw new InvalidOperationException("Active subscriber with this meter number was not found.");
            }
            var previousReading = await _context.MeterReadings
                .Where(r => r.SubscriberId == subscriber.Id)
                .OrderByDescending(r => r.ReadingDate)
                .Select(r => (double?)r.CurrentReading)
                .FirstOrDefaultAsync() ?? 0;
            if (dto.CurrentReading < previousReading)
            {
                throw new InvalidOperationException($"Current reading ({dto.CurrentReading} kWh) cannot be less than previous reading ({previousReading} kWh).");
            }
            var newReading = new MeterReading
            {
                SubscriberId = subscriber.Id,
                PreviousReading = previousReading,
                CurrentReading = dto.CurrentReading,
                ReadingDate = DateTime.UtcNow,
                IsAutomated = false 
            };

            _context.MeterReadings.Add(newReading);
            await _context.SaveChangesAsync();
            await _notifier.ReadingAddedAsync(ownerId, subscriber.Id);

            return true;
        }

        public async Task<List<MeterReading>> GetReadingHistoryAsync(string? meterNumber, int ownerId)
        {
            var query=_context.MeterReadings.Include(r => r.Subscriber)
                .Where(r => r.Subscriber.OwnerId == ownerId)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(meterNumber))
            {
                var cleanMeterNumber = meterNumber.Trim();
                query = query.Where(r => r.Subscriber.MeterNumber == cleanMeterNumber);
            }
            return await query.OrderByDescending(r => r.ReadingDate).ToListAsync();
        }
    }
}

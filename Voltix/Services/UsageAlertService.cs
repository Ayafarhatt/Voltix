using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Model;

namespace Voltix.Services
{
    public class UsageAlertService : IUsageAlertService
    {
        private const int BaselineReadings = 10;      // kam reading abl hay nehsob menhon el mou3addal
        private const int MinHistory = 5;             // a2all 3adad la nehsob
        private const double Multiplier = 3.0;        // kam marra aktar men el mutawaqqa3
        private const double MinKwh = 0.5;            // ma nsayyeh 3ala istihlak sghir
        private const int CooldownHours = 6;          // ma nkarrer el tanbih la nafs el moushtarik
        private const double MinGapHours = 1.0 / 60;  // a2all far2 wa2t (daqiqa) la nsallem men el qisme 3ala sifr
        private const int RecentHours = 24;
        private const int RecentCount = 3;

        private readonly AppDbContext _context;
        private readonly IRealtimeNotifier _notifier;
        private readonly ILogger<UsageAlertService> _logger;

        public UsageAlertService(AppDbContext context, IRealtimeNotifier notifier, ILogger<UsageAlertService> logger)
        {
            _context = context;
            _notifier = notifier;
            _logger = logger;
        }

        public async Task CheckAsync(MeterReading reading)
        {
            // El readings el manual ma byetla3 3alayhon tanbih abadan
            if (!reading.IsAutomated) return;

            try
            {
                // Akhir 10 readings abl hay, el ajdad awwalan (Consumption mehsube, fa nehsebha yadawi)
                var history = await _context.MeterReadings
                    .AsNoTracking()
                    .Where(r => r.SubscriberId == reading.SubscriberId && r.Id < reading.Id)
                    .OrderByDescending(r => r.ReadingDate)
                    .ThenByDescending(r => r.Id)
                    .Take(BaselineReadings)
                    .Select(r => new
                    {
                        r.ReadingDate,
                        Used = r.CurrentReading - r.PreviousReading
                    })
                    .ToListAsync();

                if (history.Count < MinHistory) return;

                var newest = history[0];
                var oldest = history[^1];

                // El a2dam byghayyeb 3an el hesab: istihlako sabeq la bidayet el modde
                var baselineKwh = history.Take(history.Count - 1).Sum(r => r.Used);
                var baselineHours = (newest.ReadingDate - oldest.ReadingDate).TotalHours;
                var gapHours = (reading.ReadingDate - newest.ReadingDate).TotalHours;

                if (baselineHours < MinGapHours || gapHours < MinGapHours) return;

                var ratePerHour = baselineKwh / baselineHours;
                var expected = ratePerHour * gapHours;
                if (expected <= 0) return;   // iza el mou3addal sifr, ma fi chi nqarenha fih

                var used = reading.CurrentReading - reading.PreviousReading;
                var ratio = used / expected;

                if (ratio < Multiplier || used < MinKwh) return;

                var since = DateTime.UtcNow.AddHours(-CooldownHours);
                var recentlyAlerted = await _context.UsageAlerts
                    .AnyAsync(a => a.SubscriberId == reading.SubscriberId && a.CreatedAt >= since);
                if (recentlyAlerted) return;

                var ownerId = await _context.Subscribers
                    .Where(s => s.Id == reading.SubscriberId)
                    .Select(s => (int?)s.OwnerId)
                    .FirstOrDefaultAsync();
                if (ownerId == null) return;

                _context.UsageAlerts.Add(new UsageAlert
                {
                    SubscriberId = reading.SubscriberId,
                    OwnerId = ownerId.Value,
                    CreatedAt = DateTime.UtcNow,
                    UsedKwh = (decimal)Math.Round(used, 2),
                    ExpectedKwh = (decimal)Math.Round(expected, 2),
                    Ratio = (decimal)Math.Round(Math.Min(ratio, 9_999_999.9), 1)
                });
                await _context.SaveChangesAsync();

                await _notifier.UsageAlertAsync(ownerId.Value, reading.SubscriberId);
            }
            catch (Exception ex)
            {
                // El reading nsajjal abl hay, el tanbih "bonus"
                _logger.LogError(ex, "Usage alert check failed for subscriber {SubscriberId}", reading.SubscriberId);
            }
        }

        public async Task<List<UsageAlert>> GetRecentForSubscriberAsync(int subscriberId)
        {
            var since = DateTime.UtcNow.AddHours(-RecentHours);
            return await _context.UsageAlerts
                .AsNoTracking()
                .Where(a => a.SubscriberId == subscriberId && a.CreatedAt >= since && a.DismissedBySubscriberAt == null)
                .OrderByDescending(a => a.CreatedAt)
                .Take(RecentCount)
                .ToListAsync();
        }

        public async Task<bool> DismissAsync(int subscriberId, int alertId)
        {
            var alert = await _context.UsageAlerts
                .FirstOrDefaultAsync(a => a.Id == alertId && a.SubscriberId == subscriberId);

            if (alert == null)
                return false;

            // marra wahde bas: iza dagat marratayn ma fi chi yetghayyar
            if (alert.DismissedBySubscriberAt == null)
            {
                alert.DismissedBySubscriberAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await _notifier.UsageAlertChangedForSubscriberAsync(subscriberId);
            }

            return true;
        }

        public async Task<bool> MarkReviewedAsync(int ownerId, int alertId)
        {
            var alert = await _context.UsageAlerts
                .FirstOrDefaultAsync(a => a.Id == alertId && a.OwnerId == ownerId);

            if (alert == null)
                return false;

            if (alert.ReviewedByOwnerAt == null)
            {
                alert.ReviewedByOwnerAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                await _notifier.UsageAlertChangedForOwnerAsync(ownerId);
            }

            return true;
        }
    }
}

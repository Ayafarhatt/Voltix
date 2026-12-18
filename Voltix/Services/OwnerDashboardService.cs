using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;

namespace Voltix.Services
{
    public class OwnerDashboardService : IOwnerDashboardService
    {
        private const int ChartDays = 14;        // kam youm bel graph
        private const int TopCount = 5;          // kam wahed bel lista
        private const int SilentAfterHours = 24; // meter "sāket" iza ma ba3at men hal modde

        private const int UnusualDays = 7;       // kam youm nraje3 la wara bel tanbihat

        private readonly AppDbContext _context;

        public OwnerDashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<OwnerDashboardDto> GetDashboardAsync(int ownerId)
        {
            var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var monthStartUtc = monthStart.ToUniversalTime();   // el readings mkhazzne UTC

            // ---------- 1) El arqam ----------
            var activeSubscribers = await _context.Subscribers
                .CountAsync(s => s.OwnerId == ownerId && s.isActive);

            var kwhThisMonth = await _context.MeterReadings
                .Where(r => r.Subscriber.OwnerId == ownerId && r.ReadingDate >= monthStartUtc)
                .SumAsync(r => (double?)(r.CurrentReading - r.PreviousReading)) ?? 0;

            // El invoice ma 3endo OwnerId, fa mnerbot bel subscriber
            var ownerInvoices = _context.Invoices
                .AsNoTracking()
                .Where(i => i.Subscriber != null && i.Subscriber.OwnerId == ownerId);

            // El mahsoul hal shahr = el daf3at (Payment) elli etsajjalet hal shahr,
            // + el fawateer el adime elli etdafa3at bala Payment rows (cash adim) bi PaymentDate.
            // Fatoura 3andha Payment rows ma btet7seb marratayn.
            var collectedFromPayments = await _context.Payments
                .Where(p => p.OwnerId == ownerId && p.CreatedAt >= monthStartUtc)
                .SumAsync(p => (decimal?)p.AppliedAmount) ?? 0;

            var collectedLegacy = await ownerInvoices
                .Where(i => i.IsPaid
                         && i.PaymentDate >= monthStart
                         && !_context.Payments.Any(p => p.InvoiceId == i.Id))
                .SumAsync(i => (decimal?)i.TotalAmount) ?? 0;

            var collected = collectedFromPayments + collectedLegacy;

            var unpaid = ownerInvoices.Where(i => i.IsPublished && !i.IsPaid);
            var outstandingAmount = await unpaid.SumAsync(i => (decimal?)(i.TotalAmount - i.AmountPaid)) ?? 0;
            var outstandingCount = await unpaid.CountAsync();

            // ---------- 2) Akbar 5 3alayhon deyn ----------
            var debtorRows = await unpaid
                .GroupBy(i => new
                {
                    i.SubscriberId,
                    i.Subscriber!.FirstName,
                    i.Subscriber.LastName,
                    i.Subscriber.MeterNumber
                })
                .Select(g => new
                {
                    g.Key.SubscriberId,
                    g.Key.FirstName,
                    g.Key.LastName,
                    g.Key.MeterNumber,
                    Amount = g.Sum(x => x.TotalAmount - x.AmountPaid),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Amount)
                .Take(TopCount)
                .ToListAsync();

            var topDebtors = debtorRows.Select(x => new DebtorDto
            {
                SubscriberId = x.SubscriberId ?? 0,
                Name = $"{x.FirstName} {x.LastName}".Trim(),
                MeterNumber = x.MeterNumber,
                Amount = x.Amount,
                InvoiceCount = x.Count
            }).ToList();

            // ---------- 3) Meters elli sakta ----------
            var cutoff = DateTime.UtcNow.AddHours(-SilentAfterHours);

            var silentRows = await _context.Subscribers
                .AsNoTracking()
                .Where(s => s.OwnerId == ownerId && s.isActive)
                .Select(s => new
                {
                    s.Id,
                    s.FirstName,
                    s.LastName,
                    s.MeterNumber,
                    LastReading = _context.MeterReadings
                        .Where(r => r.SubscriberId == s.Id)
                        .Max(r => (DateTime?)r.ReadingDate)
                })
                .Where(x => x.LastReading == null || x.LastReading < cutoff)
                .OrderBy(x => x.LastReading)    // elli ma 3endo wala reading awwalan
                .Take(TopCount)
                .ToListAsync();

            var silentMeters = silentRows.Select(x => new SilentMeterDto
            {
                SubscriberId = x.Id,
                Name = $"{x.FirstName} {x.LastName}".Trim(),
                MeterNumber = x.MeterNumber,
                LastReadingAt = x.LastReading
            }).ToList();

            // ---------- 3b) Istihlak ghayr 3adi (akhir 7 ayyam; elli ma etraje3 awwalan) ----------
            var alertsSince = DateTime.UtcNow.AddDays(-UnusualDays);

            var unusualUsage = await _context.UsageAlerts
                .AsNoTracking()
                .Where(a => a.OwnerId == ownerId && a.CreatedAt >= alertsSince)
                .OrderBy(a => a.ReviewedByOwnerAt != null)    // elli ma etraje3 foq
                .ThenByDescending(a => a.CreatedAt)
                .Take(TopCount)
                .Select(a => new UnusualUsageDto
                {
                    Id = a.Id,
                    SubscriberId = a.SubscriberId,
                    Name = (a.Subscriber.FirstName + " " + a.Subscriber.LastName).Trim(),
                    MeterNumber = a.Subscriber.MeterNumber,
                    Ratio = a.Ratio,
                    UsedKwh = a.UsedKwh,
                    ExpectedKwh = a.ExpectedKwh,
                    CreatedAt = a.CreatedAt,
                    ReviewedByOwnerAt = a.ReviewedByOwnerAt
                })
                .ToListAsync();

            // ---------- 4) Graph: kWh bel youm ----------
            // Mnjammi3 bel SQL (3al ta2rikh el UTC) la ma njib aaalaf el readings lal server.
            var firstDay = DateTime.UtcNow.Date.AddDays(-(ChartDays - 1));

            var daily = await _context.MeterReadings
                .Where(r => r.Subscriber.OwnerId == ownerId && r.ReadingDate >= firstDay)
                .GroupBy(r => r.ReadingDate.Date)
                .Select(g => new { Day = g.Key, Kwh = g.Sum(r => r.CurrentReading - r.PreviousReading) })
                .ToListAsync();

            var chart = new ReadingChartDto();
            for (var i = 0; i < ChartDays; i++)
            {
                var day = firstDay.AddDays(i);
                chart.Labels.Add(day.ToString("dd/MM"));
                chart.Consumption.Add(Math.Round(daily.FirstOrDefault(d => d.Day == day)?.Kwh ?? 0, 2));
            }

            return new OwnerDashboardDto
            {
                ActiveSubscribers = activeSubscribers,
                KwhThisMonth = (decimal)kwhThisMonth,
                CollectedThisMonth = collected,
                OutstandingAmount = outstandingAmount,
                OutstandingCount = outstandingCount,
                UsageChart = chart,
                TopDebtors = topDebtors,
                SilentMeters = silentMeters,
                UnusualUsage = unusualUsage
            };
        }
    }
}
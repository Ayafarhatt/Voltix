using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;

namespace Voltix.Services
{
    public class SubscriberPortalService : ISubscriberPortalService
    {
        private readonly AppDbContext _context;

        public SubscriberPortalService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SubscriberDashboardDto?> GetDashboardAsync(int subscriberId)
        {
            var subscriber = await _context.Subscribers
                .Include(s => s.Owner)
                .FirstOrDefaultAsync(s => s.Id == subscriberId);

            if (subscriber == null)
                return null;

            var invoices = _context.Invoices
                .Where(i => i.SubscriberId == subscriberId && i.IsPublished);

            var lastInvoice = await invoices
                .OrderByDescending(i => i.IssueDate)
                .FirstOrDefaultAsync();

            var unpaid = invoices.Where(i => !i.IsPaid);
            var unpaidCount = await unpaid.CountAsync();
            var unpaidTotal = await unpaid.SumAsync(i => (decimal?)(i.TotalAmount - i.AmountPaid)) ?? 0;

            var lastReading = await _context.MeterReadings
                .Where(r => r.SubscriberId == subscriberId)
                .OrderByDescending(r => r.ReadingDate)
                .FirstOrDefaultAsync();

            return new SubscriberDashboardDto
            {
                FullName = $"{subscriber.FirstName} {subscriber.FatherName} {subscriber.LastName}",
                MeterNumber = subscriber.MeterNumber,
                Amperage = subscriber.Amperage,
                GeneratorName = subscriber.Owner?.GeneratorName ?? string.Empty,
                SubscriptionStartDate = subscriber.SubscriptionStartDate,
                UnpaidCount = unpaidCount,
                UnpaidTotal = unpaidTotal,
                LastInvoice = lastInvoice,
                LastReading = lastReading
            };
        }

        public async Task<List<BillListItemDto>> GetBillsAsync(int subscriberId, BillFilter filter)
        {
            
            var query = _context.Invoices
                .AsNoTracking()
                .Where(i => i.SubscriberId == subscriberId && i.IsPublished);

            query = filter switch
            {
                BillFilter.Unpaid => query.Where(i => !i.IsPaid),
                BillFilter.Paid => query.Where(i => i.IsPaid),
                _ => query
            };

            return await query
                .OrderByDescending(i => i.IssueDate)
                .Select(i => new BillListItemDto
                {
                    Id = i.Id,
                    StartDate = i.StartDate,
                    EndDate = i.EndDate,
                    IssueDate = i.IssueDate,
                    TotalKwhUsed = i.TotalKwhUsed,
                    TotalAmount = i.TotalAmount,
                    IsPaid = i.IsPaid,
                    AmountPaid = i.AmountPaid
                })
                .ToListAsync();
        }

        public async Task<BillDetailsDto?> GetBillDetailsAsync(int subscriberId, int invoiceId)
        {
            
            var bill = await _context.Invoices
                .AsNoTracking()
                .Where(i => i.Id == invoiceId
                         && i.SubscriberId == subscriberId
                         && i.IsPublished)
                .Select(i => new BillDetailsDto
                {
                    Id = i.Id,
                    StartDate = i.StartDate,
                    EndDate = i.EndDate,
                    IssueDate = i.IssueDate,
                    TotalKwhUsed = i.TotalKwhUsed,
                    TotalAmount = i.TotalAmount,
                    IsPaid = i.IsPaid,
                    AmountPaid = i.AmountPaid,
                    MeterNumber = i.MeterNumber,
                    StartKwh = i.StartKwh,
                    EndKwh = i.EndKwh,
                    RatePerKwh = i.Tariff == null ? 0 : i.Tariff.RatePerKwh,
                    FixedFee = i.Tariff == null ? 0 : i.Tariff.FixedFee,
                    TariffAmperage = i.Tariff == null ? 0 : i.Tariff.Amperage,
                    PaymentDate = i.PaymentDate,
                    PaymentMethod = i.PaymentMethod
                })
                .FirstOrDefaultAsync();

            if (bill == null)
                return null;

            // Tarikh el daf3at (online), bas la hal moushtarik w hal fatoura
            bill.Payments = await _context.Payments
                .AsNoTracking()
                .Where(p => p.InvoiceId == invoiceId && p.SubscriberId == subscriberId)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new BillPaymentDto
                {
                    AppliedAmount = p.AppliedAmount,
                    Method = p.Method,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return bill;
        }

        public async Task<PagedResult<ReadingListItemDto>> GetReadingsAsync(int subscriberId, int page, int pageSize)
        {
            var query = _context.MeterReadings
                .AsNoTracking()
                .Where(r => r.SubscriberId == subscriberId);

            var totalCount = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            page = Math.Clamp(page, 1, totalPages);   // iza 7ada ktab page=999

            var items = await query
                .OrderByDescending(r => r.ReadingDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new ReadingListItemDto
                {
                    ReadingDate = r.ReadingDate,
                    PreviousReading = r.PreviousReading,
                    CurrentReading = r.CurrentReading,
                    // mnehsiba hon, mish r.Consumption (EF ma byetarjema)
                    Consumption = r.CurrentReading - r.PreviousReading,
                    IsAutomated = r.IsAutomated
                })
                .ToListAsync();

            return new PagedResult<ReadingListItemDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
        public async Task<ReadingChartDto> GetReadingChartAsync(int subscriberId, int take)
        {
            // Akhir "take" reading la hal moushtarik bas (el SubscriberId men el login)
            var rows = await _context.MeterReadings
                .AsNoTracking()
                .Where(r => r.SubscriberId == subscriberId)
                .OrderByDescending(r => r.ReadingDate)
                .Take(take)
                .Select(r => new { r.ReadingDate, r.PreviousReading, r.CurrentReading })
                .ToListAsync();

            rows.Reverse();   // men el a2dam la el ajdad, la ykoun el graph mn el yasar lal yamin

            return new ReadingChartDto
            {
                Labels = rows.Select(r => r.ReadingDate.ToLocalTime().ToString("dd/MM HH:mm")).ToList(),
                Consumption = rows.Select(r => Math.Round(r.CurrentReading - r.PreviousReading, 2)).ToList(),
                Reading = rows.Select(r => Math.Round(r.CurrentReading, 2)).ToList()
            };
        }
    }
}
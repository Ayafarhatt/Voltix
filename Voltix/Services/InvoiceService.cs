using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly AppDbContext _context;
        private readonly IRealtimeNotifier _notifier;

        public InvoiceService(AppDbContext context, IRealtimeNotifier notifier)
        {
            _context = context;
            _notifier = notifier;
        }

        public async Task<List<Invoice>> GenerateDailyDueInvoiceAsync(int ownerId)
        {
            var today = DateTime.Now;

            var dueSubscribers = await _context.Subscribers
                .Where(s => s.OwnerId == ownerId && s.isActive && s.SubscriptionStartDate.Day == today.Day)
                .ToListAsync();

            var generatedInvoices = new List<Invoice>();

            foreach (var subscriber in dueSubscribers)
            {
                try
                {
                    var invoice = await GenerateInvoiceAsync(subscriber.MeterNumber, ownerId);
                    if (invoice != null)
                        generatedInvoices.Add(invoice);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            return generatedInvoices;
        }

        public async Task<List<InvoiceSummaryDto>> GenerateDailyDueInvoicesWithDetailsAsync(int ownerId)
        {
            var today = DateTime.Now;

            var dueSubscribers = await _context.Subscribers
                .Where(s => s.OwnerId == ownerId && s.isActive && s.SubscriptionStartDate.Day == today.Day)
                .ToListAsync();

            var summaryList = new List<InvoiceSummaryDto>();

            foreach (var subscriber in dueSubscribers)
            {
                try
                {
                    var invoice = await GenerateInvoiceAsync(subscriber.MeterNumber, ownerId);
                    if (invoice != null)
                    {
                        summaryList.Add(new InvoiceSummaryDto
                        {
                            InvoiceId = invoice.Id,
                            SubscriberName = $"{subscriber.FirstName} {subscriber.LastName}",
                            MeterNumber = subscriber.MeterNumber,
                            TotalKwhUsed = (double)invoice.TotalKwhUsed,
                            TotalAmount = invoice.TotalAmount,
                            IssueDate = invoice.IssueDate
                        });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            return summaryList;
        }

        public async Task<Invoice?> GenerateInvoiceAsync(string meterNumber, int ownerId)
        {
            var latestReading = await _context.MeterReadings
                .Include(r => r.Subscriber)
                .Where(r => r.Subscriber.OwnerId == ownerId
                         && r.Subscriber.MeterNumber == meterNumber
                         && r.Subscriber.isActive)
                .OrderByDescending(r => r.ReadingDate)
                .FirstOrDefaultAsync();

            if (latestReading == null || latestReading.Subscriber == null)
                return null;

            double subscriberAmperage = latestReading.Subscriber.Amperage;

            var activeTariff = await _context.Tariffs
                .FirstOrDefaultAsync(t => t.OwnerId == ownerId && t.IsActive && t.Amperage == subscriberAmperage);

            if (activeTariff == null)
                throw new InvalidOperationException($"No active tariff found for {subscriberAmperage}.");

            decimal startKwh = (decimal)latestReading.PreviousReading;
            decimal endKwh = (decimal)latestReading.CurrentReading;
            decimal totalKwhUsed = (decimal)latestReading.Consumption;
            if (totalKwhUsed < 0) totalKwhUsed = 0;

            decimal totalAmount = (totalKwhUsed * activeTariff.RatePerKwh) + activeTariff.FixedFee;

            var invoice = new Invoice
            {
                SubscriberId = latestReading.SubscriberId,
                MeterNumber = meterNumber,
                StartDate = latestReading.ReadingDate.AddMonths(-1),
                EndDate = latestReading.ReadingDate,
                StartKwh = startKwh,
                EndKwh = endKwh,
                TotalKwhUsed = totalKwhUsed,
                TotalAmount = totalAmount,
                TariffId = activeTariff.Id,
                IssueDate = DateTime.Now,
                IsPaid = false
            };

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return invoice;
        }

        public async Task<List<Invoice>> GetOnlinePaymentInvoicesAsync(int ownerId)
        {
            return await _context.Invoices
                .Where(i => i.Subscriber != null
                         && i.Subscriber.OwnerId == ownerId
                         && i.Subscriber.PreffedPaymentMethod != PaymentMethod.CashToCollector)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();
        }

        public async Task<List<PaymentRecordDto>> GetStripePaymentsAsync(int ownerId)
        {
            return await _context.Payments
                .AsNoTracking()
                .Where(p => p.OwnerId == ownerId && p.Method == PaymentMethod.Stripe)
                .OrderByDescending(p => p.CreatedAt)
                .Take(100)
                .Select(p => new PaymentRecordDto
                {
                    Id = p.Id,
                    InvoiceId = p.InvoiceId,
                    MeterNumber = p.Invoice.MeterNumber,
                    SubscriberName = p.Invoice.Subscriber == null
                        ? string.Empty
                        : (p.Invoice.Subscriber.FirstName + " " + p.Invoice.Subscriber.LastName).Trim(),
                    Method = p.Method,
                    Amount = p.Amount,
                    AppliedAmount = p.AppliedAmount,
                    Reference = p.StripePaymentIntentId ?? p.StripeSessionId,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<List<CashHistoryDto>> GetPaidCashInvoicesAsync(int ownerId)
        {
            var rows = await _context.Invoices
                .AsNoTracking()
                .Where(i => i.Subscriber != null
                         && i.Subscriber.OwnerId == ownerId
                         && i.IsPaid
                         && i.PaymentMethod == PaymentMethod.CashToCollector)
                .OrderByDescending(i => i.PaymentDate)
                .Select(i => new
                {
                    i.Id,
                    i.MeterNumber,
                    i.TotalAmount,
                    i.PaymentDate,
                    i.TransactionReference,
                    Cash = _context.Payments
                        .Where(p => p.InvoiceId == i.Id && p.Method == PaymentMethod.CashToCollector)
                        .Sum(p => (decimal?)p.AppliedAmount) ?? 0,
                    Online = _context.Payments
                        .Where(p => p.InvoiceId == i.Id && p.Method == PaymentMethod.Stripe)
                        .Sum(p => (decimal?)p.AppliedAmount) ?? 0
                })
                .ToListAsync();

            return rows.Select(r => new CashHistoryDto
            {
                InvoiceId = r.Id,
                MeterNumber = r.MeterNumber,
                TotalAmount = r.TotalAmount,
                // invoices adime (cash bala Payment row): el cash = el total minus ay online
                CashAmount = r.Cash > 0 ? r.Cash : r.TotalAmount - r.Online,
                OnlineAmount = r.Online,
                PaidAt = r.PaymentDate,
                Note = r.TransactionReference
            }).ToList();
        }

        public async Task<List<Invoice>> GetPendingCashInvoicesAsync(int ownerId)
        {
            return await _context.Invoices
                .Where(i => i.Subscriber != null
                         && i.Subscriber.OwnerId == ownerId
                         && !i.IsPaid
                         && i.Subscriber.PreffedPaymentMethod == PaymentMethod.CashToCollector)
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();
        }

        public async Task<CashCollectResultDto> MarkCashInvoiceAsPaidAsync(int invoiceId, string? notes, int ownerId)
        {
            int subscriberId;
            decimal collected;

            try
            {
                await using var tx = await _context.Database.BeginTransactionAsync();

                // El owner byeqfel bas fawateer moushtarikino
                var invoice = await _context.Invoices
                    .Include(i => i.Subscriber)
                    .FirstOrDefaultAsync(i => i.Id == invoiceId
                                           && i.Subscriber != null
                                           && i.Subscriber.OwnerId == ownerId);

                if (invoice == null)
                    return CashCollectResultDto.Fail("It does not exist.");

                // El cash = el BAQI (iza daf3 online jazaiyyan), mish el total
                var remaining = invoice.Remaining;
                if (invoice.IsPaid || remaining <= 0)
                    return CashCollectResultDto.Fail("It is already fully paid.");

                subscriberId = invoice.Subscriber!.Id;
                collected = remaining;

                _context.Payments.Add(new Payment
                {
                    InvoiceId = invoice.Id,
                    SubscriberId = subscriberId,
                    OwnerId = ownerId,
                    Method = PaymentMethod.CashToCollector,
                    Amount = remaining,
                    AppliedAmount = remaining,
                    CreatedAt = DateTime.UtcNow
                });

                invoice.AmountPaid += remaining;
                invoice.IsPaid = true;
                invoice.PaymentDate = DateTime.Now;
                invoice.PaymentMethod = PaymentMethod.CashToCollector;

                if (!string.IsNullOrWhiteSpace(notes))
                    invoice.TransactionReference = $"Cash Note: {notes.Trim()}";

                // RowVersion: dabbet zerr marratayn aw webhook bi nafs el wa2t byeb2a DbUpdateConcurrencyException
                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                _context.ChangeTracker.Clear();
                return CashCollectResultDto.Fail("It was just updated by another payment. Please refresh and check again.");
            }

            // Ba3d el commit, el live "bonus": nafs event el Stripe
            await _notifier.PaymentReceivedAsync(ownerId, subscriberId);
            return CashCollectResultDto.Ok(collected);
        }

        public async Task<int> PublishTodayInvoiceAsync(int ownerId)
        {
            var today = DateTime.Today;

            var unpublishedInvoices = await _context.Invoices
                .Where(i => i.IssueDate.Date == today
                         && !i.IsPublished
                         && i.Subscriber != null
                         && i.Subscriber.OwnerId == ownerId)
                .ToListAsync();

            if (!unpublishedInvoices.Any())
                return 0;

            foreach (var invoice in unpublishedInvoices)
            {
                invoice.IsPublished = true;
                invoice.PublishedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return unpublishedInvoices.Count;
        }
    }
}
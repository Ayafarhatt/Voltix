using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;
using PaymentMethod = Voltix.Model.PaymentMethod;   // Stripe.PaymentMethod ma yetkhalbat

namespace Voltix.Services
{
    public class StripePaymentService : IStripePaymentService
    {
        public const decimal MinOnlineAmount = 0.50m;   // a2all mablagh bi Stripe (USD)

        private readonly AppDbContext _context;
        private readonly StripeSettings _settings;
        private readonly IRealtimeNotifier _notifier;
        private readonly ILogger<StripePaymentService> _logger;

        public StripePaymentService(
            AppDbContext context,
            IOptions<StripeSettings> settings,
            IRealtimeNotifier notifier,
            ILogger<StripePaymentService> logger)
        {
            _context = context;
            _settings = settings.Value;
            _notifier = notifier;
            _logger = logger;
        }

        public async Task<CheckoutResultDto> CreateCheckoutSessionAsync(
            int subscriberId, int ownerId, int invoiceId, decimal amount, string successUrl, string cancelUrl)
        {
            if (string.IsNullOrWhiteSpace(_settings.SecretKey))
                return CheckoutResultDto.Fail("Online payments are not available right now.");

            // El fatoura lezem tkoun la hal moushtarik w la nafs el owner taba3o (mish men el client)
            var invoice = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.Subscriber)
                .FirstOrDefaultAsync(i => i.Id == invoiceId
                                       && i.SubscriberId == subscriberId
                                       && i.IsPublished
                                       && i.Subscriber != null
                                       && i.Subscriber.OwnerId == ownerId);

            if (invoice == null)
                return CheckoutResultDto.Fail("Bill not found.");

            var remaining = invoice.Remaining;
            if (remaining <= 0)
                return CheckoutResultDto.Fail("This bill is already paid.");

            if (remaining < MinOnlineAmount)
                return CheckoutResultDto.Fail($"The remaining balance is below the online minimum (${MinOnlineAmount:0.00}). Please pay it to your collector.");

            amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
            if (amount < MinOnlineAmount || amount > remaining)
                return CheckoutResultDto.Fail($"Enter an amount between ${MinOnlineAmount:0.00} and ${remaining:0.00}.");

            var cents = (long)Math.Round(amount * 100, 0, MidpointRounding.AwayFromZero);

            var metadata = new Dictionary<string, string>
            {
                ["invoiceId"] = invoice.Id.ToString(CultureInfo.InvariantCulture),
                ["subscriberId"] = subscriberId.ToString(CultureInfo.InvariantCulture)
            };

            var options = new SessionCreateOptions
            {
                Mode = "payment",
                AllowedPaymentMethodTypes = new List<string> { "card" },   // card bas: ma fi daf3 mou2jjal
                ClientReferenceId = invoice.Id.ToString(CultureInfo.InvariantCulture),
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl,
                Metadata = metadata,
                PaymentIntentData = new SessionPaymentIntentDataOptions { Metadata = metadata },
                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "usd",
                            UnitAmount = cents,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Voltix bill #{invoice.Id}",
                                Description = $"Meter {invoice.MeterNumber}"
                            }
                        }
                    }
                }
            };

            try
            {
                var service = new SessionService(new StripeClient(_settings.SecretKey));
                var session = await service.CreateAsync(options);
                return CheckoutResultDto.Ok(session.Url);
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe checkout session failed for invoice {InvoiceId}", invoiceId);
                return CheckoutResultDto.Fail("Could not start the payment. Please try again.");
            }
        }

        public async Task<bool> HandleCheckoutCompletedAsync(Session session)
        {
            if (!string.Equals(session.PaymentStatus, "paid", StringComparison.OrdinalIgnoreCase)
                || !string.Equals(session.Currency, "usd", StringComparison.OrdinalIgnoreCase)
                || session.AmountTotal is null)
            {
                _logger.LogInformation("Ignoring checkout session {SessionId}: not a paid USD session", session.Id);
                return true;
            }

            if (session.Metadata == null
                || !session.Metadata.TryGetValue("invoiceId", out var invoiceRaw)
                || !session.Metadata.TryGetValue("subscriberId", out var subscriberRaw)
                || !int.TryParse(invoiceRaw, out var invoiceId)
                || !int.TryParse(subscriberRaw, out var subscriberId))
            {
                _logger.LogWarning("Checkout session {SessionId} has no valid metadata", session.Id);
                return true;   // ma fi chi nesta3mlo, Stripe ma lezem yerje3
            }

            var charged = session.AmountTotal.Value / 100m;
            int ownerId;

            try
            {
                await using var tx = await _context.Database.BeginTransactionAsync();

                // Idempotent: nafs el session mar abl
                if (await _context.Payments.AnyAsync(p => p.StripeSessionId == session.Id))
                    return true;

                var invoice = await _context.Invoices
                    .Include(i => i.Subscriber)
                    .FirstOrDefaultAsync(i => i.Id == invoiceId && i.SubscriberId == subscriberId);

                if (invoice?.Subscriber == null)
                {
                    _logger.LogError("Paid session {SessionId} does not match invoice {InvoiceId}/subscriber {SubscriberId}",
                        session.Id, invoiceId, subscriberId);
                    return true;
                }

                // El owner men el DB, mish men el metadata
                ownerId = invoice.Subscriber.OwnerId;

                // Overpayment: el deyn ma byeb2a salbi. El far2 byetsajjal bel Payment la el owner yerjje3o.
                var applied = Math.Min(charged, invoice.Remaining);

                _context.Payments.Add(new Payment
                {
                    InvoiceId = invoice.Id,
                    SubscriberId = subscriberId,
                    OwnerId = ownerId,
                    Method = PaymentMethod.Stripe,
                    Amount = charged,
                    AppliedAmount = applied,
                    StripeSessionId = session.Id,
                    StripePaymentIntentId = session.PaymentIntentId,
                    CreatedAt = DateTime.UtcNow
                });

                invoice.AmountPaid += applied;
                if (!invoice.IsPaid && invoice.AmountPaid >= invoice.TotalAmount)
                {
                    invoice.IsPaid = true;
                    invoice.PaymentDate = DateTime.Now;
                    invoice.PaymentMethod = PaymentMethod.Stripe;
                    invoice.TransactionReference = session.PaymentIntentId ?? session.Id;
                }

                if (charged > applied)
                {
                    _logger.LogWarning("Overpayment on invoice {InvoiceId}: charged {Charged}, applied {Applied} (session {SessionId})",
                        invoiceId, charged, applied, session.Id);
                }

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // wahed tene 3adal nafs el fatoura bi nafs el wa2t: Stripe byerje3 ybaa3t w el idempotency byeh3ni
                _logger.LogWarning(ex, "Concurrent update while recording session {SessionId}", session.Id);
                return false;
            }
            catch (DbUpdateException ex)
            {
                // Iza el unique index masak, ya3ni el webhook dakhal marratayn: khalas, mat3amalet
                _context.ChangeTracker.Clear();
                if (await _context.Payments.AnyAsync(p => p.StripeSessionId == session.Id))
                    return true;

                _logger.LogError(ex, "Could not record session {SessionId}", session.Id);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not record session {SessionId}", session.Id);
                return false;
            }

            // Ba3d el commit, el live "bonus": SafeSendAsync ma byekser chi
            await _notifier.PaymentReceivedAsync(ownerId, subscriberId);
            return true;
        }
    }
}

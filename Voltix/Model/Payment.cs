using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Voltix.Model
{
    // Daf3a wahde ma3rouf kam. Bas el webhook (Stripe) byesajjel hon, abadan el success page.
    [Index(nameof(StripeSessionId), IsUnique = true)]   // idempotency: webhook marratayn ma byesajjel marratayn
    public class Payment
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; } = default!;

        public int SubscriberId { get; set; }
        public int OwnerId { get; set; }

        public PaymentMethod Method { get; set; } = PaymentMethod.Stripe;

        // elli Stripe khad
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // elli neqes men el deyn fe3lan (a2all iza fi overpayment)
        [Column(TypeName = "decimal(18,2)")]
        public decimal AppliedAmount { get; set; }

        public string? StripeSessionId { get; set; }
        public string? StripePaymentIntentId { get; set; }

        // UTC, mitl el readings
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // > 0 ya3ni el moushtarik dafa3 aktar men el mawjoud: el owner byerjje3 el far2 men Stripe
        [NotMapped]
        public decimal ExcessAmount => Amount - AppliedAmount;
    }
}

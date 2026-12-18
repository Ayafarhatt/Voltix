using Voltix.Model;

namespace Voltix.DTO
{
    // Natijet "ibda2 el daf3": ya url la Stripe Checkout, ya rissalet khata2
    public class CheckoutResultDto
    {
        public bool Success { get; set; }
        public string? Url { get; set; }
        public string? Error { get; set; }

        public static CheckoutResultDto Ok(string url) => new() { Success = true, Url = url };
        public static CheckoutResultDto Fail(string error) => new() { Error = error };
    }

    // Satr bel jadwal taba3 el owner
    public class PaymentRecordDto
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string MeterNumber { get; set; } = string.Empty;
        public string SubscriberName { get; set; } = string.Empty;
        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public decimal AppliedAmount { get; set; }
        public string? Reference { get; set; }
        public DateTime CreatedAt { get; set; }   // UTC

        public decimal ExcessAmount => Amount - AppliedAmount;
    }

    // Natijet "mark as paid (cash)"
    public class CashCollectResultDto
    {
        public bool Success { get; set; }
        public decimal Amount { get; set; }
        public string? Error { get; set; }

        public static CashCollectResultDto Ok(decimal amount) => new() { Success = true, Amount = amount };
        public static CashCollectResultDto Fail(string error) => new() { Error = error };
    }

    // Satr bel Cash history (owner)
    public class CashHistoryDto
    {
        public int InvoiceId { get; set; }
        public string MeterNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal CashAmount { get; set; }
        public decimal OnlineAmount { get; set; }
        public DateTime? PaidAt { get; set; }
        public string? Note { get; set; }

        // nos online w nos cash
        public bool IsSplit => OnlineAmount > 0 && CashAmount > 0;
    }

    // Satr bel tarikh taba3 el fatoura (portal)
    public class BillPaymentDto
    {
        public decimal AppliedAmount { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime CreatedAt { get; set; }   // UTC
    }
}

using Voltix.Model;

namespace Voltix.Services
{
    public class CashPaymentStrategy : IPaymentStrategy
    {
        public PaymentMethod SupportedMethod => PaymentMethod.CashToCollector;

        public async Task<bool> ProcessPaymentAsync(Invoice invoice, string? paymentTokenOrRef)
        {
            invoice.IsPaid = true;
            invoice.PaymentDate = DateTime.Now;
            invoice.TransactionReference = paymentTokenOrRef ?? "Cash Collected by Staff";
            return await Task.FromResult(true);
        }
    }
}

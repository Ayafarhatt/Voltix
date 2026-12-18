namespace Voltix.Services
{
    public class PaymentContext
    {
        private readonly IEnumerable<IPaymentStrategy> _strategies;
        public PaymentContext(IEnumerable<IPaymentStrategy> strategies)
        {
            _strategies = strategies;
        }
        public async Task<bool> ExecutePaymentAsync(Voltix.Model.Invoice invoice, string? paymentTokenOrRef)
        {
            if (!invoice.PaymentMethod.HasValue)
            {
                invoice.PaymentMethod = Voltix.Model.PaymentMethod.CashToCollector; 
            }

            
            var strategy = _strategies.FirstOrDefault(s => s.SupportedMethod == invoice.PaymentMethod.Value);
            if (strategy == null)
            {
                throw new InvalidOperationException($"No payment strategy found for method {invoice.PaymentMethod.Value}");
            }

            return await strategy.ProcessPaymentAsync(invoice, paymentTokenOrRef);
        }
    }
}

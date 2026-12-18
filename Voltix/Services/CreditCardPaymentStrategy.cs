using Microsoft.Extensions.Options;
using Stripe;
using Voltix.Model;

namespace Voltix.Services
{
    public class CreditCardPaymentStrategy : IPaymentStrategy
    {
        private readonly StripeSettings _stripeSettings;
        public CreditCardPaymentStrategy(IOptions<StripeSettings> stripeSettings)
        {
            _stripeSettings = stripeSettings.Value;
        }
        public Voltix.Model.PaymentMethod SupportedMethod => Voltix.Model.PaymentMethod.PayPal;

        Model.PaymentMethod IPaymentStrategy.SupportedMethod => throw new NotImplementedException();

        public async Task<bool> ProcessPaymentAsync(Voltix.Model.Invoice invoice, string? paymentTokenOrRef)
        {
            try
            {
                StripeConfiguration.ApiKey = _stripeSettings.SecretKey;

                var options = new PaymentIntentCreateOptions
                {
                    Amount = (long)(invoice.TotalAmount * 100), // Cents
                    Currency = "usd",
                    PaymentMethod = paymentTokenOrRef,
                    Confirm = true,
                    AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions
                    {
                        Enabled = true,
                        AllowRedirects = "never"
                    },
                    Description = $"Voltix Invoice #{invoice.Id} - Meter {invoice.MeterNumber}"
                };

                var service = new PaymentIntentService();
                PaymentIntent intent = await service.CreateAsync(options);

                if (intent.Status == "succeeded")
                {
                    invoice.IsPaid = true;
                    invoice.PaymentDate = DateTime.Now;
                    invoice.TransactionReference = intent.Id;
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        
    }
}

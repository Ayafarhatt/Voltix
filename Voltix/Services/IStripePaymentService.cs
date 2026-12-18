using Stripe.Checkout;
using Voltix.DTO;

namespace Voltix.Services
{
    public interface IStripePaymentService
    {
        // Moushtarik: byenshi Checkout Session. El amount byetsha77a2 3ala el baqi el 7aali (mish 3ala el client).
        Task<CheckoutResultDto> CreateCheckoutSessionAsync(
            int subscriberId, int ownerId, int invoiceId, decimal amount, string successUrl, string cancelUrl);

        // Webhook: byesajjel el daf3a (idempotent). false = fashal, Stripe byerje3 ybaa3t.
        Task<bool> HandleCheckoutCompletedAsync(Session session);
    }
}

using Voltix.Model;
namespace Voltix.Services
{
    public interface IPaymentStrategy
    {
        PaymentMethod SupportedMethod { get; }
        Task<bool> ProcessPaymentAsync(Invoice invoice, string? paymentTokenOrRef);
    }
}

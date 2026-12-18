using Voltix.Model;

namespace Voltix.Services
{
    public interface ISubscriberAccessService
    {
        Task<string> GenerateTokenAsync(int ownerId, int subscriberId);
        Task<Subscriber?> ValidateTokenAsync(string token);
        Task<Subscriber?> RedeemTokenAsync(string token);
        Task RevokeAllAsync(int ownerId, int subscriberId);
    }
}
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface ISubscriberAccountService
    {
        Task<Subscriber?> AuthenticateAsync(string email, string password);
        Task<Subscriber?> GetProfileAsync(int subscriberId);
        Task<(bool Success, string ErrorMessage)> SetCredentialsAsync(int subscriberId, string email, string password);
        Task<(bool Success, string ErrorMessage)> UpdateAccountAsync(int subscriberId, SubscriberAccountUpdateDto dto);
    }
}

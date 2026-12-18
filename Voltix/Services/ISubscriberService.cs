using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface ISubscriberService
    {
        Task AddSubscriberAsync(int ownerId, CreateSubscriberBinding subscriber);
        Task<List<Subscriber>> GetAllSubscribersAsync(int ownerId, string? searchTerm = null);
        Task<Subscriber?> GetSubscriberByIdAsync(int ownerId, int id);
        Task UpdateSubscriberAsync(int ownerId, EditSubscriberBinding subscriber);
        Task ToggleSubscriberStatusAsync(int ownerId, int id);
    }
}
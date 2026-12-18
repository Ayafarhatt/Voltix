using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface IAnnouncementService
    {
        // Owner
        Task<List<Announcement>> GetForOwnerAsync(int ownerId);
        Task CreateAsync(int ownerId, CreateAnnouncementDto input);
        Task<bool> ResolveAsync(int ownerId, int announcementId);

        // Moushtarik: el e3lanat el shaghghale la owner taba3o
        Task<List<Announcement>> GetActiveAsync(int ownerId);
    }
}
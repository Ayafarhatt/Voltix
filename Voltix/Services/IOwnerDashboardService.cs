using Voltix.DTO;

namespace Voltix.Services
{
    public interface IOwnerDashboardService
    {
        Task<OwnerDashboardDto> GetDashboardAsync(int ownerId);
    }
}
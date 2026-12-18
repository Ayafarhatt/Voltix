using System.Threading.Tasks;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface IOwnerService
    {
        Task<Owner?> GetByIdAsync(int ownerId);
        Task<(bool Success, string ErrorMessage)> UpdateProfileAsync(int ownerId, UpdateProfileDto dto);
    }
}
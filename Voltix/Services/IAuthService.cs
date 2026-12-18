using System.Threading.Tasks;
using Voltix.Model;
using Voltix.ViewModels;

namespace Voltix.Services
{
    public interface IAuthService
    {
        Task<Owner?> AuthenticateAsync(string email, string password);
        Task<(bool Success, string ErrorMessage, Owner? Owner)> RegisterAsync(RegisterDto dto);
    }
}
using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Model;
using Voltix.ViewModels;

namespace Voltix.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Owner?> AuthenticateAsync(string email, string password)
        {
            var owner = await _context.Owners.FirstOrDefaultAsync(o => o.Email == email);

            if (owner == null || !PasswordHelper.Verify(owner.PasswordHash, password))
                return null;

            return owner;
        }

        public async Task<(bool Success, string ErrorMessage, Owner? Owner)> RegisterAsync(RegisterDto dto)
        {
            var existingOwner = await _context.Owners.FirstOrDefaultAsync(o => o.Email == dto.Email);
            if (existingOwner != null)
                return (false, "This email address is already registered!", null);

            var newOwner = new Owner
            {
                Name = dto.Name,
                GeneratorName = dto.GeneratorName,
                Email = dto.Email,
                PasswordHash = PasswordHelper.Hash(dto.Password)
            };

            _context.Owners.Add(newOwner);
            await _context.SaveChangesAsync();

            return (true, string.Empty, newOwner);
        }
    }
}

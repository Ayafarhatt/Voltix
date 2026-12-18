using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;
using Voltix.ViewModels;

namespace Voltix.Services
{
    public class OwnerService : IOwnerService
    {
        private readonly AppDbContext _context;

        public OwnerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Owner?> GetByIdAsync(int ownerId)
        {
            return await _context.Owners.FindAsync(ownerId);
        }

        public async Task<(bool Success, string ErrorMessage)> UpdateProfileAsync(int ownerId, UpdateProfileDto dto)
        {
            var owner = await _context.Owners.FindAsync(ownerId);
            if (owner == null)
            {
                return (false, "Owner not found.");
            }

            
            var emailExists = await _context.Owners
                .AnyAsync(o => o.Email == dto.Email && o.Id != ownerId);
            if (emailExists)
            {
                return (false, "This email is already in use by another account.");
            }

            owner.Name = dto.Name;
            owner.GeneratorName = dto.GeneratorName;
            owner.Email = dto.Email;


            if (!string.IsNullOrEmpty(dto.NewPassword))
            {
                if (string.IsNullOrEmpty(dto.CurrentPassword) ||
                    !PasswordHelper.Verify(owner.PasswordHash, dto.CurrentPassword))
                {
                    return (false, "Current password is incorrect.");
                }
                owner.PasswordHash = PasswordHelper.Hash(dto.NewPassword);
            }


            _context.Owners.Update(owner);
            await _context.SaveChangesAsync();

            return (true, string.Empty);
        }
    }
}
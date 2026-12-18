using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class SubscriberAccountService : ISubscriberAccountService
    {
        private readonly AppDbContext _context;

        public SubscriberAccountService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Subscriber?> AuthenticateAsync(string email, string password)
        {
            var normalized = Normalize(email);
            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.Email == normalized && s.isActive);

            if (subscriber == null || !PasswordHelper.Verify(subscriber.PasswordHash, password))
                return null;

            return subscriber;
        }

        public async Task<Subscriber?> GetProfileAsync(int subscriberId)
        {
            return await _context.Subscribers
                .Include(s => s.Owner)
                .FirstOrDefaultAsync(s => s.Id == subscriberId);
        }

        public async Task<(bool Success, string ErrorMessage)> SetCredentialsAsync(int subscriberId, string email, string password)
        {
            var subscriber = await _context.Subscribers.FindAsync(subscriberId);
            if (subscriber == null)
                return (false, "Account not found.");

            var normalized = Normalize(email);
            if (await EmailTakenAsync(normalized, subscriberId))
                return (false, "This email is already used by another account.");

            subscriber.Email = normalized;
            subscriber.PasswordHash = PasswordHelper.Hash(password);
            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        public async Task<(bool Success, string ErrorMessage)> UpdateAccountAsync(int subscriberId, SubscriberAccountUpdateDto dto)
        {
            var subscriber = await _context.Subscribers.FindAsync(subscriberId);
            if (subscriber == null)
                return (false, "Account not found.");

            if (!PasswordHelper.Verify(subscriber.PasswordHash, dto.CurrentPassword))
                return (false, "Current password is incorrect.");

            var normalized = Normalize(dto.Email);
            if (await EmailTakenAsync(normalized, subscriberId))
                return (false, "This email is already used by another account.");

            subscriber.Email = normalized;
            if (!string.IsNullOrEmpty(dto.NewPassword))
                subscriber.PasswordHash = PasswordHelper.Hash(dto.NewPassword);

            await _context.SaveChangesAsync();
            return (true, string.Empty);
        }

        private Task<bool> EmailTakenAsync(string email, int exceptSubscriberId) =>
            _context.Subscribers.AnyAsync(s => s.Email == email && s.Id != exceptSubscriberId);

        private static string Normalize(string email) => email.Trim().ToLowerInvariant();
    }
}

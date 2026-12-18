using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Model;

namespace Voltix.Services
{
    public class SubscriberAccessService : ISubscriberAccessService
    {
        private readonly AppDbContext _context;
        private static readonly TimeSpan LinkLifetime = TimeSpan.FromDays(7);

        public SubscriberAccessService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateTokenAsync(int ownerId, int subscriberId)
        {
            var belongsToOwner = await _context.Subscribers
                .AnyAsync(s => s.Id == subscriberId && s.OwnerId == ownerId && s.isActive);

            if (!belongsToOwner)
                throw new InvalidOperationException("Subscriber not found.");

            await RevokeActiveTokensAsync(subscriberId);

            var token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

            _context.SubscriberAccessTokens.Add(new SubscriberAccessToken
            {
                SubscriberId = subscriberId,
                TokenHash = Hash(token),
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.Add(LinkLifetime)
            });

            await _context.SaveChangesAsync();
            return token;
        }

        public async Task<Subscriber?> ValidateTokenAsync(string token)
        {
            var accessToken = await FindValidTokenAsync(token);
            return accessToken?.Subscriber;
        }

        public async Task<Subscriber?> RedeemTokenAsync(string token)
        {
            var accessToken = await FindValidTokenAsync(token);
            if (accessToken == null) return null;

            accessToken.UsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return accessToken.Subscriber;
        }

        public async Task RevokeAllAsync(int ownerId, int subscriberId)
        {
            var belongsToOwner = await _context.Subscribers
                .AnyAsync(s => s.Id == subscriberId && s.OwnerId == ownerId);
            if (!belongsToOwner) return;

            await RevokeActiveTokensAsync(subscriberId);
            await _context.SaveChangesAsync();
        }

        private async Task RevokeActiveTokensAsync(int subscriberId)
        {
            var activeTokens = await _context.SubscriberAccessTokens
                .Where(t => t.SubscriberId == subscriberId && t.RevokedAt == null && t.UsedAt == null)
                .ToListAsync();

            foreach (var t in activeTokens)
                t.RevokedAt = DateTime.UtcNow;
        }

        private async Task<SubscriberAccessToken?> FindValidTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;

            var hash = Hash(token);
            var now = DateTime.UtcNow;

            return await _context.SubscriberAccessTokens
                .Include(t => t.Subscriber)
                .FirstOrDefaultAsync(t => t.TokenHash == hash
                                       && t.RevokedAt == null
                                       && t.UsedAt == null
                                       && t.ExpiresAt > now
                                       && t.Subscriber!.isActive);
        }

        private static string Hash(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class DeviceKeyService : IDeviceKeyService
    {
        private const int KeyBytes = 32;
        private const int HintLength = 4;

        // Nehseb dayman, hatta lal meter el gher mawjoud, la ma el wa2t yfashshi chi
        private static readonly byte[] DummyHash = SHA256.HashData(Encoding.UTF8.GetBytes("voltix-no-device-key"));

        private readonly AppDbContext _context;

        public DeviceKeyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GenerateAsync(int ownerId, int subscriberId)
        {
            // El owner byeqfel bas moushtarikino
            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.Id == subscriberId && s.OwnerId == ownerId);

            if (subscriber == null)
                throw new InvalidOperationException("Subscriber not found.");

            var key = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(KeyBytes));

            subscriber.DeviceKeyHash = Hash(key);
            subscriber.DeviceKeyHint = key[..HintLength];
            subscriber.DeviceKeyCreatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return key;
        }

        public async Task<DeviceKeyStatusDto> GetStatusAsync(int ownerId, int subscriberId)
        {
            var status = await _context.Subscribers
                .AsNoTracking()
                .Where(s => s.Id == subscriberId && s.OwnerId == ownerId)
                .Select(s => new DeviceKeyStatusDto
                {
                    HasKey = s.DeviceKeyHash != null,
                    Hint = s.DeviceKeyHint,
                    CreatedAt = s.DeviceKeyCreatedAt
                })
                .FirstOrDefaultAsync();

            return status ?? new DeviceKeyStatusDto();
        }

        public async Task<Subscriber?> AuthenticateAsync(string? meterNumber, string? key)
        {
            var meter = meterNumber?.Trim() ?? string.Empty;

            var subscriber = meter.Length == 0
                ? null
                : await _context.Subscribers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.MeterNumber == meter && s.isActive);

            var provided = Hash(key ?? string.Empty);
            var expected = subscriber?.DeviceKeyHash is { Length: > 0 } stored ? stored : DummyHash;
            var matches = CryptographicOperations.FixedTimeEquals(provided, expected);

            if (subscriber == null || subscriber.DeviceKeyHash == null || string.IsNullOrEmpty(key) || !matches)
                return null;

            return subscriber;
        }

        private static byte[] Hash(string key) => SHA256.HashData(Encoding.UTF8.GetBytes(key));
    }
}

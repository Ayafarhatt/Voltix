using Microsoft.Extensions.Caching.Memory;

namespace Voltix.Services
{
    // Bel zakira (single instance): byesfar iza ya3ml restart lal app
    public class LoginThrottle : ILoginThrottle
    {
        private const int MaxFailures = 5;
        private static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan FailureMemory = TimeSpan.FromMinutes(15);

        private readonly IMemoryCache _cache;

        public LoginThrottle(IMemoryCache cache)
        {
            _cache = cache;
        }

        private sealed class Entry
        {
            public int Failures;
            public DateTime? LockedUntil;
        }

        public bool IsLockedOut(string scope, string? email, string? ip)
        {
            if (!_cache.TryGetValue(KeyOf(scope, email, ip), out Entry? entry) || entry == null)
                return false;

            lock (entry)
            {
                return entry.LockedUntil is { } until && until > DateTime.UtcNow;
            }
        }

        public void RegisterFailure(string scope, string? email, string? ip)
        {
            var key = KeyOf(scope, email, ip);
            var entry = _cache.GetOrCreate(key, e =>
            {
                e.AbsoluteExpirationRelativeToNow = FailureMemory;
                return new Entry();
            })!;

            lock (entry)
            {
                // el lock el adim intaha: nebda men jdid
                if (entry.LockedUntil is { } until && until <= DateTime.UtcNow)
                {
                    entry.Failures = 0;
                    entry.LockedUntil = null;
                }

                entry.Failures++;
                if (entry.Failures >= MaxFailures)
                {
                    entry.LockedUntil = DateTime.UtcNow.Add(LockDuration);
                    _cache.Set(key, entry, LockDuration);   // byenshal ba3d el lock
                }
            }
        }

        public void Reset(string scope, string? email, string? ip) =>
            _cache.Remove(KeyOf(scope, email, ip));

        private static string KeyOf(string scope, string? email, string? ip)
        {
            var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
            if (normalized.Length > 256) normalized = normalized[..256];
            return $"login:{scope}:{normalized}:{ip}";
        }
    }
}

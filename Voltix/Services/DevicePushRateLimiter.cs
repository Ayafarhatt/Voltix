using System.Threading.RateLimiting;

namespace Voltix.Services
{
    // Hadd la kell meter: marra kell 5 sawani. Byetbaq ba3d ma el key yetsha77a2,
    // la ma ay wahed ye2dar yqafel jehez ghayro bi spam 3ala raqm el meter.
    public class DevicePushRateLimiter : IDisposable
    {
        private static readonly TimeSpan Window = TimeSpan.FromSeconds(5);

        private readonly PartitionedRateLimiter<string> _limiter =
            PartitionedRateLimiter.Create<string, string>(meter =>
                RateLimitPartition.GetFixedWindowLimiter(meter, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 1,
                    Window = Window,
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

        public bool TryAcquire(string meterNumber, out TimeSpan retryAfter)
        {
            using var lease = _limiter.AttemptAcquire(meterNumber);
            if (lease.IsAcquired)
            {
                retryAfter = TimeSpan.Zero;
                return true;
            }

            retryAfter = lease.TryGetMetadata(MetadataName.RetryAfter, out var wait) ? wait : Window;
            return false;
        }

        public void Dispose() => _limiter.Dispose();
    }
}

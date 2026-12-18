using Voltix.Model;

namespace Voltix.Services
{
    public interface IUsageAlertService
    {
        // Byentada3a ba3d ma yetsajjal reading automated; ma byerma exception abadan
        Task CheckAsync(MeterReading reading);

        // Moushtarik: akhir 3 tanbihat bel 24 sa3a
        Task<List<UsageAlert>> GetRecentForSubscriberAsync(int subscriberId);

        // Moushtarik: "Got it" (bas la tanbihato hu). false = ma la hal moushtarik.
        Task<bool> DismissAsync(int subscriberId, int alertId);

        // Owner: "Reviewed" (bas la tanbihat moushtarikino). false = ma la hal owner.
        Task<bool> MarkReviewedAsync(int ownerId, int alertId);
    }
}

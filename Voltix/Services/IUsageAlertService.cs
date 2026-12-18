using Voltix.Model;

namespace Voltix.Services
{
    public interface IUsageAlertService
    {
        // Byentada3a ba3d ma yetsajjal reading automated; ma byerma exception abadan
        Task CheckAsync(MeterReading reading);

        // Moushtarik: akhir 3 tanbihat bel 24 sa3a
        Task<List<UsageAlert>> GetRecentForSubscriberAsync(int subscriberId);
    }
}

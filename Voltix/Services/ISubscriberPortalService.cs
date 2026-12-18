using Voltix.DTO;

namespace Voltix.Services
{
    public interface ISubscriberPortalService
    {
        Task<SubscriberDashboardDto?> GetDashboardAsync(int subscriberId);

        Task<List<BillListItemDto>> GetBillsAsync(int subscriberId, BillFilter filter);
        Task<BillDetailsDto?> GetBillDetailsAsync(int subscriberId, int invoiceId);
        Task<PagedResult<ReadingListItemDto>> GetReadingsAsync(int subscriberId, int page, int pageSize);
        Task<ReadingChartDto> GetReadingChartAsync(int subscriberId, int take);
    }
}
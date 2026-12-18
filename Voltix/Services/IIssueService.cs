using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface IIssueService
    {
        // Moushtarik
        Task CreateAsync(int subscriberId, int ownerId, ReportIssueDto input);
        Task<List<IssueReport>> GetMineAsync(int subscriberId);

        // Owner
        Task<List<IssueListItemDto>> GetForOwnerAsync(int ownerId, IssueFilter filter);
        Task<int> CountOpenAsync(int ownerId);
        Task<bool> ReplyAsync(int ownerId, int issueId, string? reply, bool resolve);
    }
}
using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class IssueService : IIssueService
    {
        private const int MaxOpenPerSubscriber = 5;
        private const int MaxReplyLength = 1000;

        private readonly AppDbContext _context;
        private readonly IRealtimeNotifier _notifier;

        public IssueService(AppDbContext context, IRealtimeNotifier notifier)
        {
            _context = context;
            _notifier = notifier;
        }

        // ---------------- Moushtarik ----------------

        public async Task CreateAsync(int subscriberId, int ownerId, ReportIssueDto input)
        {
            var openCount = await _context.IssueReports
                .CountAsync(i => i.SubscriberId == subscriberId && i.Status != IssueStatus.Resolved);

            if (openCount >= MaxOpenPerSubscriber)
                throw new InvalidOperationException(
                    "You already have several open reports. Please wait for a reply before sending more.");

            _context.IssueReports.Add(new IssueReport
            {
                SubscriberId = subscriberId,
                OwnerId = ownerId,
                Subject = input.Subject.Trim(),
                Message = input.Message.Trim()
            });
            await _context.SaveChangesAsync();
            await _notifier.IssuesChangedForOwnerAsync(ownerId, await CountOpenAsync(ownerId));
        }

        public async Task<List<IssueReport>> GetMineAsync(int subscriberId)
        {
            return await _context.IssueReports
                .AsNoTracking()
                .Where(i => i.SubscriberId == subscriberId)
                .OrderByDescending(i => i.CreatedAt)
                .Take(30)
                .ToListAsync();
        }

        // ---------------- Owner ----------------

        public async Task<List<IssueListItemDto>> GetForOwnerAsync(int ownerId, IssueFilter filter)
        {
            var query = _context.IssueReports
                .AsNoTracking()
                .Where(i => i.OwnerId == ownerId);

            query = filter switch
            {
                IssueFilter.Open => query.Where(i => i.Status != IssueStatus.Resolved),
                IssueFilter.Resolved => query.Where(i => i.Status == IssueStatus.Resolved),
                _ => query
            };

            return await query
                .OrderBy(i => i.Status == IssueStatus.Resolved)   // el maftouha awwalan
                .ThenByDescending(i => i.CreatedAt)
                .Take(100)
                .Select(i => new IssueListItemDto
                {
                    Id = i.Id,
                    SubscriberName = i.Subscriber!.FirstName + " " + i.Subscriber.LastName,
                    MeterNumber = i.Subscriber.MeterNumber,
                    Subject = i.Subject,
                    Message = i.Message,
                    Status = i.Status,
                    CreatedAt = i.CreatedAt,
                    OwnerReply = i.OwnerReply,
                    RepliedAt = i.RepliedAt
                })
                .ToListAsync();
        }

        public async Task<int> CountOpenAsync(int ownerId)
        {
            return await _context.IssueReports
                .CountAsync(i => i.OwnerId == ownerId && i.Status != IssueStatus.Resolved);
        }

        public async Task<bool> ReplyAsync(int ownerId, int issueId, string? reply, bool resolve)
        {
            var issue = await _context.IssueReports
                .FirstOrDefaultAsync(i => i.Id == issueId && i.OwnerId == ownerId);

            if (issue == null)
                return false;

            if (!string.IsNullOrWhiteSpace(reply))
            {
                var text = reply.Trim();
                if (text.Length > MaxReplyLength)
                    text = text[..MaxReplyLength];

                issue.OwnerReply = text;
                issue.RepliedAt = DateTime.Now;
            }

            if (resolve)
            {
                issue.Status = IssueStatus.Resolved;
                issue.ResolvedAt = DateTime.Now;
            }
            else if (issue.Status == IssueStatus.Open)
            {
                issue.Status = IssueStatus.Seen;
            }

            await _context.SaveChangesAsync();
            await _notifier.IssueUpdatedForSubscriberAsync(issue.SubscriberId);
            await _notifier.IssuesChangedForOwnerAsync(ownerId, await CountOpenAsync(ownerId));
            return true;
        }
    }
}
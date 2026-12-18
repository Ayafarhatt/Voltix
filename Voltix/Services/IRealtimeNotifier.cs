namespace Voltix.Services
{
    public interface IRealtimeNotifier
    {
        Task IssuesChangedForOwnerAsync(int ownerId, int openCount);
        Task IssueUpdatedForSubscriberAsync(int subscriberId);
        Task AnnouncementsChangedAsync(int ownerId);
        Task UsageAlertAsync(int ownerId, int subscriberId);
        Task UsageAlertChangedForOwnerAsync(int ownerId);
        Task UsageAlertChangedForSubscriberAsync(int subscriberId);
        Task ReadingAddedAsync(int ownerId, int subscriberId);
        Task PaymentReceivedAsync(int ownerId, int subscriberId);
    }
}
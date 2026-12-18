using Microsoft.AspNetCore.SignalR;
using Voltix.Hubs;

namespace Voltix.Services
{
    public class RealtimeNotifier : IRealtimeNotifier
    {
        private readonly IHubContext<VoltixHub> _hub;

        public RealtimeNotifier(IHubContext<VoltixHub> hub)
        {
            _hub = hub;
        }

        public Task IssuesChangedForOwnerAsync(int ownerId, int openCount) =>
            SafeSendAsync(RealtimeGroups.Owner(ownerId), "issuesChanged", openCount);

        public Task IssueUpdatedForSubscriberAsync(int subscriberId) =>
            SafeSendAsync(RealtimeGroups.Subscriber(subscriberId), "issueUpdated", null);

        public Task AnnouncementsChangedAsync(int ownerId) =>
            SafeSendAsync(RealtimeGroups.OwnerSubscribers(ownerId), "announcementsChanged", null);

        // Daf3a online etsajjalet: bas "isharet", el page btejib el data men el server
        public async Task PaymentReceivedAsync(int ownerId, int subscriberId)
        {
            await SafeSendAsync(RealtimeGroups.Owner(ownerId), "paymentReceived", null);
            await SafeSendAsync(RealtimeGroups.Subscriber(subscriberId), "paymentReceived", null);
        }

        // Reading jdide: bas "isharet", el page btejib el data men el server
        public async Task ReadingAddedAsync(int ownerId, int subscriberId)
        {
            await SafeSendAsync(RealtimeGroups.Owner(ownerId), "readingAdded", null);
            await SafeSendAsync(RealtimeGroups.Subscriber(subscriberId), "readingAdded", null);
        }

        // Tanbih istihlak ghayr 3adi: la el owner w la el moushtarik
        public async Task UsageAlertAsync(int ownerId, int subscriberId)
        {
            await SafeSendAsync(RealtimeGroups.Owner(ownerId), "usageAlert", null);
            await SafeSendAsync(RealtimeGroups.Subscriber(subscriberId), "usageAlert", null);
        }

        // El owner 3amal "Reviewed" / el moushtarik 3amal "Got it": bas el "isharet", nafs el event, bala data
        public Task UsageAlertChangedForOwnerAsync(int ownerId) =>
            SafeSendAsync(RealtimeGroups.Owner(ownerId), "usageAlert", null);

        public Task UsageAlertChangedForSubscriberAsync(int subscriberId) =>
            SafeSendAsync(RealtimeGroups.Subscriber(subscriberId), "usageAlert", null);

        // Iza el live fashal, el 3amaliye el asliye (save) ma lezem tefshal
        private async Task SafeSendAsync(string group, string method, object? payload)
        {
            try
            {
                await _hub.Clients.Group(group).SendAsync(method, payload);
            }
            catch
            {
                // el live "bonus", mish lezem yekser chi
            }
        }
    }
}
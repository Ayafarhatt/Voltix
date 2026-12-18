using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Voltix.Hubs
{
    // Asma2 el "groups": kell wahed byenzam bas la grouphon
    public static class RealtimeGroups
    {
        public static string Owner(int ownerId) => $"owner-{ownerId}";
        public static string Subscriber(int subscriberId) => $"sub-{subscriberId}";
        public static string OwnerSubscribers(int ownerId) => $"owner-{ownerId}-subs";
    }

    [Authorize(AuthenticationSchemes = "Cookies,SubscriberAuth")]
    public class VoltixHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            // El groups btetnazzam men el login (claims), mish men chi byeb3to el browser
            foreach (var identity in Context.User!.Identities)
            {
                if (!int.TryParse(identity.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id))
                    continue;

                if (identity.HasClaim(identity.RoleClaimType, "Owner"))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.Owner(id));
                }
                else if (identity.HasClaim(identity.RoleClaimType, "Subscriber"))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.Subscriber(id));

                    if (int.TryParse(identity.FindFirst("OwnerId")?.Value, out var ownerId))
                        await Groups.AddToGroupAsync(Context.ConnectionId, RealtimeGroups.OwnerSubscribers(ownerId));
                }
            }

            await base.OnConnectedAsync();
        }
    }
}
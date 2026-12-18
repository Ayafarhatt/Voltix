using System.Security.Claims;
using Voltix.Model;

namespace Voltix.Services
{
    public static class SubscriberClaims
    {
        public const string Scheme = "SubscriberAuth";

        public static ClaimsPrincipal CreatePrincipal(Subscriber subscriber)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, subscriber.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{subscriber.FirstName} {subscriber.LastName}"),
                new Claim(ClaimTypes.Role, "Subscriber"),
                new Claim("OwnerId", subscriber.OwnerId.ToString()),
                new Claim("MeterNumber", subscriber.MeterNumber)
            };

            return new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme));
        }
    }
}

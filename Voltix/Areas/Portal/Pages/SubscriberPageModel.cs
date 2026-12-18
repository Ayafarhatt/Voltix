using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Services;

namespace Voltix.Areas.Portal.Pages
{
    public abstract class SubscriberPageModel : PageModel
    {
        protected int SubscriberId { get; private set; }
        protected int OwnerId { get; private set; }

        protected virtual bool RequiresCompletedAccount => true;

        public override async Task OnPageHandlerExecutionAsync(
            PageHandlerExecutingContext context,
            PageHandlerExecutionDelegate next)
        {
            var hasIds =
                int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var subscriberId) &
                int.TryParse(User.FindFirstValue("OwnerId"), out var ownerId);

            var isActive = false;
            string? passwordHash = null;

            if (hasIds)
            {
                var db = HttpContext.RequestServices.GetRequiredService<AppDbContext>();
                var account = await db.Subscribers
                    .Where(s => s.Id == subscriberId && s.OwnerId == ownerId && s.isActive)
                    .Select(s => new { s.PasswordHash })
                    .FirstOrDefaultAsync();

                isActive = account != null;
                passwordHash = account?.PasswordHash;
            }

            if (!isActive)
            {
                await HttpContext.SignOutAsync(SubscriberClaims.Scheme);
                context.Result = RedirectToPage("/Login", new { area = "Portal" });
                return;
            }

            SubscriberId = subscriberId;
            OwnerId = ownerId;

            if (RequiresCompletedAccount && passwordHash == null)
            {
                context.Result = RedirectToPage("/SetupAccount", new { area = "Portal" });
                return;
            }

            await next();
        }
    }
}

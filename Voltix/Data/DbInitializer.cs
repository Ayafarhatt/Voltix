using Microsoft.EntityFrameworkCore;
using Voltix.Services;

namespace Voltix.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            var owners = await context.Owners.ToListAsync();
            var changed = false;

            foreach (var owner in owners)
            {
                if (!PasswordHelper.IsHashed(owner.PasswordHash))
                {
                    owner.PasswordHash = PasswordHelper.Hash(owner.PasswordHash);
                    changed = true;
                }
            }

            if (changed)
                await context.SaveChangesAsync();
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class AnnouncementService : IAnnouncementService
    {
        private readonly AppDbContext _context;
        private readonly IRealtimeNotifier _notifier;

        public AnnouncementService(AppDbContext context, IRealtimeNotifier notifier)
        {
            _context = context;
            _notifier = notifier;
        }

        public async Task<List<Announcement>> GetForOwnerAsync(int ownerId)
        {
            // el shaghghale awwalan, ba3dain el ma2fule, el ajdad foq
            return await _context.Announcements
                .AsNoTracking()
                .Where(a => a.OwnerId == ownerId)
                .OrderBy(a => a.ResolvedAt != null)
                .ThenByDescending(a => a.CreatedAt)
                .Take(50)
                .ToListAsync();
        }

        public async Task CreateAsync(int ownerId, CreateAnnouncementDto input)
        {
            _context.Announcements.Add(new Announcement
            {
                OwnerId = ownerId,
                Title = input.Title.Trim(),
                Message = input.Message.Trim(),
                Kind = input.Kind
            });
            await _context.SaveChangesAsync();
            await _notifier.AnnouncementsChangedAsync(ownerId);
        }

        public async Task<bool> ResolveAsync(int ownerId, int announcementId)
        {
            // el owner byeqfel bas e3lanato hu
            var item = await _context.Announcements
                .FirstOrDefaultAsync(a => a.Id == announcementId && a.OwnerId == ownerId);

            if (item == null)
                return false;

            item.ResolvedAt ??= DateTime.Now;
            await _context.SaveChangesAsync();
            await _notifier.AnnouncementsChangedAsync(ownerId);
            return true;
        }

        public async Task<List<Announcement>> GetActiveAsync(int ownerId)
        {
            // el inqitaa3 awwalan (Kind = 2), ba3dain el ajdad
            return await _context.Announcements
                .AsNoTracking()
                .Where(a => a.OwnerId == ownerId && a.ResolvedAt == null)
                .OrderByDescending(a => a.Kind)
                .ThenByDescending(a => a.CreatedAt)
                .Take(5)
                .ToListAsync();
        }
    }
}
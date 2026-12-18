using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class SubscriberService : ISubscriberService
    {
        private readonly AppDbContext _context;

        public SubscriberService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddSubscriberAsync(int ownerId, CreateSubscriberBinding subscriber)
        {
            var exist = await _context.Subscribers
                .AnyAsync(s => s.MeterNumber == subscriber.MeterNumber && s.isActive);
            if (exist)
                throw new InvalidOperationException("A subscriber with this meter number already exists.");

            var newSubscriber = new Subscriber
            {
                OwnerId = ownerId,
                FirstName = subscriber.FirstName,
                LastName = subscriber.LastName,
                FatherName = subscriber.FatherName,
                PhoneNumber = subscriber.PhoneNumber,
                MeterNumber = subscriber.MeterNumber,
                Amperage = subscriber.Amperage,
                isActive = true
            };

            await _context.Subscribers.AddAsync(newSubscriber);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Subscriber>> GetAllSubscribersAsync(int ownerId, string? searchTerm = null)
        {
            var query = _context.Subscribers
                .Where(s => s.OwnerId == ownerId && s.isActive);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();

                query = query.Where(s =>
                    s.FirstName.ToLower().Contains(searchTerm) ||
                    s.FatherName.ToLower().Contains(searchTerm) ||
                    s.LastName.ToLower().Contains(searchTerm) ||
                    s.MeterNumber.ToLower().Contains(searchTerm) ||
                    s.PhoneNumber.ToLower().Contains(searchTerm));
            }

            return await query.ToListAsync();
        }

        public async Task<Subscriber?> GetSubscriberByIdAsync(int ownerId, int id)
        {
            return await _context.Subscribers
                .FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId);
        }

        public async Task ToggleSubscriberStatusAsync(int ownerId, int id)
        {
            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.Id == id && s.OwnerId == ownerId);

            if (subscriber != null)
            {
                subscriber.isActive = !subscriber.isActive;
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateSubscriberAsync(int ownerId, EditSubscriberBinding subscriber)
        {
            var subscriberToUpdate = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.Id == subscriber.Id && s.OwnerId == ownerId);

            if (subscriberToUpdate == null)
                throw new InvalidOperationException("Subscriber not found.");

            var meterExists = await _context.Subscribers.AnyAsync(s =>
                s.MeterNumber == subscriber.MeterNumber && s.Id != subscriber.Id && s.isActive);
            if (meterExists)
                throw new InvalidOperationException("A subscriber with this meter number already exists.");

            subscriberToUpdate.FirstName = subscriber.FirstName;
            subscriberToUpdate.LastName = subscriber.LastName;
            subscriberToUpdate.FatherName = subscriber.FatherName;
            subscriberToUpdate.PhoneNumber = subscriber.PhoneNumber;
            subscriberToUpdate.MeterNumber = subscriber.MeterNumber;
            subscriberToUpdate.Amperage = subscriber.Amperage;

            await _context.SaveChangesAsync();
        }
    }
}
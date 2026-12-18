using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public class TariffService : ITariffService
    {
        private readonly AppDbContext _context;
        public TariffService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Tariff>> GetActiveTariffsAsync(int ownerId)
        {
            return await _context.Tariffs
                .Where(t => t.OwnerId == ownerId && t.IsActive)
                .OrderBy(t => t.Amperage)
                .ToListAsync();
        }

        public async Task SaveTariffAsync(CreateTariffDto dto, int ownerId)
        {

            var currentActive = await _context.Tariffs.FirstOrDefaultAsync(t => t.OwnerId == ownerId && t.IsActive);
            decimal globalRate = currentActive?.RatePerKwh ?? dto.RatePerKwh;

            var existing = await _context.Tariffs
                .FirstOrDefaultAsync(t => t.OwnerId == ownerId && t.Amperage == dto.Amperage && t.IsActive);

            if (existing != null)
            {
                existing.IsActive = false;
            }

            var newTariff = new Tariff
            {
                OwnerId = ownerId,
                Amperage = dto.Amperage,
                RatePerKwh = globalRate, 
                FixedFee = dto.FixedFee,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tariffs.Add(newTariff);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateGlobalRateAsync(decimal newRate, int ownerId)
        {
            var activeTariffs = await _context.Tariffs.Where(t => t.OwnerId == ownerId && t.IsActive).ToListAsync();
            foreach (var tariff in activeTariffs)
            {
                tariff.RatePerKwh = newRate;
            }
            await _context.SaveChangesAsync();
        }
    }
   }


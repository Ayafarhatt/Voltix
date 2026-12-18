using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface ITariffService
    {
        Task<List<Tariff>> GetActiveTariffsAsync(int ownerId);
        Task SaveTariffAsync(CreateTariffDto dto, int ownerId);
        Task UpdateGlobalRateAsync(decimal newRate, int ownerId);
    }
}

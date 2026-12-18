using Voltix.DTO;
using Voltix.Model;

namespace Voltix.Services
{
    public interface IDeviceKeyService
    {
        // Owner: byeb3at key jdid la moushtarik men 3ando (el adim byebtel fawran). El plain key byetraja3 marra wahde.
        Task<string> GenerateAsync(int ownerId, int subscriberId);

        Task<DeviceKeyStatusDto> GetStatusAsync(int ownerId, int subscriberId);

        // ESP32: null = ay sabab (meter gher mawjoud, gher active, key ghalat, ma fi key). Nafs el jawab dayman.
        Task<Subscriber?> AuthenticateAsync(string? meterNumber, string? key);
    }
}

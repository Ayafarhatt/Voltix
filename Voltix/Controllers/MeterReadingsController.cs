using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.DTO;
using Voltix.Model;
using Voltix.Services;

namespace Voltix.Controllers
{

     [ApiController]
     [Route("api/[controller]")]
     public class MeterReadingsController:ControllerBase
     {
        private readonly AppDbContext _context;
        private readonly IUsageAlertService _usageAlerts;
        private readonly IRealtimeNotifier _notifier;
        private readonly IDeviceKeyService _deviceKeys;
        private readonly DevicePushRateLimiter _meterLimiter;
        public MeterReadingsController(
            AppDbContext context,
            IUsageAlertService usageAlerts,
            IRealtimeNotifier notifier,
            IDeviceKeyService deviceKeys,
            DevicePushRateLimiter meterLimiter)
        {
            _context = context;
            _usageAlerts = usageAlerts;
            _notifier = notifier;
            _deviceKeys = deviceKeys;
            _meterLimiter = meterLimiter;
        }
        [HttpPost("push")]
        [EnableRateLimiting("DevicePushIp")]
        public async Task<IActionResult> PushReading([FromBody] ArduinoReadingDto dto)
        {
            // Key ghalat, meter gher mawjoud/gher active, aw ma fi key: nafs el jawab, la ma yetkashaf raqm meter
            var subscriber = await _deviceKeys.AuthenticateAsync(dto.MeterNumber, dto.ApiKey);
            if (subscriber == null)
            {
                return Unauthorized(new { message = "Invalid device credentials." });
            }

            // Bas ba3d ma el key yetsha77a2: ma 7ada ye2dar yqafel jehez ghayro
            if (!_meterLimiter.TryAcquire(subscriber.MeterNumber, out var retryAfter))
            {
                Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
                return StatusCode(StatusCodes.Status429TooManyRequests, new { message = "Too many requests for this meter." });
            }

            var lastReading = await _context.MeterReadings
                .Where(r => r.SubscriberId == subscriber.Id)
                .OrderByDescending(r => r.ReadingDate)
                .FirstOrDefaultAsync();
            double previousValue=lastReading!=null? lastReading.CurrentReading : 0;
            if(dto.CurrentReading < previousValue)
            {
                return BadRequest(new { message = "Current reading cannot be less than the previous reading." });
            }
            var newReading = new MeterReading
            {
                SubscriberId = subscriber.Id,
                PreviousReading = previousValue,
                CurrentReading = dto.CurrentReading,
                ReadingDate = DateTime.UtcNow,
                IsAutomated = true
            };
            await _context.MeterReadings.AddAsync(newReading);
            await _context.SaveChangesAsync();

            // El live "bonus": SafeSendAsync byebla3 ay khata2, fa el request ma byefshal
            await _notifier.ReadingAddedAsync(subscriber.OwnerId, subscriber.Id);

            // CheckAsync ma byerma exception, fa el reading elli etsajjal ma byt2athar
            await _usageAlerts.CheckAsync(newReading);

            return Ok(new
            {
                message = "Reading saved successfully from IoT Device!",
                subscriberName = $"{subscriber.FirstName} {subscriber.LastName}",
                consumption = newReading.Consumption
            }

                );
        }

     }

}

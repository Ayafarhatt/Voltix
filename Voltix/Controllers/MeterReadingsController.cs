using Microsoft.AspNetCore.Mvc;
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
        private const string API_KEY = "Voltix-Secret-Key-2026";
        public MeterReadingsController(AppDbContext context, IUsageAlertService usageAlerts, IRealtimeNotifier notifier)
        {
            _context = context;
            _usageAlerts = usageAlerts;
            _notifier = notifier;
        }
        [HttpPost("push")]
        public async Task<IActionResult> PushReading([FromBody] ArduinoReadingDto dto)
        {
            if(dto.ApiKey != API_KEY)
            {
                return Unauthorized(new { message = "Invalid API Key." });
            }
            var subscriber=await _context.Subscribers.FirstOrDefaultAsync(s => s.MeterNumber == dto.MeterNumber && s.isActive);
            if (subscriber == null) {
                return NotFound(new { message = "Active subscriber with this meter number was not found." });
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

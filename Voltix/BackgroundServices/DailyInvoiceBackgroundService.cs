using Microsoft.EntityFrameworkCore;
using Voltix.Data;
using Voltix.Services;

namespace Voltix.BackgroundServices
{
    public class DailyInvoiceBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DailyInvoiceBackgroundService> _logger;

        public DailyInvoiceBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<DailyInvoiceBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.Now;

                if (now.Hour == 0 && now.Minute == 5)
                {
                    _logger.LogInformation("Checking for daily due subscriber invoices...");

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var invoiceService = scope.ServiceProvider.GetRequiredService<IInvoiceService>();
                        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                        var ownerIds = await context.Owners
                            .Select(o => o.Id)
                            .ToListAsync(stoppingToken);

                        foreach (var ownerId in ownerIds)
                        {
                            try
                            {
                                var invoices = await invoiceService.GenerateDailyDueInvoiceAsync(ownerId);

                                _logger.LogInformation($"Successfully generated {invoices.Count} due invoices for owner {ownerId}.");
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError(ex, $"Failed to generate daily invoices for owner {ownerId}.");
                            }
                        }
                    }

                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }


                await Task.Delay(TimeSpan.FromMinutes(30), stoppingToken);
            }
        }
    }
}


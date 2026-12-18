using Voltix.Model;

namespace Voltix.DTO
{
    public class SubscriberDashboardDto
    {
        public string FullName { get; set; } = string.Empty;
        public string MeterNumber { get; set; } = string.Empty;
        public double Amperage { get; set; }
        public string GeneratorName { get; set; } = string.Empty;
        public DateTime SubscriptionStartDate { get; set; }

        public int UnpaidCount { get; set; }
        public decimal UnpaidTotal { get; set; }

        public Invoice? LastInvoice { get; set; }
        public MeterReading? LastReading { get; set; }
    }
}
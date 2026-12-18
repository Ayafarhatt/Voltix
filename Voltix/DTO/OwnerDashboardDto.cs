namespace Voltix.DTO
{
    public class OwnerDashboardDto
    {
        public int ActiveSubscribers { get; set; }
        public decimal KwhThisMonth { get; set; }
        public decimal CollectedThisMonth { get; set; }

        public decimal OutstandingAmount { get; set; }
        public int OutstandingCount { get; set; }

      
        public ReadingChartDto UsageChart { get; set; } = new();

        public List<DebtorDto> TopDebtors { get; set; } = new();
        public List<SilentMeterDto> SilentMeters { get; set; } = new();
        public List<UnusualUsageDto> UnusualUsage { get; set; } = new();
    }

    public class DebtorDto
    {
        public int SubscriberId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MeterNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int InvoiceCount { get; set; }
    }

    public class UnusualUsageDto
    {
        public int Id { get; set; }
        public int SubscriberId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MeterNumber { get; set; } = string.Empty;
        public decimal Ratio { get; set; }
        public decimal UsedKwh { get; set; }
        public decimal ExpectedKwh { get; set; }
        public DateTime CreatedAt { get; set; }   // UTC
        public DateTime? ReviewedByOwnerAt { get; set; }   // UTC

        public bool IsReviewed => ReviewedByOwnerAt != null;
    }

    public class SilentMeterDto
    {
        public int SubscriberId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string MeterNumber { get; set; } = string.Empty;
        public DateTime? LastReadingAt { get; set; }   // null = ma 3ando ayya reading
    }
}
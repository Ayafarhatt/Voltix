using Voltix.Model;

namespace Voltix.DTO
{
    public enum BillFilter
    {
        All = 0,
        Unpaid = 1,
        Paid = 2
    }

    // Satr wehad bel lista
    public class BillListItemDto
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime IssueDate { get; set; }
        public decimal TotalKwhUsed { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsPaid { get; set; }
        public decimal AmountPaid { get; set; }

        // El baqi (cash aw daf3 kemel => sifr)
        public decimal Remaining => IsPaid ? 0 : Math.Max(0, TotalAmount - AmountPaid);
    }

    // Safhet el tafsil: kell chi bel lista + ziyede
    public class BillDetailsDto : BillListItemDto
    {
        public string MeterNumber { get; set; } = string.Empty;
        public decimal StartKwh { get; set; }
        public decimal EndKwh { get; set; }
        public decimal RatePerKwh { get; set; }
        public decimal FixedFee { get; set; }
        public double TariffAmperage { get; set; }
        public DateTime? PaymentDate { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public List<BillPaymentDto> Payments { get; set; } = new();
    }

    public class ReadingListItemDto
    {
        public DateTime ReadingDate { get; set; }
        public double PreviousReading { get; set; }
        public double CurrentReading { get; set; }
        public double Consumption { get; set; }
        public bool IsAutomated { get; set; }
    }

    // Wi3e 3am (reusable) la ay lista fiha paging
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
        public bool HasPrevious => Page > 1;
        public bool HasNext => Page < TotalPages;
    }
}

public class ReadingChartDto
{
    public List<string> Labels { get; set; } = new();
    public List<double> Consumption { get; set; } = new();   
    public List<double> Reading { get; set; } = new();      
}
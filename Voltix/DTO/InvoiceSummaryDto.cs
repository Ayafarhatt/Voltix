namespace Voltix.DTO
{
    public class InvoiceSummaryDto
    {
        public int InvoiceId { get; set; }
        public string SubscriberName { get; set; } = string.Empty;
        public string MeterNumber { get; set; } = string.Empty;
        public double TotalKwhUsed { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime IssueDate { get; set; }
    }
}

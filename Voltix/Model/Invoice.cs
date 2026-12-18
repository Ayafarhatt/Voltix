using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Voltix.Model
{
    public class Invoice
    {
        [Key]
        public int Id { get; set; }
        public int? SubscriberId { get; set; }

        [ForeignKey(nameof(SubscriberId))]
        public Subscriber? Subscriber { get; set; }
        [Required]
        [StringLength(100)]
        public string MeterNumber { get; set; } = string.Empty;

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal StartKwh { get; set; } 

        [Column(TypeName = "decimal(18,2)")]
        public decimal EndKwh { get; set; } 

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalKwhUsed { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } 

        public bool IsPaid { get; set; } = false;

        public DateTime IssueDate { get; set; } = DateTime.Now;

        public DateTime? PaymentDate { get; set; }

       
        public int TariffId { get; set; }

        [ForeignKey(nameof(TariffId))]
        public Tariff? Tariff { get; set; }
        public bool IsPublished { get; set; } = false;
        public DateTime? PublishedAt { get; set; }
        public PaymentMethod? PaymentMethod { get; set; }
        public string? TransactionReference { get; set; }

        // Majmou3 el daf3at elli tatbaqat (online); el cash byaadal IsPaid kemel
        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }

        // Concurrency: webhookayn 3ala nafs el fatoura ma byenjahou ma3 ba3d
        [Timestamp]
        public byte[]? RowVersion { get; set; }

        // El baqi 3ala el moushtarik (IsPaid = cash aw daf3 kemel => sifr)
        [NotMapped]
        public decimal Remaining => IsPaid ? 0 : Math.Max(0, TotalAmount - AmountPaid);
    }
}

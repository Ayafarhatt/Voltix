using System.ComponentModel.DataAnnotations.Schema;

namespace Voltix.Model
{
    public class UsageAlert
    {
        public int Id { get; set; }
        public int SubscriberId { get; set; }
        public Subscriber Subscriber { get; set; } = default!;
        public int OwnerId { get; set; }

        // UTC, mitl el readings
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UsedKwh { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExpectedKwh { get; set; }

        [Column(TypeName = "decimal(9,1)")]
        public decimal Ratio { get; set; }

        // El moushtarik dagat "Got it": ma yeb2a yeshufo (el owner lesa byeshufo)
        public DateTime? DismissedBySubscriberAt { get; set; }   // UTC

        // El owner dagat "Reviewed": byeb2a dimmed bel dashboard taba3o
        public DateTime? ReviewedByOwnerAt { get; set; }         // UTC
    }
}

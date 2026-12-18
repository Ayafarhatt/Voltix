using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Voltix.Model
{
    public class Tariff
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public double Amperage { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RatePerKwh { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal FixedFee { get; set; } = 0; 

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int OwnerId { get; set; }
    }
}

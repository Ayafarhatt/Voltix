using System.ComponentModel.DataAnnotations;

namespace Voltix.DTO
{
    public class CreateTariffDto
    {
        [Required(ErrorMessage = "Amperage capacity is required.")]
        [Range(1, 500, ErrorMessage = "Amperage must be between 1 and 500.")]
        public double Amperage { get; set; }

        [Required(ErrorMessage = "Rate per kWh is required.")]
        [Range(0, 100, ErrorMessage = "Rate per kWh must be a positive value.")]
        public decimal RatePerKwh { get; set; }

        [Required(ErrorMessage = "Fixed fee is required.")]
        [Range(0, 1000, ErrorMessage = "Fixed fee must be a positive value.")]
        public decimal FixedFee { get; set; }
    }
}

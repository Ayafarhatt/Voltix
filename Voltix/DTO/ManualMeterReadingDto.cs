using System.ComponentModel.DataAnnotations;

namespace Voltix.DTO
{
    public class ManualMeterReadingDto
    {
        [Required(ErrorMessage = "Meter number is required.")]
        public string MeterNumber { get; set; }
        [Required(ErrorMessage = "Current reading is required.")]
        public double CurrentReading { get; set; }
     
    }
}

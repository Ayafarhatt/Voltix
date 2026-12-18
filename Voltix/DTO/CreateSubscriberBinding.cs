using System.ComponentModel.DataAnnotations;

namespace Voltix.DTO
{
    public class CreateSubscriberBinding
    {
        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Father's name is required.")]
        public string FatherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "The Phone Number is required.")]
        [MinLength(8)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "The Meter Number is required.")]
        public string MeterNumber { get; set; } = string.Empty;
        [Required(ErrorMessage = "Amperage is required.")]
        [Range(2.5, 100.0, ErrorMessage = "Amperage must be between 2.5 and 100.0.")]
        public double Amperage { get; set; } = 5.0;
    }
}

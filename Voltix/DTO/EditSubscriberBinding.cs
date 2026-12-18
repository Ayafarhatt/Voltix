using System.ComponentModel.DataAnnotations;

namespace Voltix.DTO
{
    public class EditSubscriberBinding
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Father's name is required.")]
        public string FatherName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Meter number is required.")]
        public string MeterNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Amperage is required.")]
        [Range(0.5, 100.0, ErrorMessage = "Amperage must be between 0.5 and 100.")]
        public double Amperage { get; set; }
    }
}

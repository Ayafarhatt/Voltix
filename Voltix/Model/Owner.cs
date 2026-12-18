using System.ComponentModel.DataAnnotations;

namespace Voltix.Model
{
    public class Owner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username Required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Required")]
        [EmailAddress(ErrorMessage = "The Email format not valid")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password Required")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "The Generator Name is Required")]
        public string GeneratorName { get; set; } = string.Empty;

        
        public List<Subscriber> Subscribers { get; set; } = new();
    }
}

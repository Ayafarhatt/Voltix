using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Voltix.Model
{
    [Index(nameof(Email), IsUnique = true)]
    public class Subscriber
    {
        public int Id { get; set; }
        [Required]
        public int OwnerId { get; set; }
        public Owner? Owner { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string FatherName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string MeterNumber { get; set; } = string.Empty;
        public DateTime SubscriptionStartDate { get; set; } = DateTime.Now;
        public double Amperage { get; set; }
        public bool isActive { get; set; } = true;
        public PaymentMethod PreffedPaymentMethod { get; set; } = PaymentMethod.CashToCollector;

        [EmailAddress]
        [StringLength(256)]
        public string? Email { get; set; }

        public string? PasswordHash { get; set; }

        // Key el jehez (ESP32): bas el hash (SHA-256) w awwal 4 hrouf lal ta3rif. El plain key ma byetkhazzan abadan.
        [MaxLength(32)]
        public byte[]? DeviceKeyHash { get; set; }

        [StringLength(8)]
        public string? DeviceKeyHint { get; set; }

        public DateTime? DeviceKeyCreatedAt { get; set; }   // UTC
    }
}

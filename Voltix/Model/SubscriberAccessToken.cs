using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Voltix.Model
{
    [Index(nameof(TokenHash), IsUnique = true)]
    public class SubscriberAccessToken
    {
        public int Id { get; set; }

        [Required]
        public int SubscriberId { get; set; }
        public Subscriber? Subscriber { get; set; }

        [Required]
        [StringLength(64)]
        public string TokenHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public DateTime? UsedAt { get; set; }
        public DateTime? RevokedAt { get; set; }
    }
}

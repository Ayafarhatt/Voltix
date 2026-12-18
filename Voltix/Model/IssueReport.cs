using System.ComponentModel.DataAnnotations;

namespace Voltix.Model
{
    public enum IssueStatus
    {
        Open = 0,
        Seen = 1,
        Resolved = 2
    }

    public class IssueReport
    {
        public int Id { get; set; }

        public int SubscriberId { get; set; }
        public Subscriber? Subscriber { get; set; }

        public int OwnerId { get; set; }

        [Required, StringLength(120)]
        public string Subject { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        public IssueStatus Status { get; set; } = IssueStatus.Open;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [StringLength(1000)]
        public string? OwnerReply { get; set; }
        public DateTime? RepliedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
    }
}
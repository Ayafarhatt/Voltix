using System.ComponentModel.DataAnnotations;
using Voltix.Model;

namespace Voltix.DTO
{
    public class CreateAnnouncementDto
    {
        [Required(ErrorMessage = "Please add a title."), StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please write the message."), StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public AnnouncementKind Kind { get; set; } = AnnouncementKind.Info;
    }

    public class ReportIssueDto
    {
        [Required(ErrorMessage = "Please give your report a short title."), StringLength(120)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please describe the problem."), StringLength(2000)]
        public string Message { get; set; } = string.Empty;
    }

    public enum IssueFilter
    {
        Open = 0,
        Resolved = 1,
        All = 2
    }

    public class IssueListItemDto
    {
        public int Id { get; set; }
        public string SubscriberName { get; set; } = string.Empty;
        public string MeterNumber { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public IssueStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? OwnerReply { get; set; }
        public DateTime? RepliedAt { get; set; }
    }
}

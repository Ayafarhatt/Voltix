using System.ComponentModel.DataAnnotations;

namespace Voltix.Model
{
    public enum AnnouncementKind
    {
        Info = 0,
        Maintenance = 1,
        Outage = 2
    }

    public class Announcement
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        public string Message { get; set; } = string.Empty;

        public AnnouncementKind Kind { get; set; } = AnnouncementKind.Info;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // null = lessa shaghghal (byezhar lal moushtarikin)
        public DateTime? ResolvedAt { get; set; }
    }

    // Shwayyet helpers la ykoun el lawn w el icon bi makan wehde
    public static class AnnouncementKindExtensions
    {
        public static string CssClass(this AnnouncementKind kind) => kind switch
        {
            AnnouncementKind.Outage => "vx-notice--outage",
            AnnouncementKind.Maintenance => "vx-notice--maintenance",
            _ => "vx-notice--info"
        };

        public static string Icon(this AnnouncementKind kind) => kind switch
        {
            AnnouncementKind.Outage => "bi-exclamation-octagon-fill",
            AnnouncementKind.Maintenance => "bi-tools",
            _ => "bi-info-circle-fill"
        };

        public static string Label(this AnnouncementKind kind) => kind switch
        {
            AnnouncementKind.Outage => "Outage",
            AnnouncementKind.Maintenance => "Maintenance",
            _ => "Info"
        };
    }
}
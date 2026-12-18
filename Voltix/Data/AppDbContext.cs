using Microsoft.EntityFrameworkCore;
using Voltix.Model;

namespace Voltix.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Owner> Owners { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<MeterReading> MeterReadings { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<SubscriberAccessToken> SubscriberAccessTokens { get; set; }
        public DbSet<Tariff> Tariffs { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<IssueReport> IssueReports { get; set; }
        public DbSet<UsageAlert> UsageAlerts { get; set; }
        public DbSet<Payment> Payments { get; set; }
    }
}

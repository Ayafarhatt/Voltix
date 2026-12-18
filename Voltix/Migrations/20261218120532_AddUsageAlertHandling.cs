using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltix.Migrations
{
    /// <inheritdoc />
    public partial class AddUsageAlertHandling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DismissedBySubscriberAt",
                table: "UsageAlerts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewedByOwnerAt",
                table: "UsageAlerts",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DismissedBySubscriberAt",
                table: "UsageAlerts");

            migrationBuilder.DropColumn(
                name: "ReviewedByOwnerAt",
                table: "UsageAlerts");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltix.Migrations
{
    /// <inheritdoc />
    public partial class AddDeviceKeyToSubscriber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeviceKeyCreatedAt",
                table: "Subscribers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "DeviceKeyHash",
                table: "Subscribers",
                type: "varbinary(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeviceKeyHint",
                table: "Subscribers",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeviceKeyCreatedAt",
                table: "Subscribers");

            migrationBuilder.DropColumn(
                name: "DeviceKeyHash",
                table: "Subscribers");

            migrationBuilder.DropColumn(
                name: "DeviceKeyHint",
                table: "Subscribers");
        }
    }
}

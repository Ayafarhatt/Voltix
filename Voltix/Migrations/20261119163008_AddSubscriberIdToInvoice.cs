using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltix.Migrations
{
    /// <inheritdoc />
    public partial class AddSubscriberIdToInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubscriberId",
                table: "Invoices",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE i SET i.SubscriberId = s.Id
                FROM Invoices i
                CROSS APPLY (
                    SELECT TOP 1 Id FROM Subscribers
                    WHERE MeterNumber = i.MeterNumber
                    ORDER BY isActive DESC, Id DESC
                ) s
                WHERE i.SubscriberId IS NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_SubscriberId",
                table: "Invoices",
                column: "SubscriberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Subscribers_SubscriberId",
                table: "Invoices",
                column: "SubscriberId",
                principalTable: "Subscribers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Subscribers_SubscriberId",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_SubscriberId",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "SubscriberId",
                table: "Invoices");
        }
    }
}
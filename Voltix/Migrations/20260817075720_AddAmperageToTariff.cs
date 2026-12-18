using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltix.Migrations
{
    /// <inheritdoc />
    public partial class AddAmperageToTariff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Amperage",
                table: "Tariffs",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amperage",
                table: "Tariffs");
        }
    }
}

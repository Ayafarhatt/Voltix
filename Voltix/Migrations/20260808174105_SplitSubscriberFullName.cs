using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltix.Migrations
{
    /// <inheritdoc />
    public partial class SplitSubscriberFullName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "Subscribers",
                newName: "LastName");

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                table: "Subscribers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Subscribers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FatherName",
                table: "Subscribers");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Subscribers");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "Subscribers",
                newName: "FullName");
        }
    }
}

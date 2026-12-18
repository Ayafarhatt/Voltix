using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voltix.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnerIdToSubscriberAndTariff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Tariffs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "OwnerId",
                table: "Subscribers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneratorName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Subscribers_OwnerId",
                table: "Subscribers",
                column: "OwnerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Subscribers_Owners_OwnerId",
                table: "Subscribers",
                column: "OwnerId",
                principalTable: "Owners",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Subscribers_Owners_OwnerId",
                table: "Subscribers");

            migrationBuilder.DropTable(
                name: "Owners");

            migrationBuilder.DropIndex(
                name: "IX_Subscribers_OwnerId",
                table: "Subscribers");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Tariffs");

            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Subscribers");
        }
    }
}

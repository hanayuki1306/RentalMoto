using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentalMoto.Migrations
{
    /// <inheritdoc />
    public partial class AddRentalType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RentalType",
                table: "RentalRequests",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "DAILY");

            migrationBuilder.AddColumn<string>(
                name: "RentalType",
                table: "RentalContracts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "DAILY");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RentalType",
                table: "RentalRequests");

            migrationBuilder.DropColumn(
                name: "RentalType",
                table: "RentalContracts");
        }
    }
}

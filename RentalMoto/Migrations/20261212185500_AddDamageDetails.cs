using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentalMoto.Migrations
{
    /// <inheritdoc />
    public partial class AddDamageDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "StatusNote",
                table: "Vehicles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DamageReason",
                table: "RentalContracts",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostReturnVehicleStatus",
                table: "RentalContracts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StatusNote",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "DamageReason",
                table: "RentalContracts");

            migrationBuilder.DropColumn(
                name: "PostReturnVehicleStatus",
                table: "RentalContracts");
        }
    }
}

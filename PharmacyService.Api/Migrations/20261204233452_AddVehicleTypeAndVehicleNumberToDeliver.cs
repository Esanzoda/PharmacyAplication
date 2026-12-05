using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PharmacyService.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddVehicleTypeAndVehicleNumberToDeliver : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliverEntity_VehicleNumber",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeliverEntity_VehicleType",
                table: "Users",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliverEntity_VehicleNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "DeliverEntity_VehicleType",
                table: "Users");
        }
    }
}

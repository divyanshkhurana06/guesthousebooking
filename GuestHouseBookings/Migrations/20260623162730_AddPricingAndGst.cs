using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuestHouseBookings.Migrations
{
    /// <inheritdoc />
    public partial class AddPricingAndGst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PricePerNight",
                table: "Rooms",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseAmount",
                table: "Bookings",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "GstAmount",
                table: "Bookings",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalAmount",
                table: "Bookings",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_GuestHouseId",
                table: "Rooms",
                column: "GuestHouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_GuestHouses_GuestHouseId",
                table: "Rooms",
                column: "GuestHouseId",
                principalTable: "GuestHouses",
                principalColumn: "GuestHouseId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_GuestHouses_GuestHouseId",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_GuestHouseId",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "PricePerNight",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "BaseAmount",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "GstAmount",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "TotalAmount",
                table: "Bookings");
        }
    }
}

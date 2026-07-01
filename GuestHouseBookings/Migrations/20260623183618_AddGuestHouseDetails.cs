using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuestHouseBookings.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestHouseDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CheckInTime",
                table: "GuestHouses",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CheckOutTime",
                table: "GuestHouses",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "GuestHouses",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Facilities",
                table: "GuestHouses",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullAddress",
                table: "GuestHouses",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckInTime",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "CheckOutTime",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "Facilities",
                table: "GuestHouses");

            migrationBuilder.DropColumn(
                name: "FullAddress",
                table: "GuestHouses");
        }
    }
}

using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MeetingRoomBooking.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261223100211_AddBookingRequesterFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Purpose",
            table: "Bookings",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "RequesterEmail",
            table: "Bookings",
            type: "TEXT",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "RequesterName",
            table: "Bookings",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Purpose",
            table: "Bookings");

        migrationBuilder.DropColumn(
            name: "RequesterEmail",
            table: "Bookings");

        migrationBuilder.DropColumn(
            name: "RequesterName",
            table: "Bookings");
    }
}

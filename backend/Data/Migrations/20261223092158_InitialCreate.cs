using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MeetingRoomBooking.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261223092158_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Rooms",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RoomId = table.Column<string>(type: "TEXT", nullable: false),
                RoomName = table.Column<string>(type: "TEXT", nullable: false),
                Location = table.Column<string>(type: "TEXT", nullable: false),
                Capacity = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rooms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "RoomFacilities",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RoomId = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomFacilities", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoomFacilities_Rooms_RoomId",
                    column: x => x.RoomId,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Rooms",
            columns: new[] { "Id", "Capacity", "Location", "RoomId", "RoomName" },
            values: new object[,]
            {
                { 1, 4, "Floor 1", "R001", "Orchid" },
                { 2, 6, "Floor 1", "R002", "Jasmine" },
                { 3, 8, "Floor 2", "R003", "Lavender" },
                { 4, 10, "Floor 2", "R004", "Lotus" },
                { 5, 12, "Floor 3", "R005", "Tulip" }
            });

        migrationBuilder.InsertData(
            table: "RoomFacilities",
            columns: new[] { "Id", "Name", "RoomId" },
            values: new object[,]
            {
                { 1, "Whiteboard", 1 },
                { 2, "Whiteboard", 2 },
                { 3, "Video Conferencing", 2 },
                { 4, "Video Conferencing", 3 },
                { 5, "Whiteboard", 4 },
                { 6, "Video Conferencing", 4 },
                { 7, "Display", 4 },
                { 8, "Video Conferencing", 5 },
                { 9, "Display", 5 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_RoomFacilities_RoomId",
            table: "RoomFacilities",
            column: "RoomId");

        migrationBuilder.CreateIndex(
            name: "IX_Rooms_RoomId",
            table: "Rooms",
            column: "RoomId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "RoomFacilities");

        migrationBuilder.DropTable(
            name: "Rooms");
    }
}

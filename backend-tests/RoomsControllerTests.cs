using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Controllers;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dtos;

namespace MeetingRoomBooking.Api.Tests;

public class RoomsControllerTests
{
    private static AppDbContext NewSeededContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    [Fact]
    public async Task GetRooms_WithNoFilters_ReturnsAllRooms()
    {
        await using var db = NewSeededContext(nameof(GetRooms_WithNoFilters_ReturnsAllRooms));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRooms(null, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsAssignableFrom<IEnumerable<RoomSummaryDto>>(ok.Value);
        Assert.Equal(5, rooms.Count());
    }

    [Fact]
    public async Task GetRooms_OnEmptyCatalog_ReturnsEmptyListNotError()
    {
        await using var db = NewSeededContext(nameof(GetRooms_OnEmptyCatalog_ReturnsEmptyListNotError));
        db.RoomFacilities.RemoveRange(db.RoomFacilities);
        db.Rooms.RemoveRange(db.Rooms);
        await db.SaveChangesAsync();
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRooms(null, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsAssignableFrom<IEnumerable<RoomSummaryDto>>(ok.Value);
        Assert.Empty(rooms);
    }

    [Fact]
    public async Task GetRooms_FilteredByExistingLocation_ReturnsOnlyMatchingRooms()
    {
        await using var db = NewSeededContext(nameof(GetRooms_FilteredByExistingLocation_ReturnsOnlyMatchingRooms));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRooms("Floor 1", null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsAssignableFrom<IEnumerable<RoomSummaryDto>>(ok.Value).ToList();
        Assert.Equal(2, rooms.Count);
        Assert.All(rooms, r => Assert.Equal("Floor 1", r.Location));
    }

    [Fact]
    public async Task GetRooms_FilteredByLocationWithNoRooms_ReturnsEmptyListNotError()
    {
        await using var db = NewSeededContext(nameof(GetRooms_FilteredByLocationWithNoRooms_ReturnsEmptyListNotError));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRooms("Floor 99", null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsAssignableFrom<IEnumerable<RoomSummaryDto>>(ok.Value);
        Assert.Empty(rooms);
    }

    [Fact]
    public async Task GetRooms_FilteredByMinCapacity_ReturnsOnlyRoomsAtOrAboveCapacity()
    {
        await using var db = NewSeededContext(nameof(GetRooms_FilteredByMinCapacity_ReturnsOnlyRoomsAtOrAboveCapacity));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRooms(null, 8);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsAssignableFrom<IEnumerable<RoomSummaryDto>>(ok.Value).ToList();
        Assert.Equal(3, rooms.Count);
        Assert.All(rooms, r => Assert.True(r.Capacity >= 8));
    }

    [Fact]
    public async Task GetRooms_FilteredByLocationAndMinCapacity_CombinesBothFilters()
    {
        await using var db = NewSeededContext(nameof(GetRooms_FilteredByLocationAndMinCapacity_CombinesBothFilters));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRooms("Floor 2", 10);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsAssignableFrom<IEnumerable<RoomSummaryDto>>(ok.Value).ToList();
        var room = Assert.Single(rooms);
        Assert.Equal("R004", room.RoomId);
    }

    [Fact]
    public async Task GetRooms_RoomWithMultipleFacilities_ReturnsThemAsSeparateListItems()
    {
        await using var db = NewSeededContext(nameof(GetRooms_RoomWithMultipleFacilities_ReturnsThemAsSeparateListItems));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRooms(null, null);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var rooms = Assert.IsAssignableFrom<IEnumerable<RoomSummaryDto>>(ok.Value).ToList();
        var jasmine = rooms.Single(r => r.RoomId == "R002");
        Assert.Equal(2, jasmine.Facilities.Count);
        Assert.Contains("Whiteboard", jasmine.Facilities);
        Assert.Contains("Video Conferencing", jasmine.Facilities);
    }

    [Fact]
    public async Task GetRoomDetail_RoomExists_ReturnsFullDetail()
    {
        await using var db = NewSeededContext(nameof(GetRoomDetail_RoomExists_ReturnsFullDetail));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRoomDetail("R001");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var room = Assert.IsType<RoomDetailDto>(ok.Value);
        Assert.Equal("Orchid", room.RoomName);
        Assert.Equal("Floor 1", room.Location);
        Assert.Equal(4, room.Capacity);
        Assert.Equal(["Whiteboard"], room.Facilities);
    }

    [Fact]
    public async Task GetRoomDetail_RoomDoesNotExist_ReturnsNotFoundWithNoInternalDetail()
    {
        await using var db = NewSeededContext(nameof(GetRoomDetail_RoomDoesNotExist_ReturnsNotFoundWithNoInternalDetail));
        var sut = new RoomsController(db, TimeProvider.System);

        var result = await sut.GetRoomDetail("R999");

        var notFound = Assert.IsType<NotFoundResult>(result.Result);
        Assert.Equal(404, notFound.StatusCode);
    }
}

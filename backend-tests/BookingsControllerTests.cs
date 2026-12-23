using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Controllers;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dtos;

namespace MeetingRoomBooking.Api.Tests;

// Uses a real SQLite connection (see BookingCreateTests) since BookingsController delegates to
// AppDbContext.TryCreateBookingAsync, which needs real transaction semantics.
public class BookingsControllerTests : IDisposable
{
    private readonly SqliteConnection keepAliveConnection;
    private readonly string connectionString;
    private static readonly TimeProvider Clock = new FixedTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    public BookingsControllerTests()
    {
        var dbName = $"bookings-controller-tests-{Guid.NewGuid():N}";
        connectionString = $"Data Source=file:{dbName}?mode=memory&cache=shared";
        keepAliveConnection = new SqliteConnection(connectionString);
        keepAliveConnection.Open();

        using var migrateContext = NewContext();
        migrateContext.Database.Migrate();
    }

    public void Dispose() => keepAliveConnection.Dispose();

    private AppDbContext NewContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .Options;
        return new AppDbContext(options);
    }

    private static CreateBookingRequestDto ValidRequest(string roomId = "R001") => new(
        roomId,
        "Jane Doe",
        "jane@example.com",
        "Team sync",
        new DateOnly(2026, 1, 10),
        new TimeOnly(9, 0),
        new TimeOnly(10, 0));

    [Fact]
    public async Task CreateBooking_ValidRequestForFreeWindow_ReturnsCreated()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var result = await sut.CreateBooking(ValidRequest());

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        var dto = Assert.IsType<BookingDto>(created.Value);
        Assert.Equal("R001", dto.RoomId);
        Assert.Equal("Jane Doe", dto.RequesterName);
    }

    [Fact]
    public async Task CreateBooking_OverlappingWindow_ReturnsConflictWithTimeRangeOnly()
    {
        using var seedDb = NewContext();
        var seedController = new BookingsController(seedDb, Clock);
        await seedController.CreateBooking(ValidRequest());

        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var overlapping = ValidRequest() with { StartTime = new TimeOnly(9, 30), EndTime = new TimeOnly(10, 30) };

        var result = await sut.CreateBooking(overlapping);

        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
        var conflict = Assert.IsType<AvailabilityConflictDto>(conflictResult.Value);
        Assert.Equal(new DateTime(2026, 1, 10, 9, 0, 0), conflict.StartTime);
        Assert.Equal(new DateTime(2026, 1, 10, 10, 0, 0), conflict.EndTime);
    }

    [Fact]
    public async Task CreateBooking_EmptyRequesterName_ReturnsBadRequest()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var invalid = ValidRequest() with { RequesterName = "" };

        var result = await sut.CreateBooking(invalid);

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task CreateBooking_InvalidRequesterEmail_ReturnsBadRequest()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var invalid = ValidRequest() with { RequesterEmail = "not-an-email" };

        var result = await sut.CreateBooking(invalid);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("email", (string)badRequest.Value!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateBooking_PastDate_ReturnsBadRequest()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var pastDated = ValidRequest() with { Date = new DateOnly(2025, 1, 1) };

        var result = await sut.CreateBooking(pastDated);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("past", (string)badRequest.Value!);
    }

    [Fact]
    public async Task CreateBooking_OutsideWorkingHours_ReturnsBadRequest()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var outsideHours = ValidRequest() with { StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(7, 0) };

        var result = await sut.CreateBooking(outsideHours);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("working hours", (string)badRequest.Value!);
    }

    [Fact]
    public async Task CreateBooking_NotAlignedToSlotGranularity_ReturnsBadRequest()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var misaligned = ValidRequest() with { StartTime = new TimeOnly(9, 10), EndTime = new TimeOnly(10, 0) };

        var result = await sut.CreateBooking(misaligned);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("30-minute slots", (string)badRequest.Value!);
    }

    [Fact]
    public async Task CreateBooking_BeyondAdvanceBookingWindow_ReturnsBadRequest()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var tooFarOut = ValidRequest() with { Date = new DateOnly(2026, 1, 1).AddDays(91) };

        var result = await sut.CreateBooking(tooFarOut);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("90 days", (string)badRequest.Value!);
    }

    [Fact]
    public async Task CreateBooking_UnknownRoom_ReturnsNotFound()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var result = await sut.CreateBooking(ValidRequest("R999"));

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task CreateBooking_AdjacentNonOverlappingWindow_ReturnsCreated()
    {
        using var seedDb = NewContext();
        var seedController = new BookingsController(seedDb, Clock);
        await seedController.CreateBooking(ValidRequest());

        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var adjacent = ValidRequest() with { StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(11, 0) };

        var result = await sut.CreateBooking(adjacent);

        Assert.IsType<CreatedAtActionResult>(result.Result);
    }
}

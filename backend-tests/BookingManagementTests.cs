using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Controllers;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dtos;

namespace MeetingRoomBooking.Api.Tests;

// Uses a real SQLite connection (see BookingCreateTests) since BookingsController delegates to
// AppDbContext.TryCreateBookingAsync for setup, which needs real transaction semantics.
public class BookingManagementTests : IDisposable
{
    private readonly SqliteConnection keepAliveConnection;
    private readonly string connectionString;
    private static readonly TimeProvider Clock = new FixedTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    public BookingManagementTests()
    {
        var dbName = $"booking-management-tests-{Guid.NewGuid():N}";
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

    private static CreateBookingRequestDto Request(string roomId, string email, TimeOnly start, TimeOnly end) => new(
        roomId,
        "Requester",
        email,
        "Purpose",
        new DateOnly(2026, 1, 10),
        start,
        end);

    private async Task<BookingDto> SeedBooking(string roomId, string email, TimeOnly start, TimeOnly end)
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);
        var result = await sut.CreateBooking(Request(roomId, email, start, end));
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        return Assert.IsType<BookingDto>(created.Value);
    }

    [Fact]
    public async Task GetBookings_EmployeeWithBookings_ReturnsThemOrderedByStartTime()
    {
        await SeedBooking("R001", "jane@example.com", new TimeOnly(13, 0), new TimeOnly(14, 0));
        await SeedBooking("R001", "jane@example.com", new TimeOnly(9, 0), new TimeOnly(10, 0));

        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var result = await sut.GetBookings("jane@example.com");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var bookings = Assert.IsAssignableFrom<IEnumerable<BookingSummaryDto>>(ok.Value).ToList();
        Assert.Equal(2, bookings.Count);
        Assert.Equal(new TimeOnly(9, 0), TimeOnly.FromDateTime(bookings[0].StartTime));
        Assert.Equal("R001", bookings[0].RoomId);
        Assert.Equal("Orchid", bookings[0].RoomName);
    }

    [Fact]
    public async Task GetBookings_EmployeeWithNoBookings_ReturnsEmptyListNotError()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var result = await sut.GetBookings("nobody@example.com");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var bookings = Assert.IsAssignableFrom<IEnumerable<BookingSummaryDto>>(ok.Value);
        Assert.Empty(bookings);
    }

    [Fact]
    public async Task GetBookings_OtherEmployeesBookingsAreNotIncluded()
    {
        await SeedBooking("R001", "jane@example.com", new TimeOnly(9, 0), new TimeOnly(10, 0));
        await SeedBooking("R002", "john@example.com", new TimeOnly(9, 0), new TimeOnly(10, 0));

        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var result = await sut.GetBookings("jane@example.com");

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var bookings = Assert.IsAssignableFrom<IEnumerable<BookingSummaryDto>>(ok.Value).ToList();
        var booking = Assert.Single(bookings);
        Assert.Equal("R001", booking.RoomId);
    }

    [Fact]
    public async Task CancelBooking_Owner_RemovesIt()
    {
        var created = await SeedBooking("R001", "jane@example.com", new TimeOnly(9, 0), new TimeOnly(10, 0));

        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var result = await sut.CancelBooking(created.Id, "jane@example.com");

        Assert.IsType<NoContentResult>(result);

        using var verifyDb = NewContext();
        var verifySut = new BookingsController(verifyDb, Clock);
        var remaining = await verifySut.GetBookings("jane@example.com");
        var ok = Assert.IsType<OkObjectResult>(remaining.Result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<BookingSummaryDto>>(ok.Value));
    }

    [Fact]
    public async Task CancelBooking_NonMatchingEmail_IsRejectedIndistinguishablyFromNotFound()
    {
        var created = await SeedBooking("R001", "jane@example.com", new TimeOnly(9, 0), new TimeOnly(10, 0));

        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var wrongEmailResult = await sut.CancelBooking(created.Id, "someone-else@example.com");
        var notFoundResult = await sut.CancelBooking(999999, "jane@example.com");

        Assert.IsType<NotFoundResult>(wrongEmailResult);
        Assert.IsType<NotFoundResult>(notFoundResult);
        Assert.Equal(
            ((NotFoundResult)wrongEmailResult).StatusCode,
            ((NotFoundResult)notFoundResult).StatusCode);

        using var verifyDb = NewContext();
        var verifySut = new BookingsController(verifyDb, Clock);
        var remaining = await verifySut.GetBookings("jane@example.com");
        var ok = Assert.IsType<OkObjectResult>(remaining.Result);
        Assert.Single(Assert.IsAssignableFrom<IEnumerable<BookingSummaryDto>>(ok.Value));
    }

    [Fact]
    public async Task CancelBooking_DoesNotExist_ReturnsNotFound()
    {
        using var db = NewContext();
        var sut = new BookingsController(db, Clock);

        var result = await sut.CancelBooking(999999, "jane@example.com");

        Assert.IsType<NotFoundResult>(result);
    }
}

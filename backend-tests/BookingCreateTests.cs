using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Tests;

// TryCreateBookingAsync relies on real SQLite transaction/locking semantics to close the
// check-then-write race, which the EF Core InMemory provider does not model at all
// (it throws on Database.BeginTransactionAsync). These tests use a real SQLite
// "shared cache, in-memory" database instead, with a dedicated connection kept open for
// the test's duration so the database isn't torn down between the separate connections
// each simulated "request" opens.
public class BookingCreateTests : IDisposable
{
    private readonly SqliteConnection keepAliveConnection;
    private readonly string connectionString;

    public BookingCreateTests()
    {
        var dbName = $"booking-create-tests-{Guid.NewGuid():N}";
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

    private static Booking NewBooking(int roomId, DateTime start, DateTime end) => new()
    {
        RoomId = roomId,
        StartTime = start,
        EndTime = end,
        RequesterName = "Test Requester",
        RequesterEmail = "test@example.com",
        Purpose = "Test meeting",
    };

    [Fact]
    public async Task TryCreateBookingAsync_FreeWindow_CreatesBooking()
    {
        using var db = NewContext();
        var booking = NewBooking(1, new DateTime(2026, 1, 10, 9, 0, 0), new DateTime(2026, 1, 10, 10, 0, 0));

        var (created, conflict) = await db.TryCreateBookingAsync(booking);

        Assert.NotNull(created);
        Assert.Null(conflict);
        Assert.True(created!.Id > 0);
    }

    [Fact]
    public async Task TryCreateBookingAsync_OverlappingExistingBooking_IsRejectedWithConflict()
    {
        using (var seed = NewContext())
        {
            var (created, _) = await seed.TryCreateBookingAsync(
                NewBooking(1, new DateTime(2026, 1, 11, 9, 0, 0), new DateTime(2026, 1, 11, 10, 0, 0)));
            Assert.NotNull(created);
        }

        using var db = NewContext();
        var (created2, conflict) = await db.TryCreateBookingAsync(
            NewBooking(1, new DateTime(2026, 1, 11, 9, 30, 0), new DateTime(2026, 1, 11, 10, 30, 0)));

        Assert.Null(created2);
        Assert.NotNull(conflict);
        Assert.Equal(new DateTime(2026, 1, 11, 9, 0, 0), conflict!.StartTime);
        Assert.Equal(new DateTime(2026, 1, 11, 10, 0, 0), conflict!.EndTime);
    }

    [Fact]
    public async Task TryCreateBookingAsync_AdjacentNonOverlappingWindow_IsAccepted()
    {
        using (var seed = NewContext())
        {
            var (created, _) = await seed.TryCreateBookingAsync(
                NewBooking(1, new DateTime(2026, 1, 12, 9, 0, 0), new DateTime(2026, 1, 12, 10, 0, 0)));
            Assert.NotNull(created);
        }

        using var db = NewContext();
        var (created2, conflict) = await db.TryCreateBookingAsync(
            NewBooking(1, new DateTime(2026, 1, 12, 10, 0, 0), new DateTime(2026, 1, 12, 11, 0, 0)));

        Assert.NotNull(created2);
        Assert.Null(conflict);
    }

    [Fact]
    public async Task TryCreateBookingAsync_TwoNearSimultaneousRequestsForSameWindow_ExactlyOneSucceeds()
    {
        var start = new DateTime(2026, 1, 13, 9, 0, 0);
        var end = new DateTime(2026, 1, 13, 10, 0, 0);

        using var dbA = NewContext();
        using var dbB = NewContext();

        var taskA = dbA.TryCreateBookingAsync(NewBooking(1, start, end));
        var taskB = dbB.TryCreateBookingAsync(NewBooking(1, start, end));

        var results = await Task.WhenAll(taskA, taskB);

        var successCount = results.Count(r => r.Created is not null);
        var conflictCount = results.Count(r => r.Conflict is not null);

        Assert.Equal(1, successCount);
        Assert.Equal(1, conflictCount);
    }
}

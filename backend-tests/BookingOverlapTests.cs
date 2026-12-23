using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Tests;

public class BookingOverlapTests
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
    public void HasOverlap_NoExistingBooking_ReturnsFalse()
    {
        using var db = NewSeededContext(nameof(HasOverlap_NoExistingBooking_ReturnsFalse));

        var result = db.HasOverlap(1, new DateTime(2026, 1, 10, 9, 0, 0), new DateTime(2026, 1, 10, 10, 0, 0));

        Assert.False(result);
    }

    [Fact]
    public void HasOverlap_OverlappingExistingBooking_ReturnsTrue()
    {
        using var db = NewSeededContext(nameof(HasOverlap_OverlappingExistingBooking_ReturnsTrue));
        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            StartTime = new DateTime(2026, 1, 10, 9, 0, 0),
            EndTime = new DateTime(2026, 1, 10, 10, 0, 0),
            RequesterName = "Test Requester",
            RequesterEmail = "test@example.com",
            Purpose = "Test meeting",
        });
        db.SaveChanges();

        var result = db.HasOverlap(1, new DateTime(2026, 1, 10, 9, 30, 0), new DateTime(2026, 1, 10, 10, 30, 0));

        Assert.True(result);
    }

    [Fact]
    public void HasOverlap_RequestedWindowExactlyAdjacentToExistingBooking_ReturnsFalse()
    {
        using var db = NewSeededContext(nameof(HasOverlap_RequestedWindowExactlyAdjacentToExistingBooking_ReturnsFalse));
        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            StartTime = new DateTime(2026, 1, 10, 9, 0, 0),
            EndTime = new DateTime(2026, 1, 10, 10, 0, 0),
            RequesterName = "Test Requester",
            RequesterEmail = "test@example.com",
            Purpose = "Test meeting",
        });
        db.SaveChanges();

        var result = db.HasOverlap(1, new DateTime(2026, 1, 10, 10, 0, 0), new DateTime(2026, 1, 10, 11, 0, 0));

        Assert.False(result);
    }
}

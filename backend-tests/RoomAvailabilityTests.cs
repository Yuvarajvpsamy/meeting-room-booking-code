using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Controllers;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dtos;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Tests;

public class RoomAvailabilityTests
{
    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static readonly TimeProvider Clock = new FixedTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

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
    public async Task GetAvailability_NoConflict_ReturnsAvailable()
    {
        await using var db = NewSeededContext(nameof(GetAvailability_NoConflict_ReturnsAvailable));
        var sut = new RoomsController(db, Clock);

        var result = await sut.GetAvailability("R001", new DateOnly(2026, 1, 10), new TimeOnly(9, 0), new TimeOnly(10, 0));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<AvailabilityResultDto>(ok.Value);
        Assert.True(dto.IsAvailable);
        Assert.Null(dto.Conflict);
    }

    [Fact]
    public async Task GetAvailability_WithConflict_ReturnsUnavailableAndConflictingWindowOnly()
    {
        await using var db = NewSeededContext(nameof(GetAvailability_WithConflict_ReturnsUnavailableAndConflictingWindowOnly));
        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            StartTime = new DateTime(2026, 1, 10, 9, 0, 0),
            EndTime = new DateTime(2026, 1, 10, 10, 0, 0),
        });
        await db.SaveChangesAsync();
        var sut = new RoomsController(db, Clock);

        var result = await sut.GetAvailability("R001", new DateOnly(2026, 1, 10), new TimeOnly(9, 30), new TimeOnly(10, 30));

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var dto = Assert.IsType<AvailabilityResultDto>(ok.Value);
        Assert.False(dto.IsAvailable);
        Assert.NotNull(dto.Conflict);
        Assert.Equal(new DateTime(2026, 1, 10, 9, 0, 0), dto.Conflict!.StartTime);
        Assert.Equal(new DateTime(2026, 1, 10, 10, 0, 0), dto.Conflict!.EndTime);
    }

    [Fact]
    public async Task GetAvailability_UnknownRoom_ReturnsNotFound()
    {
        await using var db = NewSeededContext(nameof(GetAvailability_UnknownRoom_ReturnsNotFound));
        var sut = new RoomsController(db, Clock);

        var result = await sut.GetAvailability("R999", new DateOnly(2026, 1, 10), new TimeOnly(9, 0), new TimeOnly(10, 0));

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task GetAvailability_WindowOutsideWorkingHours_ReturnsBadRequestWithValidatorMessage()
    {
        await using var db = NewSeededContext(nameof(GetAvailability_WindowOutsideWorkingHours_ReturnsBadRequestWithValidatorMessage));
        var sut = new RoomsController(db, Clock);

        var result = await sut.GetAvailability("R001", new DateOnly(2026, 1, 10), new TimeOnly(6, 0), new TimeOnly(7, 0));

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Contains("working hours", (string)badRequest.Value!);
    }
}

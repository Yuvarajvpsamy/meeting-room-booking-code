using MeetingRoomBooking.Api.Validation;

namespace MeetingRoomBooking.Api.Tests;

public class BookingWindowValidatorTests
{
    private static readonly DateOnly Today = new(2026, 1, 10);

    [Fact]
    public void Validate_WithinWorkingHoursAndAlignedSlots_ReturnsNull()
    {
        var error = BookingWindowValidator.Validate(Today, new TimeOnly(9, 0), new TimeOnly(10, 0), Today);

        Assert.Null(error);
    }

    [Fact]
    public void Validate_TimeOutsideWorkingHours_ReturnsError()
    {
        var error = BookingWindowValidator.Validate(Today, new TimeOnly(7, 0), new TimeOnly(8, 0), Today);

        Assert.NotNull(error);
        Assert.Contains("working hours", error);
    }

    [Fact]
    public void Validate_TimeNotAlignedToSlotGranularity_ReturnsError()
    {
        var error = BookingWindowValidator.Validate(Today, new TimeOnly(9, 10), new TimeOnly(10, 0), Today);

        Assert.NotNull(error);
        Assert.Contains("30-minute slots", error);
    }

    [Fact]
    public void Validate_DateBeyondAdvanceWindow_ReturnsError()
    {
        var farDate = Today.AddDays(BookingWindowValidator.MaxAdvanceDays + 1);

        var error = BookingWindowValidator.Validate(farDate, new TimeOnly(9, 0), new TimeOnly(10, 0), Today);

        Assert.NotNull(error);
        Assert.Contains("90 days", error);
    }

    [Fact]
    public void Validate_DateInThePast_ReturnsError()
    {
        var pastDate = Today.AddDays(-1);

        var error = BookingWindowValidator.Validate(pastDate, new TimeOnly(9, 0), new TimeOnly(10, 0), Today);

        Assert.NotNull(error);
        Assert.Contains("past", error);
    }

    [Fact]
    public void Validate_EndTimeNotAfterStartTime_ReturnsError()
    {
        var error = BookingWindowValidator.Validate(Today, new TimeOnly(10, 0), new TimeOnly(10, 0), Today);

        Assert.NotNull(error);
        Assert.Contains("after start time", error);
    }
}

using MeetingRoomBooking.Api.Validation;

namespace MeetingRoomBooking.Api.Tests;

public class BookingRequestValidatorTests
{
    [Fact]
    public void Validate_AllFieldsValid_ReturnsNull()
    {
        var error = BookingRequestValidator.Validate("Jane Doe", "jane@example.com", "Team sync");

        Assert.Null(error);
    }

    [Fact]
    public void Validate_MissingRequesterName_ReturnsError()
    {
        var error = BookingRequestValidator.Validate("   ", "jane@example.com", "Team sync");

        Assert.NotNull(error);
        Assert.Contains("name", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_InvalidRequesterEmail_ReturnsError()
    {
        var error = BookingRequestValidator.Validate("Jane Doe", "not-an-email", "Team sync");

        Assert.NotNull(error);
        Assert.Contains("email", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_MissingPurpose_ReturnsError()
    {
        var error = BookingRequestValidator.Validate("Jane Doe", "jane@example.com", "");

        Assert.NotNull(error);
        Assert.Contains("purpose", error, StringComparison.OrdinalIgnoreCase);
    }
}

using System.Net.Mail;

namespace MeetingRoomBooking.Api.Validation;

public static class BookingRequestValidator
{
    public static string? Validate(string requesterName, string requesterEmail, string purpose)
    {
        if (string.IsNullOrWhiteSpace(requesterName))
        {
            return "Requester name is required.";
        }

        if (string.IsNullOrWhiteSpace(purpose))
        {
            return "Purpose is required.";
        }

        if (!IsValidEmail(requesterEmail))
        {
            return "Requester email is not a valid email address.";
        }

        return null;
    }

    private static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

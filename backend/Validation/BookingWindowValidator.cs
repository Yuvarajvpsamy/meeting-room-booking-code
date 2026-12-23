namespace MeetingRoomBooking.Api.Validation;

public static class BookingWindowValidator
{
    public static readonly TimeOnly WorkingHoursStart = new(8, 0);
    public static readonly TimeOnly WorkingHoursEnd = new(20, 0);
    public const int SlotMinutes = 30;
    public const int MaxAdvanceDays = 90;

    public static string? Validate(DateOnly date, TimeOnly startTime, TimeOnly endTime, DateOnly today)
    {
        if (endTime <= startTime)
        {
            return "End time must be after start time.";
        }

        if (date < today)
        {
            return "Cannot check availability for a date in the past.";
        }

        if (date > today.AddDays(MaxAdvanceDays))
        {
            return $"Date must be within {MaxAdvanceDays} days from today.";
        }

        if (startTime < WorkingHoursStart || endTime > WorkingHoursEnd)
        {
            return $"Requested time must be within working hours ({WorkingHoursStart.ToString("HH:mm")}–{WorkingHoursEnd.ToString("HH:mm")}).";
        }

        if (startTime.Minute % SlotMinutes != 0 || endTime.Minute % SlotMinutes != 0)
        {
            return $"Start and end time must align to {SlotMinutes}-minute slots.";
        }

        return null;
    }
}

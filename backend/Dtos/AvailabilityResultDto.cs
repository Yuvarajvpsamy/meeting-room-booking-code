namespace MeetingRoomBooking.Api.Dtos;

public record AvailabilityConflictDto(DateTime StartTime, DateTime EndTime);

public record AvailabilityResultDto(bool IsAvailable, AvailabilityConflictDto? Conflict);

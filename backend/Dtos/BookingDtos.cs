namespace MeetingRoomBooking.Api.Dtos;

public record CreateBookingRequestDto(
    string RoomId,
    string RequesterName,
    string RequesterEmail,
    string Purpose,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime);

public record BookingDto(
    int Id,
    string RoomId,
    string RequesterName,
    string RequesterEmail,
    string Purpose,
    DateTime StartTime,
    DateTime EndTime);

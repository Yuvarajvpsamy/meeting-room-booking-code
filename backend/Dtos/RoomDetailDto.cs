namespace MeetingRoomBooking.Api.Dtos;

public record RoomDetailDto(string RoomId, string RoomName, string Location, int Capacity, IReadOnlyList<string> Facilities);

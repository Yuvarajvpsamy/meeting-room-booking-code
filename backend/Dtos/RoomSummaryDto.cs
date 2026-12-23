namespace MeetingRoomBooking.Api.Dtos;

public record RoomSummaryDto(string RoomId, string RoomName, string Location, int Capacity, IReadOnlyList<string> Facilities);

namespace MeetingRoomBooking.Api.Models;

public class Room
{
    public int Id { get; set; }
    public required string RoomId { get; set; }
    public required string RoomName { get; set; }
    public required string Location { get; set; }
    public int Capacity { get; set; }

    public List<RoomFacility> Facilities { get; set; } = [];
}

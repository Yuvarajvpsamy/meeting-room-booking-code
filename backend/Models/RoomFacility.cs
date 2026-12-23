namespace MeetingRoomBooking.Api.Models;

public class RoomFacility
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public required string Name { get; set; }

    public Room? Room { get; set; }
}

namespace MeetingRoomBooking.Api.Models;

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public required string RequesterName { get; set; }
    public required string RequesterEmail { get; set; }
    public required string Purpose { get; set; }

    public Room? Room { get; set; }
}

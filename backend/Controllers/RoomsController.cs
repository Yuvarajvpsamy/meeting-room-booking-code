using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dtos;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomSummaryDto>>> GetRooms(
        [FromQuery] string? location,
        [FromQuery] int? minCapacity)
    {
        var query = db.Rooms.Include(r => r.Facilities).AsQueryable();

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(r => r.Location == location);
        }

        if (minCapacity.HasValue)
        {
            query = query.Where(r => r.Capacity >= minCapacity.Value);
        }

        var rooms = await query.ToListAsync();
        return Ok(rooms.Select(ToSummaryDto));
    }

    [HttpGet("{roomId}")]
    public async Task<ActionResult<RoomDetailDto>> GetRoomDetail(string roomId)
    {
        var room = await db.Rooms
            .Include(r => r.Facilities)
            .FirstOrDefaultAsync(r => r.RoomId == roomId);

        if (room is null)
        {
            return NotFound();
        }

        return Ok(ToDetailDto(room));
    }

    private static RoomSummaryDto ToSummaryDto(Room room) => new(
        room.RoomId,
        room.RoomName,
        room.Location,
        room.Capacity,
        room.Facilities.Select(f => f.Name).ToList());

    private static RoomDetailDto ToDetailDto(Room room) => new(
        room.RoomId,
        room.RoomName,
        room.Location,
        room.Capacity,
        room.Facilities.Select(f => f.Name).ToList());
}

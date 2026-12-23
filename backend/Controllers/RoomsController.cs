using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dtos;
using MeetingRoomBooking.Api.Models;
using MeetingRoomBooking.Api.Validation;

namespace MeetingRoomBooking.Api.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController(AppDbContext db, TimeProvider timeProvider) : ControllerBase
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

    [HttpGet("{roomId}/availability")]
    public async Task<ActionResult<AvailabilityResultDto>> GetAvailability(
        string roomId,
        [FromQuery] DateOnly date,
        [FromQuery] TimeOnly startTime,
        [FromQuery] TimeOnly endTime)
    {
        var room = await db.Rooms.FirstOrDefaultAsync(r => r.RoomId == roomId);
        if (room is null)
        {
            return NotFound();
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);
        var validationError = BookingWindowValidator.Validate(date, startTime, endTime, today);
        if (validationError is not null)
        {
            return BadRequest(validationError);
        }

        var start = date.ToDateTime(startTime);
        var end = date.ToDateTime(endTime);

        var conflict = await db.FindOverlapping(room.Id, start, end);

        return Ok(conflict is null
            ? new AvailabilityResultDto(true, null)
            : new AvailabilityResultDto(false, new AvailabilityConflictDto(conflict.StartTime, conflict.EndTime)));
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

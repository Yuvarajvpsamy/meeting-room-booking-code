using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Data;
using MeetingRoomBooking.Api.Dtos;
using MeetingRoomBooking.Api.Models;
using MeetingRoomBooking.Api.Validation;

namespace MeetingRoomBooking.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController(AppDbContext db, TimeProvider timeProvider) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BookingDto>> CreateBooking(CreateBookingRequestDto request)
    {
        var fieldError = BookingRequestValidator.Validate(request.RequesterName, request.RequesterEmail, request.Purpose);
        if (fieldError is not null)
        {
            return BadRequest(fieldError);
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().DateTime);
        var windowError = BookingWindowValidator.Validate(request.Date, request.StartTime, request.EndTime, today);
        if (windowError is not null)
        {
            return BadRequest(windowError);
        }

        var room = await db.Rooms.FirstOrDefaultAsync(r => r.RoomId == request.RoomId);
        if (room is null)
        {
            return NotFound();
        }

        var booking = new Booking
        {
            RoomId = room.Id,
            StartTime = request.Date.ToDateTime(request.StartTime),
            EndTime = request.Date.ToDateTime(request.EndTime),
            RequesterName = request.RequesterName.Trim(),
            RequesterEmail = request.RequesterEmail.Trim(),
            Purpose = request.Purpose.Trim(),
        };

        var (created, conflict) = await db.TryCreateBookingAsync(booking);

        if (created is not null)
        {
            var dto = new BookingDto(
                created.Id,
                request.RoomId,
                created.RequesterName,
                created.RequesterEmail,
                created.Purpose,
                created.StartTime,
                created.EndTime);
            return CreatedAtAction(nameof(CreateBooking), new { id = created.Id }, dto);
        }

        return Conflict(new AvailabilityConflictDto(conflict!.StartTime, conflict.EndTime));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookingSummaryDto>>> GetBookings([FromQuery] string requesterEmail)
    {
        if (!BookingRequestValidator.IsValidEmail(requesterEmail))
        {
            return BadRequest("Requester email is not a valid email address.");
        }

        var bookings = await db.Bookings
            .Include(b => b.Room)
            .Where(b => b.RequesterEmail == requesterEmail)
            .OrderBy(b => b.StartTime)
            .ToListAsync();

        return Ok(bookings.Select(b => new BookingSummaryDto(
            b.Id,
            b.Room!.RoomId,
            b.Room.RoomName,
            b.Room.Location,
            b.StartTime,
            b.EndTime,
            b.Purpose)));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> CancelBooking(int id, [FromQuery] string requesterEmail)
    {
        var booking = await db.Bookings.FirstOrDefaultAsync(b => b.Id == id);
        if (booking is null || booking.RequesterEmail != requesterEmail)
        {
            return NotFound();
        }

        db.Bookings.Remove(booking);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

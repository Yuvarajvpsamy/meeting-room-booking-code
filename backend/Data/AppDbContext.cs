using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomFacility> RoomFacilities => Set<RoomFacility>();
    public DbSet<Booking> Bookings => Set<Booking>();

    private static Expression<Func<Booking, bool>> OverlapPredicate(int roomId, DateTime start, DateTime end, int? excludeBookingId) =>
        b => b.RoomId == roomId &&
             b.Id != (excludeBookingId ?? -1) &&
             b.StartTime < end &&
             start < b.EndTime;

    public bool HasOverlap(int roomId, DateTime start, DateTime end, int? excludeBookingId = null) =>
        Bookings.Any(OverlapPredicate(roomId, start, end, excludeBookingId));

    public async Task<Booking?> FindOverlapping(int roomId, DateTime start, DateTime end, int? excludeBookingId = null) =>
        await Bookings
            .Where(OverlapPredicate(roomId, start, end, excludeBookingId))
            .OrderBy(b => b.StartTime)
            .FirstOrDefaultAsync();

    /// <summary>
    /// Creates a booking only if the window is still free, closing the check-then-write race: a
    /// harmless UPDATE on the room forces SQLite's write lock before the overlap check runs, so a
    /// second concurrent caller blocks here until this transaction commits or rolls back, and then
    /// sees this booking (if created) in its own check.
    /// </summary>
    public async Task<(Booking? Created, Booking? Conflict)> TryCreateBookingAsync(Booking booking)
    {
        await using var transaction = await Database.BeginTransactionAsync();

        await Database.ExecuteSqlRawAsync(
            "UPDATE Rooms SET RoomName = RoomName WHERE Id = {0}", booking.RoomId);

        var conflict = await FindOverlapping(booking.RoomId, booking.StartTime, booking.EndTime);
        if (conflict is not null)
        {
            await transaction.RollbackAsync();
            return (null, conflict);
        }

        Bookings.Add(booking);
        await SaveChangesAsync();
        await transaction.CommitAsync();
        return (booking, null);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(room =>
        {
            room.HasIndex(r => r.RoomId).IsUnique();

            room.HasMany(r => r.Facilities)
                .WithOne(f => f.Room)
                .HasForeignKey(f => f.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            room.HasData(
                new { Id = 1, RoomId = "R001", RoomName = "Orchid", Location = "Floor 1", Capacity = 4 },
                new { Id = 2, RoomId = "R002", RoomName = "Jasmine", Location = "Floor 1", Capacity = 6 },
                new { Id = 3, RoomId = "R003", RoomName = "Lavender", Location = "Floor 2", Capacity = 8 },
                new { Id = 4, RoomId = "R004", RoomName = "Lotus", Location = "Floor 2", Capacity = 10 },
                new { Id = 5, RoomId = "R005", RoomName = "Tulip", Location = "Floor 3", Capacity = 12 }
            );
        });

        modelBuilder.Entity<RoomFacility>(facility =>
        {
            facility.HasData(
                new { Id = 1, RoomId = 1, Name = "Whiteboard" },
                new { Id = 2, RoomId = 2, Name = "Whiteboard" },
                new { Id = 3, RoomId = 2, Name = "Video Conferencing" },
                new { Id = 4, RoomId = 3, Name = "Video Conferencing" },
                new { Id = 5, RoomId = 4, Name = "Whiteboard" },
                new { Id = 6, RoomId = 4, Name = "Video Conferencing" },
                new { Id = 7, RoomId = 4, Name = "Display" },
                new { Id = 8, RoomId = 5, Name = "Video Conferencing" },
                new { Id = 9, RoomId = 5, Name = "Display" }
            );
        });

        modelBuilder.Entity<Booking>(booking =>
        {
            booking.HasOne(b => b.Room)
                .WithMany()
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            booking.HasIndex(b => new { b.RoomId, b.StartTime, b.EndTime });
        });
    }
}

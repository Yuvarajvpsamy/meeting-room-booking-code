using Microsoft.EntityFrameworkCore;
using MeetingRoomBooking.Api.Models;

namespace MeetingRoomBooking.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomFacility> RoomFacilities => Set<RoomFacility>();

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
    }
}

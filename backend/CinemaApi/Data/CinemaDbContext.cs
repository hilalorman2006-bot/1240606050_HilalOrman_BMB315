using System.Text.RegularExpressions;
using CinemaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApi.Data;

public class CinemaDbContext(DbContextOptions<CinemaDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Showtime> Showtimes => Set<Showtime>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationSeat> ReservationSeats => Set<ReservationSeat>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Name).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.PasswordHash).HasMaxLength(100);
            e.Property(x => x.Role).HasMaxLength(20);
        });

        b.Entity<Movie>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(150);
            e.Property(x => x.Genre).HasMaxLength(50);
            e.Property(x => x.AgeRating).HasMaxLength(10);
            e.Property(x => x.Synopsis).HasMaxLength(1000);
            e.Property(x => x.PosterColor).HasMaxLength(7);
        });

        b.Entity<Hall>(e =>
        {
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.Name).HasMaxLength(50);
        });

        b.Entity<Showtime>(e =>
        {
            e.HasIndex(x => new { x.HallId, x.ShowDate, x.StartTime }).IsUnique();
            e.HasOne(x => x.Movie).WithMany(m => m.Showtimes)
                .HasForeignKey(x => x.MovieId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Hall).WithMany(h => h.Showtimes)
                .HasForeignKey(x => x.HallId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Reservation>(e =>
        {
            e.Property(x => x.TotalPrice).HasPrecision(10, 2);
            e.HasOne(x => x.User).WithMany(u => u.Reservations)
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Showtime).WithMany()
                .HasForeignKey(x => x.ShowtimeId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<ReservationSeat>(e =>
        {
            e.HasIndex(x => new { x.ShowtimeId, x.SeatRow, x.SeatNumber }).IsUnique();
            e.Property(x => x.SeatRow).HasMaxLength(1);
            e.Property(x => x.TicketType).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.Price).HasPrecision(10, 2);
            e.Property(x => x.ServiceFee).HasPrecision(10, 2);
            e.HasOne(x => x.Reservation).WithMany(r => r.Seats)
                .HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Showtime).WithMany(s => s.Seats)
                .HasForeignKey(x => x.ShowtimeId).OnDelete(DeleteBehavior.Restrict);
        });

        // Tablo ve sütun adları PostgreSQL'de snake_case (db/schema.sql ile birebir aynı)
        foreach (var entity in b.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnake(entity.GetTableName()!));
            foreach (var property in entity.GetProperties())
                property.SetColumnName(ToSnake(property.GetColumnName()));
        }
    }

    private static string ToSnake(string name) =>
        Regex.Replace(name, "([a-z0-9])([A-Z])", "$1_$2").ToLowerInvariant();
}

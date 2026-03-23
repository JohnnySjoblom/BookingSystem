using Microsoft.EntityFrameworkCore;
using BookingSystem.Models;

namespace BookingSystem.Data;

public class BookingContext : DbContext
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5433;Database=bookingdb;Username=bookinguser;Password=bookingpass"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email)
            .IsUnique();

        
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Anna Krusovice", Email = "anna@testmail.com" },
            new Customer { Id = 2, Name = "Erik Lagerblad", Email = "erik@testmail.com" }
        );

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Name = "Conference Room", Capacity = 10 },
            new Room { Id = 2, Name = "Meeting Room", Capacity = 5 }
        );
    }
}

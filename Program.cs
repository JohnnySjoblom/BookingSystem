using BookingSystem.Data;
using BookingSystem.Models;
using Microsoft.EntityFrameworkCore;

using var context = new BookingContext();

  // New customers
if (!context.Customers.Any())
{
    context.Customers.AddRange(
        new Customer { Name = "Ingrid Nilsson", Email = "ingrid@testmail.com" },
        new Customer { Name = "Robert Karlsson", Email = "robert@testmail.com" },
        new Customer { Name = "Svante Larsson", Email = "svante@etestmail.com" }
    );
    context.SaveChanges();
    Console.WriteLine("Seeded Customers.");
}

// New rooms
if (!context.Rooms.Any())
{
    context.Rooms.AddRange(
        new Room { Name = "Conference Room", Capacity = 10 },
        new Room { Name = "Meeting Room", Capacity = 5 },
        new Room { Name = "Small Room", Capacity = 2 }
    );
    context.SaveChanges();
    Console.WriteLine("Seeded Rooms.");
}

// Create a booking
var ingrid = context.Customers.FirstOrDefault(c => c.Name == "Ingrid Nilsson");
if (ingrid == null)
{
    ingrid = new Customer { Name = "Ingrid Nilsson", Email = "ingrid@testmail.com" };
    context.Customers.Add(ingrid);
    context.SaveChanges();
}
var conference = context.Rooms.FirstOrDefault(r => r.Name == "Conference Room");
if (conference == null)
{
    conference = new Room { Name = "Conference Room", Capacity = 10 };
    context.Rooms.Add(conference);
    context.SaveChanges();
}

var startDate = DateTime.UtcNow.AddDays(1);
var endDate = DateTime.UtcNow.AddDays(2);

bool roomAlreadyBooked = context.Bookings.Any(b =>
    b.RoomId == conference.Id &&
    startDate < b.EndDate &&
    endDate > b.StartDate
);
 //Avoid double booking. Unnecessary?
if (roomAlreadyBooked)
{
    Console.WriteLine("Room is already booked for this time period.");
}
else
{
    var booking = new Booking
    {
        CustomerId = ingrid.Id,
        RoomId = conference.Id,
        StartDate = startDate,
        EndDate = endDate
    };

    context.Bookings.Add(booking);
    context.SaveChanges();

    Console.WriteLine($"✅ Created booking for {ingrid.Name} in {conference.Name}");
}


var bookings = context.Bookings
    .Include(b => b.Customer)
    .Include(b => b.Room)
    .ToList();

Console.WriteLine("\nAll Bookings:");
foreach (var b in bookings)
{
    Console.WriteLine($"- {b.Customer.Name} booked {b.Room.Name} from {b.StartDate:d} to {b.EndDate:d}");
}


var firstBooking = context.Bookings.First();
firstBooking.EndDate = firstBooking.EndDate.AddDays(1);
context.SaveChanges();
Console.WriteLine($"\nUpdated booking for {firstBooking.Customer.Name} to end on {firstBooking.EndDate:d}");


var bookingToremove = context.Bookings
    .OrderByDescending (b => b.Id)
    .First();

context.Bookings.Remove(bookingToremove);
context.SaveChanges();

Console.WriteLine($"\nDeleted booking for {bookingToremove.Customer.Name}.");


var finalBookings = context.Bookings
    .Include(b => b.Customer)
    .Include(b => b.Room)
    .ToList();

Console.WriteLine("\nFinal Bookings:");

if (!finalBookings.Any())
{
    Console.WriteLine("- No bookings found.");
}
else
{
    foreach (var b in finalBookings)
    {
        Console.WriteLine($"- {b.Customer.Name} booked {b.Room.Name} from {b.StartDate:d} to {b.EndDate:d}");
    }
}

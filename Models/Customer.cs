using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Models;

public class Customer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

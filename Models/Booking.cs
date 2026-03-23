namespace BookingSystem.Models;

public class Booking
{
    public int Id { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
  
    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;
}

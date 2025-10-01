namespace BookingApi.Models;
public class Booking
{
    public int Id { get; set; }
    public int SlotId { get; set; }
    public int UserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Active"; // Active | Cancelled
    public string? Notes { get; set; }
}

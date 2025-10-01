namespace BookingApi.Models;
public class Slot
{
    public int Id { get; set; }
    public int LocationId { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public bool IsBooked { get; set; }
}

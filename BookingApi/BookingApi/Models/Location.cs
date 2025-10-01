namespace BookingApi.Models;
public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Address { get; set; }
    public string? Type { get; set; } // Hotel / Clinica / Restaurante
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

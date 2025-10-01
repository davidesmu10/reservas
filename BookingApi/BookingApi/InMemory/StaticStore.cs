using BookingApi.Models;

namespace BookingApi.InMemory;

public static class StaticStore
{
    public static readonly List<User> Users = new();
    public static readonly List<Location> Locations = new();
    public static readonly List<Slot> Slots = new();
    public static readonly List<Booking> Bookings = new();

    public static int UserSeq = 1;
    public static int LocationSeq = 1;
    public static int SlotSeq = 1;
    public static int BookingSeq = 1;

    public static void Seed()
    {
        if (Users.Any()) return;

        // Usuarios demo (password en texto -> hashed al registrar si usas flow real)
        Users.Add(new User { Id = UserSeq++, Email = "admin@booking.test", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*"), FullName = "Admin", Role = "Admin" });
        Users.Add(new User { Id = UserSeq++, Email = "user@booking.test", PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123*"), FullName = "Demo User", Role = "User" });

        // Locations
        Locations.Add(new Location { Id = LocationSeq++, Name = "Hotel Sol", Address = "Calle 1 #2", Type = "Hotel", Email = "contact@hotelsol.com", Phone = "+34 600000000" });
        Locations.Add(new Location { Id = LocationSeq++, Name = "Clínica Vida", Address = "Av Salud 123", Type = "Clinica", Email = "citas@clinicavida.com", Phone = "+34 611111111" });

        // Slots: crear slots próximos 7 días para cada location
        var rand = new Random(42);
        foreach (var loc in Locations)
        {
            for (int d = 0; d < 7; d++)
            {
                var date = DateTime.UtcNow.Date.AddDays(d);
                var times = loc.Type == "Hotel" ? new[] { 14, 17, 20 } : new[] { 9, 11, 15, 17 };
                foreach (var h in times)
                {
                    var s = new Slot
                    {
                        Id = SlotSeq++,
                        LocationId = loc.Id,
                        StartsAt = new DateTime(date.Year, date.Month, date.Day, h, 0, 0, DateTimeKind.Utc),
                        EndsAt = new DateTime(date.Year, date.Month, date.Day, h + 1, 0, 0, DateTimeKind.Utc),
                        IsBooked = false
                    };
                    Slots.Add(s);
                }
            }
        }
    }
}

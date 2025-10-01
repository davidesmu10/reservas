using System.Security.Claims;
using BookingApi.DTOs;
using BookingApi.InMemory;
using BookingApi.Models;
using BookingApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly EmailService _mail;
    public BookingsController(EmailService mail) => _mail = mail;

    private int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value ?? "0");
    private string CurrentUserEmail => User.FindFirst(ClaimTypes.Email)?.Value ?? StaticStore.Users.First(u => u.Id == CurrentUserId).Email;

    [HttpGet]
    public ActionResult<IEnumerable<object>> MyBookings([FromQuery] string? status)
    {
        var q = StaticStore.Bookings.Where(b => b.UserId == CurrentUserId).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(b => b.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        var result = q.Select(b => new
        {
            b.Id,
            b.Status,
            b.CreatedAt,
            b.Notes,
            Slot = StaticStore.Slots.First(s => s.Id == b.SlotId),
            Location = StaticStore.Locations.First(l => l.Id == StaticStore.Slots.First(s => s.Id == b.SlotId).LocationId)
        }).OrderByDescending(x => x.CreatedAt);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create(BookingCreateDto dto)
    {
        var slot = StaticStore.Slots.FirstOrDefault(s => s.Id == dto.SlotId);
        if (slot is null || slot.IsBooked) return BadRequest("Slot no disponible.");
        slot.IsBooked = true;
        var booking = new Booking { Id = StaticStore.BookingSeq++, SlotId = dto.SlotId, UserId = CurrentUserId, Notes = dto.Notes };
        StaticStore.Bookings.Add(booking);

        var loc = StaticStore.Locations.First(l => l.Id == slot.LocationId);
        await _mail.SendAsync(CurrentUserEmail, "Reserva confirmada",
            $"<h3>Reserva confirmada</h3><p>Lugar: {loc.Name}</p><p>Fecha: {slot.StartsAt:yyyy-MM-dd HH:mm}</p>");

        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, new { booking.Id, booking.Status });
    }

    [HttpGet("{id:int}")]
    public ActionResult<object> GetById(int id)
    {
        var b = StaticStore.Bookings.FirstOrDefault(b => b.Id == id && b.UserId == CurrentUserId);
        if (b is null) return NotFound();
        var slot = StaticStore.Slots.First(s => s.Id == b.SlotId);
        var loc = StaticStore.Locations.First(l => l.Id == slot.LocationId);
        return Ok(new { b.Id, b.Status, b.CreatedAt, b.Notes, Slot = slot, Location = loc });
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        var b = StaticStore.Bookings.FirstOrDefault(b => b.Id == id && b.UserId == CurrentUserId);
        if (b is null) return NotFound();
        if (b.Status == "Cancelled") return BadRequest("Ya cancelada.");
        b.Status = "Cancelled";
        var slot = StaticStore.Slots.First(s => s.Id == b.SlotId);
        slot.IsBooked = false;
        await _mail.SendAsync(CurrentUserEmail, "Reserva cancelada", $"<p>Tu reserva #{b.Id} fue cancelada.</p>");
        return Ok(b);
    }
}

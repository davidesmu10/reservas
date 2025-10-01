using BookingApi.DTOs;
using BookingApi.InMemory;
using BookingApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApi.Controllers;

[ApiController]
[Route("api/locations/{locationId:int}/[controller]")]
public class SlotsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Slot>> GetAvailability(int locationId, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var q = StaticStore.Slots.Where(s => s.LocationId == locationId && !s.IsBooked).AsQueryable();
        if (from.HasValue) q = q.Where(s => s.StartsAt >= from.Value);
        if (to.HasValue) q = q.Where(s => s.EndsAt <= to.Value);
        return Ok(q.OrderBy(s => s.StartsAt));
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult<Slot> Create(int locationId, SlotCreateDto dto)
    {
        if (!StaticStore.Locations.Any(l => l.Id == locationId)) return NotFound("Location no existe.");
        if (dto.EndsAt <= dto.StartsAt) return BadRequest("Rango inválido.");
        var slot = new Slot { Id = StaticStore.SlotSeq++, LocationId = locationId, StartsAt = dto.StartsAt, EndsAt = dto.EndsAt, IsBooked = false };
        StaticStore.Slots.Add(slot);
        return Created($"/api/locations/{locationId}/slots/{slot.Id}", slot);
    }
}

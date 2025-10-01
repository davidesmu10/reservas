using BookingApi.DTOs;
using BookingApi.InMemory;
using BookingApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Location>> GetAll([FromQuery] string? type)
    {
        var q = StaticStore.Locations.AsQueryable();
        if (!string.IsNullOrWhiteSpace(type)) q = q.Where(l => l.Type != null && l.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
        return Ok(q);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Location> GetById(int id) => StaticStore.Locations.FirstOrDefault(l => l.Id == id) is var loc && loc != null ? Ok(loc) : NotFound();

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public ActionResult<Location> Create(LocationCreateDto dto)
    {
        var loc = new Location { Id = StaticStore.LocationSeq++, Name = dto.Name, Address = dto.Address, Type = dto.Type, Phone = dto.Phone, Email = dto.Email };
        StaticStore.Locations.Add(loc);
        return CreatedAtAction(nameof(GetById), new { id = loc.Id }, loc);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public ActionResult<Location> Update(int id, LocationCreateDto dto)
    {
        var loc = StaticStore.Locations.FirstOrDefault(l => l.Id == id);
        if (loc is null) return NotFound();
        loc.Name = dto.Name; loc.Address = dto.Address; loc.Type = dto.Type; loc.Phone = dto.Phone; loc.Email = dto.Email;
        return Ok(loc);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var loc = StaticStore.Locations.FirstOrDefault(l => l.Id == id);
        if (loc is null) return NotFound();
        StaticStore.Locations.Remove(loc);
        StaticStore.Slots.RemoveAll(s => s.LocationId == id);
        return NoContent();
    }
}

namespace BookingApi.DTOs;
public record LocationCreateDto(string Name, string? Address, string? Type, string? Phone, string? Email);
public record SlotCreateDto(DateTime StartsAt, DateTime EndsAt);
public record BookingCreateDto(int SlotId, string? Notes);

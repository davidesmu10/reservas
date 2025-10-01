using BookingApi.DTOs;
using BookingApi.InMemory;
using BookingApi.Models;
using BookingApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookingApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly JwtService _jwt;
    public AuthController(JwtService jwt) => _jwt = jwt;

    [HttpPost("register")]
    public ActionResult<AuthResponse> Register(RegisterRequest req)
    {
        if (StaticStore.Users.Any(u => u.Email == req.Email)) return Conflict("Email ya registrado.");
        var user = new User
        {
            Id = StaticStore.UserSeq++,
            Email = req.Email,
            FullName = req.FullName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = "User"
        };
        StaticStore.Users.Add(user);
        var token = _jwt.Create(user);
        return Ok(new AuthResponse(token, user.Email, user.FullName, user.Role));
    }

    [HttpPost("login")]
    public ActionResult<AuthResponse> Login(LoginRequest req)
    {
        var user = StaticStore.Users.FirstOrDefault(u => u.Email == req.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash)) return Unauthorized("Credenciales inválidas.");
        var token = _jwt.Create(user);
        return Ok(new AuthResponse(token, user.Email, user.FullName, user.Role));
    }
}

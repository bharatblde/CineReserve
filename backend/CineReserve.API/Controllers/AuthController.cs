using BCrypt.Net;
using CineReserve.API.Data;
using CineReserve.API.DTOs;
using CineReserve.API.Models;
using CineReserve.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    private readonly TokenService _tokenService;

    public AuthController(
        AppDbContext context,
        TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        if (_context.Users.Any(x =>
            x.Username == dto.Username))
        {
            return BadRequest(
                "Username already exists");
        }

        var user = new User
        {
            Username = dto.Username,

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    dto.Password),

            Role = dto.Role,

            CreditBalance =
                dto.CreditBalance
        };

        _context.Users.Add(user);

        _context.SaveChanges();

        return Ok(
            "Registration Successful");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginDto dto)
    {
        var user =
            await _context.Users.FirstOrDefaultAsync(
                u => u.Username == dto.Username);

        if (user == null)
        {
            return Unauthorized(
                "Invalid Username");
        }

        bool validPassword =
            BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);

        if (!validPassword)
        {
            return Unauthorized(
                "Invalid Password");
        }

        var token =
            _tokenService.CreateToken(user);

        return Ok(new
        {
            token
        });
    }
}
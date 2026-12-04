using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolApi.Data;
using SchoolApi.Models;
using SchoolApi.Services;

namespace SchoolApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private static readonly string[] Roles = { "Teacher", "Student" };
    private readonly IUserRepository _users;
    private readonly ITokenService _tokens;

    public AuthController(IUserRepository users, ITokenService tokens)
    {
        _users = users;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest? req)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.Email)
            || string.IsNullOrEmpty(req.Password) || req.Password.Length < 6)
            return BadRequest(new { message = "Name, email and a password of at least 6 characters are required." });

        if (!Roles.Contains(req.Designation))
            return BadRequest(new { message = "Designation must be Teacher or Student." });

        try
        {
            var email = req.Email.Trim().ToLowerInvariant();
            if (await _users.GetByEmailAsync(email) is not null)
                return Conflict(new { message = "Email already registered." });

            await _users.AddAsync(new AppUser
            {
                Name = req.Name.Trim(),
                DateOfBirth = DateOnly.FromDateTime(req.DateOfBirth),
                Designation = req.Designation,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
            });
            return StatusCode(201, new { message = "Registered successfully." });
        }
        catch (DbUpdateException)
        {
            return StatusCode(500, new { message = "Database error." });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest? req)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrEmpty(req.Password))
            return BadRequest(new { message = "Email and password are required." });

        try
        {
            var user = await _users.GetByEmailAsync(req.Email.Trim().ToLowerInvariant());
            if (user is null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(new { token = _tokens.CreateToken(user), name = user.Name, role = user.Designation });
        }
        catch (DbUpdateException)
        {
            return StatusCode(500, new { message = "Database error." });
        }
    }
}

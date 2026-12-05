
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;

namespace MyApi.Controllers;

[ApiController]
[Route("api/v2/accounts")]
public class AccountsController : ControllerBase
{
    private readonly AppDbContext _context;

    public AccountsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("admin")]
    [Authorize(Roles = "Root")]
    public async Task<IActionResult> CreateAdmin(CreateAccountRequest request)
    {
        // Controleer of de username al bestaat.
        bool usernameExists = await _context.Accounts
            .AnyAsync(a => a.Username == request.Username);

        if (usernameExists)
        {
            return Conflict(new
            {
                message = "Deze gebruikersnaam bestaat al."
            });
        }

        // Controleer of het e-mailadres al bestaat.
        bool emailExists = await _context.Accounts
            .AnyAsync(a => a.Email == request.Email);

        if (emailExists)
        {
            return Conflict(new
            {
                message = "Dit e-mailadres bestaat al."
            });
        }

        // Maak het Admin-account aan.
        var admin = new Account
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "Admin",
            CreatedAt = DateTime.UtcNow
        };

        _context.Accounts.Add(admin);
        await _context.SaveChangesAsync();

        return Created("", new
        {
            message = "Admin-account succesvol aangemaakt!",
            username = admin.Username,
            role = admin.Role
        });
    }
}

// Gegevens die Root moet aanleveren.
public class CreateAccountRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

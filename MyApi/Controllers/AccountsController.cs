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

    [HttpGet("admins")]
    [Authorize(Roles = "Root")]
    public async Task<IActionResult> GetAdmins()
    {
        var admins = await _context.Accounts
            .Where(a => a.Role == "Admin")
            .Select(a => new
            {
                a.Id,
                a.Username,
                a.Email,
                a.Role,
                a.CreatedAt
            })
            .ToListAsync();

        return Ok(admins);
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

    [HttpPut("admin/{id}")]
    [Authorize(Roles = "Root")]
    public async Task<IActionResult> UpdateAdmin(int id, UpdateAccountRequest request)
    {
        var admin = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == id && a.Role == "Admin");

        if (admin == null)
        {
            return NotFound(new
            {
                message = "Admin-account niet gevonden."
            });
        }

        bool usernameExists = await _context.Accounts
            .AnyAsync(a => a.Username == request.Username && a.Id != id);

        if (usernameExists)
        {
            return Conflict(new
            {
                message = "Deze gebruikersnaam bestaat al."
            });
        }

        bool emailExists = await _context.Accounts
            .AnyAsync(a => a.Email == request.Email && a.Id != id);

        if (emailExists)
        {
            return Conflict(new
            {
                message = "Dit e-mailadres bestaat al."
            });
        }

        admin.Username = request.Username;
        admin.Email = request.Email;

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Admin-account succesvol bijgewerkt!",
            username = admin.Username,
            email = admin.Email,
            role = admin.Role
        });
    }

    [HttpDelete("admin/{id}")]
    [Authorize(Roles = "Root")]
    public async Task<IActionResult> DeleteAdmin(int id)
    {
        var admin = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == id && a.Role == "Admin");

        if (admin == null)
        {
            return NotFound(new
            {
                message = "Admin-account niet gevonden."
            });
        }

        _context.Accounts.Remove(admin);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Admin-account succesvol verwijderd!"
        });
    }

    [HttpGet("users")]
    [Authorize(Roles = "Root,Admin")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Accounts
            .Where(a => a.Role == "User")
            .Select(a => new
            {
                a.Id,
                a.Username,
                a.Email,
                a.Role,
                a.CreatedAt
            })
            .ToListAsync();

        return Ok(users);
    }
}

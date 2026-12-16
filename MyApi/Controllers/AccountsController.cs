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
                a.CreatedAt,
                a.ApiKeyProfileId,
                ApiKeyProfile = a.ApiKeyProfile != null
                    ? a.ApiKeyProfile.App
                    : null
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpPost("user")]
    [Authorize(Roles = "Root,Admin")]
    public async Task<IActionResult> CreateUser(CreateAccountRequest request)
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

        // Controleer of het API-keyprofiel bestaat en actief is.
        if (!request.ApiKeyProfileId.HasValue)
        {
            return BadRequest(new
            {
                message = "Een API-keyprofiel is verplicht voor een User."
            });
        }

        var apiKeyProfile = await _context.ApiKeyProfiles
            .FirstOrDefaultAsync(p =>
                p.Id == request.ApiKeyProfileId.Value &&
                p.IsActive);

        if (apiKeyProfile == null)
        {
            return BadRequest(new
            {
                message = "Het opgegeven API-keyprofiel bestaat niet of is inactief."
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

        // Maak het User-account aan.
        var user = new Account
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User",
            CreatedAt = DateTime.UtcNow,
            ApiKeyProfileId = apiKeyProfile.Id
        };

        _context.Accounts.Add(user);
        await _context.SaveChangesAsync();

        return Created("", new
        {
            message = "User-account succesvol aangemaakt!",
            username = user.Username,
            role = user.Role,
            apiKeyProfileId = user.ApiKeyProfileId,
            apiKeyProfile = apiKeyProfile.App
        });
    }

    [HttpPut("user/{id}")]
    [Authorize(Roles = "Root,Admin")]
    public async Task<IActionResult> UpdateUser(int id, UpdateAccountRequest request)
    {
        var user = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == id && a.Role == "User");

        if (user == null)
        {
            return NotFound(new
            {
                message = "User-account niet gevonden."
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

        // Controleer een nieuw API-keyprofiel als dit is meegestuurd.
        if (request.ApiKeyProfileId.HasValue)
        {
            var apiKeyProfile = await _context.ApiKeyProfiles
                .FirstOrDefaultAsync(p =>
                    p.Id == request.ApiKeyProfileId.Value &&
                    p.IsActive);

            if (apiKeyProfile == null)
            {
                return BadRequest(new
                {
                    message = "Het opgegeven API-keyprofiel bestaat niet of is inactief."
                });
            }

            user.ApiKeyProfileId = apiKeyProfile.Id;
        }

        user.Username = request.Username;
        user.Email = request.Email;

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User-account succesvol bijgewerkt!",
            username = user.Username,
            email = user.Email,
            role = user.Role,
            apiKeyProfileId = user.ApiKeyProfileId,
            apiKeyProfile = await _context.ApiKeyProfiles
                .Where(p => p.Id == user.ApiKeyProfileId)
                .Select(p => p.App)
                .FirstOrDefaultAsync()
        });
    }

    [HttpDelete("user/{id}")]
    [Authorize(Roles = "Root")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Id == id && a.Role == "User");

        if (user == null)
        {
            return NotFound(new
            {
                message = "User-account niet gevonden."
            });
        }

        _context.Accounts.Remove(user);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User-account succesvol verwijderd!"
        });
    }
}

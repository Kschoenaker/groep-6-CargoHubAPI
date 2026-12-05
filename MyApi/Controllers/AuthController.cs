
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MyApi.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MyApi.Controllers;

[ApiController]
[Route("api/v2/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(
        AppDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        // Zoek het account op basis van de username.
        var account = await _context.Accounts
            .FirstOrDefaultAsync(a => a.Username == request.Username);

        // Controleer of het account bestaat en het wachtwoord klopt.
        if (account == null ||
            !BCrypt.Net.BCrypt.Verify(request.Password, account.PasswordHash))
        {
            return Unauthorized(new
            {
                message = "Ongeldige gebruikersnaam of wachtwoord."
            });
        }

        // Haal de JWT-instellingen op.
        string secret = _configuration["Jwt:Secret"]!;
        string issuer = _configuration["Jwt:Issuer"]!;
        string audience = _configuration["Jwt:Audience"]!;

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(secret));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        // Voeg de accountgegevens toe aan het token.
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()),
            new Claim(ClaimTypes.Name, account.Username),
            new Claim(ClaimTypes.Role, account.Role)
        };

        // Maak het JWT-token aan.
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials);

        string tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return Ok(new
        {
            message = "Succesvol ingelogd!",
            username = account.Username,
            role = account.Role,
            token = tokenString
        });
    }
}

// Gegevens die de gebruiker bij het inloggen verstuurt.
public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

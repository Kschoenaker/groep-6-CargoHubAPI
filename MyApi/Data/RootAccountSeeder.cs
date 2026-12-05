
using Microsoft.EntityFrameworkCore;
using MyApi.Models;

namespace MyApi.Data;

public static class RootAccountSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // Controleer of er al een Root-account bestaat.
        bool rootExists = await context.Accounts
            .AnyAsync(account => account.Role == "Root");

        if (rootExists)
        {
            Console.WriteLine("Root-account bestaat al.");
            return;
        }

        // Haal de gegevens uit de environment variables.
        string username = Environment.GetEnvironmentVariable("ROOT_USERNAME")
            ?? throw new InvalidOperationException("ROOT_USERNAME ontbreekt.");

        string email = Environment.GetEnvironmentVariable("ROOT_EMAIL")
            ?? throw new InvalidOperationException("ROOT_EMAIL ontbreekt.");

        string password = Environment.GetEnvironmentVariable("ROOT_PASSWORD")
            ?? throw new InvalidOperationException("ROOT_PASSWORD ontbreekt.");

        // Maak het Root-account aan.
        var rootAccount = new Account
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = "Root",
            CreatedAt = DateTime.UtcNow
        };

        context.Accounts.Add(rootAccount);

        await context.SaveChangesAsync();

        Console.WriteLine("Root-account succesvol aangemaakt!");
    }
}

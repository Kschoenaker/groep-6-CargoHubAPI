using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;

namespace MyApi.Services;

// Draait op de achtergrond zolang de API aan staat.
// Elke 15 minuten kijkt hij of er shipments, orders of transfers
// langer dan 15 minuten op "Scheduled" of "Pending" staan.
// Zo ja: de floor manager krijgt een mail.
public class StuckStatusChecker : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);
    private static readonly string[] WaitingStatuses = { "Scheduled", "Pending" };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<StuckStatusChecker> _logger;

    public StuckStatusChecker(IServiceScopeFactory scopeFactory, IConfiguration config, ILogger<StuckStatusChecker> logger)
    {
        _scopeFactory = scopeFactory;
        _config = config;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckOnce();
            }
            catch (Exception ex)
            {
                // Een fout mag nooit de hele API laten crashen.
                _logger.LogError(ex, "Controle op vastgelopen statussen is mislukt.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    public async Task CheckOnce()
    {
        // Alleen dingen die in de afgelopen ronde "vastgelopen" zijn:
        // updated_at ligt tussen 30 en 15 minuten geleden.
        // Zo krijgt de floor manager elk item maar één keer gemaild.
        var now = DateTime.UtcNow;
        var stuckSince = now - Interval;
        var previousCheck = stuckSince - Interval;

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var lines = new List<string>();

        var shipments = await db.Shipments
            .Where(s => WaitingStatuses.Contains(s.shipment_status)
                     && s.updated_at <= stuckSince && s.updated_at > previousCheck)
            .ToListAsync();
        foreach (var s in shipments)
            lines.Add($"Shipment id {s.id} - status {s.shipment_status} - updated_at {s.updated_at:u}");

        var orders = await db.Orders
            .Where(o => WaitingStatuses.Contains(o.order_status)
                     && o.updated_at <= stuckSince && o.updated_at > previousCheck)
            .ToListAsync();
        foreach (var o in orders)
            lines.Add($"Order id {o.id} - status {o.order_status} - updated_at {o.updated_at:u}");

        var transfers = await db.Transfers
            .Where(t => WaitingStatuses.Contains(t.transfer_status)
                     && t.updated_at <= stuckSince && t.updated_at > previousCheck)
            .ToListAsync();
        foreach (var t in transfers)
            lines.Add($"Transfer id {t.id} - status {t.transfer_status} - updated_at {t.updated_at:u}");

        if (lines.Count == 0)
            return; // niets vastgelopen, geen mail

        var body = "De volgende items staan langer dan 15 minuten op Scheduled of Pending:\n\n"
                 + string.Join("\n", lines);

        SendMail(body);
    }

    private void SendMail(string body)
    {
        // Instellingen komen uit appsettings.json (sectie "Email").
        var host = _config["Email:SmtpHost"];
        var to = _config["Email:FloorManager"];

        // Geen mailserver ingesteld? Dan alleen loggen (handig lokaal en in tests).
        if (string.IsNullOrEmpty(host) || string.IsNullOrEmpty(to))
        {
            _logger.LogWarning("Geen mailserver ingesteld. Mail zou zijn:\n{Body}", body);
            return;
        }

        using var client = new SmtpClient(host, int.Parse(_config["Email:SmtpPort"] ?? "587"))
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_config["Email:Username"], _config["Email:Password"])
        };

        var from = _config["Email:From"] ?? _config["Email:Username"]!;
        client.Send(from, to, "CargoHub: vastgelopen statussen", body);
    }
}

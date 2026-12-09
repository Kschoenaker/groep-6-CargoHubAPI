//Klanten beheren
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Models;
using MyApi.Services;

namespace MyApi.Controllers;

[ApiController]
[Route("api/v2/clients")]
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly VaultTransitService _vault;

    public ClientsController(AppDbContext context, VaultTransitService vault)
    {
        _context = context;
        _vault = vault;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetClients()
    {
        var clients = await _context.Clients.AsNoTracking().ToListAsync();

        foreach (var client in clients)
        {
            await DecryptClientAsync(client);
        }

        return Ok(clients);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetClient(int id)
    {
        var client = await _context.Clients.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);

        if (client == null)
        {
            return NotFound();
        }

        await DecryptClientAsync(client);

        return Ok(client);
    }

   [HttpPost]
    public async Task<IActionResult> CreateClient(Client client)
    {
        client.created_at = DateTime.UtcNow;
        client.updated_at = DateTime.UtcNow;

        await EncryptClientAsync(client);

        await _context.Clients.AddAsync(client);
        await _context.SaveChangesAsync();

        // Return a decrypted copy, without changing the saved entity
        var responseClient = await CreateDecryptedResponseAsync(client);

        return Ok(responseClient);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateClient(int id, Client client)
    {
        var existingClient = await _context.Clients.FirstOrDefaultAsync(x => x.id == id);

        if (existingClient == null)
        {
            return NotFound();
        }

        existingClient.name = client.name;
        existingClient.address = client.address;
        existingClient.city = client.city;
        existingClient.zip_code = client.zip_code;
        existingClient.province = client.province;
        existingClient.country = client.country;
        existingClient.contact_name = client.contact_name;
        existingClient.contact_phone = client.contact_phone;
        existingClient.contact_email = client.contact_email;


        await EncryptClientAsync(existingClient);

        existingClient.updated_at = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // returns decyrpted body
        var responseClient = await CreateDecryptedResponseAsync(existingClient);

        return Ok(responseClient);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        var client = await _context.Clients.FirstOrDefaultAsync(x => x.id == id);

        if (client == null)
        {
            return NotFound();
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return Ok();
    }

     private async Task EncryptClientAsync(Client client) //species what needs to be encrypted
    {
        client.address = await _vault.EncryptAsync(client.address) ?? "";
        client.city = await _vault.EncryptAsync(client.city) ?? "";
        client.zip_code = await _vault.EncryptAsync(client.zip_code) ?? "";
        client.province = await _vault.EncryptAsync(client.province) ?? "";
        client.country = await _vault.EncryptAsync(client.country) ?? "";
        client.contact_name = await _vault.EncryptAsync(client.contact_name) ?? "";
        client.contact_phone = await _vault.EncryptAsync(client.contact_phone) ?? "";
        client.contact_email = await _vault.EncryptAsync(client.contact_email) ?? "";
    }

    private async Task DecryptClientAsync(Client client) //decrypt if neccesary
    {
        client.address = await _vault.DecryptAsync(client.address) ?? "";
        client.city = await _vault.DecryptAsync(client.city) ?? "";
        client.zip_code = await _vault.DecryptAsync(client.zip_code) ?? "";
        client.province = await _vault.DecryptAsync(client.province) ?? "";
        client.country = await _vault.DecryptAsync(client.country) ?? "";
        client.contact_name = await _vault.DecryptAsync(client.contact_name) ?? "";
        client.contact_phone = await _vault.DecryptAsync(client.contact_phone) ?? "";
        client.contact_email = await _vault.DecryptAsync(client.contact_email) ?? "";
    }

    private async Task<Client> CreateDecryptedResponseAsync(Client client) //creates a copy for api responses
    {
        var responseClient = new Client
        {
            id = client.id,
            name = client.name,
            address = client.address,
            city = client.city,
            zip_code = client.zip_code,
            province = client.province,
            country = client.country,
            contact_name = client.contact_name,
            contact_phone = client.contact_phone,
            contact_email = client.contact_email,
            created_at = client.created_at,
            updated_at = client.updated_at
        };

        await DecryptClientAsync(responseClient);

        return responseClient;
    }

}
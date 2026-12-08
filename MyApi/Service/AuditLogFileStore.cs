
using System.Text.Json;
using MyApi.Models;

namespace MyApi.Services;

public class AuditLogFileStore
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public AuditLogFileStore(IWebHostEnvironment environment)
    {
        var folder = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(folder);

        _filePath = Path.Combine(folder, "auditlogs.json");
    }

    public async Task<List<AuditLog>> GetAllAsync()
    {
        await _lock.WaitAsync();

        try
        {
            if (!File.Exists(_filePath))
                return new List<AuditLog>();

            var json = await File.ReadAllTextAsync(_filePath);

            return JsonSerializer.Deserialize<List<AuditLog>>(json)
                   ?? new List<AuditLog>();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<AuditLog?> GetByIdAsync(int id)
    {
        var logs = await GetAllAsync();
        return logs.FirstOrDefault(a => a.Id == id);
    }

    public async Task AddAsync(AuditLog auditLog)
    {
        await _lock.WaitAsync();

        try
        {
            List<AuditLog> logs;

            if (File.Exists(_filePath))
            {
                var json = await File.ReadAllTextAsync(_filePath);

                logs = JsonSerializer.Deserialize<List<AuditLog>>(json)
                       ?? new List<AuditLog>();
            }
            else
            {
                logs = new List<AuditLog>();
            }

            auditLog.Id = logs.Count == 0 ? 1 : logs.Max(a => a.Id) + 1;
            logs.Add(auditLog);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var newJson = JsonSerializer.Serialize(logs, options);
            await File.WriteAllTextAsync(_filePath, newJson);
        }
        finally
        {
            _lock.Release();
        }
    }
}

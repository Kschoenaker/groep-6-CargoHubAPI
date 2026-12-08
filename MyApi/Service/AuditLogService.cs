
using MyApi.Models;
namespace MyApi.Services;

public class AuditLogService : IAuditLogService
{
    private readonly AuditLogFileStore _store;

    public AuditLogService(AuditLogFileStore store)
    {
        _store = store;
    }

    public async Task SaveAuditLogAsync(AuditLog auditLog)
    {
        await _store.AddAsync(auditLog);
    }

    public async Task<List<AuditLog>> GetAllAuditLogsAsync()
    {
        return await _store.GetAllAsync();
    }

    public async Task<AuditLog?> GetAuditLogByIdAsync(int id)
    {
        return await _store.GetByIdAsync(id);
    }

    public async Task<List<AuditLog>> GetAuditLogsByDateRangeAsync(
        DateTime startDate, DateTime endDate)
    {
        var logs = await _store.GetAllAsync();

        return logs
            .Where(a => a.Timestamp >= startDate &&
                        a.Timestamp <= endDate)
            .ToList();
    }

    public async Task<List<AuditLog>> GetAuditLogsByOneDayAsync(DateTime date)
    {
        var start = date.Date;
        var end = start.AddDays(1);

        var logs = await _store.GetAllAsync();

        return logs
            .Where(a => a.Timestamp >= start &&
                        a.Timestamp < end)
            .ToList();
    }

    public async Task<List<AuditLog>> GetAuditLogsByDateRangeAsync(
        DateOnly startDate, DateOnly endDate)
    {
        var start = startDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var logs = await _store.GetAllAsync();

        return logs
            .Where(a => a.Timestamp >= start &&
                        a.Timestamp < end)
            .ToList();
    }

    public async Task<List<AuditLog>> GetAuditLogsByOneDayAsync(DateOnly date)
    {
        var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var logs = await _store.GetAllAsync();

        return logs
            .Where(a => a.Timestamp >= start &&
                        a.Timestamp < end)
            .ToList();
    }
}

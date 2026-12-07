using MyApi.Models;

namespace MyApi.Services;

public interface IAuditLogService
{
    Task SaveAuditLogAsync(AuditLog auditLog);
    Task<List<AuditLog>> GetAllAuditLogsAsync();
    Task<AuditLog?> GetAuditLogByIdAsync(int id);
    Task<List<AuditLog>> GetAuditLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<List<AuditLog>> GetAuditLogsByOneDayAsync(DateTime date);
    Task<List<AuditLog>> GetAuditLogsByDateRangeAsync(DateOnly startDate, DateOnly endDate);
    Task<List<AuditLog>> GetAuditLogsByOneDayAsync(DateOnly date);
}
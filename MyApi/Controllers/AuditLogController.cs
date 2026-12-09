using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;    
using MyApi.Data;
using MyApi.Models;

namespace MyApi.Controllers;

[ApiController]
[Route("api/v2/auditlogs")]
public class AuditLogController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuditLogController(AppDbContext context)
    {
        _context = context;
    }


    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //Get all audit logs
    [HttpGet]
    public async Task<IActionResult> GetAuditLogs()
    {
        var auditLogs = await _context.AuditLogs.ToListAsync();
        return Ok(auditLogs);
    }

    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //Get audit log by id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAuditLogById(int id)
    {
        var auditLog = await _context.AuditLogs.FindAsync(id);
        if (auditLog == null)
        {
            return NotFound();
        }
        return Ok(auditLog);
    }
  
    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //Get all audit logs by user id
    
    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //Get all audit logs by date range
    [HttpGet("date-range")]
    public async Task<IActionResult> GetAuditLogsByDateRange(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate)
    {
        var start = startDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = endDate.ToDateTime(TimeOnly.MaxValue, DateTimeKind.Utc);

        var auditLogs = await _context.AuditLogs
            .Where(a => a.Timestamp >= start && a.Timestamp <= end)
            .ToListAsync();

        return Ok(auditLogs);
    }
    
    //---------------------------------------------------------------------------------------------------------------------------------------------------------------------
    //Get all audit logs logged in 1 day
    [HttpGet("one-day")]
    public async Task<IActionResult> GetAuditLogsByOneDay([FromQuery] DateOnly date)
    {
        var start = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var auditLogs = await _context.AuditLogs
            .Where(a => a.Timestamp >= start && a.Timestamp < end)
            .ToListAsync();

        return Ok(auditLogs);
    }
    
}

using MyApi.Data;
using MyApi.Models;

namespace MyApi.Middleware;

public class AuditLogMiddleware
{
    private readonly RequestDelegate _next;

    public AuditLogMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
    {
        // 1. Catch incoming API requests
        var endpoint = $"{context.Request.Method} {context.Request.Path}";
        
        // 2. Read the user ID
        var userId = context.User?.Identity?.Name;

        // 3. Get the current timestamp
        var timestamp = DateTime.UtcNow;

        // 4. Create an audit log entry
        var auditLog = new AuditLog
        {
            Endpoint = endpoint,
            // UserId = int.TryParse(userId, out var parsedUserId)
            //     ? parsedUserId
            //     : (int?)null,
            UserId = null,
            Timestamp = timestamp
        };

        // 5. Save the audit log to the database
        dbContext.AuditLogs.Add(auditLog);
        await dbContext.SaveChangesAsync();

        // 6. Continue to the next middleware
        await _next(context);
    }
}

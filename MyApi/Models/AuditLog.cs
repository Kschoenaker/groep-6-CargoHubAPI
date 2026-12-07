namespace MyApi.Models;

public class AuditLog
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public string Endpoint { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}

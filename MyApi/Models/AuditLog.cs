namespace MyApi.Models;

public class AuditLog
{
    public int id { get; set; }
    public string Endpoint { get; set; }
    public int User_id { get; set; }
    public DateTime timestamp { get; set; }
}
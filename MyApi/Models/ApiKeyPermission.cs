namespace MyApi.Models;

public class ApiKeyPermission
{
    public int Id { get; set; }

    public int ApiKeyProfileId { get; set; }

    public string Endpoint { get; set; } = string.Empty;

    public bool CanGet { get; set; }

    public bool CanPost { get; set; }

    public bool CanPut { get; set; }

    public bool CanDelete { get; set; }

    public ApiKeyProfile? ApiKeyProfile { get; set; }
}

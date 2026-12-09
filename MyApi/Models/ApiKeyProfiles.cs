namespace MyApi.Models;

// Een applicatieprofiel, zoals analytics_dashboard.
public class ApiKeyProfile
{
    public int Id { get; set; }

    public string App { get; set; } = string.Empty;

    public string ApiKeyHash { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public ICollection<ApiKeyPermission> Permissions { get; set; }
        = new List<ApiKeyPermission>();
}

// De toegangsrechten per endpoint binnen een profiel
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


// Request voor het aanmaken van een API-keyprofiel.
public class CreateApiKeyProfileRequest
{
    public string App { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;

    public List<ApiKeyPermissionRequest> Permissions { get; set; }
        = new List<ApiKeyPermissionRequest>();
}

// Request voor het aanpassen van de endpointrechten van een profiel.
public class UpdateApiKeyProfileRequest
{
    public bool IsActive { get; set; }

    public List<ApiKeyPermissionRequest> Permissions { get; set; }
        = new List<ApiKeyPermissionRequest>();
}

// De rechten voor één endpoint.
public class ApiKeyPermissionRequest
{
    public string Endpoint { get; set; } = string.Empty;

    public bool CanGet { get; set; }

    public bool CanPost { get; set; }

    public bool CanPut { get; set; }

    public bool CanDelete { get; set; }
}

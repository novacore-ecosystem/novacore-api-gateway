namespace NovaCore.Gateway.Yarp.Configuration;

public sealed class ServiceOptions
{
    /// <summary>Address of the service, for example http://product-service:8080.</summary>
    public string Url { get; set; } = string.Empty;
    /// <summary>Name shown in the combined API documentation.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Path prefix the gateway serves the service under; removed before forwarding.</summary>
    public string Path { get; set; } = string.Empty;
    /// <summary>Document path relative to the prefix; empty hides the service from the documentation.</summary>
    public string? SwaggerUrl { get; set; } = "swagger/v1/swagger.json";
    /// <summary>Rejects requests without a valid token before they reach the service.</summary>
    public bool RequireAuth { get; set; } = true;
    /// <summary>Paths below the prefix that need no token even when authentication is required.</summary>
    public string[] AnonymousPaths { get; set; } = [];
    /// <summary>Full paths forwarded unchanged, such as real-time hubs.</summary>
    public string[] PassThroughPaths { get; set; } = [];
    /// <summary>Turns the service off without removing its settings.</summary>
    public bool Enabled { get; set; } = true;
}

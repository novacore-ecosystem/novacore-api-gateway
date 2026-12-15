namespace NovaCore.Gateway.Yarp.Configuration;

public sealed class GatewayOptions
{
    public const string Section = "Gateway";

    /// <summary>Back-end services by key; the key is also the route and cluster id.</summary>
    public Dictionary<string, ServiceOptions> Services { get; set; } = [];
    /// <summary>Paths below a service prefix this gateway never forwards, answered as not found.</summary>
    public string[] BlockedPaths { get; set; } = [];
    /// <summary>When not empty, the only paths below a service prefix this gateway forwards besides the shared ones; the rest is answered as not found.</summary>
    public string[] AllowedPaths { get; set; } = [];
}

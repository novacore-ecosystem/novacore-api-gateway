namespace NovaCore.Gateway.Yarp.Configuration;

public sealed class GatewayOptions
{
    public const string Section = "Gateway";

    /// <summary>Back-end services by key; the key is also the route and cluster id.</summary>
    public Dictionary<string, ServiceOptions> Services { get; set; } = [];
}

using NovaCore.Gateway.Yarp.Configuration;
using NovaCore.Gateway.Yarp.Routing;

namespace NovaCore.Gateway.Yarp.Setup;

internal static class GatewaySetup
{
    /// <summary>
    /// Reads and checks the gateway settings; the process stops with the list of problems when they are wrong
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>The gateway options</returns>
    internal static GatewayOptions ReadOptions(IConfiguration configuration)
    {
        var options = configuration
            .GetSection(GatewayOptions.Section)
            .Get<GatewayOptions>() ?? new();
        var errors = GatewayOptionsValidator.Validate(options);
        if (errors.Count > 0)
            throw new InvalidOperationException($"Invalid gateway settings: {string.Join(" ", errors)}");

        return options;
    }

    /// <summary>
    /// Registers the gateway: options, token validation, CORS, health and the reverse proxy
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="options">Gateway options</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddGateway(
        this IServiceCollection services,
        IConfiguration configuration,
        GatewayOptions options)
    {
        services.AddSingleton(options);
        services.AddHealthChecks();
        services
            .AddTokenValidation(configuration, options)
            .AddBrowserCors(configuration);

        var routes = ProxyConfigFactory.BuildRoutes(options);
        var clusters = ProxyConfigFactory.BuildClusters(options);
        services
            .AddReverseProxy()
            .LoadFromMemory(routes, clusters);

        return services;
    }
}

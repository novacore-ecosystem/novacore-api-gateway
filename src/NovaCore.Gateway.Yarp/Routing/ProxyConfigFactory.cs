using NovaCore.Gateway.Yarp.Configuration;

using Yarp.ReverseProxy.Configuration;

namespace NovaCore.Gateway.Yarp.Routing;

internal static class ProxyConfigFactory
{
    /// <summary>
    /// Builds a prefix route and one unchanged route per pass-through path for every enabled service
    /// </summary>
    /// <param name="options">Gateway options</param>
    /// <returns>The routes</returns>
    internal static List<RouteConfig> BuildRoutes(GatewayOptions options)
    {
        List<RouteConfig> routes = [];

        var enabledServices = options.Services.Where(x => x.Value.Enabled);
        foreach (var (key, service) in enabledServices)
        {
            var prefix = service.Path.TrimEnd('/');
            routes.Add(new RouteConfig
            {
                RouteId = key,
                ClusterId = key,
                Match = new RouteMatch
                {
                    Path = $"{prefix}/{{**catch-all}}",
                },
                Transforms = [new Dictionary<string, string>
                {
                    ["PathRemovePrefix"] = prefix,
                }],
            });

            var index = 0;
            foreach (var path in service.PassThroughPaths)
            {
                routes.Add(new RouteConfig
                {
                    RouteId = $"{key}:pass-through:{index++}",
                    ClusterId = key,
                    Match = new RouteMatch
                    {
                        Path = $"{path.TrimEnd('/')}/{{**catch-all}}",
                    },
                });
            }
        }

        return routes;
    }

    /// <summary>
    /// Builds one cluster with a single destination for every enabled service
    /// </summary>
    /// <param name="options">Gateway options</param>
    /// <returns>The clusters</returns>
    internal static List<ClusterConfig> BuildClusters(GatewayOptions options)
    {
        var clusters = options.Services
            .Where(x => x.Value.Enabled)
            .Select(x => new ClusterConfig
            {
                ClusterId = x.Key,
                Destinations = new Dictionary<string, DestinationConfig>
                {
                    [x.Key] = new()
                    {
                        Address = x.Value.Url,
                    },
                },
            })
            .ToList();

        return clusters;
    }
}

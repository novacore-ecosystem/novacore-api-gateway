using NovaCore.Gateway.Yarp.Configuration;

namespace NovaCore.Gateway.Yarp.Routing;

internal static class ServiceLookup
{
    /// <summary>
    /// Finds the service whose prefix or pass-through path the request path belongs to
    /// </summary>
    /// <param name="options">Gateway options</param>
    /// <param name="path">Request path</param>
    /// <returns>The service and the path below its prefix, or null when no service owns the path</returns>
    internal static (ServiceOptions Service, string RelativePath)? Find(
        GatewayOptions options,
        string path)
    {
        var enabledServices = options.Services.Values.Where(x => x.Enabled);
        foreach (var service in enabledServices)
        {
            if (service.PassThroughPaths.Any(x => IsUnder(path, x)))
                return (service, path);

            if (IsUnder(path, service.Path))
                return (service, path[service.Path.TrimEnd('/').Length..]);
        }

        return null;
    }

    private static bool IsUnder(string path, string prefix)
    {
        var trimmed = prefix.TrimEnd('/');
        return path.Equals(trimmed, StringComparison.OrdinalIgnoreCase)
            || path.StartsWith(
                $"{trimmed}/",
                StringComparison.OrdinalIgnoreCase);
    }
}

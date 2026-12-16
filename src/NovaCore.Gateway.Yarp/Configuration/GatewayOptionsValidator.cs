namespace NovaCore.Gateway.Yarp.Configuration;

internal static class GatewayOptionsValidator
{
    /// <summary>
    /// Lists every problem of the gateway settings
    /// </summary>
    /// <param name="options">Gateway options</param>
    /// <returns>The problems; empty when the settings are valid</returns>
    internal static List<string> Validate(GatewayOptions options)
    {
        List<string> errors = [];

        var enabled = options.Services
            .Where(x => x.Value.Enabled)
            .ToArray();
        if (enabled.Length == 0)
            errors.Add("Gateway:Services needs at least one enabled service.");

        foreach (var (key, service) in enabled)
            errors.AddRange(ValidateService(key, service));

        if (options.BlockedPaths.Concat(options.AllowedPaths).Any(x => !IsRootedPath(x)))
            errors.Add("Gateway:BlockedPaths and Gateway:AllowedPaths must all start with '/'.");

        var duplicated = enabled
            .GroupBy(
                x => x.Value.Path.TrimEnd('/'),
                StringComparer.OrdinalIgnoreCase)
            .Where(x => x.Count() > 1)
            .Select(x => $"Path '{x.Key}' is used by more than one service.");
        errors.AddRange(duplicated);

        return errors;
    }

    /// <summary>
    /// Lists the problems of one service
    /// </summary>
    /// <param name="key">Service key</param>
    /// <param name="service">Service options</param>
    /// <returns>The problems</returns>
    private static List<string> ValidateService(
        string key,
        ServiceOptions service)
    {
        List<string> errors = [];
        var prefix = $"Gateway:Services:{key}";

        if (!Uri.TryCreate(service.Url, UriKind.Absolute, out _))
            errors.Add($"{prefix}:Url must be an absolute URL.");

        if (string.IsNullOrWhiteSpace(service.Name))
            errors.Add($"{prefix}:Name is required.");

        if (!IsRootedPath(service.Path))
            errors.Add($"{prefix}:Path must start with '/' and not be only '/'.");

        if (service.PassThroughPaths.Any(x => !IsRootedPath(x)))
            errors.Add($"{prefix}:PassThroughPaths must all start with '/'.");

        return errors;
    }

    private static bool IsRootedPath(
        string path) => path.StartsWith('/') && path.Trim('/').Length > 0;
}

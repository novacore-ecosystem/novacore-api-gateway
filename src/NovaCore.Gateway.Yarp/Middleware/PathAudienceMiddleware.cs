using NovaCore.Gateway.Yarp.Configuration;
using NovaCore.Gateway.Yarp.Routing;

namespace NovaCore.Gateway.Yarp.Middleware;

/// <summary>
/// Keeps a site from reaching paths meant for another audience, whatever spelling it uses
/// </summary>
/// <remarks>
/// The path is normalized first and the normalized form is what gets forwarded, so the checked path and the forwarded path cannot differ.
/// </remarks>
public sealed class PathAudienceMiddleware(
    RequestDelegate next,
    GatewayOptions options)
{
    /// <summary>
    /// Answers 400 for a disguised path and 404 for a path this gateway does not serve
    /// </summary>
    /// <param name="context">Http context</param>
    public async Task InvokeAsync(HttpContext context)
    {
        var raw = context.Request.Path.Value ?? string.Empty;

        var isNormalized = RequestPathNormalizer.TryNormalize(
            raw,
            out var path);
        if (!isNormalized)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        var found = ServiceLookup.Find(options, path);
        if (found is not null && IsRefused(found.Value.RelativePath))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        context.Request.Path = path;

        await next(context);
    }

    /// <summary>
    /// Whether the path below the service prefix is blocked or outside the allowed ones
    /// </summary>
    /// <param name="relativePath">Path below the service prefix</param>
    /// <returns>True when this gateway must not forward it</returns>
    private bool IsRefused(string relativePath)
    {
        var isBlocked = options.BlockedPaths.Any(x => RequestPathNormalizer.IsUnder(
            relativePath,
            x));
        if (isBlocked) return true;

        var hasAllowList = options.AllowedPaths.Length > 0;
        var isAllowed = options.AllowedPaths.Any(x => RequestPathNormalizer.IsUnder(
            relativePath,
            x));

        return hasAllowList && !isAllowed;
    }
}

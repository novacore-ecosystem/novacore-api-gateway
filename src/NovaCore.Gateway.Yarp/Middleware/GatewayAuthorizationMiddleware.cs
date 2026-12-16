using NovaCore.Gateway.Yarp.Configuration;
using NovaCore.Gateway.Yarp.Routing;

namespace NovaCore.Gateway.Yarp.Middleware;

/// <summary>
/// Rejects requests without a valid token for services that require one. Services still run their own full authorization
/// </summary>
public sealed class GatewayAuthorizationMiddleware(
    RequestDelegate next,
    GatewayOptions options)
{
    /// <summary>
    /// Answers 401 when the target service needs a token and the request has none
    /// </summary>
    /// <param name="context">Http context</param>
    /// <param name="environment">Host environment</param>
    public async Task InvokeAsync(
        HttpContext context,
        IWebHostEnvironment environment)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var found = ServiceLookup.Find(options, path);

        var requiresSignIn = found is not null
            && !NeedsNoToken(
                found.Value.Service,
                found.Value.RelativePath,
                path,
                environment)
            && context.User.Identity?.IsAuthenticated != true;
        if (requiresSignIn)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                Success = false,
                Message = GatewayMessages.Unauthorized,
                MessageCode = GatewayMessages.UnauthorizedCode,
            });
            return;
        }

        await next(context);
    }

    private static bool NeedsNoToken(
        ServiceOptions service,
        string relativePath,
        string path,
        IWebHostEnvironment environment)
    {
        var isDocument = environment.IsDevelopment() && path.EndsWith(
            "/swagger.json",
            StringComparison.OrdinalIgnoreCase);
        var isAnonymous = service.AnonymousPaths.Any(x => relativePath.StartsWith(
            x,
            StringComparison.OrdinalIgnoreCase));

        return !service.RequireAuth || isDocument || isAnonymous;
    }
}

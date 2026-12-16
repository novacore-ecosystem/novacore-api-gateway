using NovaCore.BuildingBlock.SharedKernel.Constants;

namespace NovaCore.Gateway.Yarp.Middleware;

/// <summary>
/// Forwards the incoming correlation id, or creates one so every service sees the same id for the request
/// </summary>
public sealed class CorrelationIdMiddleware(RequestDelegate next)
{
    /// <summary>
    /// Sets the correlation id header when it is missing and passes the request on
    /// </summary>
    /// <param name="context">Http context</param>
    public async Task InvokeAsync(HttpContext context)
    {
        var hasCorrelationId = context.Request.Headers.TryGetValue(
            HeaderKeyConstant.CorrelationId,
            out var value)
            && !string.IsNullOrWhiteSpace(value);

        if (!hasCorrelationId)
            context.Request.Headers[HeaderKeyConstant.CorrelationId] = Guid.NewGuid()
                .ToString();

        await next(context);
    }
}

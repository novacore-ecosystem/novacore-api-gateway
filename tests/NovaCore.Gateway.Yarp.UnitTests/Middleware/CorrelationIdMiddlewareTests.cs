using Microsoft.AspNetCore.Http;

using NovaCore.BuildingBlock.SharedKernel.Constants;
using NovaCore.Gateway.Yarp.Middleware;

namespace NovaCore.Gateway.Yarp.UnitTests.Middleware;

public sealed class CorrelationIdMiddlewareTests
{
    [Fact]
    public async Task Invoke_MissingId_CreatesOne()
    {
        var context = new DefaultHttpContext();

        await new CorrelationIdMiddleware(_ => Task.CompletedTask).InvokeAsync(context);

        Guid.TryParse(
            context.Request.Headers[HeaderKeyConstant.CorrelationId],
            out _)
            .ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_ExistingId_IsKept()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[HeaderKeyConstant.CorrelationId] = "abc";

        await new CorrelationIdMiddleware(_ => Task.CompletedTask).InvokeAsync(context);

        context.Request
            .Headers[HeaderKeyConstant.CorrelationId]
            .ToString()
            .ShouldBe("abc");
    }
}

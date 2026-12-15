using Microsoft.AspNetCore.Http;

using NovaCore.Gateway.Yarp.Configuration;
using NovaCore.Gateway.Yarp.Middleware;

namespace NovaCore.Gateway.Yarp.UnitTests.Middleware;

public sealed class PathAudienceMiddlewareTests
{
    private static async Task<(int Status, string? Forwarded)> Run(
        string path,
        string[]? blocked = null,
        string[]? allowed = null)
    {
        string? forwarded = null;
        var options = TestOptions.Gateway();
        options.BlockedPaths = blocked ?? ["/admin", "/internal"];
        options.AllowedPaths = allowed ?? [];
        var middleware = new PathAudienceMiddleware(
            context =>
            {
                forwarded = context.Request.Path.Value;
                return Task.CompletedTask;
            },
            options);
        var context = new DefaultHttpContext();
        context.Request.Path = path;

        await middleware.InvokeAsync(context);

        return (context.Response.StatusCode, forwarded);
    }

    [Theory]
    [InlineData("/api/product/admin/products")]
    [InlineData("/api/product/ADMIN/products")]
    [InlineData("/api/product//admin/products")]
    [InlineData("/api/product/public/../admin/products")]
    [InlineData("/api/product/admin;x=1/products")]
    [InlineData("/api/product/internal/x")]
    [InlineData("/api/product/%61dmin/products")]
    public async Task Invoke_BlockedPathInAnySpelling_Answers404(string path)
    {
        var (status, forwarded) = await Run(path);

        status.ShouldBe(404);
        forwarded.ShouldBeNull();
    }

    [Theory]
    [InlineData("/api/product/a\0b")]
    public async Task Invoke_DisguisedPath_Answers400(string path)
    {
        var (status, forwarded) = await Run(path);

        status.ShouldBe(400);
        forwarded.ShouldBeNull();
    }

    [Fact]
    public async Task Invoke_AllowedPath_ForwardsTheNormalizedPath()
    {
        var (status, forwarded) = await Run("/api/product//public/products");

        status.ShouldBe(200);
        forwarded.ShouldBe("/api/product/public/products");
    }

    [Fact]
    public async Task Invoke_AdminNameInsideOtherSegment_IsNotBlocked()
    {
        var (_, forwarded) = await Run("/api/product/public/products/admin");

        forwarded.ShouldBe("/api/product/public/products/admin");
    }

    [Fact]
    public async Task Invoke_AllowListWithoutTheShare_Answers404()
    {
        var (status, _) = await Run(
            "/api/product/public/products",
            blocked: [],
            allowed: ["/admin"]);

        status.ShouldBe(404);
    }

    [Fact]
    public async Task Invoke_AllowListWithThePath_Forwards()
    {
        var (status, forwarded) = await Run(
            "/api/product/admin/products",
            blocked: [],
            allowed: ["/admin"]);

        status.ShouldBe(200);
        forwarded.ShouldBe("/api/product/admin/products");
    }

    [Fact]
    public async Task Invoke_PathOfNoService_PassesOn()
    {
        var (_, forwarded) = await Run("/swagger");

        forwarded.ShouldBe("/swagger");
    }
}

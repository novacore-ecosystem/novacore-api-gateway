using System.Security.Claims;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

using NovaCore.Gateway.Yarp.Middleware;

namespace NovaCore.Gateway.Yarp.UnitTests.Middleware;

public sealed class GatewayAuthorizationMiddlewareTests
{
    private sealed class Environment(string name) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "t";
        public Microsoft.Extensions.FileProviders.IFileProvider WebRootFileProvider { get; set; } = null!;
        public string WebRootPath { get; set; } = "";
        public string EnvironmentName { get; set; } = name;
        public string ContentRootPath { get; set; } = "";
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } = null!;
    }

    private static async Task<(int Status, bool Reached)> Run(
        string path,
        bool authenticated,
        string environment = "Production")
    {
        var reached = false;
        var middleware = new GatewayAuthorizationMiddleware(
            _ =>
            {
                reached = true;
                return Task.CompletedTask;
            },
            TestOptions.Gateway());
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.Request.Path = path;
        if (authenticated)
            context.User = new ClaimsPrincipal(new ClaimsIdentity("test"));

        await middleware.InvokeAsync(context, new Environment(environment));

        return (context.Response.StatusCode, reached);
    }

    [Fact]
    public async Task Invoke_ProtectedPathWithoutToken_Answers401()
    {
        var (status, reached) = await Run(
            "/api/product/items",
            authenticated: false);

        status.ShouldBe(401);
        reached.ShouldBeFalse();
    }

    [Fact]
    public async Task Invoke_ProtectedPathWithToken_PassesOn()
    {
        var (_, reached) = await Run("/api/product/items", authenticated: true);

        reached.ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_AnonymousPath_PassesOn()
    {
        var (_, reached) = await Run(
            "/api/product/public/brands",
            authenticated: false);

        reached.ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_ServiceWithoutRequiredAuth_PassesOn()
    {
        var (_, reached) = await Run("/api/chat/rooms", authenticated: false);

        reached.ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_UnknownPath_PassesOn()
    {
        var (_, reached) = await Run("/health", authenticated: false);

        reached.ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_DocumentInDevelopment_PassesOn()
    {
        var (_, reached) = await Run(
            "/api/product/swagger/v1/swagger.json",
            authenticated: false,
            "Development");

        reached.ShouldBeTrue();
    }

    [Fact]
    public async Task Invoke_DocumentInProduction_Answers401()
    {
        var (status, _) = await Run(
            "/api/product/swagger/v1/swagger.json",
            authenticated: false);

        status.ShouldBe(401);
    }
}

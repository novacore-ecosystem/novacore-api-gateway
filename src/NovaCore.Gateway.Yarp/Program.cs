using Microsoft.AspNetCore.Server.Kestrel.Core;

using NovaCore.BuildingBlock.Observability.Logging;
using NovaCore.BuildingBlock.Observability.Logging.Configuration;
using NovaCore.BuildingBlock.Observability.Logging.Seq;
using NovaCore.BuildingBlock.Observability.Logging.Seq.Configuration;
using NovaCore.BuildingBlock.Observability.Tracing;
using NovaCore.BuildingBlock.Observability.Tracing.Configuration;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;
using NovaCore.BuildingBlock.Web.RequestLogging;
using NovaCore.BuildingBlock.Web.RequestLogging.Configuration;
using NovaCore.Gateway.Yarp.Middleware;
using NovaCore.Gateway.Yarp.Setup;
using NovaCore.Gateway.Yarp.Swagger;

using Serilog;
using Serilog.Events;

using Yarp.ReverseProxy.Model;

var builder = WebApplication.CreateBuilder(args);

// Personal secret files are added after environment variables and the command line, so they always win; only Vault is read later
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false);

var vault = builder.Configuration
    .GetSection("Vault")
    .Get<VaultOptions>() ?? new();
await builder.Configuration.AddVaultSecretsAsync(vault);

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging(
        "gateway-yarp",
        context.Configuration
            .GetSection("Logging:App")
            .Get<AppLoggingOptions>())
    .MinimumLevel.Override("Yarp.ReverseProxy", LogEventLevel.Warning)
    .WriteToSeq(
        context.Configuration
            .GetSection("Logging:Seq")
            .Get<SeqLoggingOptions>() ?? new()
            {
                Enabled = false,
            }));

builder.WebHost.ConfigureKestrel(options =>
{
    var httpPort = int.Parse(
        builder.Configuration["ASPNETCORE_HTTP_PORT"] ?? "8080");
    options.ListenAnyIP(
        httpPort,
        listen => listen.Protocols = HttpProtocols.Http1);
});

var gateway = GatewaySetup.ReadOptions(builder.Configuration);
builder.Services
    .AddGateway(builder.Configuration, gateway)
    .AddOtlpTracing(
        "gateway-yarp",
        builder.Configuration
            .GetSection("Tracing")
            .Get<TracingOptions>() ?? new()
            {
                Enabled = false,
            });

var app = builder.Build();

// Request log
app.UseAppRequestLogging(
    builder.Configuration
        .GetSection("RequestLogging")
        .Get<RequestLoggingOptions>(),
    (diagnosticContext, httpContext) =>
    {
        var proxy = httpContext.Features.Get<IReverseProxyFeature>();
        if (proxy is null) return;

        diagnosticContext.Set("Cluster", proxy.Cluster.Config.ClusterId);
        diagnosticContext.Set("Upstream", proxy.ProxiedDestination?.Model.Config.Address);
    });

app.MapHealthChecks("/health");
app.UseMiddleware<CorrelationIdMiddleware>();

// CORS answers preflight requests itself, before authentication, because a preflight never carries credentials
if (CorsSetup.GetOrigins(app.Configuration).Length > 0)
    app.UseCors(CorsSetup.PolicyName);

app.UseMiddleware<PathAudienceMiddleware>();
app.UseAuthentication();
app.UseMiddleware<GatewayAuthorizationMiddleware>();

app.MapGet(
    "/swagger",
    () => Results.Content(SwaggerIndexPage.Render(gateway), "text/html"));
app.MapReverseProxy();

app.Run();

/// <summary>
/// Entry point marker used by tests
/// </summary>
public partial class Program;

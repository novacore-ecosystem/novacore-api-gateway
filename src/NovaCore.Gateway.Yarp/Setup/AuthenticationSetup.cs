using System.Text;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using NovaCore.Gateway.Yarp.Routing;

namespace NovaCore.Gateway.Yarp.Setup;

internal static class AuthenticationSetup
{
    private const string _accessTokenQuery = "access_token";
    private const string _accessTokenCookie = "AccessToken";

    /// <summary>
    /// Validates bearer tokens with the same signing settings as the services: signature, issuer, audience and lifetime
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="gateway">Gateway options</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddTokenValidation(
        this IServiceCollection services,
        IConfiguration configuration,
        GatewayOptions gateway)
    {
        var jwt = configuration.GetSection("Jwt").Get<JwtSettings>() ?? new();
        var errors = jwt.Validate();
        if (errors.Count > 0)
            throw new InvalidOperationException($"Invalid Jwt settings: {string.Join(" ", errors)}");

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(bearer =>
            {
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.SecretKey)),
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                };
                bearer.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context => ReadHubToken(
                        context,
                        gateway),
                };
            });

        return services;
    }

    /// <summary>
    /// Takes the token of a real-time connection from the query string or the session cookie, since browsers cannot set headers on it
    /// </summary>
    /// <param name="context">Message received context</param>
    /// <param name="gateway">Gateway options</param>
    /// <returns>A completed task</returns>
    internal static async Task ReadHubToken(
        MessageReceivedContext context,
        GatewayOptions gateway)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var token = context.Request.Query[_accessTokenQuery].ToString();
        var cookieToken = context.Request.Cookies[_accessTokenCookie];
        var isPassThrough = gateway.Services.Values
            .Where(x => x.Enabled)
            .SelectMany(x => x.PassThroughPaths)
            .Any(x => path.StartsWith(x, StringComparison.OrdinalIgnoreCase));

        if (!isPassThrough) return;

        var hubToken = string.IsNullOrEmpty(token) ? cookieToken : token;
        if (!string.IsNullOrEmpty(hubToken))
            context.Token = hubToken;

        await Task.CompletedTask;
    }
}

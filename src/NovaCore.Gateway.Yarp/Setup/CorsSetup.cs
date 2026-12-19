namespace NovaCore.Gateway.Yarp.Setup;

internal static class CorsSetup
{
    internal const string PolicyName = "browser";

    /// <summary>
    /// Allows the configured browser origins with credentials; none means no cross-origin access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddBrowserCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = GetOrigins(configuration);
        if (origins.Length == 0)
            return services.AddCors();

        services.AddCors(cors => cors.AddPolicy(
            PolicyName,
            policy => policy
                .WithOrigins(origins)
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials()));

        return services;
    }

    /// <summary>
    /// Reads the browser origins
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>A collection of origins</returns>
    internal static string[] GetOrigins(IConfiguration configuration)
        => configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];
}

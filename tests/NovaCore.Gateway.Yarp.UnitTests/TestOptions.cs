using NovaCore.Gateway.Yarp.Configuration;

namespace NovaCore.Gateway.Yarp.UnitTests;

internal static class TestOptions
{
    internal static GatewayOptions Gateway() => new()
    {
        Services = new()
        {
            ["product"] = new()
            {
                Url = "http://product:8080",
                Name = "Product",
                Path = "/api/product",
                AnonymousPaths = ["/public/"],
            },
            ["chat"] = new()
            {
                Url = "http://chat:8080",
                Name = "Chat",
                Path = "/api/chat",
                RequireAuth = false,
                PassThroughPaths = ["/hubs/chat"],
            },
        },
    };
}

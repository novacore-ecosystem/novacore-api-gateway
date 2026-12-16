using NovaCore.Gateway.Yarp.Routing;

namespace NovaCore.Gateway.Yarp.UnitTests.Routing;

public sealed class ProxyConfigFactoryTests
{
    [Fact]
    public void BuildRoutes_PrefixRouteRemovesThePrefix()
    {
        var routes = ProxyConfigFactory.BuildRoutes(TestOptions.Gateway());

        var product = routes.Single(x => x.RouteId == "product");
        product.Match.Path.ShouldBe("/api/product/{**catch-all}");
        product.Transforms!
            .Single()["PathRemovePrefix"]
            .ShouldBe("/api/product");
    }

    [Fact]
    public void BuildRoutes_PassThroughRouteKeepsThePath()
    {
        var routes = ProxyConfigFactory.BuildRoutes(TestOptions.Gateway());

        var hub = routes.Single(x => x.RouteId == "chat:pass-through:0");
        hub.ClusterId.ShouldBe("chat");
        hub.Match.Path.ShouldBe("/hubs/chat/{**catch-all}");
        hub.Transforms.ShouldBeNull();
    }

    [Fact]
    public void BuildRoutes_DisabledServiceHasNoRoute()
    {
        var options = TestOptions.Gateway();
        options.Services["chat"].Enabled = false;

        var routes = ProxyConfigFactory.BuildRoutes(options);

        routes.ShouldAllBe(x => x.ClusterId == "product");
    }

    [Fact]
    public void BuildClusters_HasOneDestinationPerService()
    {
        var clusters = ProxyConfigFactory.BuildClusters(TestOptions.Gateway());

        clusters.Count.ShouldBe(2);
        clusters
            .Single(x => x.ClusterId == "product")
            .Destinations!["product"]
            .Address
            .ShouldBe("http://product:8080");
    }

    [Theory]
    [InlineData("/api/product/items", "product", "/items")]
    [InlineData("/api/product", "product", "")]
    [InlineData("/hubs/chat/negotiate", "chat", "/hubs/chat/negotiate")]
    public void Find_PathOfAService_ReturnsTheServiceAndTheRelativePath(
        string path,
        string name,
        string relative)
    {
        var found = ServiceLookup.Find(TestOptions.Gateway(), path);

        found.ShouldNotBeNull();
        found.Value.Service.Name.ToLowerInvariant().ShouldBe(name);
        found.Value.RelativePath.ShouldBe(relative);
    }

    [Theory]
    [InlineData("/api/products")]
    [InlineData("/other")]
    public void Find_UnknownPath_ReturnsNull(string path)
    {
        ServiceLookup.Find(TestOptions.Gateway(), path).ShouldBeNull();
    }
}

using NovaCore.Gateway.Yarp.Swagger;

namespace NovaCore.Gateway.Yarp.UnitTests.Swagger;

public sealed class SwaggerIndexPageTests
{
    [Fact]
    public void Render_ListsTheDocumentOfEachService()
    {
        var html = SwaggerIndexPage.Render(TestOptions.Gateway());

        html.ShouldContain("url: '/api/product/swagger/v1/swagger.json', name: 'Product'");
        html.ShouldContain("url: '/api/chat/swagger/v1/swagger.json', name: 'Chat'");
    }

    [Fact]
    public void Render_ServiceWithoutDocument_IsLeftOut()
    {
        var options = TestOptions.Gateway();
        options.Services["chat"].SwaggerUrl = null;

        var html = SwaggerIndexPage.Render(options);

        html.ShouldNotContain("name: 'Chat'");
    }
}

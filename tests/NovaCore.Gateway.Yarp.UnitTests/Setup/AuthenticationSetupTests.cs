using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;

using NovaCore.Gateway.Yarp.Setup;

namespace NovaCore.Gateway.Yarp.UnitTests.Setup;

public sealed class AuthenticationSetupTests
{
    [Fact]
    public async Task ReadHubToken_QueryToken_IsUsed()
    {
        var context = CreateContext(
            "/hubs/chat/negotiate",
            "?access_token=query-token",
            null);

        await AuthenticationSetup.ReadHubToken(context, TestOptions.Gateway());

        context.Token.ShouldBe("query-token");
    }

    [Fact]
    public async Task ReadHubToken_NoQueryToken_UsesSessionCookie()
    {
        var context = CreateContext(
            "/hubs/chat/negotiate",
            "",
            "AccessToken=cookie-token");

        await AuthenticationSetup.ReadHubToken(context, TestOptions.Gateway());

        context.Token.ShouldBe("cookie-token");
    }

    [Fact]
    public async Task ReadHubToken_QueryAndCookie_QueryWins()
    {
        var context = CreateContext(
            "/hubs/chat",
            "?access_token=query-token",
            "AccessToken=cookie-token");

        await AuthenticationSetup.ReadHubToken(context, TestOptions.Gateway());

        context.Token.ShouldBe("query-token");
    }

    [Fact]
    public async Task ReadHubToken_NotAHubPath_IgnoresCookieAndQuery()
    {
        var context = CreateContext(
            "/api/product/items",
            "?access_token=query-token",
            "AccessToken=cookie-token");

        await AuthenticationSetup.ReadHubToken(context, TestOptions.Gateway());

        context.Token.ShouldBeNull();
    }

    private static MessageReceivedContext CreateContext(
        string path,
        string query,
        string? cookie)
    {
        var http = new DefaultHttpContext();
        http.Request.Path = path;
        http.Request.QueryString = new QueryString(query);
        if (cookie is not null)
            http.Request.Headers.Cookie = cookie;

        return new MessageReceivedContext(
            http,
            new AuthenticationScheme("Bearer", null, typeof(JwtBearerHandler)),
            new JwtBearerOptions());
    }
}

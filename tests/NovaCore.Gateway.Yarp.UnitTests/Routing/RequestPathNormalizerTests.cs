using NovaCore.Gateway.Yarp.Routing;

namespace NovaCore.Gateway.Yarp.UnitTests.Routing;

public sealed class RequestPathNormalizerTests
{
    [Theory]
    [InlineData("/api/product//admin/x", "/api/product/admin/x")]
    [InlineData("//admin", "/admin")]
    [InlineData("/public/../admin", "/admin")]
    [InlineData("/a/./b", "/a/b")]
    [InlineData("/admin;x=1/users", "/admin/users")]
    [InlineData("\\admin\\users", "/admin/users")]
    [InlineData("/ADMIN/Users", "/ADMIN/Users")]
    [InlineData("", "/")]
    public void TryNormalize_HiddenForms_ReturnsTheSimpleForm(
        string path,
        string expected)
    {
        var ok = RequestPathNormalizer.TryNormalize(path, out var normalized);

        ok.ShouldBeTrue();
        normalized.ShouldBe(expected);
    }

    [Theory]
    [InlineData("/%61dmin")]
    [InlineData("/a%2fb")]
    [InlineData("/../admin")]
    [InlineData("/a\0b")]
    public void TryNormalize_DisguisedPath_IsRejected(string path)
    {
        var ok = RequestPathNormalizer.TryNormalize(path, out _);

        ok.ShouldBeFalse();
    }

    [Theory]
    [InlineData("/admin", "/admin", true)]
    [InlineData("/ADMIN/users", "/admin", true)]
    [InlineData("/admin/users", "/admin/", true)]
    [InlineData("/administrators", "/admin", false)]
    [InlineData("/public/admin", "/admin", false)]
    public void IsUnder_MatchesWholeSegmentsWithoutCase(
        string path,
        string prefix,
        bool expected)
        => RequestPathNormalizer.IsUnder(path, prefix).ShouldBe(expected);
}

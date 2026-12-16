using NovaCore.Gateway.Yarp.Configuration;

namespace NovaCore.Gateway.Yarp.UnitTests.Configuration;

public sealed class GatewayOptionsValidatorTests
{
    [Fact]
    public void Validate_ValidOptions_HasNoErrors()
    {
        var errors = GatewayOptionsValidator.Validate(TestOptions.Gateway());

        errors.ShouldBeEmpty();
    }

    [Fact]
    public void Validate_NoServices_Fails()
    {
        var errors = GatewayOptionsValidator.Validate(new GatewayOptions());

        errors.ShouldContain(x => x.Contains("at least one"));
    }

    [Fact]
    public void Validate_BadService_ReportsEveryProblem()
    {
        var options = new GatewayOptions
        {
            Services = new()
            {
                ["x"] = new()
                {
                    Url = "nope",
                    Name = "",
                    Path = "api",
                },
            },
        };

        var errors = GatewayOptionsValidator.Validate(options);

        errors.Count.ShouldBe(3);
    }

    [Fact]
    public void Validate_DuplicatedPath_Fails()
    {
        var options = TestOptions.Gateway();
        options.Services["other"] = new()
        {
            Url = "http://o:8080",
            Name = "Other",
            Path = "/api/product/",
        };

        var errors = GatewayOptionsValidator.Validate(options);

        errors.ShouldContain(x => x.Contains("more than one"));
    }

    [Fact]
    public void Validate_DisabledServiceIsIgnored()
    {
        var options = TestOptions.Gateway();
        options.Services["off"] = new()
        {
            Url = "bad",
            Name = "",
            Path = "x",
            Enabled = false,
        };

        var errors = GatewayOptionsValidator.Validate(options);

        errors.ShouldBeEmpty();
    }

    [Fact]
    public void JwtSettings_WeakKey_Fails()
    {
        var jwt = new JwtSettings
        {
            SecretKey = "short",
            Issuer = "i",
            Audience = "a",
        };

        jwt.Validate().ShouldContain(x => x.Contains("SecretKey"));
    }
}

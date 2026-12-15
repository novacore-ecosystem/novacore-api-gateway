namespace NovaCore.Gateway.Yarp.Configuration;

public sealed class JwtSettings
{
    /// <summary>Signing key shared with the services.</summary>
    public string SecretKey { get; set; } = string.Empty;
    /// <summary>Expected issuer.</summary>
    public string Issuer { get; set; } = string.Empty;
    /// <summary>Expected audience.</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Lists what is missing or too weak.
    /// </summary>
    /// <returns>The problems; empty when the settings are valid</returns>
    public List<string> Validate()
    {
        List<string> errors = [];

        if (SecretKey.Length < 32)
            errors.Add("SecretKey needs at least 32 characters.");

        if (string.IsNullOrWhiteSpace(Issuer))
            errors.Add("Issuer is required.");

        if (string.IsNullOrWhiteSpace(Audience))
            errors.Add("Audience is required.");

        return errors;
    }
}

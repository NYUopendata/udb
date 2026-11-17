using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace IP.Verification.Api.Security;

public sealed class IdentityOptions
{
    public string Profile { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string PublicKeyPem { get; set; } = "";
    public string SessionEndpoint { get; set; } = "";
    public int SessionTimeoutSeconds { get; set; } = 5;

    internal RsaSecurityKey CreateValidationKey()
    {
        var pem = PublicKeyPem.AsSpan().Trim();
        if (!PemEncoding.TryFind(pem, out var fields) || !pem[fields.Label].SequenceEqual("PUBLIC KEY") ||
            fields.Location.GetOffsetAndLength(pem.Length) != (0, pem.Length))
            throw new CryptographicException();
        var bytes = Convert.FromBase64String(pem[fields.Base64Data].ToString());
        using var rsa = RSA.Create();
        rsa.ImportSubjectPublicKeyInfo(bytes, out var read);
        if (read != bytes.Length || rsa.KeySize < 2048) throw new CryptographicException();
        return new RsaSecurityKey(rsa.ExportParameters(false));
    }
}

internal sealed class IdentityOptionsValidator : IValidateOptions<IdentityOptions>
{
    public ValidateOptionsResult Validate(string? name, IdentityOptions options)
    {
        var errors = new List<string>();
        if (options.Profile != "Udb") errors.Add("Identity:Profile must explicitly select Udb.");
        if (string.IsNullOrWhiteSpace(options.Issuer)) errors.Add("Identity:Issuer is required.");
        if (string.IsNullOrWhiteSpace(options.Audience)) errors.Add("Identity:Audience is required.");
        if (!Uri.TryCreate(options.SessionEndpoint, UriKind.Absolute, out var endpoint) ||
            endpoint.Scheme != Uri.UriSchemeHttps || string.IsNullOrEmpty(endpoint.Host) ||
            endpoint.UserInfo.Length != 0 || endpoint.Query.Length != 0 || endpoint.Fragment.Length != 0)
            errors.Add("Identity:SessionEndpoint must be a trusted HTTPS URL without credentials, query or fragment.");
        if (options.SessionTimeoutSeconds <= 0 || options.SessionTimeoutSeconds > int.MaxValue / 1000)
            errors.Add("Identity:SessionTimeoutSeconds must fit a positive HttpClient timeout.");
        try { _ = options.CreateValidationKey(); }
        catch (Exception error) when (error is CryptographicException or ArgumentException or FormatException)
        {
            errors.Add("Identity:PublicKeyPem must contain one RSA PUBLIC KEY of at least 2048 bits; private material is not accepted.");
        }
        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}

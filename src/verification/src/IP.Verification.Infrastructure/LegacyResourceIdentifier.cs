using System.Text;

namespace IP.Verification.Infrastructure;

// Reversible opaque identifier, not an authorization or confidentiality boundary.
internal sealed class LegacyResourceIdentifier
{
    private readonly UnicodeEncoding encoding = new(false, false, true);

    public string Encode(string key)
    {
        if (string.IsNullOrWhiteSpace(key) || key.Length > 12)
            throw new ArgumentException("A legacy key of at most 12 UTF-16 code units is required.");
        return "l" + Convert.ToHexStringLower(encoding.GetBytes(key));
    }

    public bool TryDecode(string identifier, out string key)
    {
        key = string.Empty;
        if (identifier is null || identifier.Length is < 5 or > 49 || identifier[0] != 'l' ||
            (identifier.Length - 1) % 4 != 0) return false;
        try
        {
            var decoded = encoding.GetString(Convert.FromHexString(identifier[1..]));
            if (Encode(decoded) != identifier) return false;
            key = decoded;
            return true;
        }
        catch (ArgumentException) { return false; }
        catch (FormatException) { return false; }
    }
}

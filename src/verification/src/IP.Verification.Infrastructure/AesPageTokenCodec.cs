using System.Security.Cryptography;
using System.Text;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Infrastructure;

// Deployment supplies a shared 256-bit key; tokens do not contain or confer authorization.
public sealed class AesPageTokenCodec : IPageTokenCodec
{
    private readonly byte[] key;
    private static readonly byte[] Purpose = Encoding.UTF8.GetBytes("verification.configuration-page.v1");
    public AesPageTokenCodec(byte[] key)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (key.Length != 32) throw new ArgumentException("A 256-bit pagination key is required.");
        this.key = key.ToArray();
    }
    public string Protect(string content)
    {
        var plain = Encoding.UTF8.GetBytes(content); var packed = new byte[1 + 12 + 16 + plain.Length]; packed[0] = 1;
        RandomNumberGenerator.Fill(packed.AsSpan(1, 12));
        using var aes = new AesGcm(key, 16);
        aes.Encrypt(packed.AsSpan(1, 12), plain, packed.AsSpan(29), packed.AsSpan(13, 16), Purpose);
        return Encode(packed);
    }
    public bool TryUnprotect(string token, out string? content)
    {
        content = null;
        if (token is not { Length: >= 39 and <= 4096 }) return false;
        try
        {
            var base64 = token.Replace('-', '+').Replace('_', '/');
            var packed = Convert.FromBase64String(base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '='));
            if (packed.Length < 29 || packed[0] != 1 || Encode(packed) != token) return false;
            var plain = new byte[packed.Length - 29]; using var aes = new AesGcm(key, 16);
            aes.Decrypt(packed.AsSpan(1, 12), packed.AsSpan(29), packed.AsSpan(13, 16), plain, Purpose);
            content = Encoding.UTF8.GetString(plain); return true;
        }
        catch (Exception e) when (e is FormatException or CryptographicException) { return false; }
    }
    private static string Encode(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

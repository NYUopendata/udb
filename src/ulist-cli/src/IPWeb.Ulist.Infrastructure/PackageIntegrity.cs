using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace IPWeb.Ulist.Infrastructure;

internal sealed class PackageTokenHash(string prefix) : IDisposable
{
    private readonly IncrementalHash hash = Create(prefix);
    private static IncrementalHash Create(string prefix)
    {
        var value = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        value.AppendData(Encoding.UTF8.GetBytes(prefix));
        return value;
    }
    public void Add(string? value, char kind)
    {
        var bytes = value is null ? [] : Encoding.UTF8.GetBytes(value);
        Span<byte> header = stackalloc byte[5];
        header[0] = (byte)(value is null ? 'n' : kind);
        BinaryPrimitives.WriteUInt32BigEndian(header[1..], checked((uint)bytes.Length));
        hash.AppendData(header);
        hash.AppendData(bytes);
    }
    public void Add(int value) => Add(value.ToString(CultureInfo.InvariantCulture), 'i');
    public string Finish() => Convert.ToHexStringLower(hash.GetHashAndReset());
    public void Dispose() => hash.Dispose();
}

public sealed class ImportPackageException(string code, string? sheet = null, int? row = null) : Exception(code)
{
    public string Code { get; } = code;
    public string? Sheet { get; } = sheet;
    public int? Row { get; } = row;
}

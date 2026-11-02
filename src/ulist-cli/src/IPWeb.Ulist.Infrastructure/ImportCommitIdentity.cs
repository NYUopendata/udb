using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.Infrastructure;

public static class ImportCommitIdentity
{
    public static string Hash<T>(T value) => Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));
    public static ImportCommitRequest Create(VerifiedImportPackage package, CampusQueryScope baseline, IReadOnlyCollection<CampusSchoolKey> skips, string? replaceBatch)
    {
        var providers = package.Origins.Values.Select(o => o.Provider).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var hash = Hash(new { Version = "ulist.import-request.v1", package.Scope, package.ContentFingerprint, Providers = providers,
            Baseline = baseline, Skips = skips.Distinct().OrderBy(s => s.Provider, StringComparer.Ordinal).ThenBy(s => s.SchoolId, StringComparer.Ordinal).ToArray() });
        return new(package.Scope, package.ContentFingerprint, hash, providers, replaceBatch);
    }
}

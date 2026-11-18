using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class SignatureEvidenceOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public string RootPath { get; set; } = "";
    public int DependencyTimeoutSeconds { get; set; }
    public bool IsValid(IWebHostEnvironment environment)
    {
        if (Mode == "Unconfigured") return true;
        if (Mode != "IsolatedLocal" || DependencyTimeoutSeconds <= 0 || DependencyTimeoutSeconds > (uint.MaxValue - 1) / 1000
            || string.IsNullOrWhiteSpace(RootPath) || !Path.IsPathFullyQualified(RootPath)) return false;
        try
        {
            var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(RootPath));
            var web = Path.TrimEndingDirectorySeparator(Path.GetFullPath(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot")));
            var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            return LinkFree(root) && LinkFree(web) && !root.Equals(web, comparison)
                && !root.StartsWith(web + Path.DirectorySeparatorChar, comparison);
        }
        catch (Exception e) when (e is ArgumentException or NotSupportedException or IOException or UnauthorizedAccessException) { return false; }
    }
    private static bool LinkFree(string path)
    {
        // Reject aliases rather than relying on a lexical web-root comparison that links can bypass.
        for (var directory = new DirectoryInfo(path); directory is not null; directory = directory.Parent)
            if (directory.LinkTarget is not null || directory.Exists && (directory.Attributes & FileAttributes.ReparsePoint) != 0) return false;
        return true;
    }
}
internal static class SignatureEvidenceRegistration
{
    public static IServiceCollection AddSignatureEvidence(this IServiceCollection services)
    {
        services.AddOptions<SignatureEvidenceOptions>().BindConfiguration("VerificationSignatures")
            .Validate<IWebHostEnvironment>((o, environment) => o.IsValid(environment), "Invalid signature storage configuration.")
            .Validate<IOptions<VerificationPersistenceOptions>>((o, persistence) => o.Mode == "Unconfigured" || persistence.Value.Mode == "IsolatedSql",
                "Native signature storage requires isolated persistence.").ValidateOnStart();
        services.TryAddScoped<ISignatureFileStore>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            return options.Mode == "Unconfigured" ? new UnconfiguredSignatureFileStore() : new LocalSignatureFileStore(options.RootPath);
        });
        services.TryAddScoped<ISignatureEvidenceVerifier>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<SignatureEvidenceOptions>>().Value;
            if (options.Mode == "Unconfigured") return new UnconfiguredSignatureEvidenceVerifier();
            var sql = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return new SqlNativeSignatureEvidenceVerifier(new(sql.ConnectionString, sql.ExpectedMachine),
                provider.GetRequiredService<ISignatureFileStore>(), TimeSpan.FromSeconds(options.DependencyTimeoutSeconds));
        });
        return services;
    }
}

internal sealed class UnconfiguredSignatureFileStore : ISignatureFileStore
{
    public Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> bytes, CancellationToken ct)
        => throw new IOException("Signature storage is not configured.");
    public Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct)
        => throw new IOException("Signature storage is not configured.");
}

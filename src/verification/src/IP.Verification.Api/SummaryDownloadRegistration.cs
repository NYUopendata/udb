using IP.Verification.Application;
using IP.Verification.Application.Persistence;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

internal sealed class SummaryDownloadOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumDocumentBytes { get; set; }
    public bool IsValid() => Mode == "Unconfigured" || Mode == "Enabled" && MaximumDocumentBytes > 0;
}
public sealed record SummaryDownloadRuntime(VerificationSummaryDownloadService? Service);
internal static class SummaryDownloadRegistration
{
    public static IServiceCollection AddSummaryDownloads(this IServiceCollection services)
    {
        services.AddOptions<SummaryDownloadOptions>().BindConfiguration("VerificationSummaryDownload")
            .Validate(o => o.IsValid(), "Invalid summary download configuration.").ValidateOnStart();
        services.TryAddScoped<IVerificationSummaryDocumentProvider, UnconfiguredSummaryDocumentProvider>();
        services.AddScoped<SummaryDownloadRuntime>(provider =>
        {
            var options = provider.GetRequiredService<IOptions<SummaryDownloadOptions>>().Value;
            if (options.Mode == "Unconfigured") return new(null);
            var reads = provider.GetRequiredService<SchoolProgressRuntime>().SummaryService;
            return reads is null ? new(null) : new(new(reads,
                provider.GetRequiredService<IVerificationSummaryDocumentProvider>(), options.MaximumDocumentBytes));
        });
        return services;
    }
}

internal sealed class UnconfiguredSummaryDocumentProvider : IVerificationSummaryDocumentProvider
{
    public Task<VerificationSummaryDocument?> CreateAsync(VerificationSummaryView summary, CancellationToken cancellationToken)
    { cancellationToken.ThrowIfCancellationRequested(); throw new VerificationSummaryDocumentUnavailableException(); }
    public Task<bool> IsCurrentAsync(VerificationSummaryView summary, string contentVersion, CancellationToken cancellationToken)
    { cancellationToken.ThrowIfCancellationRequested(); throw new VerificationSummaryDocumentUnavailableException(); }
}

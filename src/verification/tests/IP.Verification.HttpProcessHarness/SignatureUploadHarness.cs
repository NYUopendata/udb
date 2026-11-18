using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace IP.Verification.HttpProcessHarness;

internal static partial class HarnessProgram
{
    private static bool ValidSignature(HttpHarnessRequest input)
    {
        if (input.SignatureRoot is null) return input.SignaturePause is null;
        if (input.SignaturePause is not (null or "first-file" or "response")) return false;
        var root = Path.GetFullPath(input.SignatureRoot);
        return root == input.SignatureRoot && Path.GetDirectoryName(root) == Path.TrimEndingDirectorySeparator(Path.GetTempPath())
            && Path.GetFileName(root).StartsWith("verification-upload-app-", StringComparison.Ordinal);
    }

    private static void ConfigureSignatures(IWebHostBuilder builder, HttpHarnessRequest input)
    {
        if (input.SignatureRoot is null) return;
        builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["VerificationBatchExecution:Mode"] = "Unconfigured",
            ["VerificationProgress:Mode"] = "Enabled", ["VerificationProgress:MaximumSnapshotAgeSeconds"] = "60",
            ["VerificationSignatures:Mode"] = "IsolatedLocal", ["VerificationSignatures:RootPath"] = input.SignatureRoot,
            ["VerificationSignatures:DependencyTimeoutSeconds"] = "120"
        }));
        builder.ConfigureServices(services =>
        {
            if (input.SignaturePause == "first-file")
            {
                services.RemoveAll<ISignatureFileStore>();
                services.AddScoped<ISignatureFileStore>(_ => new FileSavePause(new LocalSignatureFileStore(input.SignatureRoot)));
            }
            if (input.SignaturePause == "response") services.Configure<MvcOptions>(o => o.Filters.Add(new SignatureResponsePause()));
        });
    }

    private sealed class FileSavePause(ISignatureFileStore inner) : ISignatureFileStore
    {
        public async Task<StoredSignatureFile> SaveAsync(Guid id, ReadOnlyMemory<byte> content, CancellationToken ct)
        {
            var saved = await inner.SaveAsync(id, content, ct);
            // The actual private blob is durable; the group service has not yet received its first receipt.
            Emit("signature-file-saved", id.ToString("N"));
            await Task.Delay(Timeout.InfiniteTimeSpan, ct);
            return saved;
        }
        public Task<byte[]?> ReadAsync(StoredSignatureFile expected, CancellationToken ct) => inner.ReadAsync(expected, ct);
    }

    private sealed class SignatureResponsePause : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            if (context.HttpContext.Request.Method == "POST"
                && context.HttpContext.Request.Path.Value!.EndsWith("/signatureSubmissions", StringComparison.Ordinal)
                && context.Result is OkObjectResult)
            {
                // Product controller has the committed receipt; serialization/headers have not begun.
                Emit("signature-committed", "before-response");
                await Task.Delay(Timeout.InfiniteTimeSpan, context.HttpContext.RequestAborted);
            }
            await next();
        }
    }
}

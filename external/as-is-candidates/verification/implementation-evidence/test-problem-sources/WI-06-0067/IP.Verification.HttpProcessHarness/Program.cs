using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace IP.Verification.HttpProcessHarness;

// Test-only process. Product Program/controllers/worker run unchanged, with fixture
// identity/access dependencies. Secrets never appear in argv, events or artifacts.
internal static partial class HarnessProgram
{
    public static async Task<int> Main()
    {
        try
        {
            var input = JsonSerializer.Deserialize<HttpHarnessRequest>((await Console.In.ReadLineAsync())!);
            if (Environment.GetEnvironmentVariable("VERIFICATION_HTTP_PROCESS_HARNESS") != "isolated-batch-http-v1" || !Valid(input))
            { Emit("rejected", ""); return 3; }
            var database = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
                Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await using (var guard = await database.OpenAsync()) { }
            await using (var factory = new ProductFactory(input!, database))
            {
                factory.UseKestrel(options => options.Listen(IPAddress.Loopback, 0));
                factory.StartServer();
                var address = factory.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.Single();
                var uri = new Uri(address);
                if (uri.Scheme != "http" || uri.Host != "127.0.0.1" || uri.Port == 0) throw new InvalidOperationException();
                Emit("ready", address);
                if (await Console.In.ReadLineAsync() != "stop") return 4;
            }
            Emit("stopped", ""); return 0;
        }
        catch (Exception error)
        { Emit("failed", error.GetType().Name); return 2; }
    }
    private static bool Valid(HttpHarnessRequest? input)
    {
        if (input is null || !VerificationTarget.TryParse(input.Parent, out var parent)
            || parent!.Kind != VerificationTargetKind.SchoolVerification
            || !parent.Period.StartsWith("fixture-command-", StringComparison.Ordinal) || parent.School != "s1"
            || input.Actor is null || input.Actor.Issuer != "https://identity.example.invalid" || input.Actor.Subject == Guid.Empty
            || input.Actor.LegacyUserKey is not ("actual-school-user" or "remapped-school-user")
            || input.GrantedChecks is null || input.GrantedChecks.Any(x => x is not ("c1" or "c2"))
            || input.PauseAfterIndex is < 0 or > 1 || input.ActorStatus is not ("Current" or "Inactive" or "Unavailable")
            || !ValidSignature(input) || string.IsNullOrWhiteSpace(input.PublicKeyPem) || input.PublicKeyPem.Length > 4096) return false;
        try { using var key = RSA.Create(); key.ImportFromPem(input.PublicKeyPem); return key.KeySize >= 2048; }
        catch (ArgumentException) { return false; }
        catch (CryptographicException) { return false; }
    }
    internal static void Emit(string kind, string value)
    {
        // TextWriter supplied by Console serializes concurrent worker/HTTP event writes.
        Console.WriteLine(JsonSerializer.Serialize(new HarnessEvent(kind, value)));
        Console.Out.Flush();
    }
    private sealed class ProductFactory(HttpHarnessRequest input, IsolatedSqlDatabase database) : WebApplicationFactory<global::Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureLogging(log => log.ClearProviders());
            builder.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Identity:Profile"] = "Udb", ["Identity:Issuer"] = "https://identity.example.invalid", ["Identity:Audience"] = "batch-http-process",
                ["Identity:PublicKeyPem"] = input.PublicKeyPem, ["Identity:SessionEndpoint"] = "https://identity.example.invalid/auth/api/v1/auth/session",
                ["VerificationPersistence:Mode"] = "IsolatedSql", ["VerificationPersistence:ConnectionString"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION"),
                ["VerificationPersistence:ExpectedMachine"] = Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE"), ["VerificationPersistence:IdempotencyRetentionSeconds"] = "300",
                ["VerificationBatch:Mode"] = "Enabled", ["VerificationBatch:MaximumItems"] = "10",
                ["VerificationBatchExecution:Mode"] = "Enabled", ["VerificationBatchExecution:MaximumOperationsPerScan"] = "1", ["VerificationBatchExecution:PollIntervalMilliseconds"] = "20"
            }));
            ConfigureSignatures(builder, input);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<IAccessGrantSource>(); services.AddSingleton<IAccessGrantSource>(new FixtureAccess(input));
                services.AddSingleton<IBatchActorResolver>(new FixtureResolver(input));
                services.AddHttpClient("IdentitySession").ConfigurePrimaryHttpMessageHandler(() => new FixtureSession());
                if (input.PauseAfterIndex is { } index)
                {
                    services.RemoveAll<IBatchItemRunner>();
                    services.AddScoped<IBatchItemRunner>(_ => new CommitPause(new SqlBatchItemExecutor(database, TimeSpan.FromMinutes(5)), index));
                }
                if (input.PauseAfterAdmission)
                {
                    services.RemoveAll<IBatchRespondRepository>();
                    services.AddScoped<IBatchRespondRepository>(_ => new AdmissionPause(new SqlBatchRespondRepository(database, new(10, TimeSpan.FromMinutes(5)))));
                }
            });
        }
    }
    private sealed class FixtureAccess(HttpHarnessRequest input) : IAccessGrantSource
    {
        private int observed;
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            if (actor != input.Actor) return Task.FromResult<AccessSnapshot?>(null);
            if (Interlocked.Exchange(ref observed, 1) == 0) Emit("grants-read", input.ParentActive ? "active" : "denied");
            var grants = new List<ResourceGrant>
            {
                new(BusinessRole.School, VerificationOperation.ReadBatchOperation, input.Parent, true),
                new(BusinessRole.School, VerificationOperation.BatchRespondReportChecks, input.Parent, input.ParentActive)
            };
            if (input.SignatureRoot is not null)
            {
                grants.Add(new(BusinessRole.School, VerificationOperation.UploadSignature, input.Parent, input.ParentActive));
                grants.Add(new(BusinessRole.School, VerificationOperation.ReadSchoolProgress, input.Parent, input.ParentActive));
            }
            foreach (var check in input.GrantedChecks)
                grants.Add(new(BusinessRole.School, VerificationOperation.RespondReportCheck, input.Parent + "/reportChecks/" + check, true));
            return Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"], grants));
        }
    }
    private sealed class FixtureResolver(HttpHarnessRequest input) : IBatchActorResolver
    {
        private int observed;
        public Task<BatchActorResolution> ResolveAsync(string issuer, Guid subject, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();
            var status = issuer != input.Actor.Issuer || subject != input.Actor.Subject || input.PauseAfterAdmission
                ? BatchActorStatus.Unavailable : Enum.Parse<BatchActorStatus>(input.ActorStatus);
            if (Interlocked.Exchange(ref observed, 1) == 0) Emit("resolved", status.ToString());
            return Task.FromResult(new BatchActorResolution(status, status == BatchActorStatus.Current ? input.Actor : null));
        }
    }
    private sealed class FixtureSession : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(new HttpResponseMessage(HttpStatusCode.NoContent));
    }
    private sealed class CommitPause(IBatchItemRunner inner, int index) : IBatchItemRunner
    {
        public async Task<BatchItemExecutionResult> RunAsync(VerificationActor actor, BatchItemExecutionRequest request, CancellationToken cancellationToken = default)
        {
            var result = await inner.RunAsync(actor, request, cancellationToken);
            if (request.Index == index && result.Status == BatchItemExecutionStatus.Applied && result.Operation!.Journal.Items[index].State == BatchItemState.Succeeded)
            {
                // Real transaction is already committed/disposed; pause before Application observes it.
                Emit("committed", index.ToString(System.Globalization.CultureInfo.InvariantCulture));
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            }
            return result;
        }
    }
    private sealed class AdmissionPause(IBatchRespondRepository inner) : IBatchRespondRepository
    {
        public async Task<BatchAdmissionResult> AdmitAsync(VerificationActor actor, BatchRespondRequest request, CancellationToken cancellationToken = default)
        {
            var result = await inner.AdmitAsync(actor, request, cancellationToken);
            if (result.Status == BatchAdmissionStatus.Created)
            {
                // Durable admission exists, but the Application/controller has not received its receipt.
                Emit("admitted", result.Operation!.Journal.Name);
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            }
            return result;
        }
        public Task<BatchJournalReadResult> ReadAsync(string name, CancellationToken cancellationToken = default)
            => inner.ReadAsync(name, cancellationToken);
    }
}
internal sealed record HttpHarnessRequest(string Parent, VerificationActor Actor, string PublicKeyPem, bool ParentActive,
    string[] GrantedChecks, int? PauseAfterIndex, bool PauseAfterAdmission, string ActorStatus, string? SignatureRoot = null, string? SignaturePause = null);
internal sealed record HarnessEvent(string Kind, string Value);

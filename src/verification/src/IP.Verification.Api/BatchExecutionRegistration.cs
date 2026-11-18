using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api;

public sealed class BatchExecutionOptions
{
    public string Mode { get; set; } = "Unconfigured";
    public int MaximumOperationsPerScan { get; set; }
    public int PollIntervalMilliseconds { get; set; }
}
internal static class BatchExecutionRegistration
{
    public static IServiceCollection AddBatchExecution(this IServiceCollection services)
    {
        services.AddOptions<BatchExecutionOptions>().BindConfiguration("VerificationBatchExecution")
            .Validate(o => o.Mode == "Unconfigured" || o.Mode == "Enabled" && o.MaximumOperationsPerScan > 0 && o.PollIntervalMilliseconds > 0,
                "Invalid batch execution configuration.")
            .Validate<IOptions<BatchOperationOptions>, IOptions<VerificationPersistenceOptions>, IServiceProviderIsService>((o, batch, storage, registered) =>
                o.Mode == "Unconfigured" || batch.Value.Mode == "Enabled" && storage.Value.Mode == "IsolatedSql"
                && registered.IsService(typeof(IBatchActorResolver)), "Batch execution requires configured storage, admission policy and a current actor resolver.")
            .ValidateOnStart();
        services.TryAddScoped<IBatchWorkSource>(provider =>
        {
            var storage = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return new SqlBatchWorkSource(new(storage.ConnectionString, storage.ExpectedMachine));
        });
        services.TryAddScoped<IBatchItemRunner>(provider =>
        {
            var storage = provider.GetRequiredService<IOptions<VerificationPersistenceOptions>>().Value;
            return new SqlBatchItemExecutor(new(storage.ConnectionString, storage.ExpectedMachine), TimeSpan.FromSeconds(storage.IdempotencyRetentionSeconds));
        });
        services.AddScoped<BatchExecutionService>();
        services.AddHostedService<BatchExecutionHost>();
        return services;
    }
}

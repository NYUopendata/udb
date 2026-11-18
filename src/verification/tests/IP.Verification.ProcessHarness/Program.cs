using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Contracts;
using IP.Verification.Infrastructure;

namespace IP.Verification.ProcessHarness;

// Test-only executable. Credentials come from the guarded SQL runner's inherited environment,
// never argv, stdout, request JSON or artifacts. This is not a deployment/service entrypoint.
internal static class Program
{
    public static async Task<int> Main()
    {
        try
        {
            var input = JsonSerializer.Deserialize<HarnessRequest>(await Console.In.ReadToEndAsync());
            if (Environment.GetEnvironmentVariable("VERIFICATION_PROCESS_HARNESS") != "isolated-batch-crash-v1"
                || input is null || !VerificationOperationName.TryParse(input.Name, out var operation)
                || !VerificationResourceName.TryParse(operation!.Parent, out var parent)
                || !parent!.Period.StartsWith("fixture-command-", StringComparison.Ordinal) || parent.School != "s1"
                || input.Actor is null || input.Actor.Issuer != "fixture-issuer" || input.Actor.Subject == Guid.Empty
                || input.Actor.LegacyUserKey != "actual-school-user" || input.GrantedChecks is null
                || input.GrantedChecks.Any(x => x is not ("c1" or "c2")) || input.PauseAfterIndex is < 0 or > 1)
            { Console.WriteLine("HARNESS_REJECTED"); return 3; }
            var db = new IsolatedSqlDatabase(Environment.GetEnvironmentVariable("VERIFICATION_SQL_CONNECTION") ?? "",
                Environment.GetEnvironmentVariable("VERIFICATION_SQL_MACHINE") ?? "");
            await using (var guard = await db.OpenAsync()) { }
            Console.WriteLine("HARNESS_READY"); await Console.Out.FlushAsync();
            IBatchItemRunner runner = new SqlBatchItemExecutor(db, TimeSpan.FromMinutes(5));
            if (input.PauseAfterIndex is { } index) runner = new PauseAfterCommit(runner, index);
            var service = new BatchExecutionService(new(new FixtureAccess(input, operation.Parent)),
                new SqlBatchRespondRepository(db, new(10, TimeSpan.FromMinutes(5))), runner, TimeProvider.System);
            var result = await service.ExecuteAsync(input.Actor, input.Name);
            Console.WriteLine(JsonSerializer.Serialize(new HarnessResult("result", result.Outcome.ToString(), result.Operation?.Done,
                result.Operation?.SucceededCount, result.Operation?.FailedCount, result.Operation?.PendingCount)));
            return 0;
        }
        catch
        { Console.Error.WriteLine("HARNESS_FAILED"); return 2; }
    }
    private sealed class FixtureAccess(HarnessRequest input, string parent) : IAccessGrantSource
    {
        public Task<AccessSnapshot?> ReadAsync(VerificationActor actor, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (actor != input.Actor) return Task.FromResult<AccessSnapshot?>(null);
            var grants = new List<ResourceGrant> { new(BusinessRole.School, VerificationOperation.BatchRespondReportChecks, parent, input.ParentActive) };
            foreach (var check in input.GrantedChecks)
                grants.Add(new(BusinessRole.School, VerificationOperation.RespondReportCheck, parent + "/reportChecks/" + check, true));
            return Task.FromResult<AccessSnapshot?>(new(actor, true, ["s1"], grants));
        }
    }
    private sealed class PauseAfterCommit(IBatchItemRunner inner, int index) : IBatchItemRunner
    {
        public async Task<BatchItemExecutionResult> RunAsync(VerificationActor actor, BatchItemExecutionRequest request,
            CancellationToken cancellationToken = default)
        {
            var result = await inner.RunAsync(actor, request, cancellationToken);
            if (request.Index == index && result.Status == BatchItemExecutionStatus.Applied
                && result.Operation!.Journal.Items[index].State == BatchItemState.Succeeded)
            {
                // The real runner already committed/disposed its SQL transaction. Pause before the
                // Application receives the result; the owning test must verify SQL and kill this PID.
                Console.WriteLine("ITEM_COMMITTED:" + index); await Console.Out.FlushAsync();
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            }
            return result;
        }
    }

}
internal sealed record HarnessRequest(string Name, VerificationActor Actor, bool ParentActive, string[] GrantedChecks, int? PauseAfterIndex);
internal sealed record HarnessResult(string Kind, string Outcome, bool? Done, int? Succeeded, int? Failed, int? Pending);

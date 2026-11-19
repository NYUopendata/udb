using System.Diagnostics;
using System.Text.Json;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Sql.Tests;

public sealed partial class PreUploadCheckCommandTests
{
    private sealed record ProcessRequest(string Name, VerificationActor Actor, bool ParentActive, string[] GrantedChecks, int? PauseAfterIndex);
    private sealed record ProcessResult(string Kind, string Outcome, bool? Done, int? Succeeded, int? Failed, int? Pending);
    private static ProcessRequest ProcessInput(BatchFixture f, BatchOperationSnapshot saved, int? pause = null)
        => new(saved.Journal.Name, f.F.Actor, true, ["c1", "c2"], pause);

    [Fact]
    public async Task BatchProcess_kill_during_uncommitted_domain_write_rolls_back_before_new_process_resumes()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request());
        var before = await f.F.Facts(); var journal = await f.Facts();
        await f.F.Execute("CREATE TRIGGER verification.wi09_process_delay ON verification.AuditEvent AFTER INSERT AS BEGIN IF EXISTS(SELECT 1 FROM inserted WHERE ResourceName LIKE '%/reportChecks/c1') WAITFOR DELAY '00:00:15'; END");
        try
        {
            await using var child = await CrashChild.Start(ProcessInput(f, saved), "uncommitted-kill");
            var deadline = DateTime.UtcNow.AddSeconds(8); var observed = false;
            while (DateTime.UtcNow < deadline && !child.HasExited)
            {
                // Observation only: never use dirty-read facts as recovery/commit evidence.
                var running = (int)(await f.F.Scalar("SELECT COUNT(*) FROM verification.BatchRespondItem WITH(READUNCOMMITTED) WHERE PeriodId=@p AND ItemIndex=0 AND State='RUNNING'"))!;
                var history = (int)(await f.F.Scalar("SELECT COUNT(*) FROM verification.CheckResponseHistory WITH(READUNCOMMITTED) WHERE PeriodId=@p"))!;
                if (running == 1 && history == 1) { observed = true; break; }
                await Task.Delay(20);
            }
            Assert.True(observed); child.ObservedUncommitted = true;
            await child.KillAsync();
            using var fenceLimit = new CancellationTokenSource(TimeSpan.FromSeconds(25));
            var actual = await f.Repo.ReadAsync(saved.Journal.Name, fenceLimit.Token);
            Assert.Equal(BatchJournalReadStatus.Found, actual.Status);
            Assert.Equal(1, actual.Operation!.Journal.Revision); Assert.All(actual.Operation.Journal.Items, x => Assert.Equal(BatchItemState.Pending, x.State));
            Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
        }
        finally { await f.F.Execute("DROP TRIGGER verification.wi09_process_delay"); }
        await using var restart = await CrashChild.Start(ProcessInput(f, saved), "uncommitted-restart");
        var result = await restart.FinishAsync(); Assert.Equal("Finished", result.Outcome); Assert.Equal(2, result.Succeeded); Assert.Equal(0, result.Pending);
        Assert.Equal(2, await f.F.Count("CheckResponseHistory")); Assert.Equal(2, await f.F.Audits()); Assert.Equal(2, await f.F.Receipts());
    }

    [Theory]
    [InlineData("resume")] [InlineData("item-grant")] [InlineData("parent-grant")] [InlineData("deadline")]
    public async Task BatchProcess_kill_after_first_commit_then_withdraw_and_restart_uses_current_conditions(string change)
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request());
        var committed = await KillAfterFirstCommit(f, saved, "partial-" + change);
        var receipt = committed.Journal.Items[0].Success; Assert.Equal(BatchOperationState.Running, committed.State);
        Assert.Equal(BatchItemState.Pending, committed.Journal.Items[1].State);
        await f.F.Repo.ExecuteAsync(f.F.Actor, await f.F.Write(PreUploadCheckOperation.Withdraw));
        var withdrawn = (await f.F.Read())!.Check;
        if (change == "deadline") await f.F.Execute("UPDATE verification.VerificationStage SET OpenTimeUtc=DATEADD(day,-2,SYSUTCDATETIME()),CloseTimeUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE PeriodId=@p");
        var input = ProcessInput(f, saved) with { ParentActive = change != "parent-grant", GrantedChecks = change == "item-grant" ? ["c1"] : ["c1", "c2"] };
        await using var restart = await CrashChild.Start(input, "partial-restart-" + change); var result = await restart.FinishAsync();
        Assert.Equal(change == "parent-grant" ? "Denied" : "Finished", result.Outcome);
        var current = (await f.F.Read())!.Check; Assert.Equal("PENDING", current.State); Assert.Equal(withdrawn.ETag, current.ETag);
        var actual = (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!;
        Assert.Equal(receipt, actual.Journal.Items[0].Success);
        if (change == "resume") Assert.Equal(BatchItemState.Succeeded, actual.Journal.Items[1].State);
        else if (change == "parent-grant") Assert.Equal(BatchItemState.Pending, actual.Journal.Items[1].State);
        else Assert.Equal(change == "item-grant" ? BatchItemFailure.Denied : BatchItemFailure.PeriodClosed, actual.Journal.Items[1].Failure);
        Assert.Equal(change == "resume" ? 2 : 1, await f.F.Count("CheckResponseHistory"));
        Assert.Equal(change == "resume" ? 3 : 2, await f.F.Audits());
    }

    [Fact]
    public async Task BatchProcess_kill_after_final_commit_before_application_response_retains_done_after_withdrawal()
    {
        await using var f = await BatchFixture.Create(); var request = await f.Request(); var saved = await f.Admit(request with { Requests = [request.Requests[0]] });
        var committed = await KillAfterFirstCommit(f, saved, "final-commit"); Assert.Equal(BatchOperationState.Completed, committed.State);
        await f.F.Repo.ExecuteAsync(f.F.Actor, await f.F.Write(PreUploadCheckOperation.Withdraw)); var before = await f.F.Facts(); var journal = await f.Facts();
        await using var restart = await CrashChild.Start(ProcessInput(f, saved), "final-restart"); var result = await restart.FinishAsync();
        Assert.Equal("Finished", result.Outcome); Assert.True(result.Done); Assert.Equal(1, result.Succeeded);
        Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts()); Assert.Equal("PENDING", (await f.F.Read())!.Check.State);
    }

    [Fact]
    public async Task BatchProcess_two_new_processes_after_crash_commit_remaining_item_only_once()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); await KillAfterFirstCommit(f, saved, "concurrent");
        await f.F.Repo.ExecuteAsync(f.F.Actor, await f.F.Write(PreUploadCheckOperation.Withdraw)); var withdrawn = (await f.F.Read())!.Check;
        await using var first = await CrashChild.Start(ProcessInput(f, saved), "concurrent-restart-a");
        await using var second = await CrashChild.Start(ProcessInput(f, saved), "concurrent-restart-b");
        var results = await Task.WhenAll(first.FinishAsync(), second.FinishAsync()); Assert.All(results, r => Assert.Equal("Finished", r.Outcome));
        Assert.Equal(2, await f.F.Count("CheckResponseHistory")); Assert.Equal(3, await f.F.Audits());
        Assert.Equal(1, (await f.F.Read("c2"))!.Check.ResponseRevision); Assert.Equal(withdrawn.ETag, (await f.F.Read())!.Check.ETag);
        Assert.Equal(3, (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.Journal.Revision);
    }

    [Fact]
    public async Task BatchProcess_restart_never_guesses_preexisting_unknown_running_item_committed_or_rolled_back()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request());
        await f.F.Execute("UPDATE verification.BatchRespondItem SET State='RUNNING',AttemptId=NEWID() WHERE PeriodId=@p AND ItemIndex=0");
        var unknown = (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.Journal.Items[0];
        await using var child = await CrashChild.Start(ProcessInput(f, saved), "unknown-running"); var result = await child.FinishAsync();
        Assert.Equal("Pending", result.Outcome); Assert.False(result.Done); Assert.Equal(1, result.Succeeded); Assert.Equal(1, result.Pending);
        Assert.Equal(unknown, (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!.Journal.Items[0]);
        Assert.Equal("PENDING", (await f.F.Read())!.Check.State); Assert.Equal(1, await f.F.Count("CheckResponseHistory"));
    }

    [Fact]
    public async Task BatchProcess_corrupt_journal_after_crash_stops_restart_without_erasing_committed_facts()
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); await KillAfterFirstCommit(f, saved, "corrupt");
        await f.F.Execute("DELETE verification.BatchRespondItem WHERE PeriodId=@p AND ItemIndex=1"); var before = await f.F.Facts(); var journal = await f.Facts();
        await using var child = await CrashChild.Start(ProcessInput(f, saved), "corrupt-restart"); var result = await child.FinishAsync();
        Assert.Equal("DataUnavailable", result.Outcome); Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
        Assert.Equal(1, await f.F.Count("CheckResponseHistory")); Assert.Equal(1, await f.F.Audits());
    }

    [Theory]
    [InlineData("gate")] [InlineData("scope")]
    public async Task BatchProcess_test_harness_rejects_missing_opt_in_or_nonfixture_scope_without_work(string variant)
    {
        await using var f = await BatchFixture.Create(); var saved = await f.Admit(await f.Request()); var input = ProcessInput(f, saved);
        if (variant == "scope") input = input with { Name = "verificationPeriods/other/schoolVerifications/s1/operations/op1" };
        var before = await f.F.Facts(); var journal = await f.Facts();
        await using var child = await CrashChild.Start(input, "guard-" + variant, expectedReady: false, gate: variant == "gate" ? "wrong" : "isolated-batch-crash-v1");
        await child.AssertRejectedAsync(); Assert.Equal(before, await f.F.Facts()); Assert.Equal(journal, await f.Facts());
    }

    private static async Task<BatchOperationSnapshot> KillAfterFirstCommit(BatchFixture f, BatchOperationSnapshot saved, string label)
    {
        await using var child = await CrashChild.Start(ProcessInput(f, saved, 0), label + "-kill");
        await child.WaitForCommittedAsync(0);
        // Confirm durable state from an independent SQL connection before deliberately killing.
        var actual = (await f.Repo.ReadAsync(saved.Journal.Name)).Operation!;
        Assert.Equal(BatchItemState.Succeeded, actual.Journal.Items[0].State); Assert.Equal(2, actual.Journal.Revision);
        await child.KillAsync(); return actual;
    }

    private sealed class CrashChild : IAsyncDisposable
    {
        private readonly Process process;
        private readonly Task<string> error;
        private readonly string label;
        private readonly DateTimeOffset startedAt = DateTimeOffset.UtcNow;
        private bool ready, killed, cleanupKill; private int? committedIndex; private string? outcome;
        public bool ObservedUncommitted { get; set; }
        public bool HasExited => process.HasExited;
        private CrashChild(Process process, string label) { this.process = process; this.label = label; error = process.StandardError.ReadToEndAsync(); }
        public static async Task<CrashChild> Start(ProcessRequest input, string label, bool expectedReady = true, string gate = "isolated-batch-crash-v1")
        {
            var dll = Path.Combine(AppContext.BaseDirectory, "process-harness", "IP.Verification.ProcessHarness.dll"); Assert.True(File.Exists(dll));
            var info = new ProcessStartInfo("dotnet") { UseShellExecute = false, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true };
            info.ArgumentList.Add(dll); info.Environment["VERIFICATION_PROCESS_HARNESS"] = gate;
            info.Environment["DOTNET_USE_POLLING_FILE_WATCHER"] = "1";
            var child = new CrashChild(Process.Start(info)!, label);
            try
            {
                await child.process.StandardInput.WriteLineAsync(JsonSerializer.Serialize(input)); child.process.StandardInput.Close();
                var first = await child.process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(20));
                Assert.Equal(expectedReady ? "HARNESS_READY" : "HARNESS_REJECTED", first); child.ready = expectedReady; return child;
            }
            catch { await child.DisposeAsync(); throw; }
        }
        public async Task WaitForCommittedAsync(int index)
        {
            var line = await process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(20));
            Assert.Equal("ITEM_COMMITTED:" + index, line); committedIndex = index; Assert.False(process.HasExited);
        }
        public async Task KillAsync()
        {
            Assert.False(process.HasExited); process.Kill(entireProcessTree: true); killed = true;
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(15)); Assert.NotEqual(0, process.ExitCode);
        }
        public async Task<ProcessResult> FinishAsync()
        {
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(30));
            Assert.Equal(0, process.ExitCode); Assert.Empty(await error);
            var text = await process.StandardOutput.ReadToEndAsync(); var result = JsonSerializer.Deserialize<ProcessResult>(text);
            Assert.NotNull(result); Assert.Equal("result", result.Kind); outcome = result.Outcome; return result;
        }
        public async Task AssertRejectedAsync()
        { await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(15)); Assert.Equal(3, process.ExitCode); Assert.Empty(await error); }
        public async ValueTask DisposeAsync()
        {
            if (!process.HasExited) { process.Kill(entireProcessTree: true); cleanupKill = true; }
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(20));
            await error; await process.StandardOutput.ReadToEndAsync();
            var directory = Environment.GetEnvironmentVariable("VERIFICATION_PROCESS_EVIDENCE_DIR");
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
                var record = new { label, pid = process.Id, startedAt, finishedAt = DateTimeOffset.UtcNow, ready, committedIndex,
                    observedUncommitted = ObservedUncommitted, deliberatelyKilled = killed, cleanupKill, exitCode = process.ExitCode, outcome };
                await File.WriteAllTextAsync(Path.Combine(directory, $"process-{process.Id}-{Guid.NewGuid():N}.json"), JsonSerializer.Serialize(record));
            }
            process.Dispose();
        }
    }
}

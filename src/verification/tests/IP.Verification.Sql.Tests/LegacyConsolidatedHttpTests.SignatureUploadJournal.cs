using System.Data;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

// Signature upload write-ahead attempts on the legacy database. Reservations never change school facts.
public sealed partial class LegacyConsolidatedHttpTests
{
    [Fact]
    public async Task Prepared_attempt_reserves_file_ids_without_changing_legacy_signature_facts()
    {
        var f = new CheckWriteFixture("UPLOADPREP"); var before = await f.SignatureRow();
        var result = await new LegacyConsolidatedSignatureUploadJournal(f.Database).PrepareAsync(f.Actor, Plan(f), default);
        var stored = await new LegacyConsolidatedSignatureUploadJournal(f.Database).FindAsync(f.Actor, f.SchoolName, result.Attempt!.AttemptId, default);
        var after = await f.SignatureRow(); var attempts = await f.Attempts();
        Assert.Equal(SignatureUploadPrepareStatus.Created, result.Status);
        Assert.Equal(2, result.Attempt.Files.Select(x => x.Id).Distinct().Count());
        Assert.Equal(System.Text.Json.JsonSerializer.Serialize(result.Attempt), System.Text.Json.JsonSerializer.Serialize(stored));
        Assert.Equal(before, after);
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task Same_attempt_and_plan_returns_existing_reservation()
    {
        var f = new CheckWriteFixture("UPLOADREPEAT"); var journal = new LegacyConsolidatedSignatureUploadJournal(f.Database); var plan = Plan(f);
        var first = await journal.PrepareAsync(f.Actor, plan, default);
        var again = await journal.PrepareAsync(f.Actor, plan, default);
        var attempts = await f.Attempts();
        Assert.Equal(SignatureUploadPrepareStatus.Existing, again.Status);
        Assert.Equal(first.Attempt!.Files.Select(x => x.Id), again.Attempt!.Files.Select(x => x.Id));
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task Same_attempt_with_changed_plan_conflicts()
    {
        var f = new CheckWriteFixture("UPLOADCONFLICT"); var journal = new LegacyConsolidatedSignatureUploadJournal(f.Database); var plan = Plan(f);
        await journal.PrepareAsync(f.Actor, plan, default);
        var changed = await journal.PrepareAsync(f.Actor, plan with { SummaryEtag = "\"summary-v1.changed\"" }, default);
        var attempts = await f.Attempts();
        Assert.Equal(SignatureUploadPrepareStatus.Conflict, changed.Status);
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task Request_id_binds_one_attempt_and_is_found_before_eligibility()
    {
        var f = new CheckWriteFixture("UPLOADREQUEST"); var requests = Requests(f); var request = RequestPlan(f, Guid.NewGuid());
        var created = await requests.PrepareRequestAsync(f.Actor, request);
        var found = await requests.FindRequestAsync(f.Actor, request);
        Assert.Equal(SignatureUploadPrepareStatus.Created, created.Status);
        Assert.Equal(SignatureUploadPrepareStatus.Existing, found!.Status);
        Assert.Equal(created.Attempt!.AttemptId, found.Attempt!.AttemptId);
    }

    [Fact]
    public async Task Request_id_retry_returns_original_attempt_without_new_reservation()
    {
        var f = new CheckWriteFixture("UPLOADREQREPLAY"); var requests = Requests(f); var request = RequestPlan(f, Guid.NewGuid());
        var created = await requests.PrepareRequestAsync(f.Actor, request);
        var retried = await requests.PrepareRequestAsync(f.Actor, request);
        var attempts = await f.Attempts();
        Assert.Equal(SignatureUploadPrepareStatus.Existing, retried.Status);
        Assert.Equal(created.Attempt!.AttemptId, retried.Attempt!.AttemptId);
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task Request_id_with_changed_files_conflicts_without_new_reservation()
    {
        var f = new CheckWriteFixture("UPLOADREQCONFLICT"); var requests = Requests(f); var id = Guid.NewGuid();
        await requests.PrepareRequestAsync(f.Actor, RequestPlan(f, id));
        var changed = await requests.PrepareRequestAsync(f.Actor, RequestPlan(f, id) with { Files = [File("other.pdf", 'C')] });
        var attempts = await f.Attempts();
        Assert.Equal(SignatureUploadPrepareStatus.Conflict, changed.Status);
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task Same_subject_and_request_id_under_another_issuer_gets_its_own_attempt()
    {
        var f = new CheckWriteFixture("UPLOADISSUER"); var requests = Requests(f); var request = RequestPlan(f, Guid.NewGuid());
        var first = await requests.PrepareRequestAsync(f.Actor, request);
        var other = await requests.PrepareRequestAsync(f.Actor with { Issuer = "https://other-issuer.example.invalid" }, request);
        var attempts = await f.Attempts();
        Assert.Equal(SignatureUploadPrepareStatus.Created, other.Status);
        Assert.NotEqual(first.Attempt!.AttemptId, other.Attempt!.AttemptId);
        Assert.Equal(2, attempts);
    }

    [Fact]
    public async Task Concurrent_identical_requests_reserve_one_attempt()
    {
        var f = new CheckWriteFixture("UPLOADRACE"); var request = RequestPlan(f, Guid.NewGuid());
        var results = await Task.WhenAll(Requests(f).PrepareRequestAsync(f.Actor, request), Requests(f).PrepareRequestAsync(f.Actor, request));
        var attempts = await f.Attempts();
        Assert.Equal(new[] { SignatureUploadPrepareStatus.Created, SignatureUploadPrepareStatus.Existing }, results.Select(x => x.Status).Order());
        Assert.Equal(results[0].Attempt!.AttemptId, results[1].Attempt!.AttemptId);
        Assert.Equal(1, attempts);
    }

    [Fact]
    public async Task Storage_observation_is_recorded_once_per_run()
    {
        var f = new CheckWriteFixture("UPLOADSTORE"); var journal = new LegacyConsolidatedSignatureUploadJournal(f.Database);
        var attempt = (await journal.PrepareAsync(f.Actor, Plan(f), default)).Attempt!;
        var status = await journal.RecordStorageAsync(f.Actor, attempt, new(Guid.NewGuid(), SignatureStorageOutcome.FilesVerified), default);
        var observations = await f.Observations();
        Assert.Equal(SignatureStorageRecordStatus.Stored, status);
        Assert.Equal(1, observations);
    }

    [Fact]
    public async Task Same_storage_run_replays_as_existing()
    {
        var f = new CheckWriteFixture("UPLOADSTOREREPLAY"); var journal = new LegacyConsolidatedSignatureUploadJournal(f.Database);
        var attempt = (await journal.PrepareAsync(f.Actor, Plan(f), default)).Attempt!;
        var observation = new SignatureStorageObservation(Guid.NewGuid(), SignatureStorageOutcome.FilesVerified);
        await journal.RecordStorageAsync(f.Actor, attempt, observation, default);
        var replay = await journal.RecordStorageAsync(f.Actor, attempt, observation, default);
        var observations = await f.Observations();
        Assert.Equal(SignatureStorageRecordStatus.Existing, replay);
        Assert.Equal(1, observations);
    }

    [Fact]
    public async Task Same_storage_run_with_other_outcome_or_tampered_manifest_conflicts()
    {
        var f = new CheckWriteFixture("UPLOADSTORECONFLICT"); var journal = new LegacyConsolidatedSignatureUploadJournal(f.Database);
        var attempt = (await journal.PrepareAsync(f.Actor, Plan(f), default)).Attempt!; var run = Guid.NewGuid();
        await journal.RecordStorageAsync(f.Actor, attempt, new(run, SignatureStorageOutcome.FilesVerified), default);
        var otherOutcome = await journal.RecordStorageAsync(f.Actor, attempt, new(run, SignatureStorageOutcome.Unavailable, attempt.Files[0].Id), default);
        var tampered = await journal.RecordStorageAsync(f.Actor, attempt with { Files = attempt.Files.Take(1).ToArray() },
            new(Guid.NewGuid(), SignatureStorageOutcome.FilesVerified), default);
        var observations = await f.Observations();
        Assert.Equal(SignatureStorageRecordStatus.Conflict, otherOutcome);
        Assert.Equal(SignatureStorageRecordStatus.Conflict, tampered);
        Assert.Equal(1, observations);
    }

    [Fact]
    public async Task Product_account_cannot_rewrite_or_delete_reserved_attempts()
    {
        var f = new CheckWriteFixture("UPLOADDENY");
        await new LegacyConsolidatedSignatureUploadJournal(f.Database).PrepareAsync(f.Actor, Plan(f), default);
        var update = await Record.ExceptionAsync(() => f.ExecuteAsProduct("UPDATE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT SET REQUIREMENT_REVISION=REQUIREMENT_REVISION+1"));
        var delete = await Record.ExceptionAsync(() => f.ExecuteAsProduct("DELETE dbo.QA_OPENDATA_STAT_AUDIT_SIGNATURE_ATTEMPT"));
        var attempts = await f.Attempts();
        Assert.Equal(229, Assert.IsType<SqlException>(update).Number);
        Assert.Equal(229, Assert.IsType<SqlException>(delete).Number);
        Assert.Equal(1, attempts);
    }

    private static LegacyConsolidatedSignatureUploadRequestJournal Requests(CheckWriteFixture f) => new(f.Database, TimeSpan.FromMinutes(5));
    private static SignatureUploadFilePlan File(string name, char digit) => new(name, "application/pdf", 42, new string(digit, 64));
    private static SignatureUploadPlan Plan(CheckWriteFixture f)
        => new(Guid.NewGuid(), f.SchoolName, 1, "\"summary-v1.fixture\"", [File("a.pdf", 'A'), File("b.pdf", 'B')]);
    private static SignatureUploadRequestPlan RequestPlan(CheckWriteFixture f, Guid requestId)
        => new(f.SchoolName, 1, "\"summary-v1.fixture\"", [File("a.pdf", 'A'), File("b.pdf", 'B')], requestId);
}

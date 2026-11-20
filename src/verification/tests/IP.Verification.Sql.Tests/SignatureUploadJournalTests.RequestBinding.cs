using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class SignatureUploadJournalTests
{
    [Fact]
    public async Task RequestBinding_concurrent_requests_reserve_one_committed_manifest()
    {
        await using var f = await Fixture.Create();
        var before = await f.SchoolState();
        var request = BindingRequest(f);

        var results = await Task.WhenAll(RequestJournal(f).PrepareRequestAsync(f.Actor, request),
            RequestJournal(f).PrepareRequestAsync(f.Actor, request));
        var attempts = await f.Count();
        var bindings = await BindingCount(f);
        var after = await f.SchoolState();

        Assert.Single(results, x => x.Status == SignatureUploadPrepareStatus.Created);
        Assert.Single(results, x => x.Status == SignatureUploadPrepareStatus.Existing);
        Assert.Equal(JsonSerializer.Serialize(results[0].Attempt), JsonSerializer.Serialize(results[1].Attempt));
        Assert.Equal(1, attempts);
        Assert.Equal(1, bindings);
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task RequestBinding_partial_file_retry_preserves_group_after_legacy_user_key_changes()
    {
        await using var f = await Fixture.Create();
        var before = await f.SchoolState();
        var request = BindingRequest(f);
        var first = (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Attempt!;
        var root = Path.Combine(Path.GetTempPath(), "verification-binding-" + Guid.NewGuid().ToString("N"));
        try
        {
            await new LocalSignatureFileStore(root).SaveAsync(first.Files[0].Id, f.Bytes[0], default);

            var replay = await RequestJournal(f).PrepareRequestAsync(f.Actor with { LegacyUserKey = "new-legacy-key" }, request);
            var disk = new LocalSignatureFileStore(root);
            var firstReceipt = await disk.SaveAsync(replay.Attempt!.Files[0].Id, f.Bytes[0], default);
            var secondReceipt = await disk.SaveAsync(replay.Attempt.Files[1].Id, f.Bytes[1], default);
            var firstBytes = await disk.ReadAsync(firstReceipt, default);
            var secondBytes = await disk.ReadAsync(secondReceipt, default);
            var blobs = Directory.GetFiles(root, "*.blob");
            var attempts = await f.Count();
            var bindings = await BindingCount(f);
            var after = await f.SchoolState();
            var evidence = await f.Scalar("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period");

            Assert.Equal(SignatureUploadPrepareStatus.Existing, replay.Status);
            Assert.Equal(JsonSerializer.Serialize(first), JsonSerializer.Serialize(replay.Attempt));
            Assert.Equal(f.Bytes[0], firstBytes);
            Assert.Equal(f.Bytes[1], secondBytes);
            Assert.Equal(2, blobs.Length);
            Assert.Equal(1, attempts);
            Assert.Equal(1, bindings);
            Assert.Equal(before, after);
            Assert.Equal(0, evidence);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData("requirement")]
    [InlineData("summary")]
    [InlineData("file-order")]
    [InlineData("file-name")]
    [InlineData("content-type")]
    [InlineData("file-size")]
    [InlineData("file-hash")]
    public async Task RequestBinding_changed_request_content_cannot_replace_the_reserved_group(string changedField)
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        var original = (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Attempt!;
        var changed = changedField switch
        {
            "requirement" => request with { RequirementRevision = 2 },
            "summary" => request with { SummaryEtag = "different" },
            "file-order" => request with { Files = [request.Files[1], request.Files[0]] },
            "file-name" => request with { Files = [request.Files[0] with { DisplayName = "renamed.bin" }, request.Files[1]] },
            "content-type" => request with { Files = [request.Files[0] with { ContentType = "image/png" }, request.Files[1]] },
            "file-size" => request with { Files = [request.Files[0] with { SizeBytes = 4 }, request.Files[1]] },
            "file-hash" => request with { Files = [request.Files[0] with { Sha256 = new string('0', 64) }, request.Files[1]] },
            _ => throw new ArgumentException("Unknown request identity field.")
        };

        var rejected = await RequestJournal(f).PrepareRequestAsync(f.Actor, changed);
        var retained = await f.Journal.FindAsync(f.Actor, f.School, original.AttemptId, default);
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Equal(SignatureUploadPrepareStatus.Conflict, rejected.Status);
        Assert.Null(rejected.Attempt);
        Assert.Equal(JsonSerializer.Serialize(original), JsonSerializer.Serialize(retained));
        Assert.Equal(1, attempts);
        Assert.Equal(1, bindings);
    }

    [Fact]
    public async Task RequestBinding_digest_letter_case_does_not_change_the_request_identity()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        var original = (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Attempt!;
        var canonical = request with { Files = [
            request.Files[0] with { Sha256 = request.Files[0].Sha256.ToLowerInvariant() },
            request.Files[1] with { Sha256 = request.Files[1].Sha256.ToLowerInvariant() }] };

        var replay = await RequestJournal(f).PrepareRequestAsync(f.Actor, canonical);
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Equal(SignatureUploadPrepareStatus.Existing, replay.Status);
        Assert.Equal(JsonSerializer.Serialize(original), JsonSerializer.Serialize(replay.Attempt));
        Assert.Equal(1, attempts);
        Assert.Equal(1, bindings);
    }

    [Theory]
    [InlineData("issuer")]
    [InlineData("subject")]
    [InlineData("school")]
    public async Task RequestBinding_same_request_id_in_another_scope_creates_an_independent_group(string boundary)
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        var original = (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Attempt!;
        var actor = boundary switch
        {
            "issuer" => f.Actor with { Issuer = "other-issuer" },
            "subject" => f.Actor with { Subject = Guid.NewGuid() },
            _ => f.Actor
        };
        var scopedRequest = boundary == "school"
            ? request with { SchoolName = f.School.Replace("s1", "s2") } : request;

        var scoped = await RequestJournal(f).PrepareRequestAsync(actor, scopedRequest);
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Equal(SignatureUploadPrepareStatus.Created, scoped.Status);
        Assert.NotNull(scoped.Attempt);
        Assert.NotEqual(original.AttemptId, scoped.Attempt.AttemptId);
        Assert.Equal(2, attempts);
        Assert.Equal(2, bindings);
    }

    [Fact]
    public async Task RequestBinding_without_request_id_creates_a_new_group_for_each_upload()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f) with { RequestId = null };
        var first = (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Attempt!;

        var second = await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Equal(SignatureUploadPrepareStatus.Created, second.Status);
        Assert.NotNull(second.Attempt);
        Assert.NotEqual(first.AttemptId, second.Attempt.AttemptId);
        Assert.Equal(2, attempts);
        Assert.Equal(0, bindings);
    }

    [Fact]
    public async Task RequestBinding_manifest_is_not_readable_by_another_subject()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        var reserved = (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Attempt!;
        var other = f.Actor with { Subject = Guid.NewGuid() };

        var result = await f.Journal.FindAsync(other, f.School, reserved.AttemptId, default);

        Assert.Null(result);
    }

    [Fact]
    public async Task RequestBinding_insert_failure_rolls_back_binding_and_manifest()
    {
        await using var f = await Fixture.Create();
        var before = await f.SchoolState();
        var request = BindingRequest(f);
        await using var fault = new BindingInsertFault(f);
        await fault.InstallAsync();

        var error = await Record.ExceptionAsync(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request));
        var attempts = await f.Count();
        var bindings = await BindingCount(f);
        var after = await f.SchoolState();

        Assert.Contains(Assert.IsType<SqlException>(error).Errors.Cast<SqlError>(), x => x.Number == 51048);
        Assert.Equal(0, attempts);
        Assert.Equal(0, bindings);
        Assert.Equal(before, after);
    }

    [Fact]
    public async Task RequestBinding_retry_after_rollback_creates_one_complete_reservation()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        Exception? initialError;
        await using (var fault = new BindingInsertFault(f))
        {
            await fault.InstallAsync();
            initialError = await Record.ExceptionAsync(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request));
        }

        var recovered = await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Contains(Assert.IsType<SqlException>(initialError).Errors.Cast<SqlError>(), x => x.Number == 51048);
        Assert.Equal(SignatureUploadPrepareStatus.Created, recovered.Status);
        Assert.NotNull(recovered.Attempt);
        Assert.Equal(1, attempts);
        Assert.Equal(1, bindings);
    }

    private sealed class BindingInsertFault(Fixture fixture) : IAsyncDisposable
    {
        public Task InstallAsync() => fixture.Execute("""
            CREATE TRIGGER verification.wi11_binding_fault ON verification.IdempotencyRecord AFTER INSERT AS
            BEGIN
                IF EXISTS(SELECT 1 FROM inserted WHERE Operation='PrepareSignatureUpload')
                    THROW 51048,'Synthetic upload binding failure',1;
            END
            """);
        public async ValueTask DisposeAsync() => await fixture.Execute("DROP TRIGGER IF EXISTS verification.wi11_binding_fault");
    }

    [Fact]
    public async Task RequestBinding_expired_retained_mapping_resumes_the_original_group()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        var first = await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        await ExpireBinding(f);

        var replay = await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Equal(SignatureUploadPrepareStatus.Existing, replay.Status);
        Assert.Equal(JsonSerializer.Serialize(first.Attempt), JsonSerializer.Serialize(replay.Attempt));
        Assert.Equal(1, attempts);
        Assert.Equal(1, bindings);
    }

    [Fact]
    public async Task RequestBinding_expiration_does_not_allow_replacing_the_reserved_summary()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        await ExpireBinding(f);

        var changed = await RequestJournal(f).PrepareRequestAsync(f.Actor, request with { SummaryEtag = "new" });
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Equal(SignatureUploadPrepareStatus.Conflict, changed.Status);
        Assert.Null(changed.Attempt);
        Assert.Equal(1, attempts);
        Assert.Equal(1, bindings);
    }

    [Fact]
    public async Task RequestBinding_corrupt_retained_receipt_is_rejected_without_another_reservation()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f);
        await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        await ExpireBinding(f);
        await f.Execute("UPDATE verification.IdempotencyRecord SET ResponseJson=JSON_MODIFY(ResponseJson,'$.attemptId',CONVERT(nvarchar(36),NEWID())) WHERE Operation='PrepareSignatureUpload' AND ResourceName='verificationPeriods/'+@period+'/schoolVerifications/s1'");

        var error = await Record.ExceptionAsync(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request));
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.IsType<InvalidOperationException>(error);
        Assert.Equal(1, attempts);
        Assert.Equal(1, bindings);
    }

    private Task ExpireBinding(Fixture fixture) => fixture.Execute(
        "UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(day,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE Operation='PrepareSignatureUpload' AND ResourceName='verificationPeriods/'+@period+'/schoolVerifications/s1'");

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("12345678-1234-1234-8234-123456789abc")]
    public async Task RequestBinding_invalid_request_id_leaves_no_reservation(string id)
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f) with { RequestId = Guid.Parse(id) };

        var error = await Record.ExceptionAsync(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request));
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.IsType<ArgumentException>(error);
        Assert.Equal(0, attempts);
        Assert.Equal(0, bindings);
    }

    [Fact]
    public async Task RequestBinding_missing_school_leaves_no_reservation()
    {
        await using var f = await Fixture.Create();
        var request = BindingRequest(f) with { SchoolName = f.School.Replace("s1", "missing") };

        var missing = await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        var attempts = await f.Count();
        var bindings = await BindingCount(f);

        Assert.Equal(SignatureUploadPrepareStatus.SchoolNotFound, missing.Status);
        Assert.Null(missing.Attempt);
        Assert.Equal(0, attempts);
        Assert.Equal(0, bindings);
    }

    private static SignatureUploadRequestPlan BindingRequest(Fixture f)
        => new(f.School, f.Plan.RequirementRevision, f.Plan.SummaryEtag, f.Plan.Files, Guid.NewGuid());
    private static SqlSignatureUploadRequestJournal RequestJournal(Fixture f) => new(f.Database, TimeSpan.FromHours(1));
    private static Task<object?> BindingCount(Fixture f)
        => f.Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE Operation='PrepareSignatureUpload' AND ResourceName IN('verificationPeriods/'+@period+'/schoolVerifications/s1','verificationPeriods/'+@period+'/schoolVerifications/s2')");
}

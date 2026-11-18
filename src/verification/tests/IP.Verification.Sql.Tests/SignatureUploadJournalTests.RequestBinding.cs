using System.Text.Json;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;
using IP.Verification.Infrastructure;
using Microsoft.Data.SqlClient;

namespace IP.Verification.Sql.Tests;

public sealed partial class SignatureUploadJournalTests
{
    [Fact]
    public async Task RequestBinding_concurrent_requests_and_partial_file_retry_recover_one_committed_manifest()
    {
        await using var f = await Fixture.Create(); var before = await f.SchoolState(); var request = BindingRequest(f);
        var results = await Task.WhenAll(RequestJournal(f).PrepareRequestAsync(f.Actor, request),
            RequestJournal(f).PrepareRequestAsync(f.Actor, request));
        Assert.Single(results, x => x.Status == SignatureUploadPrepareStatus.Created);
        Assert.Single(results, x => x.Status == SignatureUploadPrepareStatus.Existing);
        var first = results[0].Attempt!;
        Assert.Equal(JsonSerializer.Serialize(first), JsonSerializer.Serialize(results[1].Attempt));
        var root = Path.Combine(Path.GetTempPath(), "verification-binding-" + Guid.NewGuid().ToString("N"));
        try
        {
            // Persist only the first file. A fresh provider and repository resume the original group.
            await new LocalSignatureFileStore(root).SaveAsync(first.Files[0].Id, f.Bytes[0], default);
            var replay = await RequestJournal(f).PrepareRequestAsync(f.Actor with { LegacyUserKey = "new-legacy-key" }, request);
            Assert.Equal(SignatureUploadPrepareStatus.Existing, replay.Status);
            Assert.Equal(JsonSerializer.Serialize(first), JsonSerializer.Serialize(replay.Attempt));
            var disk = new LocalSignatureFileStore(root);
            for (var i = 0; i < first.Files.Count; i++)
            {
                var entry = replay.Attempt!.Files[i];
                var receipt = await disk.SaveAsync(entry.Id, f.Bytes[i], default);
                Assert.Equal(f.Bytes[i], await disk.ReadAsync(receipt, default));
            }
            Assert.Equal(2, Directory.GetFiles(root, "*.blob").Length);
            Assert.Equal(1, await f.Count()); Assert.Equal(1, await BindingCount(f));
            Assert.Equal(before, await f.SchoolState());
            Assert.Equal(0, await f.Scalar("SELECT COUNT(*) FROM verification.SchoolSignatureEvidence WHERE PeriodId=@period"));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Fact]
    public async Task RequestBinding_changed_semantic_payload_cannot_replace_the_reserved_group()
    {
        await using var f = await Fixture.Create(); var request = BindingRequest(f);
        var first = await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        Assert.Equal(SignatureUploadPrepareStatus.Created, first.Status);
        // These are independent parts of one request identity, not a Cartesian test matrix.
        SignatureUploadRequestPlan[] changes = [request with { RequirementRevision = 2 }, request with { SummaryEtag = "different" },
            request with { Files = request.Files.Reverse().ToArray() },
            request with { Files = [request.Files[0] with { DisplayName = "renamed.bin" }, request.Files[1]] },
            request with { Files = [request.Files[0] with { ContentType = "image/png" }, request.Files[1]] },
            request with { Files = [request.Files[0] with { SizeBytes = 4 }, request.Files[1]] },
            request with { Files = [request.Files[0] with { Sha256 = new string('0', 64) }, request.Files[1]] }];
        foreach (var change in changes)
        {
            var rejected = await RequestJournal(f).PrepareRequestAsync(f.Actor, change);
            Assert.Equal(SignatureUploadPrepareStatus.Conflict, rejected.Status); Assert.Null(rejected.Attempt);
        }
        var canonical = request with { Files = request.Files.Select(x => x with { Sha256 = x.Sha256.ToLowerInvariant() }).ToArray() };
        Assert.Equal(JsonSerializer.Serialize(first.Attempt), JsonSerializer.Serialize((await RequestJournal(f).PrepareRequestAsync(f.Actor, canonical)).Attempt));
        Assert.Equal(1, await f.Count()); Assert.Equal(1, await BindingCount(f));
    }

    [Fact]
    public async Task RequestBinding_scope_includes_issuer_subject_school_and_absent_id_does_not_promise_replay()
    {
        await using var f = await Fixture.Create(); var request = BindingRequest(f);
        var results = new List<SignatureUploadPrepareResult>
        {
            await RequestJournal(f).PrepareRequestAsync(f.Actor, request),
            await RequestJournal(f).PrepareRequestAsync(f.Actor with { Issuer = "other-issuer" }, request),
            await RequestJournal(f).PrepareRequestAsync(f.Actor with { Subject = Guid.NewGuid() }, request),
            await RequestJournal(f).PrepareRequestAsync(f.Actor, request with { SchoolName = f.School.Replace("s1", "s2") }),
            await RequestJournal(f).PrepareRequestAsync(f.Actor, request with { RequestId = null }),
            await RequestJournal(f).PrepareRequestAsync(f.Actor, request with { RequestId = null })
        };
        Assert.All(results, x => { Assert.Equal(SignatureUploadPrepareStatus.Created, x.Status); Assert.NotNull(x.Attempt); });
        Assert.Equal(6, results.Select(x => x.Attempt!.AttemptId).Distinct().Count());
        Assert.Equal(6, await f.Count()); Assert.Equal(4, await BindingCount(f));
        Assert.Null(await f.Journal.FindAsync(f.Actor with { Subject = Guid.NewGuid() }, f.School, results[0].Attempt!.AttemptId, default));
    }

    [Fact]
    public async Task RequestBinding_insert_failure_rolls_back_both_binding_and_manifest_then_retry_succeeds()
    {
        await using var f = await Fixture.Create(); var before = await f.SchoolState(); var request = BindingRequest(f);
        await f.Execute("""
            CREATE TRIGGER verification.wi11_binding_fault ON verification.IdempotencyRecord AFTER INSERT AS
            BEGIN
                IF EXISTS(SELECT 1 FROM inserted WHERE Operation='PrepareSignatureUpload')
                    THROW 51048,'Synthetic upload binding failure',1;
            END
            """);
        try
        {
            var error = await Assert.ThrowsAsync<SqlException>(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request));
            Assert.Contains(error.Errors.Cast<SqlError>(), x => x.Number == 51048);
            Assert.Equal(0, await f.Count()); Assert.Equal(0, await BindingCount(f)); Assert.Equal(before, await f.SchoolState());
        }
        finally { await f.Execute("DROP TRIGGER verification.wi11_binding_fault"); }
        Assert.Equal(SignatureUploadPrepareStatus.Created, (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Status);
        Assert.Equal(SignatureUploadPrepareStatus.Existing, (await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Status);
        Assert.Equal(1, await f.Count()); Assert.Equal(1, await BindingCount(f));
    }

    [Fact]
    public async Task RequestBinding_expired_but_retained_mapping_still_resumes_and_corrupt_receipt_cannot_create_another_group()
    {
        await using var f = await Fixture.Create(); var request = BindingRequest(f);
        var first = await RequestJournal(f).PrepareRequestAsync(f.Actor, request);
        Assert.Equal(SignatureUploadPrepareStatus.Created, first.Status);
        await f.Execute("UPDATE verification.IdempotencyRecord SET CreatedAtUtc=DATEADD(day,-2,SYSUTCDATETIME()),ExpiresAtUtc=DATEADD(day,-1,SYSUTCDATETIME()) WHERE Operation='PrepareSignatureUpload' AND ResourceName='verificationPeriods/'+@period+'/schoolVerifications/s1'");
        Assert.Equal(JsonSerializer.Serialize(first.Attempt), JsonSerializer.Serialize((await RequestJournal(f).PrepareRequestAsync(f.Actor, request)).Attempt));
        Assert.Equal(SignatureUploadPrepareStatus.Conflict, (await RequestJournal(f).PrepareRequestAsync(f.Actor, request with { SummaryEtag = "new" })).Status);
        await f.Execute("UPDATE verification.IdempotencyRecord SET ResponseJson=JSON_MODIFY(ResponseJson,'$.attemptId',CONVERT(nvarchar(36),NEWID())) WHERE Operation='PrepareSignatureUpload' AND ResourceName='verificationPeriods/'+@period+'/schoolVerifications/s1'");
        await Assert.ThrowsAsync<InvalidOperationException>(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request));
        Assert.Equal(1, await f.Count()); Assert.Equal(1, await BindingCount(f));
    }

    [Fact]
    public async Task RequestBinding_invalid_id_and_missing_school_leave_no_reservation()
    {
        await using var f = await Fixture.Create(); var request = BindingRequest(f);
        await Assert.ThrowsAsync<ArgumentException>(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request with { RequestId = Guid.Empty }));
        await Assert.ThrowsAsync<ArgumentException>(() => RequestJournal(f).PrepareRequestAsync(f.Actor, request with { RequestId = Guid.Parse("12345678-1234-1234-8234-123456789abc") }));
        var missing = await RequestJournal(f).PrepareRequestAsync(f.Actor, request with { SchoolName = f.School.Replace("s1", "missing") });
        Assert.Equal(SignatureUploadPrepareStatus.SchoolNotFound, missing.Status); Assert.Null(missing.Attempt);
        Assert.Equal(0, await f.Count()); Assert.Equal(0, await BindingCount(f));
    }

    private static SignatureUploadRequestPlan BindingRequest(Fixture f)
        => new(f.School, f.Plan.RequirementRevision, f.Plan.SummaryEtag, f.Plan.Files, Guid.NewGuid());
    private static SqlSignatureUploadRequestJournal RequestJournal(Fixture f) => new(f.Database, TimeSpan.FromHours(1));
    private static Task<object?> BindingCount(Fixture f)
        => f.Scalar("SELECT COUNT(*) FROM verification.IdempotencyRecord WHERE Operation='PrepareSignatureUpload' AND ResourceName IN('verificationPeriods/'+@period+'/schoolVerifications/s1','verificationPeriods/'+@period+'/schoolVerifications/s2')");
}

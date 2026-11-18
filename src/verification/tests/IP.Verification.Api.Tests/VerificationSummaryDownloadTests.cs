using System.Security.Cryptography;
using IP.Verification.Application;
using IP.Verification.Application.Authorization;
using IP.Verification.Application.Persistence;

namespace IP.Verification.Api.Tests;

// Application coordination only. Synthetic bytes are not a print layout or an accepted output sample.
public sealed class VerificationSummaryDownloadTests
{
    private const string School = "verificationPeriods/p115/schoolVerifications/s01";
    private const string Name = School + "/summary";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-11-18T13:00:00Z");
    private static readonly VerificationActor Actor = new("fixture", Guid.Parse("11111111-1111-1111-1111-111111111111"), "school-user");

    [Fact]
    public async Task Verified_content_is_detached_from_provider_memory_and_keeps_bound_manifest()
    {
        var f = new Fixture(); var etag = await f.Etag();
        f.Provider.DuringValidation = () => f.Provider.Bytes[0] = 99;
        var result = await f.Download(etag);
        Assert.Equal(VerificationSummaryDownloadOutcome.Success, result.Outcome); Assert.Null(result.SummaryFailure);
        var file = Assert.IsType<VerificationSummaryDocument>(result.Document);
        Assert.Equal(new byte[] { 1, 2, 3 }, file.Content.ToArray());
        Assert.Equal(Name, file.SummaryName); Assert.Equal(etag, file.SummaryEtag);
        Assert.Equal("layout-labels-order-v1", file.ContentVersion); Assert.Equal("application/octet-stream", file.MediaType);
        Assert.Equal(Convert.ToHexString(SHA256.HashData(new byte[] { 1, 2, 3 })), file.Sha256);
        Assert.Equal(" 原始備註 ", Assert.Single(f.Provider.Seen!.Entries).Comment);
    }

    [Theory]
    [InlineData("denied", VerificationSummaryOutcome.Denied)]
    [InlineData("incomplete", VerificationSummaryOutcome.ChecksIncomplete)]
    [InlineData("old", VerificationSummaryOutcome.SummaryOutdated)]
    public async Task Initial_rejection_never_requests_document(string change, VerificationSummaryOutcome expected)
    {
        var f = new Fixture(); var etag = await f.Etag();
        if (change == "denied") f.Access.Grants = [];
        if (change == "incomplete") f.Repo.Withdraw();
        var result = await f.Download(change == "old" ? "old-etag" : etag);
        AssertRejected(result, expected); Assert.Null(f.Provider.Seen);
    }

    [Theory]
    [InlineData("revoked", VerificationSummaryOutcome.Denied)]
    [InlineData("withdrawn", VerificationSummaryOutcome.ChecksIncomplete)]
    [InlineData("changed", VerificationSummaryOutcome.SummaryOutdated)]
    public async Task Changes_during_document_work_prevent_release(string change, VerificationSummaryOutcome expected)
    {
        var f = new Fixture(); var etag = await f.Etag();
        f.Provider.DuringValidation = () =>
        {
            if (change == "revoked") f.Access.Grants = [];
            if (change == "withdrawn") f.Repo.Withdraw();
            if (change == "changed") f.Repo.ChangeComment();
        };
        AssertRejected(await f.Download(etag), expected);
    }

    [Fact]
    public async Task Changed_external_content_version_does_not_release_old_document()
    {
        var f = new Fixture(); f.Provider.Current = false;
        var result = await f.Download(await f.Etag());
        Assert.Equal(VerificationSummaryDownloadOutcome.DocumentOutdated, result.Outcome); Assert.Null(result.Document);
    }

    [Theory]
    [InlineData("scope")]
    [InlineData("etag")]
    [InlineData("checksum")]
    [InlineData("oversize")]
    [InlineData("empty")]
    [InlineData("media-type")]
    [InlineData("version")]
    public async Task Unbound_corrupt_or_invalid_document_is_not_released(string fault)
    {
        var f = new Fixture(); f.Provider.Fault = fault;
        var result = await f.Download(await f.Etag());
        Assert.Equal(VerificationSummaryDownloadOutcome.DocumentInvalid, result.Outcome); Assert.Null(result.Document);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Known_provider_failure_never_becomes_a_successful_file(bool validating)
    {
        var f = new Fixture(); f.Provider.FailureAtValidation = validating;
        f.Provider.Fail = true;
        var result = await f.Download(await f.Etag());
        Assert.Equal(VerificationSummaryDownloadOutcome.DocumentUnavailable, result.Outcome); Assert.Null(result.Document);
    }

    [Fact]
    public async Task Final_authorization_rejection_takes_precedence_over_provider_failure()
    {
        var f = new Fixture(); f.Provider.Fail = true; f.Provider.FailureAtValidation = true;
        f.Provider.DuringValidation = () => f.Access.Grants = [];
        AssertRejected(await f.Download(await f.Etag()), VerificationSummaryOutcome.Denied);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Cancellation_during_provider_work_is_not_converted_to_success_or_unavailable(bool validating)
    {
        var f = new Fixture(); var etag = await f.Etag(); using var stop = new CancellationTokenSource();
        f.Provider.Fail = true; f.Provider.FailureAtValidation = validating;
        if (validating) f.Provider.DuringValidation = stop.Cancel; else f.Provider.DuringCreation = stop.Cancel;
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => f.Service.DownloadAsync(Actor, Name, etag, stop.Token));
    }

    [Fact]
    public async Task Unexpected_provider_error_is_not_reported_as_known_unavailability()
    {
        var f = new Fixture(); f.Provider.DuringCreation = () => throw new InvalidOperationException("fixture");
        var etag = await f.Etag();
        await Assert.ThrowsAsync<InvalidOperationException>(() => f.Download(etag));
    }

    private static void AssertRejected(VerificationSummaryDownloadResult result, VerificationSummaryOutcome expected)
    { Assert.Equal(VerificationSummaryDownloadOutcome.SummaryRejected, result.Outcome); Assert.Equal(expected, result.SummaryFailure); Assert.Null(result.Document); }

    private sealed class Fixture
    {
        public FakeAccessSource Access = new() { Grants = [new(BusinessRole.School, VerificationOperation.DownloadSignatureSummary, School, true)] };
        public Repository Repo = new(); public Provider Provider = new();
        public VerificationSummaryReadService Reads; public VerificationSummaryDownloadService Service;
        public Fixture() { Reads = new(new(Access), Repo, new(TimeSpan.FromMinutes(1)), new Clock()); Service = new(Reads, Provider, 3); }
        public async Task<string> Etag() { var result = await Reads.GetAsync(Actor, Name); Assert.Equal(VerificationSummaryOutcome.Success, result.Outcome); return result.Resource!.ETag; }
        public Task<VerificationSummaryDownloadResult> Download(string etag) => Service.DownloadAsync(Actor, Name, etag);
    }
    private sealed class Clock : TimeProvider { public override DateTimeOffset GetUtcNow() => Now; }
    private sealed class Provider : IVerificationSummaryDocumentProvider
    {
        public byte[] Bytes = [1, 2, 3]; public VerificationSummaryView? Seen;
        public Action? DuringCreation, DuringValidation; public string? Fault; public bool Current = true, Fail, FailureAtValidation;
        public Task<VerificationSummaryDocument?> CreateAsync(VerificationSummaryView summary, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); Seen = summary; DuringCreation?.Invoke();
            if (Fail && !FailureAtValidation) throw new VerificationSummaryDocumentUnavailableException();
            var data = Fault == "oversize" ? new byte[] { 1, 2, 3, 4 } : Fault == "empty" ? [] : Bytes;
            var document = new VerificationSummaryDocument(Fault == "scope" ? Name.Replace("s01", "s02") : summary.Name,
                Fault == "etag" ? "old" : summary.ETag, Fault == "version" ? " " : "layout-labels-order-v1",
                Fault == "media-type" ? "text/plain\r\nInjected: true" : "application/octet-stream",
                Fault == "checksum" ? new string('0', 64) : Convert.ToHexString(SHA256.HashData(data)), data);
            return Task.FromResult<VerificationSummaryDocument?>(document);
        }
        public Task<bool> IsCurrentAsync(VerificationSummaryView summary, string contentVersion, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested(); Assert.Equal(Seen, summary); Assert.Equal("layout-labels-order-v1", contentVersion);
            DuringValidation?.Invoke(); if (Fail && FailureAtValidation) throw new VerificationSummaryDocumentUnavailableException();
            return Task.FromResult(Current);
        }
    }
    private sealed class Repository : IVerificationSummaryReadRepository
    {
        public VerificationSummaryReadSnapshot Snapshot = Create();
        public Task<VerificationSummaryReadSnapshot?> ReadAsync(string name, CancellationToken ct)
        { ct.ThrowIfCancellationRequested(); Assert.Equal(School, name); return Task.FromResult<VerificationSummaryReadSnapshot?>(Snapshot); }
        public void Withdraw()
        {
            var row = Snapshot.Checks![0];
            Snapshot = Snapshot with { Checks = [row with { Read = row.Read with { Check = row.Read.Check with { State = "PENDING", CurrentResponseRevision = null }, CurrentResponse = null }, Response = null }] };
        }
        public void ChangeComment()
        { var row = Snapshot.Checks![0]; Snapshot = Snapshot with { Checks = [row with { Response = row.Response! with { Comment = "新的意見" } }] }; }
        private static VerificationSummaryReadSnapshot Create()
        {
            var name = School + "/reportChecks/c1";
            var stage = new StageSnapshot("verificationPeriods/p115/stages/first", Now.AddDays(-1), Now.AddDays(1), "stage-v1", null);
            var read = new ReportCheckReadSnapshot(new(name, "r1", "data-v1", 1, 1, "COMPLETED", "row-v1", 1), stage,
                new("verificationPeriods/p115/reportConfigs/r1", "r1", "first", "OPEN", "config-v1", null),
                new(School, 1, 1, 1, true, "assignment-v1", Now.AddDays(-1)), new(name, 1, "data-v1", Now.AddMinutes(-1)), Now);
            return new(School, 1, 1, "assignment-v1", Now.AddDays(-1), 1, stage, Now,
                [new(read, new(name + "/responses/1", " 原始備註 ", "data-v1", 1, Actor, Now.AddMinutes(-1)))]);
        }
    }
}

using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Primitives;
using IPWeb.Ulist.Domain.Rules;
using IPWeb.Ulist.Infrastructure;
using NSubstitute;

namespace IPWeb.Ulist.UnitTests;

public sealed class UrlInspectionTests
{
    private static IUrlAccessibilityProbe Probe(UrlCheckStatus status = UrlCheckStatus.Accessible)
    {
        var probe = Substitute.For<IUrlAccessibilityProbe>();
        probe.CheckAsync(Arg.Any<Uri>(), Arg.Any<CancellationToken>()).Returns(call =>
            new UrlProbeResult(status, call.Arg<Uri>().AbsoluteUri, status == UrlCheckStatus.Accessible ? 200 : 404, null, DateTimeOffset.UnixEpoch));
        return probe;
    }
    private static VerifiedImportPackage WithUrls(string value)
    {
        var package = ImportProjectionTests.ValidFixture();
        foreach (var field in InspectImportUrls.Fields)
            package = ImportCandidateTests.Change(package, field.Sheet, new() { [field.Column] = value });
        return package;
    }
    [Fact]
    public async Task EveryUrlColumnHasAnOutcomeAndIdenticalUrlsShareOneNetworkCheck()
    {
        var package = WithUrls("https://example.test/a?q=1#section");
        var actualFields = package.Tables.SelectMany(t => t.Schema.Headers.Where(h => h.Contains("網址", StringComparison.Ordinal))
            .Select(h => (t.Schema.Name, h))).ToHashSet();
        Assert.True(actualFields.SetEquals(InspectImportUrls.Fields.Select(f => (f.Sheet, f.Column))));
        var probe = Probe();
        var result = await new InspectImportUrls(probe).ExecuteAsync(package);
        Assert.Equal(1, result.UniqueUrls);
        Assert.Equal(3, result.Rows.Count);
        Assert.Equal(3, result.Rows.Select(r => r.SourceRowId).Distinct().Count());
        Assert.All(result.Rows, r => Assert.Equal(UrlCheckStatus.Accessible, r.Result.Status));
        await probe.Received(1).CheckAsync(new Uri("https://example.test/a?q=1"), Arg.Any<CancellationToken>());
    }
    [Theory]
    [InlineData("", UrlCheckStatus.NotProvided)]
    [InlineData("無", UrlCheckStatus.NotProvided)]
    [InlineData("-", UrlCheckStatus.NotProvided)]
    [InlineData("NULL", UrlCheckStatus.NotProvided)]
    [InlineData("ftp://example.test/file", UrlCheckStatus.InvalidUrl)]
    [InlineData("file:///etc/passwd", UrlCheckStatus.InvalidUrl)]
    [InlineData("https://user:password@example.test", UrlCheckStatus.InvalidUrl)]
    public async Task PlaceholdersAndUnsupportedUrlsAreExplicitAndNeverRequested(string raw, UrlCheckStatus status)
    {
        var probe = Probe();
        var result = await new InspectImportUrls(probe).ExecuteAsync(WithUrls(raw));
        Assert.Equal(3, result.Rows.Count);
        Assert.All(result.Rows, r => Assert.Equal(status, r.Result.Status));
        Assert.Equal(0, result.UniqueUrls);
        await probe.DidNotReceive().CheckAsync(Arg.Any<Uri>(), Arg.Any<CancellationToken>());
    }
    [Fact]
    public async Task SchoolMissingSchemeUsesStoredPrefixAndPathCaseRemainsDistinct()
    {
        var p = WithUrls("http://example.test/A");
        p = ImportCandidateTests.Change(p, "學校", new() { ["學校網址"] = "example.test/a" });
        var probe = Probe();
        var result = await new InspectImportUrls(probe).ExecuteAsync(p);
        Assert.Equal(2, result.UniqueUrls);
        await probe.Received(1).CheckAsync(new Uri("http://example.test/a"), Arg.Any<CancellationToken>());
        await probe.Received(1).CheckAsync(new Uri("http://example.test/A"), Arg.Any<CancellationToken>());
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task EveryFailedSourceGetsAnIssueEvenWhenSchoolIsRejected(bool rejected)
    {
        var p = WithUrls("https://example.test/missing");
        if (rejected) p = ImportCandidateTests.Change(p, "學校", new() { ["學校中文名稱"] = new string('文', 81) });
        var inspection = await new InspectImportUrls(Probe(UrlCheckStatus.HttpError)).ExecuteAsync(p);
        var planner = new ImportCandidatePlanner(new ImportStorageContract());
        var plan = planner.Build(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p), DateTimeOffset.UnixEpoch, inspection);
        Assert.Equal(3, plan.Issues.Count(i => i.Code == "UL-R23"));
        var errors = plan.Candidates.Where(c => c.Table == "SBR_IMPORT_ERROR" && Equals(c.Values["COMMENT"], "網址回應非成功HTTP狀態，詳見UrlChecks")).ToArray();
        Assert.Equal(rejected ? 0 : 3, errors.Length);
        Assert.Throws<InvalidOperationException>(() => planner.Build(p, ImportCandidateTests.References(), ImportCandidateTests.Campuses(p),
            DateTimeOffset.UnixEpoch, inspection with { Rows = inspection.Rows.Skip(1).ToArray() }));
    }
    [Fact]
    public async Task BoundedConcurrencyAndCancellationDoNotBecomeSuccessfulResults()
    {
        var p = WithUrls("https://example.test/a");
        p = ImportCandidateTests.Change(p, "行政單位", new() { ["網址"] = "https://example.test/b" });
        p = ImportCandidateTests.Change(p, "學系", new() { ["學系網址"] = "https://example.test/c" });
        var probe = Substitute.For<IUrlAccessibilityProbe>();
        int active = 0, peak = 0;
        probe.CheckAsync(Arg.Any<Uri>(), Arg.Any<CancellationToken>()).Returns(async call =>
        {
            var current = Interlocked.Increment(ref active);
            lock (probe) peak = Math.Max(peak, current);
            try { await Task.Delay(20, call.Arg<CancellationToken>()); return new(UrlCheckStatus.Accessible, call.Arg<Uri>().AbsoluteUri, 200, null, DateTimeOffset.UnixEpoch); }
            finally { Interlocked.Decrement(ref active); }
        });
        var service = new InspectImportUrls(probe, 2);
        Assert.Equal(3, (await service.ExecuteAsync(p)).UniqueUrls);
        Assert.InRange(peak, 1, 2);
        using var ct = new CancellationTokenSource(); ct.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.ExecuteAsync(p, ct.Token));
    }
    [Fact]
    public void HttpAddressAndReachabilityAreSeparateFromLegacyAbsoluteUriAcceptance()
    {
        Assert.True(WebAddress.Parse("ftp://example.test/file").IsValid);
        Assert.Null(HttpWebsiteAddress.Parse("ftp://example.test/file"));
        Assert.Equal(RuleOutcome.NotApplicable, UrlMustBeReachable.Apply(UrlCheckStatus.NotProvided).Outcome);
        Assert.Equal(RuleOutcome.Violated, UrlMustBeReachable.Apply(UrlCheckStatus.Timeout).Outcome);
    }

    [Fact]
    public void UrlCheckMessagesCoverEveryViolatedStatusAndAdministrativeConfirmationButNotFormatErrors()
    {
        var violated = Enum.GetValues<UrlCheckStatus>().SelectMany(s => UrlMustBeReachable.Apply(s).Issues).Select(i => i.Message).ToArray();
        Assert.Equal(7, violated.Length);
        Assert.All(violated, m => Assert.Contains(m, UrlMustBeReachable.CheckMessages));
        Assert.Contains(UrlMustBeReachable.AdministrativeConfirmedMessage, UrlMustBeReachable.CheckMessages);
        Assert.Equal(8, UrlMustBeReachable.CheckMessages.Count);
        // Field-level website problems stay on the field-format sheets.
        Assert.DoesNotContain("網址格式錯誤", UrlMustBeReachable.CheckMessages);
        Assert.DoesNotContain("網址錯誤", UrlMustBeReachable.CheckMessages);
    }
}

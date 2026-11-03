using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Cli;
using IPWeb.Ulist.Domain.Rules;
using IPWeb.Ulist.Infrastructure;
using NSubstitute;

namespace IPWeb.Ulist.UnitTests;

public sealed class UrlInspectionReuseTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "ulist-url-reuse-" + Guid.NewGuid().ToString("N"));
    private static readonly DateTimeOffset CheckedAt = new(2026, 11, 3, 8, 0, 0, TimeSpan.Zero);
    private sealed class Clock(DateTimeOffset now) : TimeProvider { public override DateTimeOffset GetUtcNow() => now; }
    private readonly IImportReferenceQueryService references = Substitute.For<IImportReferenceQueryService>();
    private readonly ICampusQueryService campuses = Substitute.For<ICampusQueryService>();
    private readonly IUrlAccessibilityProbe probe = Substitute.For<IUrlAccessibilityProbe>();

    private async Task<PreparedImport> Validate()
    {
        var p = ImportProjectionTests.ValidFixture();
        foreach (var field in InspectImportUrls.Fields)
            p = ImportCandidateTests.Change(p, field.Sheet, new() { [field.Column] = "https://example.test/missing" });
        references.ReadAsync(p.Scope, Arg.Any<CancellationToken>()).Returns(ImportCandidateTests.References());
        var campus = p.Tables.Single(t => t.Schema.Name == "校區").Rows.Single();
        campuses.ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>()).Returns(
            ImportCandidateTests.Campuses(p).Baseline with { Rows = [new("TVEDB", "0001", campus["校區名稱"], campus["地址"], "Y", "school", "campus")] });
        probe.CheckAsync(Arg.Any<Uri>(), Arg.Any<CancellationToken>()).Returns(call =>
            new UrlProbeResult(UrlCheckStatus.HttpError, call.Arg<Uri>().AbsoluteUri, 404, null, CheckedAt));
        var prepared = await new PrepareImportService(references, campuses, new ImportStorageContract(), probe)
            .ExecuteAsync(p, CheckedAt, new(), []);
        new ImportResultWriter().WriteValidation(prepared, folder);
        return prepared;
    }
    private ValidatedUrlInspectionReader Reader(DateTimeOffset? now = null) => new(folder, TimeSpan.FromHours(1), new Clock(now ?? CheckedAt.AddMinutes(30)));
    private void Edit(Action<JsonObject> edit, bool rehash = false)
    {
        var path = Path.Combine(folder, "import-result.json");
        var root = JsonNode.Parse(File.ReadAllText(path))!.AsObject();
        edit(root);
        if (rehash)
        {
            var value = root["UrlInspection"].Deserialize<ImportUrlInspection>(new JsonSerializerOptions { Converters = { new JsonStringEnumConverter() } });
            root["UrlInspectionSha256"] = ImportCommitIdentity.Hash(value);
        }
        File.WriteAllText(path, root.ToJsonString());
    }
    [Fact]
    public async Task FreshValidationReusesFailuresWithoutHttpButReadsDatabaseReferencesAgain()
    {
        var original = await Validate();
        var result = await new PrepareImportService(references, campuses, new ImportStorageContract(), probe, Reader().Read)
            .ExecuteAsync(original.Package, CheckedAt.AddMinutes(30), new(), []);
        Assert.Equal("Reused", result.UrlInspectionReuse!.Status);
        Assert.Equal(original.UrlInspection!.Rows, result.UrlInspection!.Rows);
        Assert.All(result.UrlInspection.Rows, r => Assert.Equal(CheckedAt, r.Result.CheckedAtUtc));
        Assert.Equal(3, result.Plan.Issues.Count(i => i.Code == "UL-R23"));
        await probe.Received(1).CheckAsync(Arg.Any<Uri>(), Arg.Any<CancellationToken>());
        await references.Received(2).ReadAsync(original.Package.Scope, Arg.Any<CancellationToken>());
        await campuses.Received(2).ReadPublishedSecondAsync(Arg.Any<CampusQueryScope>(), Arg.Any<CancellationToken>());
        var second = folder + "-commit";
        try
        {
            var request = ImportCommitIdentity.Create(original.Package, new(), [], null);
            var receipt = ImportCommitWorkflowTests.Receipt(result, request);
            var report = new CommittedImportReport();
            var archive = await report.BuildAsync(result, receipt, [], CancellationToken.None);
            await report.PublishAsync(new(receipt, archive, Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(archive)), false), second, CancellationToken.None);
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(second, "import-result.json")));
            Assert.Equal("Reused", doc.RootElement.GetProperty("UrlInspectionReuse").GetProperty("Status").GetString());
        }
        finally { if (Directory.Exists(second)) Directory.Delete(second, true); }
    }
    [Theory]
    [InlineData("ContentFingerprint", "InputChanged")]
    [InlineData("ManifestSha256", "InputChanged")]
    [InlineData("SemanticSha256", "InputChanged")]
    [InlineData("RulesSha256", "RulesChanged")]
    [InlineData("ApplicationSha256", "RulesChanged")]
    [InlineData("ProgramSha256", "RulesChanged")]
    [InlineData("UrlInspectionSha256", "InvalidSnapshot")]
    public async Task DifferentInputOrRulesOrDamagedSnapshotNeverReuses(string key, string reason)
    {
        var p = await Validate(); Edit(root => root[key] = new string('0', 64));
        var result = Reader().Read(p.Package);
        Assert.Null(result.Inspection); Assert.Equal(reason, result.Decision.Reason);
    }
    [Fact]
    public async Task ChangedBatchCannotReuseEvenWithSameFingerprint()
    {
        var p = await Validate(); Edit(root => root["Scope"]!["BatchId"] = "different-batch");
        Assert.Equal("InputChanged", Reader().Read(p.Package).Decision.Reason);
    }
    [Theory]
    [InlineData(60, true)]
    [InlineData(61, false)]
    [InlineData(-1, false)]
    public async Task ExpiryUsesOriginalObservationTimeAndRejectsFutureTime(int minutes, bool reusable)
    {
        var p = await Validate();
        Assert.Equal(reusable, Reader(CheckedAt.AddMinutes(minutes)).Read(p.Package).Inspection is not null);
    }
    [Fact]
    public async Task ExpiredSnapshotFallsBackToHttpAndPreservesReason()
    {
        var p = await Validate();
        var result = await new PrepareImportService(references, campuses, new ImportStorageContract(), probe, Reader(CheckedAt.AddHours(2)).Read)
            .ExecuteAsync(p.Package, CheckedAt.AddHours(2), new(), []);
        Assert.Equal(new("Fresh", "ExpiredOrIncomplete"), result.UrlInspectionReuse);
        await probe.Received(2).CheckAsync(Arg.Any<Uri>(), Arg.Any<CancellationToken>());
    }
    [Theory]
    [InlineData("missing")]
    [InlineData("duplicate")]
    [InlineData("raw")]
    [InlineData("url")]
    [InlineData("status")]
    [InlineData("inconsistent")]
    [InlineData("oldest")]
    public async Task CompleteIdentityAndCoverageAreCheckedEvenWithMatchingChecksum(string kind)
    {
        var p = await Validate();
        Edit(root =>
        {
            var rows = root["UrlInspection"]!["Rows"]!.AsArray();
            switch (kind)
            {
                case "missing": rows.RemoveAt(0); break;
                case "duplicate": rows[1] = rows[0]!.DeepClone(); break;
                case "raw": rows[0]!["OriginalValue"] = "https://other.test/"; break;
                case "url": rows[0]!["RequestUrl"] = "https://other.test/"; break;
                case "status": rows[0]!["Result"]!["Status"] = 999; break;
                case "inconsistent": rows[0]!["Result"]!["HttpStatus"] = 500; break;
                case "oldest": rows[0]!["Result"]!["CheckedAtUtc"] = CheckedAt.AddHours(-2); break;
            }
        }, rehash: true);
        Assert.Null(Reader().Read(p.Package).Inspection);
    }
    [Theory]
    [InlineData("broken")]
    [InlineData("null")]
    [InlineData("missing")]
    [InlineData("old-format")]
    [InlineData("committed")]
    public async Task UnusableReportFallsBackWithoutTrustingItsResults(string kind)
    {
        var p = await Validate(); var path = Path.Combine(folder, "import-result.json");
        switch (kind)
        {
            case "broken": File.WriteAllText(path, "{"); break;
            case "null": File.WriteAllText(path, "null"); break;
            case "missing": File.Delete(path); break;
            case "old-format": Edit(root => root.Remove("UrlInspectionSha256")); break;
            case "committed": Edit(root => root["Committed"] = true); break;
        }
        Assert.Null(Reader().Read(p.Package).Inspection);
    }
    [Theory]
    [InlineData("validate", "60")]
    [InlineData("commit", "0")]
    [InlineData("commit", "1441")]
    [InlineData("commit", "invalid")]
    public async Task InvalidReuseOptionsStopBeforeAccessingFilesOrDatabase(string mode, string age)
    {
        using var output = new StringWriter();
        var result = await ImportValidationCommand.RunAsync(["--mode", mode, "--input", "missing.xlsx", "--manifest", "missing.json",
            "--year", "115", "--source", "HEDB", "--section", "first", "--connection-env", "MISSING", "--result-dir", folder,
            "--reuse-url-results", "validation", "--url-results-max-age-minutes", age], output);
        Assert.Equal(3, result);
    }
    public void Dispose() { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
}

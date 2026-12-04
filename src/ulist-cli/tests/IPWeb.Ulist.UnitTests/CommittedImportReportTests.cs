using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Validation;
using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Xunit;
namespace IPWeb.Ulist.UnitTests;

public sealed class CommittedImportReportTests
{
    [Fact]
    public async Task ArchivePublishesCommittedWorkbookAndActualKeys_AndReplayIsByteIdentical()
    {
        var p = ImportCommitWorkflowTests.Prepared();
        var request = ImportCommitIdentity.Create(p.Package, new(), [], null);
        var receipt = ImportCommitWorkflowTests.Receipt(p, request);
        var map = p.Plan.Candidates.Select((c,i) => new ImportRowMap(c.SourceRowId, "TVEDB", c.Table, c.KeyColumn, (i+1).ToString("X12"), c.Key.Token)).ToArray();
        var report = new CommittedImportReport(); var archive = await report.BuildAsync(p, receipt, map, default);
        var stored = new StoredImport(receipt, archive, Convert.ToHexStringLower(SHA256.HashData(archive)), false);
        var folder = Path.Combine(Path.GetTempPath(), "ulist-committed-test-" + Guid.NewGuid().ToString("N"));
        try
        {
            await report.PublishAsync(stored, folder, default);
            Assert.Equal(7, Directory.GetFiles(folder).Length);
            using var summary = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "import-result.json")));
            Assert.True(summary.RootElement.GetProperty("Committed").GetBoolean());
            Assert.Equal(receipt.ReferenceHash, summary.RootElement.GetProperty("ReferenceSnapshotSha256").GetString());
            Assert.Equal(receipt.CampusHash, summary.RootElement.GetProperty("CampusComparisonSha256").GetString());
            using (var workbook = SpreadsheetDocument.Open(Path.Combine(folder, "import-result.xlsx"), false))
                Assert.Empty(new OpenXmlValidator().Validate(workbook));
            Assert.Equal(map, File.ReadLines(Path.Combine(folder, "row-map.jsonl")).Select(line => JsonSerializer.Deserialize<ImportRowMap>(line)!));
            var hashes = Directory.GetFiles(folder).ToDictionary(f => Path.GetFileName(f), f => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f))));
            await report.PublishAsync(stored with { AlreadyImported = true }, folder, default);
            Assert.All(Directory.GetFiles(folder), f => Assert.Equal(hashes[Path.GetFileName(f)], Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(f)))));
            if (!OperatingSystem.IsWindows()) foreach (var f in Directory.GetFiles(folder)) Assert.Equal(UnixFileMode.UserRead | UnixFileMode.UserWrite, File.GetUnixFileMode(f));
            File.WriteAllText(Path.Combine(folder, "receipt.json"), "unrelated");
            await Assert.ThrowsAsync<IOException>(() => report.PublishAsync(stored, folder, default));
            Assert.Equal("unrelated", File.ReadAllText(Path.Combine(folder, "receipt.json")));
        }
        finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }
    }
    [Fact]
    public async Task InvalidArchiveHashAndTraversalAreRejectedBeforeWriting()
    {
        var p = ImportCommitWorkflowTests.Prepared(); var request = ImportCommitIdentity.Create(p.Package, new(), [], null);
        using var bytes = new MemoryStream();
        using (var zip = new ZipArchive(bytes, ZipArchiveMode.Create, true)) zip.CreateEntry("../escape");
        var stored = new StoredImport(ImportCommitWorkflowTests.Receipt(p,request), bytes.ToArray(), "wrong", true);
        var folder = Path.Combine(Path.GetTempPath(), "ulist-archive-invalid-" + Guid.NewGuid().ToString("N"));
        var report = new CommittedImportReport();
        await Assert.ThrowsAsync<InvalidDataException>(() => report.PublishAsync(stored, folder, default));
        stored = stored with { ArchiveSha256 = Convert.ToHexStringLower(SHA256.HashData(stored.ReportArchive)) };
        await Assert.ThrowsAsync<InvalidDataException>(() => report.PublishAsync(stored, folder, default));
        Assert.False(Directory.Exists(folder));
    }
    [Fact]
    public void RequestFingerprintIncludesEnrichmentDecisionsButNotReplacementPrecondition()
    {
        var p = ImportCommitWorkflowTests.Prepared().Package;
        var a = ImportCommitIdentity.Create(p, new(), [new("TVEDB","5009"),new("HEDB","0001")], null);
        var b = ImportCommitIdentity.Create(p, new(), [new("HEDB","0001"),new("TVEDB","5009"),new("TVEDB","5009")], "previous");
        Assert.Equal(a.RequestFingerprint,b.RequestFingerprint);
        Assert.NotEqual(a.RequestFingerprint, ImportCommitIdentity.Create(p,new(),[],null).RequestFingerprint);
        Assert.NotEqual(a.RequestFingerprint, ImportCommitIdentity.Create(p,new(113),[new("TVEDB","5009"),new("HEDB","0001")],null).RequestFingerprint);
    }
}

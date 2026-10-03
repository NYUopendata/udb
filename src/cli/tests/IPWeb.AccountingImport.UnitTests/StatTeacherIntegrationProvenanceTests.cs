using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Teacher;
using IPWeb.AccountingImport.Contracts.Teacher;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StatTeacherIntegrationProvenanceTests
{
    [Fact]
    public void Existing_output_is_rejected_before_lookup_and_its_bytes_are_unchanged()
    {
        var dir = Directory.CreateTempSubdirectory("teacher-existing-output-").FullName;
        try
        {
            var source = Path.Combine(dir, "raw.xlsx"); var normalized = Path.Combine(dir, "normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
            File.WriteAllText(source, "raw"); File.WriteAllText(normalized, "normalized");
            string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
            File.WriteAllText(manifest, JsonSerializer.Serialize(new { sourcePath = source, sourceSha256 = Hash(source), outputSha256 = Hash(normalized) }));
            var lookup = new Lookup();
            var error = Assert.Throws<AccountingImportException>(() => new StatTeacherIntegrationReadSourceStage(new(), lookup, lookup).Execute(new(normalized, null, true, "json", manifest, OutputPath: source)));
            Assert.Equal("OutputPathAlreadyExists", Assert.Single(error.Issues).Code); Assert.Equal(0, lookup.Calls); Assert.Equal("raw", File.ReadAllText(source));
        }
        finally { Directory.Delete(dir, true); }
    }
    [Theory]
    [InlineData("manifest", "SourceManifestUnavailable")]
    [InlineData("source", "SourceProvenanceMismatch")]
    [InlineData("sourceHash", "SourceProvenanceMismatch")]
    [InlineData("outputHash", "SourceProvenanceMismatch")]
    [InlineData("relativePath", "SourceProvenanceMismatch")]
    public void Invalid_provenance_stops_before_any_reference_lookup(string broken, string code)
    {
        var dir = Directory.CreateTempSubdirectory("teacher-provenance-").FullName;
        try
        {
            var source = Path.Combine(dir, "raw.xlsx"); var normalized = Path.Combine(dir, "normalized.xlsx"); var manifest = Path.Combine(dir, "manifest.json");
            File.WriteAllText(source, "raw"); File.WriteAllText(normalized, "normalized");
            string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
            File.WriteAllText(manifest, JsonSerializer.Serialize(new { sourcePath = broken == "relativePath" ? Path.GetRelativePath(Environment.CurrentDirectory, source) : source, sourceSha256 = broken == "sourceHash" ? "bad" : Hash(source), outputSha256 = broken == "outputHash" ? "bad" : Hash(normalized) }));
            if (broken == "source") File.Delete(source);
            if (broken == "manifest") File.Delete(manifest);
            var lookup = new Lookup();
            var error = Assert.Throws<AccountingImportException>(() => new StatTeacherIntegrationReadSourceStage(new(), lookup, lookup).Execute(new(normalized, null, true, "json", manifest)));
            Assert.Equal(code, Assert.Single(error.Issues).Code); Assert.Equal(0, lookup.Calls);
        }
        finally { Directory.Delete(dir, true); }
    }
    private sealed class Lookup : IUniversityQueryService, IStatTeacherIntegrationPeriodQueryService
    {
        public int Calls { get; private set; }
        public UniversityKeyDto? GetUniversityKey(string id) { Calls++; throw new InvalidOperationException(); }
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id) { Calls++; throw new InvalidOperationException(); }
        public IReadOnlyList<StatTeacherIntegrationPeriod> ReadPeriods() { Calls++; throw new InvalidOperationException(); }
    }
}

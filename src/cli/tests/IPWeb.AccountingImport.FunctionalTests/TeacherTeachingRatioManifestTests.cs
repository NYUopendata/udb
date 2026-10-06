using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.School;
namespace IPWeb.AccountingImport.FunctionalTests;

public sealed class TeacherTeachingRatioManifestTests
{
    [Theory]
    [InlineData("高教", "HEDB")]
    [InlineData("技專", "TVEDB")]
    [InlineData("教育部", "MOE")]
    public void Historical_bytecopy_manifest_is_rejected_while_source_classification_stays_business(string prefix, string expected) { using var f = new Fixture(prefix); var error = Assert.Throws<SchoolImportException>(() => new TeacherTeachingRatioWorksheetReader().Read(f.Request())); Assert.Contains(error.Issues, i => i.Code == "InvalidSourceManifest"); Assert.Equal(expected, TeacherTeachingRatioValueParser.InferDataSource(f.Source)); }
    [Theory]
    [InlineData("schema")]
    [InlineData("sourcehash")]
    [InlineData("outputhash")]
    [InlineData("outputpath")]
    [InlineData("sourcepath")]
    [InlineData("differentbytes")]
    [InlineData("relative")]
    [InlineData("sourcelink")]
    [InlineData("outputlink")]
    [InlineData("manifestlink")]
    public void Invalid_provenance_is_rejected_before_reading_workbook(string mode) { using var f = new Fixture("高教"); f.Corrupt(mode); var e = Assert.Throws<SchoolImportException>(() => new TeacherTeachingRatioWorksheetReader().Read(f.Request())); Assert.Contains(e.Issues, x => x.Code == "InvalidSourceManifest"); }
    private sealed class Fixture : IDisposable
    {
        public string Source { get; }
        public string Output { get; }
        public string Manifest { get; private set; }
        private string Folder { get; }
        private Dictionary<string, string> Data { get; }
        public Fixture(string prefix) { Folder = Path.Combine(Path.GetTempPath(), "s17-" + Guid.NewGuid()); Directory.CreateDirectory(Folder); Source = TestWorkbookFactory.CreateWorkbook(prefix + "-" + Guid.NewGuid() + ".xlsx", "Sheet1", [["學年度", "學期", "學校代碼", "專任教師授課數必修", "專任教師授課數選修", "兼任教師授課數必修", "兼任教師授課數選修", "專任教師授課比率", "兼任教師授課比率"], ["113", "下", "0001", "1", "2", "3", "4", "0.7", "0.3"]]); Output = Path.Combine(Folder, "normalized.xlsx"); File.Copy(Source, Output); Manifest = Path.Combine(Folder, "manifest.json"); var sha = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Source))).ToLowerInvariant(); Data = new() { { "schema", "ipweb.school.teacher-teaching-ratio.source-manifest.v1" }, { "profile", "higher_113_2" }, { "sourcePath", Source }, { "outputPath", Output }, { "sourceSha256", sha }, { "outputSha256", sha } }; Write(); }
        private void Write() => File.WriteAllText(Manifest, JsonSerializer.Serialize(Data));
        public TeacherTeachingRatioImportRequest Request() => new(Output, null, true, "json", SourceManifestPath: Manifest);
        public void Corrupt(string mode) { if (mode == "schema") Data["schema"] = "wrong"; if (mode == "sourcehash") Data["sourceSha256"] = new string('0', 64); if (mode == "outputhash") Data["outputSha256"] = new string('0', 64); if (mode == "outputpath") Data["outputPath"] = Source; if (mode == "sourcepath") Data["sourcePath"] = Output; if (mode == "relative") Data["sourcePath"] = Path.GetFileName(Source); if (mode == "differentbytes") { File.AppendAllText(Source, "changed"); Data["sourceSha256"] = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Source))).ToLowerInvariant(); } if (mode == "sourcelink") { var link = Path.Combine(Folder, "source-link.xlsx"); File.CreateSymbolicLink(link, Source); Data["sourcePath"] = link; } if (mode == "outputlink") { File.Delete(Output); File.CreateSymbolicLink(Output, Source); } Write(); if (mode == "manifestlink") { var actual = Path.Combine(Folder, "actual.json"); File.Move(Manifest, actual); File.CreateSymbolicLink(Manifest, actual); } }
        public void Dispose() { File.Delete(Source); Directory.Delete(Folder, true); }
    }
}

using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class SirdDirectorAndSupervisorListImporterTests
{
    static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "學校財團法人名稱", "類別", "性別", "姓名", "本屆屆數", "本屆任期起日", "本屆任期迄日"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Whole_workbook_filters_after_validation_preserves_diagnostics_and_one_commit(bool allFiltered)
    {
        var file = TestWorkbookFactory.CreateWorkbook([Headers, ["114", "0001", "大學", "法人", allFiltered ? "秘書" : "董事", "男", "甲", "3", "2022/01/01", "2026/01/01"], ["114", "0001", "大學", "", "秘書", "女", "乙", "3", "2022/01/01", "2026/01/01"]], "工作表1", "高教.xlsx");
        try { var manifest = Manifest(file); var q = Substitute.For<ISirdDirectorAndSupervisorListQueryService>(); q.GetUniversityKey("0001").Returns("U"); var p = Substitute.For<ISirdDirectorAndSupervisorListPersistence>(); SirdDirectorAndSupervisorListWritePlan? plan = null; p.Commit(Arg.Any<SirdDirectorAndSupervisorListWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<SirdDirectorAndSupervisorListWritePlan>(0); return new SirdDirectorAndSupervisorListPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var result = new SirdDirectorAndSupervisorListImporter(q, p).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")); Assert.True(result.Success); Assert.Equal(2, result.SourceRowCount); Assert.Equal(allFiltered ? 0 : 1, result.PreparedRowCount); q.Received(2).GetUniversityKey("0001"); p.Received(1).Commit(Arg.Any<SirdDirectorAndSupervisorListWritePlan>(), Arg.Any<ImportRequest>()); Assert.NotNull(plan); Assert.Equal(allFiltered ? 0 : 1, plan.Rows.Count); Assert.Contains(result.Diagnostics, d => d.Code == "EmptyCorporateName" && d.SourceRowNumber == 3); Assert.Empty(result.Issues); Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage)); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    [Theory]
    [InlineData("structure")]
    [InlineData("year")]
    [InlineData("reference")]
    public void Failure_in_filtered_row_prevents_commit(string mode)
    {
        var headers = mode == "structure" ? Headers[..9] : Headers; var file = TestWorkbookFactory.CreateWorkbook([headers, [mode == "year" ? "bad" : "114", "0001", "大學", "法人", "秘書", "男", "甲", "3", "2022/01/01", "2026/01/01"]], "工作表1", "高教.xlsx");
        try { var manifest = Manifest(file); var q = Substitute.For<ISirdDirectorAndSupervisorListQueryService>(); q.GetUniversityKey("0001").Returns(mode == "reference" ? (string?)null : "U"); var p = Substitute.For<ISirdDirectorAndSupervisorListPersistence>(); var r = new SirdDirectorAndSupervisorListImporter(q, p).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")); Assert.False(r.Success); Assert.NotEmpty(r.Issues); p.DidNotReceive().Commit(Arg.Any<SirdDirectorAndSupervisorListWritePlan>(), Arg.Any<ImportRequest>()); if (mode == "structure") Assert.Empty(q.ReceivedCalls()); else q.Received(1).GetUniversityKey("0001"); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    private static string Manifest(string original)
    { var copy = original + ".copy.xlsx"; File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); var manifest = original + ".manifest.json"; File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.sird-director-and-supervisor-list.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy) })); return manifest; }
}

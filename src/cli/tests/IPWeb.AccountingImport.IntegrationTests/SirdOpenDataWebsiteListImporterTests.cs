using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class SirdOpenDataWebsiteListImporterTests
{
    static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "課程資訊公開網址", "採購案件公告網址", "學校資訊公開網址"];
    [Fact]
    public void Whole_workbook_expands_URLs_once_preserves_raw_values_and_explicit_skip_diagnostic()
    { var file = TestWorkbookFactory.CreateWorkbook([Headers, ["114", "1", "大學", "https://例子.invalid/a b?q=甲&x=1", "", "ir"], ["113", "2", "二校", "c", "p", "i"]], "工作表1", "高教.xlsx"); try { var manifest = Manifest(file); var q = Substitute.For<ISirdOpenDataWebsiteListQueryService>(); q.GetUniversityKey("0001").Returns("U1"); q.GetUniversityKey("0002").Returns(""); var p = Substitute.For<ISirdOpenDataWebsiteListPersistence>(); SirdOpenDataWebsiteListWritePlan? plan = null; p.Commit(Arg.Any<SirdOpenDataWebsiteListWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<SirdOpenDataWebsiteListWritePlan>(0); return new SirdOpenDataWebsiteListPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var result = new SirdOpenDataWebsiteListImporter(q, p, options: new(SkipUrlChecks: true)).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")); Assert.True(result.Success); Assert.Equal(2, result.SourceRowCount); Assert.Equal(6, result.PreparedRowCount); q.Received(1).GetUniversityKey("0001"); q.Received(1).GetUniversityKey("0002"); p.Received(1).Commit(Arg.Any<SirdOpenDataWebsiteListWritePlan>(), Arg.Any<ImportRequest>()); Assert.NotNull(plan); Assert.Equal(["COURSE", "PURCHASE", "IR", "COURSE", "PURCHASE", "IR"], plan.Rows.Select(x => x.Category)); Assert.Equal("https://例子.invalid/a b?q=甲&x=1", plan.Rows[0].WebAddress); Assert.Equal("-", plan.Rows[1].WebAddress); Assert.Equal("", plan.Rows[3].UniversityKey); Assert.Single(result.Diagnostics, d => d.Code == "URL_ACCESSIBILITY_NOT_EVALUATED"); Assert.Single(result.Diagnostics, d => d.Code == "BlankUrl"); Assert.Empty(result.Issues); Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage)); Assert.False(File.Exists(Path.Combine(Path.GetDirectoryName(file)!, "高教問題..xlsx"))); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
    [Theory]
    [InlineData("structure")]
    [InlineData("year")]
    [InlineData("reference")]
    public void Failure_preserves_structure_then_whole_lookup_then_year_priority(string mode)
    { var file = TestWorkbookFactory.CreateWorkbook([mode == "structure" ? Headers[..5] : Headers, ["bad", "1", "大學", "c", "p", "i"], ["114", "2", "二校", "c", "p", "i"]], "工作表1", "高教.xlsx"); try { var manifest = Manifest(file); var q = Substitute.For<ISirdOpenDataWebsiteListQueryService>(); q.GetUniversityKey("0001").Returns("U"); if (mode == "reference") q.GetUniversityKey("0002").Returns(_ => throw new InvalidOperationException("late lookup")); else q.GetUniversityKey("0002").Returns(""); var p = Substitute.For<ISirdOpenDataWebsiteListPersistence>(); var result = new SirdOpenDataWebsiteListImporter(q, p, options: new(SkipUrlChecks: true)).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")); Assert.False(result.Success); Assert.NotEmpty(result.Issues); p.DidNotReceive().Commit(Arg.Any<SirdOpenDataWebsiteListWritePlan>(), Arg.Any<ImportRequest>()); if (mode == "structure") Assert.Empty(q.ReceivedCalls()); else q.Received(1).GetUniversityKey("0002"); if (mode == "year") Assert.Contains(result.Issues, x => x.Code == "InvalidYear"); if (mode == "reference") Assert.DoesNotContain(result.Issues, x => x.Code == "InvalidYear"); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
    private static string Manifest(string original) { var copy = original + ".copy.xlsx"; File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); var manifest = original + ".manifest.json"; File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.sird-opendata-website-list.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy) })); return manifest; }
}

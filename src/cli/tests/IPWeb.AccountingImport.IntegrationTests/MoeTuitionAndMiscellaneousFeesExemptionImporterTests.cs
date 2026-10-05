using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class MoeTuitionAndMiscellaneousFeesExemptionImporterTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Two_period_workbook_keeps_one_plan_and_one_commit(bool reverse)
    {
        string[] heads = ["學年度", "學期", "學校代碼", "低收入戶學生人數", "中低收入戶學生人數", "身心障礙學生及身心障礙人士子女人數", "特殊境遇家庭之子女人數", "原住民學生人數"]; string[] a = ["113", "1", "0001", "1", "2", "3", "4", "5"], b = ["113", "2", "0001", "6", "7", "8", "9", "10"];
        if (reverse) { Array.Reverse(heads); Array.Reverse(a); Array.Reverse(b); }
        var file = TestWorkbookFactory.CreateWorkbook([heads, a, b], "工作表2", "高教.xlsx");
        try { var manifest = Manifest(file); var q = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>(); q.GetUniversityKey("0001").Returns("U"); q.GetReportMasterKey("113", Arg.Any<string>()).Returns(c => "M" + c.ArgAt<string>(1)); var persistence = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionPersistence>(); MoeTuitionAndMiscellaneousFeesExemptionWritePlan? plan = null; persistence.Commit(Arg.Any<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(0); return new MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var result = new MoeTuitionAndMiscellaneousFeesExemptionImporter(q, persistence).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "new.json")); Assert.True(result.Success); Assert.Equal(2, result.SourceRowCount); Assert.Equal(10, result.PreparedRowCount); Assert.NotNull(plan); Assert.Equal(Enumerable.Range(0, 10), plan.Rows.Select(r => r.RptSeq)); Assert.All(plan.Rows.Take(5), r => Assert.Equal("M1", r.ReportMasterKey)); Assert.All(plan.Rows.Skip(5), r => Assert.Equal("M2", r.ReportMasterKey)); Assert.Equal(reverse ? ["Native", "SpecialSituation", "Disability", "Middle-low-Income", "Low-Income"] : ["Low-Income", "Middle-low-Income", "Disability", "SpecialSituation", "Native"], plan.Rows.Take(5).Select(r => r.Kind)); persistence.Received(1).Commit(Arg.Any<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(), Arg.Any<ImportRequest>()); Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage)); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    [Theory]
    [InlineData("structure")]
    [InlineData("count")]
    [InlineData("reference")]
    public void Precommit_failures_produce_structured_issue_and_zero_commit(string mode)
    {
        string[] heads = ["學年度", "學期", "學校代碼", "低收入戶學生人數", "中低收入戶學生人數", "身心障礙學生及身心障礙人士子女人數", "特殊境遇家庭之子女人數", "原住民學生人數"]; if (mode == "structure") heads = heads[..7]; var file = TestWorkbookFactory.CreateWorkbook([heads, ["113", "1", "0001", mode == "count" ? "bad" : "1", "2", "3", "4", "5"]], "工作表2", "高教.xlsx");
        try { var manifest = Manifest(file); var q = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns(_ => throw new InvalidOperationException("offline")); var p = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionPersistence>(); var result = new MoeTuitionAndMiscellaneousFeesExemptionImporter(q, p).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "new.json")); Assert.False(result.Success); Assert.NotEmpty(result.Issues); p.DidNotReceive().Commit(Arg.Any<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(), Arg.Any<ImportRequest>()); if (mode != "reference") Assert.Empty(q.ReceivedCalls()); Assert.DoesNotContain(result.StageTraces, t => t.Stage == "Commit"); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    private static string Manifest(string original)
    { var copy = original + ".copy.xlsx"; File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); var path = original + ".manifest.json"; File.WriteAllText(path, JsonSerializer.Serialize(new { schema = "ipweb.school.tuition-and-miscellaneous-fees-exemption.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy) })); return path; }
}

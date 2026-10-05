using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class ForeignLanguageTeacherAndStudentImporterTests
{
    static readonly string[] Headers = ["學年度", "學校代碼", "學校名稱", "新制學系代碼", "學系名稱", "學制名稱", "授課語言", "本國學生男", "本國學生女", "境外學生男", "境外學生女"];
    [Fact]
    public void Whole_workbook_tech_teacher_defaults_master_one_and_lossy_notice_preserve_source_text()
    { var file = TestWorkbookFactory.CreateWorkbook([Headers, ["113", "1", "大學", "03143040", "理工大數據", "博士班", "英語", "1", "2", "3", "4"], ["113", "2", "大學2", "03143040", "學系2", "博士班", "英語", "5", "6", "7", "8"]], "工作表1", "技專.xlsx"); try { var manifest = Manifest(file); var q = Substitute.For<IForeignLanguageTeacherAndStudentQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); q.GetSystemKeyByName("博士班").Returns("SYS"); q.GetReportMasterKey("113", "1").Returns(" M "); var p = Substitute.For<IForeignLanguageTeacherAndStudentPersistence>(); ForeignLanguageTeacherAndStudentWritePlan? plan = null; p.Commit(Arg.Any<ForeignLanguageTeacherAndStudentWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<ForeignLanguageTeacherAndStudentWritePlan>(0); return new ForeignLanguageTeacherAndStudentPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var r = new ForeignLanguageTeacherAndStudentImporter(q, p).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")); Assert.True(r.Success); Assert.Equal(2, r.SourceRowCount); Assert.Equal(2, r.PreparedRowCount); q.Received(1).GetReportMasterKey("113", "1"); p.Received(1).Commit(Arg.Any<ForeignLanguageTeacherAndStudentWritePlan>(), Arg.Any<ImportRequest>()); Assert.NotNull(plan); Assert.Equal("理工大數據", plan.Rows[0].TeachingUnitChineseName); Assert.All(plan.Rows, x => { Assert.Equal((0, 0), (x.FullTimeTeacher, x.PartTimeTeacher)); Assert.Equal(" M ", x.ReportMasterKey); }); Assert.Single(r.Diagnostics, d => d.Code == "LegacyVarcharBestFitProjection"); Assert.Empty(r.Issues); Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], r.StageTraces.Select(x => x.Stage)); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
    [Theory]
    [InlineData("structure")]
    [InlineData("count")]
    [InlineData("master")]
    [InlineData("encoding")]
    public void Whole_workbook_failure_never_commits(string mode)
    { var file = TestWorkbookFactory.CreateWorkbook([mode == "structure" ? Headers[..10] : Headers, ["113", "1", "大學", "03143040", mode == "encoding" ? "𠀀" : "學系", "博士班", "英語", mode == "count" ? "bad" : "1", "2", "3", "4"]], "工作表1", "技專.xlsx"); try { var manifest = Manifest(file); var q = Substitute.For<IForeignLanguageTeacherAndStudentQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); q.GetSystemKeyByName("博士班").Returns("SYS"); q.GetReportMasterKey("113", "1").Returns(_ => mode == "master" ? throw new InvalidOperationException("master unavailable") : "M"); var p = Substitute.For<IForeignLanguageTeacherAndStudentPersistence>(); var result = new ForeignLanguageTeacherAndStudentImporter(q, p).Import(new(file + ".copy.xlsx", null, true, "json", manifest, ReportPersistenceTarget.Json, "out.json")); Assert.False(result.Success); Assert.NotEmpty(result.Issues); p.DidNotReceive().Commit(Arg.Any<ForeignLanguageTeacherAndStudentWritePlan>(), Arg.Any<ImportRequest>()); if (mode == "structure") Assert.Empty(q.ReceivedCalls()); if (mode == "count") q.DidNotReceive().GetReportMasterKey(Arg.Any<string>(), Arg.Any<string>()); if (mode == "encoding") Assert.Contains(result.Issues, x => x.Code == "UnrepresentableVarchar"); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
    private static string Manifest(string original) { var copy = original + ".copy.xlsx"; File.Copy(original, copy); string Hash(string p) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p))); var manifest = original + ".manifest.json"; File.WriteAllText(manifest, JsonSerializer.Serialize(new { schema = "ipweb.school.foreign-language-teacher-and-student.source-manifest.v1", sourcePath = original, sourceSha256 = Hash(original), outputPath = copy, outputSha256 = Hash(copy), legacyDefaultFields = new[] { "FULL_TIME_TEACHER", "PART_TIME_TEACHER" } })); return manifest; }
}

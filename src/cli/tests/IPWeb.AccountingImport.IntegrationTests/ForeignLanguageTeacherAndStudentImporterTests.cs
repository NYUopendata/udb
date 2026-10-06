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
    { var request=IPWeb.AccountingImport.Tests.School15NormalizedFixture.Create("技專.xlsx","value",true);var file=request.FilePath; try {  var q = Substitute.For<IForeignLanguageTeacherAndStudentQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); q.GetSystemKeyByName("博士班").Returns("SYS"); q.GetReportMasterKey("113", "1").Returns(" M "); var p = Substitute.For<IForeignLanguageTeacherAndStudentPersistence>(); ForeignLanguageTeacherAndStudentWritePlan? plan = null; p.Commit(Arg.Any<ForeignLanguageTeacherAndStudentWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<ForeignLanguageTeacherAndStudentWritePlan>(0); return new ForeignLanguageTeacherAndStudentPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var r = new ForeignLanguageTeacherAndStudentImporter(q, p).Import(request); Assert.True(r.Success); Assert.Equal(3, r.SourceRowCount); Assert.Equal(2, r.PreparedRowCount); q.Received(1).GetReportMasterKey("113", "1"); p.Received(1).Commit(Arg.Any<ForeignLanguageTeacherAndStudentWritePlan>(), Arg.Any<ImportRequest>()); Assert.NotNull(plan); Assert.Equal("理工大數據", plan.Rows[0].TeachingUnitChineseName); Assert.All(plan.Rows, x => { Assert.Equal((0, 0), (x.FullTimeTeacher, x.PartTimeTeacher)); Assert.Equal(" M ", x.ReportMasterKey); }); Assert.Single(r.Diagnostics, d => d.Code == "LegacyVarcharBestFitProjection"); Assert.Empty(r.Issues); Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], r.StageTraces.Select(x => x.Stage)); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
    [Theory]
    [InlineData("structure")]
    [InlineData("count")]
    [InlineData("master")]
    [InlineData("encoding")]
    public void Whole_workbook_failure_never_commits(string mode)
    { var request=IPWeb.AccountingImport.Tests.School15NormalizedFixture.Create("技專.xlsx",mode=="structure"?"missing":mode,true);var file=request.FilePath; try {  var q = Substitute.For<IForeignLanguageTeacherAndStudentQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); q.GetSystemKeyByName("博士班").Returns("SYS"); q.GetReportMasterKey("113", "1").Returns(_ => mode == "master" ? throw new InvalidOperationException("master unavailable") : "M"); var p = Substitute.For<IForeignLanguageTeacherAndStudentPersistence>(); var result = new ForeignLanguageTeacherAndStudentImporter(q, p).Import(request); Assert.False(result.Success); Assert.NotEmpty(result.Issues); p.DidNotReceive().Commit(Arg.Any<ForeignLanguageTeacherAndStudentWritePlan>(), Arg.Any<ImportRequest>()); if (mode == "structure") Assert.Empty(q.ReceivedCalls()); if (mode == "count") q.DidNotReceive().GetReportMasterKey(Arg.Any<string>(), Arg.Any<string>()); if (mode == "encoding") Assert.Contains(result.Issues, x => x.Code == "UnrepresentableVarchar"); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
}

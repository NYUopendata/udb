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
        var request=IPWeb.AccountingImport.Tests.School13NormalizedFixture.Create("高教.xlsx",allFiltered?"all-filtered":"value");var file=request.FilePath;
        try {  var q = Substitute.For<ISirdDirectorAndSupervisorListQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); var p = Substitute.For<ISirdDirectorAndSupervisorListPersistence>(); SirdDirectorAndSupervisorListWritePlan? plan = null; p.Commit(Arg.Any<SirdDirectorAndSupervisorListWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<SirdDirectorAndSupervisorListWritePlan>(0); return new SirdDirectorAndSupervisorListPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var result = new SirdDirectorAndSupervisorListImporter(q, p).Import(request); Assert.True(result.Success); Assert.Equal(3, result.SourceRowCount); Assert.Equal(allFiltered ? 0 : 1, result.PreparedRowCount); q.Received(2).GetUniversityKey(Arg.Any<string>()); p.Received(1).Commit(Arg.Any<SirdDirectorAndSupervisorListWritePlan>(), Arg.Any<ImportRequest>()); Assert.NotNull(plan); Assert.Equal(allFiltered ? 0 : 1, plan.Rows.Count); Assert.Contains(result.Diagnostics, d => d.Code == "EmptyCorporateName" && d.SourceRowNumber == 4); Assert.Empty(result.Issues); Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage)); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    [Theory]
    [InlineData("structure")]
    [InlineData("year")]
    [InlineData("reference")]
    public void Failure_in_filtered_row_prevents_commit(string mode)
    {
        var request=IPWeb.AccountingImport.Tests.School13NormalizedFixture.Create("高教.xlsx",mode=="structure"?"missing":mode=="year"?"bad-filter-year":"value");var file=request.FilePath;
        try {  var q = Substitute.For<ISirdDirectorAndSupervisorListQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns(mode == "reference" ? (string?)null : "U"); var p = Substitute.For<ISirdDirectorAndSupervisorListPersistence>(); var r = new SirdDirectorAndSupervisorListImporter(q, p).Import(request); Assert.False(r.Success); Assert.NotEmpty(r.Issues); p.DidNotReceive().Commit(Arg.Any<SirdDirectorAndSupervisorListWritePlan>(), Arg.Any<ImportRequest>()); if (mode == "structure") Assert.Empty(q.ReceivedCalls()); else q.Received(mode=="year"?2:1).GetUniversityKey(Arg.Any<string>()); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
}

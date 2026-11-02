using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.School;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using NSubstitute;
namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class MemberOfTheBoardRelativesByBloodImporterTests
{
    static readonly string[] Headers = ["學年度", "學校代碼", "人數"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Whole_workbook_filters_after_values_and_zero_plan_is_legal(bool allFiltered)
    { var request=IPWeb.AccountingImport.Tests.School16NormalizedFixture.Create("source.xlsx","integration");var file=request.FilePath; try {  var q = Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>(); q.FindUniversity("0001").Returns((MemberOfTheBoardRelativesByBloodUniversityRow?)null); q.FindUniversity("0002").Returns(new MemberOfTheBoardRelativesByBloodUniversityRow("U", "0002", allFiltered, "HISTORY")); var p = Substitute.For<IMemberOfTheBoardRelativesByBloodPersistence>(); MemberOfTheBoardRelativesByBloodWritePlan? plan = null; p.Commit(Arg.Any<MemberOfTheBoardRelativesByBloodWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<MemberOfTheBoardRelativesByBloodWritePlan>(0); return new MemberOfTheBoardRelativesByBloodPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var result = new MemberOfTheBoardRelativesByBloodImporter(q, p).Import(request); Assert.True(result.Success); Assert.Equal(3, result.SourceRowCount); Assert.Equal(allFiltered ? 0 : 1, result.PreparedRowCount); Assert.NotNull(plan); Assert.Equal(allFiltered ? 2 : 1, result.Diagnostics.Count); if (!allFiltered) { var row = Assert.Single(plan.Rows); Assert.Equal((0, 114, -2, "MOE"), (row.RptSeq, row.Year, row.Count, row.DataSource)); } Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(x => x.Stage)); p.Received(1).Commit(Arg.Any<MemberOfTheBoardRelativesByBloodWritePlan>(), Arg.Any<ImportRequest>()); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
    [Theory]
    [InlineData("structure")]
    [InlineData("year")]
    [InlineData("lookup")]
    [InlineData("encoding")]
    public void Whole_workbook_errors_never_commit_and_keep_priority(string mode)
    { var request=IPWeb.AccountingImport.Tests.School16NormalizedFixture.Create("source.xlsx",mode);var file=request.FilePath; try {  var q = Substitute.For<IMemberOfTheBoardRelativesByBloodQueryService>(); q.FindUniversity("0001").Returns(_ => mode == "lookup" ? throw new InvalidOperationException("lookup") : new MemberOfTheBoardRelativesByBloodUniversityRow(mode == "encoding" ? "𠀀" : "U", "0001", false, "CURRENT")); var p = Substitute.For<IMemberOfTheBoardRelativesByBloodPersistence>(); var result = new MemberOfTheBoardRelativesByBloodImporter(q, p).Import(request); Assert.False(result.Success); Assert.NotEmpty(result.Issues); p.DidNotReceive().Commit(Arg.Any<MemberOfTheBoardRelativesByBloodWritePlan>(), Arg.Any<ImportRequest>()); if (mode is "structure" or "year") Assert.Empty(q.ReceivedCalls()); if (mode == "year") Assert.Contains(result.Issues, x => x.Code == "InvalidAcademicYear"); } finally { Directory.Delete(Path.GetDirectoryName(file)!, true); } }
}

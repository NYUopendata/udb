using System.Security.Cryptography;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.School;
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
        var request=IPWeb.AccountingImport.Tests.School12NormalizedFixture.Create("高教.xlsx",reverse:reverse);var file=request.FilePath;
        try {  var q = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns("U"); q.GetReportMasterKey("113", Arg.Any<string>()).Returns(c => "M" + c.ArgAt<string>(1)); var persistence = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionPersistence>(); MoeTuitionAndMiscellaneousFeesExemptionWritePlan? plan = null; persistence.Commit(Arg.Any<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(), Arg.Any<ImportRequest>()).Returns(c => { plan = c.ArgAt<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(0); return new MoeTuitionAndMiscellaneousFeesExemptionPersistenceResult("test", plan.Rows.Count, 0, null, false); }); var result = new MoeTuitionAndMiscellaneousFeesExemptionImporter(q,persistence,"ministry").Import(request); Assert.True(result.Success); Assert.Equal(3, result.SourceRowCount); Assert.Equal(10, result.PreparedRowCount); Assert.NotNull(plan); Assert.Equal(Enumerable.Range(0, 10), plan.Rows.Select(r => r.RptSeq)); Assert.All(plan.Rows.Take(5), r => Assert.Equal("M1", r.ReportMasterKey)); Assert.All(plan.Rows.Skip(5), r => Assert.Equal("M2", r.ReportMasterKey)); Assert.Equal(reverse ? ["Native", "SpecialSituation", "Disability", "Middle-low-Income", "Low-Income"] : ["Low-Income", "Middle-low-Income", "Disability", "SpecialSituation", "Native"], plan.Rows.Take(5).Select(r => r.Kind)); persistence.Received(1).Commit(Arg.Any<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(), Arg.Any<ImportRequest>()); Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules", "ShapeTarget", "PrepareWrite", "Commit", "ProjectResult"], result.StageTraces.Select(t => t.Stage)); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    [Theory]
    [InlineData("structure")]
    [InlineData("count")]
    [InlineData("reference")]
    public void Precommit_failures_produce_structured_issue_and_zero_commit(string mode)
    {
        var request=IPWeb.AccountingImport.Tests.School12NormalizedFixture.Create("高教.xlsx",mode=="structure"?"missing":mode=="count"?"count":"value");var file=request.FilePath;
        try {  var q = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionQueryService>(); q.GetUniversityKey(Arg.Any<string>()).Returns(_ => throw new InvalidOperationException("offline")); var p = Substitute.For<IMoeTuitionAndMiscellaneousFeesExemptionPersistence>(); var result = new MoeTuitionAndMiscellaneousFeesExemptionImporter(q,p,"ministry").Import(request); Assert.False(result.Success); Assert.NotEmpty(result.Issues); p.DidNotReceive().Commit(Arg.Any<MoeTuitionAndMiscellaneousFeesExemptionWritePlan>(), Arg.Any<ImportRequest>()); if (mode != "reference") Assert.Empty(q.ReceivedCalls()); Assert.DoesNotContain(result.StageTraces, t => t.Stage == "Commit"); }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
}

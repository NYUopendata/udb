using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class SirdAssistancesForStudentMoeTests
{
    [Fact]
    public void Moe_source_survives_all_stages_with_zero_derived_school_money()
    {
        var file = TestWorkbookFactory.CreateWorkbook([["學年度", "學期", "學校代碼", "學校名稱", "助學措施類別", "補助人數(次)男", "補助人數(次)女", "教育部補助經費(A)男", "教育部補助經費(A)女", "學校自籌經費(B)男", "學校自籌經費(B)女"], ["113", "1", "0001", "學校", "A", "2", "3", "4", "5", "0", "0"]], "工作表1", "moe.xlsx");
        try
        {
            var persistence = new Persistence();
            var result = new SirdAssistancesForStudentImporter(new OpenXmlWorksheetReader(), new University(), new Report(), persistence).Import(new(file, "工作表1", "MOE"));
            Assert.True(result.Success); Assert.Equal(2, result.PreparedRowCount); Assert.NotNull(persistence.Plan);
            Assert.All(persistence.Plan.Rows, r => { Assert.Equal("MOE", r.DataSource); Assert.Equal("A", r.MeasuresKind); Assert.Equal(0m, r.SchoolDollar); });
            Assert.Equal([4m, 5m], persistence.Plan.Rows.Select(r => r.MoeDollar));
        }
        finally { Directory.Delete(Path.GetDirectoryName(file)!, true); }
    }
    private sealed class Persistence : ISirdAssistancesForStudentPersistence
    { public SirdAssistancesForStudentWritePlan? Plan; public SirdAssistancesForStudentPersistenceResult Commit(SirdAssistancesForStudentWritePlan p, SirdAssistancesForStudentImportRequest r) { Plan = p; return new("test", p.Rows.Count, 0, false); } }
    private sealed class University : IUniversityKeyResolver
    { public string Mode => "test"; public string Resolve(string id, int row) => "UNI-" + id; }
    private sealed class Report : ISirdAssistancesForStudentReportMasterQueryService
    { public SirdAssistancesForStudentReportMasterKeyDto? GetKey(string y, string s) => new("RPTMST" + y + s); }
}

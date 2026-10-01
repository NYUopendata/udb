using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.IntegrationTests;
public sealed class StudbStudentStatisticsImporterTests
{
    private static readonly string[] Headers=["學校代碼","博士班","碩士班(日間)","碩士在職專班","學士班(日間)","學士班(進修)","二專(日間)","二專(進修)","五專"];
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Two_school_workbook_is_one_plan_or_later_error_zero_commit(bool fail)
    {
        var path=TestWorkbookFactory.CreateWorkbook([Headers,["0001","12","0","2","3","4","5","6","7"],["0002","0","0","0","0","0","0","0",fail?"bad":"0"]],"114在學生","學基庫.xlsx");
        try
        {
            var persistence=new Persistence();var outcome=new StudbStudentStatisticsImporter(new OpenXmlWorksheetReader(),new University(),persistence).Import(new(path,"114在學生",114));
            Assert.Equal(!fail,outcome.Success);Assert.Equal(fail?0:1,persistence.Calls);
            if(fail){var issue=Assert.Single(outcome.Issues);Assert.Equal(3,issue.SourceRowNumber);Assert.Equal("五專",issue.Field);}
            else{Assert.Equal(16,outcome.PreparedRowCount);Assert.Equal(8,persistence.Plan!.Rows.Count(r=>r.UniversityKey=="UNI-0002"));Assert.All(persistence.Plan.Rows.Skip(8),r=>Assert.Equal(0,r.Count));Assert.Equal(new[]{"ReadSource","Validate","ApplyBusinessRules","ShapeTarget","PrepareWrite","Commit","ProjectResult"},outcome.StageTraces.Select(t=>t.Stage));}
        }
        finally{Directory.Delete(Path.GetDirectoryName(path)!,true);}
    }
    private sealed class University:IUniversityKeyResolver{public string Mode=>"test";public string Resolve(string id,int row)=>"UNI-"+id;}
    private sealed class Persistence:IStudbStudentStatisticsPersistence
    {
        public int Calls{get;private set;}public StudbStudentStatisticsWritePlan? Plan{get;private set;}
        public StudbStudentStatisticsPersistenceResult Commit(StudbStudentStatisticsWritePlan plan,StudbStudentStatisticsImportRequest request){Calls++;Plan=plan;return new("test",plan.Rows.Count,0,false);}
    }
}

using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.IntegrationTests;
public sealed class StudbSuspensionImporterTests
{
    private static readonly string[] Headers = ["學校代碼", "學位", "該學年度至學期底總休學人數", "次學年度第1學期原校在學", "次學年度第1學期他校在學", "次學年度第1學期未在學者", "原校在學同學位", "原校在學不同學位", "他校在學同學位", "他校在學不同學位"];
    [Fact]
    public void Workbook_keeps_school_degree_rows_in_one_commit()
    {
        var path = TestWorkbookFactory.CreateWorkbook([Headers, ["0001","博士班","20","7","5","8","6","1","4","1"], ["0001","五專","12","4","3","5","3","1","2","1"]], "休學(全)", "學基庫.xlsx");
        try
        {
            var persistence = new Persistence();
            var outcome = new StudbSuspensionImporter(new OpenXmlWorksheetReader(),new University(),new References(),persistence).Import(new(path,"休學(全)",113));
            Assert.True(outcome.Success);
            Assert.Equal(2,outcome.PreparedRowCount);
            Assert.Equal(1,persistence.Calls);
            Assert.Equal(["D1","D2"],persistence.Plan!.Rows.Select(r=>r.EducationSystemId));
            Assert.Equal(["ReadSource","Validate","ApplyBusinessRules","ShapeTarget","PrepareWrite","Commit","ProjectResult"],outcome.StageTraces.Select(t=>t.Stage));
        }
        finally { Directory.Delete(Path.GetDirectoryName(path)!,true); }
    }
    [Theory]
    [InlineData(false,"InvalidInteger")]
    [InlineData(true,"ReferenceLookupUnavailable")]
    public void Later_row_failure_reports_field_and_never_commits(bool lookupFailure,string code)
    {
        var path=TestWorkbookFactory.CreateWorkbook([Headers, ["0001","博士班","20","7","5","8","6","1","4","1"], ["0001","五專","12","4","3","5","3","1","2",lookupFailure?"1":"bad"]], "休學(全)", "學基庫.xlsx");
        try
        {
            var persistence=new Persistence();
            var outcome=new StudbSuspensionImporter(new OpenXmlWorksheetReader(),new University(),new References(lookupFailure),persistence).Import(new(path,"休學(全)",113));
            Assert.False(outcome.Success);
            Assert.Equal(0,persistence.Calls);
            var issue=Assert.Single(outcome.Issues);
            Assert.Equal(code,issue.Code);
            Assert.Equal(3,issue.SourceRowNumber);
            Assert.Equal(lookupFailure?"EducationSystem":Headers[^1],issue.Field);
        }
        finally { Directory.Delete(Path.GetDirectoryName(path)!,true); }
    }
    private sealed class University:IUniversityKeyResolver
    { public string Mode=>"test"; public string Resolve(string id,int row)=>"UNI-"+id; }
    private sealed class References(bool fail=false):IStudbSuspensionReferenceQueryService
    { public StudbSuspensionEducationSystemReference? GetEducationSystemId(string name)=>name=="五專"&&fail?throw new InvalidOperationException("unavailable"):new(name=="博士班"?"D1":"D2"); }
    private sealed class Persistence:IStudbSuspensionPersistence
    {
        public int Calls{get;private set;}
        public StudbSuspensionWritePlan? Plan{get;private set;}
        public StudbSuspensionPersistenceResult Commit(StudbSuspensionWritePlan plan,StudbSuspensionImportRequest request)
        { Calls++; Plan=plan; return new("fake",plan.Rows.Count,0,false); }
    }
}

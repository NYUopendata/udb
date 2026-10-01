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
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Typed_year_failure_stops_in_Rules_before_queries(int year)
    {
        var path = TestWorkbookFactory.CreateWorkbook([Headers, ["0001","博士班","20","7","5","8","6","1","4","1"]], "休學(全)", "學基庫.xlsx");
        try
        {
            var university = new CountingUniversity();
            var education = new CountingEducation();
            var persistence = new Persistence();
            var outcome = new StudbSuspensionImporter(new OpenXmlWorksheetReader(), university, education, persistence).Import(new(path, "休學(全)", year));
            Assert.False(outcome.Success);
            var issue = Assert.Single(outcome.Issues);
            Assert.Equal(("InvalidYear", "Year"), (issue.Code, issue.Field));
            Assert.Null(issue.SourceRowNumber);
            Assert.Equal("Academic year must be positive.", issue.Message);
            Assert.Equal(["ReadSource", "Validate"], outcome.StageTraces.Select(t => t.Stage));
            Assert.Equal(0, university.Calls);
            Assert.Equal(0, education.Calls);
            Assert.Equal(0, persistence.Calls);
        }
        finally { Directory.Delete(Path.GetDirectoryName(path)!, true); }
    }
    [Theory]
    [InlineData(false, "UniversityKey")]
    [InlineData(true, "EducationSystemId")]
    public void Late_Shape_capacity_failure_has_no_Prepare_or_Commit(bool educationFailure, string field)
    {
        var path = TestWorkbookFactory.CreateWorkbook([Headers, ["0001","博士班","20","7","5","8","6","1","4","1"], ["0002","五專","12","4","3","5","3","1","2","1"]], "休學(全)", "學基庫.xlsx");
        try
        {
            var persistence = new Persistence();
            var outcome = new StudbSuspensionImporter(new OpenXmlWorksheetReader(), new CountingUniversity(!educationFailure), new CountingEducation(educationFailure), persistence).Import(new(path, "休學(全)", 113));
            Assert.False(outcome.Success);
            var issue = Assert.Single(outcome.Issues);
            Assert.Equal(("FieldTooLong", field, 3), (issue.Code, issue.Field, issue.SourceRowNumber));
            Assert.Equal(["ReadSource", "Validate", "ApplyBusinessRules"], outcome.StageTraces.Select(t => t.Stage));
            Assert.Equal(0, persistence.Calls);
        }
        finally { Directory.Delete(Path.GetDirectoryName(path)!, true); }
    }
    private sealed class CountingUniversity(bool lateLong = false) : IUniversityKeyResolver
    {
        public int Calls { get; private set; }
        public string Mode => "test";
        public string Resolve(string id, int row) { Calls++; return lateLong && Calls == 2 ? new string('X', 13) : "UNI-" + id; }
    }
    private sealed class CountingEducation(bool lateLong = false) : IStudbSuspensionReferenceQueryService
    {
        public int Calls { get; private set; }
        public StudbSuspensionEducationSystemReference? GetEducationSystemId(string name) { Calls++; return new(lateLong && Calls == 2 ? new string('X', 13) : "D1"); }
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

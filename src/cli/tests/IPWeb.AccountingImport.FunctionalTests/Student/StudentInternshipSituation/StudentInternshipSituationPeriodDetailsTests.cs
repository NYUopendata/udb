using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;

namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class StudentInternshipSituationPeriodDetailsTests
{
    private static readonly string[] Headers=["學年度","學校代碼","學校名稱","學系代碼","學系名稱","學制名稱","實習期間","人次男","人次女","實習時數"];
    [Fact]
    public void Period_details_group_counts_round_after_sum_and_keep_missing_period_zero()
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row("寒假實習","1","2","0.004"),Row("寒假實習","3","4","0.004"),Row("暑假實習","5","6","31441.599999999999")]);
        var school=new Schools();var system=new Systems();var persistence=new Sink();
        var outcome=StudentInternshipSituationImporter.CreateDefault(persistence,school,system).Import(Request(fixture));
        Assert.True(outcome.Success,JsonSerializer.Serialize(outcome.Issues));
        Assert.Equal(3,outcome.SourceRowCount);Assert.Equal(16,outcome.PreparedRowCount);
        Assert.Single(persistence.Plan!.SituationRows);Assert.Equal("HEDB",persistence.Plan.SituationRows[0].DataSource);
        Assert.Equal(4,persistence.Plan.StatRows.Single(r=>r.Internship=="winter"&&r.Gender=="Male").Count);
        Assert.Equal(6,persistence.Plan.StatRows.Single(r=>r.Internship=="winter"&&r.Gender=="Female").Count);
        Assert.Equal(0.01m,persistence.Plan.HourRows.Single(r=>r.Internship=="winter").TotalHour);
        Assert.Equal(31441.60m,persistence.Plan.HourRows.Single(r=>r.Internship=="summer").TotalHour);
        Assert.All(persistence.Plan.StatRows.Where(r=>r.Internship is "semester" or "in_semester" or "year"),r=>Assert.Equal(0,r.Count));
        Assert.Equal(new[]{4,5,6},Assert.Single(outcome.SourceGroups).SourceRows);
        Assert.Equal(1,school.Calls);Assert.Equal(1,system.Calls);Assert.Equal(0,outcome.DiagnosticCount);Assert.Null(outcome.DiagnosticArtifactPath);
    }
    [Theory]
    [InlineData("-1","InvalidCount")]
    [InlineData("NULL","InvalidCount")]
    public void Period_details_invalid_count_exports_complete_original_row(string count,string code)
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row("寒假實習",count,"2","1")]);var sink=new Sink();
        var outcome=StudentInternshipSituationImporter.CreateDefault(sink,new Schools(),new Systems()).Import(Request(fixture));
        Assert.False(outcome.Success);Assert.Null(sink.Plan);Assert.Contains(outcome.Issues,x=>x.Code==code&&x.SourceRowNumber==4);
        Assert.Equal(1,outcome.DiagnosticCount);Assert.NotNull(outcome.DiagnosticArtifactPath);
        using var doc=JsonDocument.Parse(File.ReadAllText(outcome.DiagnosticArtifactPath!));var diagnostic=doc.RootElement.GetProperty("rows")[0];
        Assert.Equal(11,diagnostic.GetProperty("originalSourceCells").GetArrayLength());
        Assert.Equal(count,diagnostic.GetProperty("originalSourceCells")[7].GetString());
        Assert.Equal(fixture.Original,diagnostic.GetProperty("originalSourcePath").GetString());
        Assert.Equal(4,diagnostic.GetProperty("originalSourceRowNumber").GetInt32());
    }
    [Fact]
    public void Period_details_checked_aggregate_overflow_reports_all_group_original_rows()
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row("寒假實習",int.MaxValue.ToString(),"0","1"),Row("寒假實習","1","0","1")]);var sink=new Sink();
        var outcome=StudentInternshipSituationImporter.CreateDefault(sink,new Schools(),new Systems()).Import(Request(fixture));
        Assert.False(outcome.Success);Assert.Null(sink.Plan);Assert.Contains(outcome.Issues,x=>x.Code=="AggregateOverflow");Assert.Equal(2,outcome.DiagnosticCount);
    }
    [Theory]
    [InlineData("未知期間","1","InvalidInternshipPeriod")]
    [InlineData(" ","1","InvalidInternshipPeriod")]
    [InlineData("寒假實習","-1","InvalidTotalHour")]
    [InlineData("寒假實習"," ","InvalidTotalHour")]
    public void Period_details_unknown_or_empty_period_and_invalid_hours_reject_with_original(string period,string hours,string code)
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row(period,"1","2",hours)]);
        var sink=new Sink();var outcome=StudentInternshipSituationImporter.CreateDefault(sink,new Schools(),new Systems()).Import(Request(fixture));
        Assert.False(outcome.Success);Assert.Null(sink.Plan);Assert.Contains(outcome.Issues,i=>i.Code==code&&i.SourceRowNumber==4);
        Assert.Equal(1,outcome.DiagnosticCount);Assert.True(File.Exists(outcome.DiagnosticArtifactPath));
    }
    [Fact]
    public void Period_details_collect_all_numeric_issues_for_the_same_original_row()
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row("寒假實習","-1","-2","-3")]);
        var outcome=StudentInternshipSituationImporter.CreateDefault(new Sink(),new Schools(),new Systems()).Import(Request(fixture));
        Assert.False(outcome.Success);Assert.Equal(3,outcome.DiagnosticCount);
        Assert.Equal(new[]{"人次男","人次女","實習時數"},outcome.Issues.Select(i=>i.Field));
    }
    [Fact]
    public void Period_details_hour_aggregate_capacity_rejects_all_original_group_rows()
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row("寒假實習","0","0","50000000"),Row("寒假實習","0","0","50000000")]);
        var outcome=StudentInternshipSituationImporter.CreateDefault(new Sink(),new Schools(),new Systems()).Import(Request(fixture));
        Assert.False(outcome.Success);Assert.Equal(2,outcome.DiagnosticCount);
        Assert.All(outcome.Issues,i=>Assert.Equal("InvalidTotalHour",i.Code));Assert.Single(outcome.SourceGroups);
    }
    [Theory]
    [InlineData("request-source")]
    [InlineData("config-source")]
    [InlineData("report")]
    public void Period_details_source_mismatch_and_tamper_reject_before_reference_queries(string mode)
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row("寒假實習","1","2","3")],mode=="config-source"?"TVEDB":"HEDB");
        var request=Request(fixture);if(mode=="request-source")request=request with{DataSource="TVEDB"};
        if(mode=="report")File.AppendAllText(fixture.Output+".report.json"," ");
        var schools=new Schools();var systems=new Systems();var sink=new Sink();
        var outcome=StudentInternshipSituationImporter.CreateDefault(sink,schools,systems).Import(request);
        Assert.False(outcome.Success);Assert.Contains(outcome.Issues,i=>i.Code=="InvalidNormalizedInput");
        Assert.Null(sink.Plan);Assert.Equal(0,schools.Calls);Assert.Equal(0,systems.Calls);Assert.Null(outcome.DiagnosticArtifactPath);
    }
    [Fact]
    public void Period_details_downstream_failure_keeps_source_groups_without_fabricating_row_errors()
    {
        var fixture=PlainProvenanceFixture.Create("student",Headers,[Row("寒假實習","1","2","3"),Row("暑假實習","1","2","3")]);
        var outcome=StudentInternshipSituationImporter.CreateDefault(new Sink{Fail=true},new Schools(),new Systems()).Import(Request(fixture));
        Assert.False(outcome.Success);Assert.Equal(new[]{4,5},Assert.Single(outcome.SourceGroups).SourceRows);
        Assert.Equal(0,outcome.DiagnosticCount);Assert.Null(outcome.DiagnosticArtifactPath);Assert.All(outcome.Issues,i=>Assert.Null(i.SourceRowNumber));
    }
    private static string[] Row(string period,string male,string female,string hours)=>["114","0001","學校","D1","系所","學士班",period,male,female,hours];
    private static StudentInternshipSituationImportRequest Request(PlainProvenanceFixture f)=>new(f.Output,"標準",true,"json",SourceProfile:"period-details-v1",SourceManifestPath:f.Manifest,ConfigPath:f.Config,DataSource:"HEDB");
    private sealed class Schools:IUniversityKeyResolver {public int Calls;public string Mode=>"test";public string Resolve(string id,int row){Calls++;return "000000000001";}}
    private sealed class Systems:IEduSystemResolver {public int Calls;public ResolvedEduSystem Resolve(string name,int row){Calls++;return new("000001","RB1",name);}}
    private sealed class Sink:IStudentInternshipSituationPersistence
    {
        public StudentInternshipSituationWritePlan? Plan;
        public bool Fail;
        public StudentInternshipSituationPersistenceResult Commit(StudentInternshipSituationWritePlan p,StudentInternshipSituationImportRequest r)
        {if(Fail)throw new IOException("simulated downstream failure");Plan=p;return new("json",p.PrimaryTableName,p.StatsTableName,p.HoursTableName,p.SituationRows.Count+p.StatRows.Count+p.HourRows.Count,0,null,false);}
    }
}

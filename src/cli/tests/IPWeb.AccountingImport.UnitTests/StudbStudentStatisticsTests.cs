using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class StudbStudentStatisticsTests
{
    private static readonly string[] Headers=["學校代碼","博士班","碩士班(日間)","碩士在職專班","學士班(日間)","學士班(進修)","二專(日間)","二專(進修)","五專"];
    private static StudbStudentStatisticsSourceWorkbook Source(string value="12",int field=1,int year=114)
    {
        string[] cells=["0001","12","0","2","3","4","5","6","7"];cells[field]=value;
        return new(new SourceWorkbook("source.xlsx","114在學生",Headers,[new(7,cells)],null),year);
    }
    private static IReadOnlyList<StudbStudentStatisticsRuledRow> Rules(StudbStudentStatisticsSourceWorkbook source,IUniversityKeyResolver? university=null)
        =>new StudbStudentStatisticsApplyBusinessRulesStage(university??new University()).Execute(new StudbStudentStatisticsValidateStage().Execute(source));
    [Theory]
    [InlineData("+12",12)]
    [InlineData("-3",-3)]
    [InlineData("\"12\"",12)]
    [InlineData(" 12 ",12)]
    [InlineData("\" 12 \"",12)]
    [InlineData("0x10",16)]
    [InlineData("&h10",16)]
    [InlineData("",0)]
    [InlineData("\"\"",0)]
    public void Legacy_converter_forms_and_blank_defaults(string value,int expected)
    {
        var row=Assert.Single(Rules(Source(value)));Assert.Equal(expected,row.Programs[0].Count);Assert.Equal(114,row.Year);Assert.Equal(8,row.Programs.Count);
    }
    [Theory]
    [InlineData("2.5",1)]
    [InlineData(" \"12\" ",1)]
    [InlineData("1,000",1)]
    [InlineData("1e3",1)]
    [InlineData("2147483648",1)]
    [InlineData("bad",8)]
    [InlineData("2147483648",8)]
    public void Invalid_count_reports_exact_row_field(string value,int field)
    {
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>Rules(Source(value,field))).Issues);
        Assert.Equal("InvalidInteger",issue.Code);Assert.Equal(7,issue.SourceRowNumber);Assert.Equal(Headers[field],issue.Field);
    }
    [Fact]
    public void Eight_fixed_codes_zero_rows_and_school_major_order()
    {
        var first=Rules(Source());var source2=Source("0");source2=source2 with {Source=source2.Source with {Rows=[new(8,new[]{"0002","0","0","2","3","4","5","6","7"})]}};var second=Rules(source2);var rows=new StudbStudentStatisticsShapeTargetStage().Execute(first.Concat(second).ToArray());
        var plan=new StudbStudentStatisticsPrepareWriteStage().Execute(rows);
        Assert.Equal(16,plan.Rows.Count);Assert.Equal(new[]{"D","MR","MT","4R","4T","2R","2T","5","D","MR","MT","4R","4T","2R","2T","5"},plan.Rows.Select(r=>r.EducationSystemId));
        Assert.Equal(Enumerable.Repeat("UNI-0001",8).Concat(Enumerable.Repeat("UNI-0002",8)),plan.Rows.Select(r=>r.UniversityKey));Assert.Equal(new[]{12,0,2,3,4,5,6,7,0,0,2,3,4,5,6,7},plan.Rows.Select(r=>r.Count));
        Assert.Equal(0,plan.Rows[1].Count);Assert.Equal(0,plan.Rows[8].Count);Assert.Equal(Enumerable.Range(0,16),plan.Rows.Select(r=>r.RptSeq));
        Assert.All(plan.Rows,r=>{Assert.Equal("STUDB",r.DataSource);Assert.Equal("Y",r.HaveData);Assert.Equal("N",r.Active);Assert.Equal(1,r.StudentSerialKey);});
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Missing_optional_count_header_or_cell_defaults_zero(bool header)
    {
        var source=Source();source=source with {Source=source.Source with {Headers=header?Headers.Take(8).ToArray():Headers,Rows=[new(7,source.Source.Rows[0].Cells.Take(8).ToArray())]}};
        Assert.Equal(0,Assert.Single(Rules(source)).Programs[^1].Count);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Invalid_year_is_rejected(int year)=>Assert.Contains(Assert.Throws<AccountingImportException>(()=>new StudbStudentStatisticsValidateStage().Execute(Source(year:year))).Issues,i=>i.Code=="InvalidYear");
    [Fact]
    public void Missing_school_header_is_rejected()
    {
        var source=Source();source=source with {Source=source.Source with{Headers=Headers.Skip(1).ToArray()}};
        Assert.Contains(Assert.Throws<AccountingImportException>(()=>new StudbStudentStatisticsValidateStage().Execute(source)).Issues,i=>i.Code=="MissingRequiredHeader");
    }
    [Fact]
    public void Duplicate_header_is_rejected()
    {
        var source=Source();source=source with {Source=source.Source with{Headers=Headers.Concat([Headers[0]]).ToArray()}};
        Assert.Contains(Assert.Throws<AccountingImportException>(()=>new StudbStudentStatisticsValidateStage().Execute(source)).Issues,i=>i.Code=="DuplicateHeader");
    }
    [Fact]
    public void Empty_source_is_rejected()
    {
        var source=Source();source=source with {Source=source.Source with{Rows=[]}};
        Assert.Contains(Assert.Throws<AccountingImportException>(()=>new StudbStudentStatisticsValidateStage().Execute(source)).Issues,i=>i.Code=="MissingDataRows");
    }
    [Fact]
    public void Unknown_university_fails_with_source_context()
    {
        var issue=Assert.Single(Assert.Throws<AccountingImportException>(()=>Rules(Source(),new University(true))).Issues);
        Assert.Equal("UniversityKeyNotFound",issue.Code);Assert.Equal(7,issue.SourceRowNumber);
    }
    private sealed class University(bool missing=false):IUniversityKeyResolver
    {public string Mode=>"test";public string Resolve(string id,int row)=>missing?"":"UNI-"+id;}
}

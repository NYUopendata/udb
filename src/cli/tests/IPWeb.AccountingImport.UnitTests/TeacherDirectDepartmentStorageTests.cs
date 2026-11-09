using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Teacher;
using NSubstitute;
namespace IPWeb.AccountingImport.UnitTests;
public sealed class TeacherDirectDepartmentStorageTests
{
    [Fact]
    public void T20_literal_NULL_rank_is_excluded_without_mutating_original()
    {
        string[] c = ["115", "1", "0001", "學校", "D1", "系名", "NULL", "是", "", "", ""];
        Assert.Empty(new TeacherActualMoreThanBasicHoursContractBoundary().ShapeGroup([new(12102,c,"HEDB")],"000000000001","000000000002",true));
        Assert.Equal("NULL", c[6]);
    }
    [Fact]
    public void T20_literal_NULL_flag_is_empty_not_invalid_or_yes()
    {
        string[] c = ["115", "1", "0001", "學校", "D1", "系名", "教授", "NULL", "是", "", ""];
        var rows = new TeacherActualMoreThanBasicHoursContractBoundary().ShapeGroup([new(2,c,"HEDB")],"000000000001","000000000002",true);
        Assert.Equal(new[]{0,1,0,0},rows.Select(x=>x.Count));
        Assert.Equal("NULL",c[7]);
    }
    [Fact]
    public void T20_varchar_storage_does_not_block_direct_department_write()
    {
        var factory=Substitute.For<IAccountingDbContextFactory>();
        var context=Substitute.For<IAccountingDbContext>();
        var table=Substitute.For<ITeacherActualMoreThanBasicHoursTableGateway>();
        factory.Create().Returns(context);
        table.ReadDepartmentStorage(context).Returns(new TeacherActualMoreThanBasicHoursDepartmentStorage("varchar",150,"Chinese_Taiwan_Stroke_CI_AS"));
        table.ValidateReferences(context,Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup>>()).Returns([]);
        table.ReadExisting(context,Arg.Any<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>()).Returns([]);
        string[] c=["115","1","0001","學校","D1","資料系","教授","是","","",""];
        var source=new TeacherActualMoreThanBasicHoursSourceRow(2,c,"HEDB");
        var targets=new TeacherActualMoreThanBasicHoursContractBoundary().ShapeGroup([source],"000000000001","000000000002",true);
        var result=new SqlTeacherActualMoreThanBasicHoursPersistence(factory,table).Commit([new([source],targets,"ready","")],new());
        Assert.Equal(4,result.Written);
        table.Received(1).Insert(context,Arg.Is<IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow>>(r=>r.All(x=>x.DepartmentName=="資料系")),Arg.Any<string>());
        context.Received(1).Commit();
    }

    private static string[] Hours(string value = "0.1") => ["115", "1", "0001", "學校", "D1", "統計與數據科學研究所", "教授", value, "0", "0", "0", "0", "0", "0", "0"];
    private static readonly Dictionary<string, string> Schools = new() { ["0001"] = "000000000002" };

    [Fact]
    public void T21_individual_rows_aggregate_exact_decimal_and_keep_all_originals()
    {
        var diagnostics = new List<CurrentTeacherRowDiagnostic>();
        var rows = CurrentTeacherDirectHours.Prepare21([new(2, Hours()), new(3, Hours("0.2"))], _ => "000000000001", Schools, diagnostics);
        Assert.Equal(8, rows.Count);
        Assert.Equal(0.3m, rows.Single(x=>x.Target.Reasons==1).Target.Hours);
        Assert.All(rows,x=>Assert.Equal(new[]{2,3},x.Originals!.Select(s=>s.OriginalRowNumber)));
        Assert.All(rows,x=>Assert.Equal("統計與數據科學研究所",x.Target.DepartmentName));
        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("0.001")]
    [InlineData("NULL")]
    public void T21_invalid_individual_hours_cannot_be_hidden_by_aggregation(string invalid)
    {
        var diagnostics = new List<CurrentTeacherRowDiagnostic>();
        var ex=Assert.Throws<InvalidDataException>(()=>CurrentTeacherDirectHours.Prepare21([new(2,Hours("2")),new(9,Hours(invalid))],_=>"000000000001",Schools,diagnostics));
        var issue=Assert.Single(TeacherReducingTeachingHoursValidationError.Issues(ex)!);
        Assert.Equal(9,issue.SourceRow);
        Assert.Equal(invalid,issue.OriginalCells[7]);
    }

    [Fact]
    public void T21_aggregate_overflow_identifies_every_contributor()
    {
        var ex=Assert.Throws<InvalidDataException>(()=>CurrentTeacherDirectHours.Prepare21([new(2,Hours("99999999.99")),new(3,Hours("0.01"))],_=>"000000000001",Schools,[]));
        Assert.Equal(new[]{2,3},TeacherReducingTeachingHoursValidationError.Issues(ex)!.Select(x=>x.SourceRow));
    }

    [Fact]
    public void T21_NULL_rank_remains_required_and_preserves_raw_value()
    {
        var c=Hours();c[6]="NULL";
        var ex=Assert.Throws<InvalidDataException>(()=>CurrentTeacherDirectHours.Prepare21([new(9,c)],_=>"000000000001",Schools,[]));
        var issue=Assert.Single(TeacherReducingTeachingHoursValidationError.Issues(ex)!);
        Assert.Equal("聘書職級",issue.ColumnName);
        Assert.Equal("NULL",issue.OriginalCells[6]);
    }

    [Fact]
    public void T20_exclusion_diagnostics_survive_later_shape_failure_and_export_full_raw_row()
    {
        string[] excluded=["115","1","0001","學校","D1","系名","NULL","是","","",""];
        string[] invalid=["115","1","0001","學校","D1","系名","教授","-1","","",""];
        var diagnostics=new List<CurrentTeacherRowDiagnostic>();
        Assert.Throws<InvalidDataException>(()=>CurrentTeacherDirectHours.Prepare20([new(12102,excluded),new(3,invalid)],_=>"000000000001",Schools,diagnostics));
        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
        try
        {
            var path=CurrentTeacherDirectHours.ExportDiagnostics(Path.Combine(dir,"source.xlsx"),"Sheet1",diagnostics);
            using var json=JsonDocument.Parse(File.ReadAllText(path!));
            var row=Assert.Single(json.RootElement.GetProperty("rows").EnumerateArray());
            Assert.Equal(12102,row.GetProperty("SourceRow").GetInt32());
            Assert.Equal("NULL",row.GetProperty("OriginalCells")[6].GetString());
            Assert.Equal("excluded",row.GetProperty("Disposition").GetString());
        }
        finally { Directory.Delete(dir,true); }
    }

    [Fact]
    public void No_diagnostics_creates_no_empty_file()
    {
        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
        try { Assert.Null(CurrentTeacherDirectHours.ExportDiagnostics(Path.Combine(dir,"source.xlsx"),"Sheet1",[]));Assert.Empty(Directory.GetFiles(dir)); }
        finally { Directory.Delete(dir,true); }
    }

    [Fact]
    public void SQL_storage_mapping_uses_reported_conversion_only_and_rejects_collision_or_overflow()
    {
        var map=TeacherDepartmentStorageComparison.BuildMap([new("統計與數據科學研究所","統計與數據科學研究所",22)],150);
        Assert.Equal("統計與數據科學研究所",map["統計與數據科學研究所"]);
        var conversion=TeacherDepartmentStorageComparison.BuildMap([new("資料系","資料系",6),new("資料系","資料系",6)],150);
        var key=new TeacherDepartmentComparisonKey("period1","HEDB","0001","D1","資料系","Prof");
        var other=key with { DepartmentName="資料系", PeriodKey="period2" };
        var lookup=TeacherDepartmentStorageComparison.BuildSourceLookup(conversion,[key,other]);
        Assert.Equal("資料系",lookup[key with { DepartmentName="資料系" }]);
        Assert.Equal("資料系",lookup[other]);
        Assert.Throws<InvalidDataException>(()=>TeacherDepartmentStorageComparison.BuildSourceLookup(conversion,[key,other with { PeriodKey="period1" }]));
        Assert.Throws<InvalidDataException>(()=>TeacherDepartmentStorageComparison.BuildMap([new("系名","系名",151)],150));
    }

    [Fact]
    public void T21_current_NULL_isced_is_empty_without_NA_or_zero_and_is_writable()
    {
        var c=Hours();c[4]="NULL";
        var diagnostics=new List<CurrentTeacherRowDiagnostic>();
        var rows=CurrentTeacherDirectHours.Prepare21([new(12997,c)],_=>"000000000001",Schools,diagnostics);
        Assert.All(rows,x=>Assert.Equal("",x.Target.IscedId));
        Assert.Equal("NULL",Assert.Single(diagnostics).RawValue);
        using var data=TeacherReducingTeachingHoursTableGateway.CreateDataTable(rows.Select(x=>x.Target).ToArray(),"2026/11/04 12:00:00");
        Assert.All(data.Rows.Cast<System.Data.DataRow>(),x=>Assert.Equal("",x["isced_id"]));
        var old = c.ToArray();old[0]="114";
        Assert.Throws<InvalidDataException>(()=>new TeacherReducingTeachingHoursContractBoundary().Shape(new(12997,"MOE",old),"000000000001","000000000002"));
    }

    [Theory]
    [InlineData("period")]
    [InlineData("source")]
    [InlineData("school")]
    [InlineData("isced")]
    [InlineData("class")]
    public void SQL_equivalent_department_names_in_distinct_business_groups_do_not_collide(string different)
    {
        var conversion=TeacherDepartmentStorageComparison.BuildMap([new("統計與數據科學研究所","統計與數據科學研究所",22),new("統計與數據科學研究所","統計與數據科學研究所",22)],150);
        var a=new TeacherDepartmentComparisonKey("period1","HEDB","0001","D1","統計與數據科學研究所","Prof");
        var b=a with { DepartmentName="統計與數據科學研究所" };
        b = different switch { "period"=>b with { PeriodKey="period2" }, "source"=>b with { DataSource="TVEDB" }, "school"=>b with { UniversityId="0002" }, "isced"=>b with { IscedId="D2" }, _=>b with { Class="lecturer" } };
        var result=TeacherDepartmentStorageComparison.BuildSourceLookup(conversion,[a,b]);
        Assert.Equal(2,result.Count);
        Assert.Equal(a.DepartmentName,result[a with { DepartmentName="統計與數據科學研究所" }]);
        Assert.Equal(b.DepartmentName,result[b]);
    }
}

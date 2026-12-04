using IPWeb.Ulist.Application;
using IPWeb.Ulist.Domain.Rules;
using IPWeb.Ulist.Infrastructure;
namespace IPWeb.Ulist.UnitTests;

public sealed class TeacherMaterialPlannerTests
{
    internal static MaterialTeacher Row(string id="row",string source="source",string expertise="專長",string isced="011301")
    {
        var fields=TeacherMaterialPlanner.TextColumns.ToDictionary(c=>c,_=>"",StringComparer.Ordinal);
        fields["TEACHER_KEY"]="000000000001";fields["TEACHER_NAME"]="測試教師";fields["EXPERTISE"]=expertise;fields["isced_id"]=isced;
        fields["DEPARTMENT_ID"]=isced[..Math.Min(4,isced.Length)];fields["IMPORT_TYPE"]="THIRD";
        return new(id,source,"TVEDB",new("Teacher","Department",true,true,1,1,0),fields);
    }
    internal static MaterialSnapshot Snapshot(params MaterialTeacher[] rows)=>new(new(new(114,1,"third","batch"),"all"),"import","Chinese_Taiwan_Stroke_CI_AS",["TVEDB"],rows,"snapshot",[]);
    internal static MaterialPlan Plan(params MaterialTeacher[] rows)=>new TeacherMaterialPlanner(new ImportStorageContract()).Build(Snapshot(rows),"rules",DateTimeOffset.UnixEpoch);
    [Fact]
    public void IdenticalTeachersAndMultipleAppointmentsRemainIndependent_WithAll28Columns()
    {
        var p=Plan(Row("one","a"),Row("two","b"),Row("third","a"));
        Assert.Equal(3,p.Candidates.Count);Assert.Equal(3,p.Candidates.Select(c=>c.Key).Distinct().Count());
        Assert.All(p.Candidates,c=>{Assert.Equal(28,c.Values.Count);Assert.Equal("N",c.Values["ACTIVE"]);Assert.Equal("N",c.Values["CHECK_STATUS"]);Assert.Equal(114,c.Values["YEAR"]);});
    }
    [Theory]
    [InlineData(250,true)]
    [InlineData(251,false)]
    public void QueryExpertiseCapacityDoesNotTruncateSource(int length,bool selected)
    {
        var row=Row(expertise:new string('文',length));var p=Plan(row);
        Assert.Equal(selected?1:0,p.Candidates.Count);Assert.Equal(length,p.Snapshot.Rows[0].Fields["EXPERTISE"].Length);
        if(!selected)Assert.Equal("EXPERTISE",Assert.Single(p.Issues).Column);
    }
    [Theory]
    [InlineData("0123456789",true)]
    [InlineData("01234567890",false)]
    [InlineData("中文中文中",true)]
    [InlineData("中文中文中文",false)]
    [InlineData("😀",false)]
    public void IscedVarcharUsesDatabaseByteCapacityAndRejectsLossyEncoding(string code,bool selected)
    {
        var p=Plan(Row(isced:code));Assert.Equal(selected?1:0,p.Candidates.Count);
        if(!selected)Assert.Contains(p.Issues,i=>i.Column=="isced_id");
    }
    [Fact]
    public void DictionaryVariantIsRetainedWithDiagnosticAndMissingLegacyLookupKeepsAnExcludedRow()
    {
        var p=Plan(Row("ambiguous") with {Facts=new("Teacher","College",true,true,2,1,1)},Row("missing") with {Facts=new("Teacher","College",true,true,1,1,0)});
        Assert.Equal(new[]{"Selected","Excluded"},p.Results.Select(r=>r.Status));Assert.Single(p.Issues);Assert.Single(p.Candidates);
    }
}

using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.UnitTests;

public sealed class BookSnapshotTableOrderTests
{
    private static BookRow Row(string school,string teacher)=>new(new Dictionary<string,string>
    { ["UNIVERSITY_KEY"]=school,["TEACHER_NAME"]=teacher,["ORGAN"]="主管",
      ["PHONE"]="",["EXTENSION"]="",["FAX"]="",["EMAIL"]="" });

    [Fact]
    public void CrossSchoolInterleavingCannotChangeSnapshotButWithinSchoolOrderStillMatters()
    {
        var a=Row("school-a","甲");var b=Row("school-b","乙");var c=Row("school-a","丙");var empty=Row("","");
        BookRow[] first=[b,a,c,a,empty];BookRow[] second=[empty,a,b,c,a];
        Assert.NotEqual(ExpertisePlanner.Hash(first),ExpertisePlanner.Hash(second));
        foreach(var table in new[]{"History","Campuses","Administrators","Colleges","AcademicManagers","OtherUnits"})
        {
            var fixedFirst=BookSnapshotTableOrder.Apply(table,first);var fixedSecond=BookSnapshotTableOrder.Apply(table,second);
            Assert.Equal(ExpertisePlanner.Hash(fixedFirst),ExpertisePlanner.Hash(fixedSecond));
            Assert.Equal(new[]{a,c,a},fixedFirst.Where(r=>r["UNIVERSITY_KEY"]=="school-a"));
            Assert.Equal(5,fixedFirst.Count);Assert.Single(fixedFirst,r=>r["UNIVERSITY_KEY"]=="");
            Assert.NotEqual(ExpertisePlanner.Hash(fixedFirst),ExpertisePlanner.Hash(BookSnapshotTableOrder.Apply(table,[empty,c,a,b,a])));
        }
    }

    [Fact]
    public void PublicationSchoolOrderIsNeverReplacedByKeyOrder()
    {
        BookRow[] publication=[Row("school-z","甲"),Row("school-a","乙"),Row("school-z","甲")];
        Assert.Equal(publication,BookSnapshotTableOrder.Apply("Universities",publication));
    }

    [Fact]
    public void SchoolGroupingDoesNotChangeDocumentContentOrderOrMultiplicity()
    {
        var snapshot=BookAssemblyTests.Snapshot(2);var tables=snapshot.Tables.ToDictionary(p=>p.Key,p=>p.Value);
        var repeated=Row("school-0","同名");
        tables["Administrators"]=[Row("school-1","乙"),repeated,Row("school-0","甲"),repeated,Row("school-1","丁")];
        var original=new BookAssemblyService().Build(snapshot with {Tables=tables});
        var normalized=tables.ToDictionary(p=>p.Key,p=>BookSnapshotTableOrder.Apply(p.Key,p.Value));
        var reordered=new BookAssemblyService().Build(snapshot with {Tables=normalized});
        Assert.Equal(ExpertisePlanner.Hash(original.Files),ExpertisePlanner.Hash(reordered.Files));
        Assert.Equal(ExpertisePlanner.Hash(original.Results),ExpertisePlanner.Hash(reordered.Results));
        var school=Assert.Single(reordered.Files).Schools[0];
        Assert.Equal(new[]{"同名","甲","同名"},school.Administrators.Rows.Select(row=>row[1].Text));
    }
}

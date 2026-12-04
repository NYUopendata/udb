using IPWeb.Ulist.Application;
namespace IPWeb.Ulist.UnitTests;

public sealed class BookAssemblyTests
{
    internal static BookSnapshot Snapshot(int count)
    {
        var source=new List<BookRow>();var universities=new List<BookRow>();
        for(var i=0;i<count;i++)
        {
            var key="school-"+i;
            source.Add(new(new Dictionary<string,string>{{"UNIVERSITY_KEY",key},{"SOURCE_ROW_ID","source-"+i},{"PROVIDER","HEDB"}}));
            universities.Add(new(new Dictionary<string,string>{{"ROWID",(i*2+1).ToString(System.Globalization.CultureInfo.InvariantCulture)},{"UNIVERSITY_KEY",key},
                {"UNIVERSITY_NAME","測試學校"+i},{"WEB_ADDRESS","https://school.test"},{"COMMENT","簡史第一行\n第二行"}}));
        }
        var tables=new Dictionary<string,IReadOnlyList<BookRow>>{{"Universities",universities}};
        foreach(var name in new[]{"History","Campuses","Administrators","Colleges","AcademicManagers","OtherUnits"})tables.Add(name,[]);
        return new(new(new(114,1,"third","book-test"),"HEDB"),"import","Chinese_Taiwan_Stroke_CI_AS",["HEDB"],source,tables,"snapshot");
    }
    [Theory]
    [InlineData(0,0)]
    [InlineData(1,1)]
    [InlineData(10,1)]
    [InlineData(11,2)]
    public void ChunkingKeepsActualNonContinuousRowIds(int schools,int files)
    {
        var plan=new BookAssemblyService().Build(Snapshot(schools));
        Assert.Equal(files,plan.Files.Count);Assert.Equal(schools,plan.Files.Sum(f=>f.Schools.Count));
        if(schools==11)Assert.Equal(new[]{"1-19.docx","21-21.docx"},plan.Files.Select(f=>f.FileName));
        Assert.All(plan.Files.SelectMany(f=>f.Schools),s=>Assert.Equal("簡史第一行\n第二行",s.Comment));
        Assert.All(plan.Results,r=>Assert.Equal("Selected",r.Status));
    }
    [Fact]
    public void UnsupportedSchoolRemainsInDispositionWithoutFabricatedBookEntry()
    {
        var snapshot=Snapshot(1);var tables=snapshot.Tables.ToDictionary(p=>p.Key,p=>p.Value);tables["Universities"]=[];
        var plan=new BookAssemblyService().Build(snapshot with {Tables=tables});
        Assert.Empty(plan.Files);Assert.Equal("LegacySchoolSelectionExcluded",Assert.Single(plan.Results).Reason);
    }
}

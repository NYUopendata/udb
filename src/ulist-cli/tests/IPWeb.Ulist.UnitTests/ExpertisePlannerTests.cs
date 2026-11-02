using IPWeb.Ulist.Application;
using IPWeb.Ulist.Infrastructure;
using Xunit;
namespace IPWeb.Ulist.UnitTests;
public sealed class ExpertisePlannerTests
{
    internal static ExpertiseRequest Request => new(new(114,1,"third","batch"),"TVEDB",113,1,"second");
    internal static ExpertiseTeacher Teacher(string id,string? source,string expertise,string path="Department") => new(id,source,"TVEDB",path,"period","school","0001","測試校","測試系",id,"測試人員",expertise,"Teacher");
    internal static ExpertiseSnapshot Snapshot(ExpertiseTeacher[] current,ExpertiseTeacher[] baseline,ExpertisePair[] pairs)
        =>new(Request,"import-hash","Chinese_Taiwan_Stroke_CI_AS",1,current,baseline,pairs,"current-hash","baseline-hash");
    [Fact]
    public void TwoIndependentSourceRowsAndTwoHistoricalMatchesProduceFourQcCandidates()
    {
        var snapshot=Snapshot([Teacher("a","source-a","新"),Teacher("b","source-b","新")],[Teacher("h1",null,"舊"),Teacher("h2",null,"舊")],
            [new("a","h1",false),new("a","h2",false),new("b","h1",false),new("b","h2",false)]);
        var plan=new ExpertisePlanner(new ImportStorageContract()).Build(snapshot,"rules",DateTimeOffset.UnixEpoch);
        Assert.Equal(4,plan.Candidates.Count);Assert.Equal(4,plan.Candidates.Select(c=>c.Key).Distinct().Count());
        Assert.Equal(2,plan.Candidates.Count(c=>c.SourceRowId=="source-a"));
        Assert.All(plan.Candidates,c=>{Assert.Equal("舊",c.Values["HIS_EXPERTISE"]);Assert.Equal("Y",c.Values["ACTIVE"]);Assert.Equal("N",c.Values["CHECK_STATUS"]);});
    }
    [Fact]
    public void WrongSourceNullHistoryMapsToLegacyEmptyStringAndSeparateDataSource()
    {
        var row=Teacher("wrong","source","新","Wrong");
        var plan=new ExpertisePlanner(new ImportStorageContract()).Build(Snapshot([row],[],[new("wrong",null,null)]),"rules",DateTimeOffset.UnixEpoch);
        var qc=Assert.Single(plan.Candidates);
        Assert.Equal("",qc.Values["HIS_EXPERTISE"]);Assert.Equal("SYS_B_TEACHER_WRONG",qc.Values["DATA_SOURCE"]);
    }
    [Fact]
    public void HistoricalExpertiseOver250IsRejectedWithoutTruncatingOrDroppingComparison()
    {
        var plan=new ExpertisePlanner(new ImportStorageContract()).Build(Snapshot([Teacher("a","source","新")],[Teacher("h",null,new string('文',251))],[new("a","h",false)]),"rules",DateTimeOffset.UnixEpoch);
        Assert.Empty(plan.Candidates);Assert.Equal("Rejected",Assert.Single(plan.Results).Status);
        Assert.Equal("HIS_EXPERTISE",Assert.Single(plan.Issues).Column);
    }
    [Fact]
    public void ManagerAndMissingUniversityKeepExplicitExclusionResults()
    {
        var rows=new[]{Teacher("a","source-a","新") with {Role="Manager"},Teacher("b","source-b","新","Wrong") with {UniversityKey=null}};
        var plan=new ExpertisePlanner(new ImportStorageContract()).Build(Snapshot(rows,[],[new("a",null,null),new("b",null,null)]),"rules",DateTimeOffset.UnixEpoch);
        Assert.Empty(plan.Candidates);Assert.Equal(2,plan.Results.Count);Assert.All(plan.Results,r=>Assert.Equal("Excluded",r.Status));
    }
    [Fact]
    public void MissingSourceComparisonIsRejectedAndRulesOrSnapshotChangesCreateNewOperation()
    {
        var p=new ExpertisePlanner(new ImportStorageContract());
        var snapshot=Snapshot([Teacher("a","source","新")],[],[]);
        Assert.Throws<ArgumentException>(()=>p.Build(snapshot,"rules",DateTimeOffset.UnixEpoch));
        snapshot=snapshot with {Pairs=[new("a",null,null)]};
        var first=p.Build(snapshot,"rules",DateTimeOffset.UnixEpoch);
        Assert.NotEqual(first.OperationId,p.Build(snapshot,"new-rules",DateTimeOffset.UnixEpoch).OperationId);
        Assert.NotEqual(first.OperationId,p.Build(snapshot with {BaselineHash="changed"},"rules",DateTimeOffset.UnixEpoch).OperationId);
    }
}

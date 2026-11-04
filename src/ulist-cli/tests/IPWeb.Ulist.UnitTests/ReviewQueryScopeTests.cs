using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;

namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewQueryScopeTests
{
    private static ReviewScope Scope => new(115,"first","all",["b1"],1);
    private static ReviewSettings Settings => new(1,new("choice","fixture-model"),new("per-option","fixture-remarks"),new());
    private static ReviewRules Rules => new(1,"合成規則",new Dictionary<string,string>{{"A","無誤"}},new Dictionary<string,string>{{"A","無誤"},{"REVIEW","複核"}});
    private static ReviewCase Row => new(1,"b1","HEDB","SYS_B_TEACHER",115,"first","p115","u1","t1",null,null,null,"舊文","新文","Y","N");
    [Theory]
    [InlineData(null,1)]
    [InlineData("p115",null)]
    [InlineData(" ",1)]
    public void IncompleteResolvedPeriodCannotEnterSnapshot(string? period,int? semester)
        => Assert.Throws<ArgumentException>(()=>ReviewPreparation.Prepare(Scope with {ResolvedPeriodKey=period,ResolvedSemester=semester},[Row],Settings,Rules));
    [Fact]
    public void ResolvedPeriodMustAgreeWithCases()
        => Assert.Throws<ArgumentException>(()=>ReviewPreparation.Prepare(Scope with {ResolvedPeriodKey="different",ResolvedSemester=1},[Row],Settings,Rules));
    [Theory]
    [InlineData(0)]
    [InlineData(65)]
    public void SourceRowIdentityCannotBeEmptyOrTruncated(int length)
        => Assert.Throws<ArgumentException>(()=>ReviewPreparation.Prepare(Scope,[Row with {SourceRowId=new string('x',length)}],Settings,Rules));
    [Fact]
    public void OldSnapshotOmissionIsCompatibleAndProvenSourceChangesIdentity()
    {
        var old=ReviewPreparation.Prepare(Scope,[Row],Settings,Rules);
        Assert.DoesNotContain("resolved",old.ScopeJson); Assert.DoesNotContain("sourceRowId",ReviewPreparation.CanonicalJson(old.Cases));
        var enriched=ReviewPreparation.Prepare(Scope with {ResolvedPeriodKey="p115",ResolvedSemester=1},[Row with {SourceRowId="row1"}],Settings,Rules);
        Assert.NotEqual(old.RunKey,enriched.RunKey); Assert.NotEqual(old.InputHash,enriched.InputHash);
        Assert.Equal(old.Cases[0].ApiInputHash,enriched.Cases[0].ApiInputHash);
    }
    [Fact]
    public async Task SettingsAndScopeAreRejectedBeforeOpeningDatabase()
    {
        var query=new SqlReviewCaseQuery("deliberately invalid connection string");
        var error=await Assert.ThrowsAsync<ArgumentException>(()=>query.PrepareAsync(Scope with {Year=0},Settings,Rules));
        Assert.Equal("ExpertiseReview.ScopeInvalid",error.Message);
        error=await Assert.ThrowsAsync<ArgumentException>(()=>query.PrepareAsync(Scope,Settings with {Decision=new("choice","")},Rules));
        Assert.Equal("ExpertiseReview.SettingsInvalid",error.Message);
    }
    [Fact]
    public async Task AtomicPrepareRejectsInvalidActorBeforeOpeningDatabase()
    {
        var service=new SqlReviewPreparationService("deliberately invalid connection string");
        var error=await Assert.ThrowsAsync<ArgumentException>(()=>service.PrepareAsync(Scope,Settings,Rules,new string('x',13)));
        Assert.Equal("ExpertiseReview.ActorInvalid",error.Message);
    }

}

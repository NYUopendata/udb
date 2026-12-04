using IPWeb.Ulist.Domain.Rules;
namespace IPWeb.Ulist.UnitTests;

public sealed class TeacherMaterialEligibilityTests
{
    [Theory]
    [InlineData("Department",0,"Selected","Eligible")]
    [InlineData("Department",1,"Selected","Eligible")]
    [InlineData("College",0,"Excluded","LegacyActiveRankMissing")]
    [InlineData("University",0,"Excluded","LegacyActiveRankMissing")]
    [InlineData("College",1,"Selected","Eligible")]
    [InlineData("University",1,"Selected","Eligible")]
    public void RankGateDiffersByLegacyPath(string path,int ranks,string status,string reason)
        =>Assert.Equal(new(status,reason),TeacherMaterialEligibility.Apply(new("Teacher",path,true,true,1,1,ranks)));
    [Theory]
    [InlineData("Teacher","Department",true,false,1,1,1,"Excluded","LegacyProgramReferenceMissing")]
    [InlineData("Manager","Department",true,true,1,1,1,"Excluded","NotTeacherRole")]
    [InlineData("Teacher","Wrong",true,true,1,1,1,"Excluded","LegacyWrongNotProjected")]
    [InlineData("Teacher","Detached",true,true,1,1,1,"Excluded","LegacyRelationMissing")]
    [InlineData("Teacher","Department",false,true,1,1,1,"Excluded","LegacySchoolTypeExcluded")]
    [InlineData("Teacher","Department",true,true,0,1,1,"Excluded","LegacyRequiredDictionaryMissing")]
    [InlineData("Teacher","Department",true,true,1,0,1,"Excluded","LegacyRequiredDictionaryMissing")]
    [InlineData("Teacher","Department",true,true,2,1,1,"Selected","LegacyDictionaryVariants")]
    [InlineData("Teacher","College",true,true,1,1,2,"Selected","LegacyDictionaryVariants")]
    public void EveryEligibilityOutcomeHasAnExplicitReason(string role,string path,bool school,bool program,int kind,int type,int rank,string status,string reason)
        =>Assert.Equal(new(status,reason),TeacherMaterialEligibility.Apply(new(role,path,school,program,kind,type,rank)));
}

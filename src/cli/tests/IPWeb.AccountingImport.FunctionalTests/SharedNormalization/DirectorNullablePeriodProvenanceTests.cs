using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.School;
using NSubstitute;

namespace IPWeb.AccountingImport.FunctionalTests;
public sealed class DirectorNullablePeriodProvenanceTests
{
    [Fact]
    public void Verified_standard_missing_period_keeps_true_presence_and_uses_existing_empty_period_business_policy()
    {
        var source=Source(7,true);
        var context=new AccountingSeedPipelineContext(new("fixture",null,true,"json",null));
        var validated=new SirdDirectorAndSupervisorListValidateStage(context).Execute(source);
        var query=Substitute.For<ISirdDirectorAndSupervisorListQueryService>();query.GetUniversityKey("0001").Returns("000000000001");
        var ruled=new SirdDirectorAndSupervisorListApplyBusinessRulesStage(query,context).Execute(validated);
        Assert.Equal("-",Assert.Single(ruled.Rows).Period);
        Assert.DoesNotContain(source.Rows[0].Cells,c=>c.Column==7);
    }
    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)]
    [InlineData(5)] [InlineData(6)] [InlineData(8)] [InlineData(9)]
    public void Other_nine_missing_physical_fields_still_reject(int missing)
    {
        var context=new AccountingSeedPipelineContext(new("fixture",null,true,"json",null));
        Assert.Throws<AccountingImportException>(()=>new SirdDirectorAndSupervisorListValidateStage(context).Execute(Source(missing,true)));
    }
    [Fact]
    public void Old_source_missing_period_remains_rejected()
    {
        var context=new AccountingSeedPipelineContext(new("fixture",null,true,"json",null));
        Assert.Throws<AccountingImportException>(()=>new SirdDirectorAndSupervisorListValidateStage(context).Execute(Source(7,false)));
    }
    private static SirdDirectorAndSupervisorListSource Source(int missing,bool current)
    {
        string[] headers=["學年度","學校代碼","學校名稱","學校財團法人名稱","類別","性別","姓名","本屆屆數","本屆任期起日","本屆任期迄日"];
        string[] values=["114","0001","學校","法人","董事","男","姓名","","114/01/01","117/12/31"];
        return new("高教原件.xls","HEDB",headers.Select((h,i)=>(h,i)).ToDictionary(x=>x.i,x=>x.h),
            [new(4,values.Select((v,i)=>new SirdDirectorAndSupervisorListCell(i,v)).Where(c=>c.Column!=missing).ToArray())])
        {HasVerifiedStandardProvenance=current};
    }
}

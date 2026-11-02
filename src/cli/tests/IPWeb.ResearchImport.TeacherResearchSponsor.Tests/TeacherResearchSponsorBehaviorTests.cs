using System.Collections.Immutable;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Research;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.ResearchImport.TeacherResearchSponsor.Tests;

public sealed class TeacherResearchSponsorBehaviorTests
{
    internal static readonly string[] Headers=["年度","學校代碼","學校名稱","學系代碼","學系名稱","計畫主持人類別","計畫名稱","教育部","科技部","經濟部","勞動部","農委會","其他政府部門","企業資助金額(B)","其他單位資助金額(C)","學校自籌金額(D)"];
    internal static AccountingSeedPipelineContext Context()=>new(new ImportRequest("fixture.xlsx",null,true,"json",null));
    internal static TeacherResearchSponsorSource Source(string amount="1",string director="專任教師",string code="0001")
        =>new("/fixtures/高教-111.xlsx",[..Headers],[new(2,["113",code,"測試大學","00123","測試學系",director,"計畫甲",..Enumerable.Repeat(amount,9)])],ImmutableDictionary<string,string?>.Empty.Add(code,"U0001"));
    internal static T Success<T>(ErrorCollection<T> result)
    { Assert.False(result.IsError,string.Join(";",result.Errors.Select(e=>e.Code+":"+e.Description))); return result.Value; }
    private static TeacherResearchSponsorRuled Rules(TeacherResearchSponsorSource source)
        =>Success(new TeacherResearchSponsorApplyBusinessRulesStage(Context(),new()).Execute(new(source)));

    [Fact, Trait("BDD","B01")]
    public void GivenProject_WhenExpanded_ThenNineOrderedSponsorsPreserveZeros()
    {
        var ruled=Rules(Source("0")); var shaped=Success(new TeacherResearchSponsorShapeTargetStage(Context()).Execute(ruled));
        Assert.Equal(new[]{"G1","G2","G3","G4","G5","G6","E","O","S"},shaped.Rows.Select(r=>r.Sponsor));
        Assert.All(shaped.Rows,r=>Assert.Equal(0,r.Amount)); Assert.Empty(shaped.Warnings);
    }
    [Fact, Trait("BDD","B02")]
    public void GivenReorderedHeaders_WhenImported_ThenMoneyStaysWithSponsor()
    {
        var s=Source();s=s with {Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.SetItem(8,"77")}]};
        s=s with {Headers=s.Headers.Reverse().ToImmutableArray(),Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.Reverse().ToImmutableArray()}]};
        var valid=Success(new TeacherResearchSponsorValidateStage(Context()).Execute(s));
        var ruled=Success(new TeacherResearchSponsorApplyBusinessRulesStage(Context(),new()).Execute(valid));
        Assert.Equal(77,ruled.Projects[0].Sponsors.Single(x=>x.Code=="G2").Amount);
    }
    [Fact, Trait("BDD","B03")]
    public void GivenNegativeAmounts_WhenRuled_ThenOneLocatedWarningAndNoValueChange()
    {
        var r=Rules(Source("-9"));var warning=Assert.Single(r.Warnings);
        Assert.Equal("NegativeAmount",warning.Code);Assert.Equal(2,warning.SourceRow);Assert.Equal("0001",warning.UniversityCode);
        Assert.All(r.Projects[0].Sponsors,s=>Assert.Equal(-9,s.Amount));
    }
    [Theory, Trait("BDD","B04")]
    [InlineData("")][InlineData("bad")][InlineData("1.5")][InlineData("1.0")][InlineData("2,000")][InlineData("2147483648")]
    public void GivenInvalidInt32_WhenRuled_ThenZeroWithPerCellWarning(string amount)
    {
        var r=Rules(Source(amount));Assert.Equal(9,r.Warnings.Length);
        Assert.All(r.Warnings,w=>Assert.Equal("InvalidAmountZeroed",w.Code));Assert.All(r.Projects[0].Sponsors,s=>Assert.Equal(0,s.Amount));
    }
    [Fact, Trait("BDD","B05")]
    public void GivenDuplicateSourceProjects_WhenShaped_ThenBothSurvive()
    {
        var s=Source();s=s with {Rows=s.Rows.Add(s.Rows[0] with {RowNumber=3})};
        Assert.Equal(18,Success(new TeacherResearchSponsorShapeTargetStage(Context()).Execute(Rules(s))).Rows.Length);
    }
    [Theory, Trait("BDD","B07")]
    [InlineData("專任教師","A")][InlineData("其他專任教師","B")][InlineData("行政人員","C")][InlineData("學校","D")][InlineData("研究人員","E")][InlineData("A","A")][InlineData("X","X")]
    public void GivenDirectorCategory_WhenRuled_ThenMapOnlyKnownLabels(string input,string expected)
    {Assert.Equal(expected,Rules(Source(director:input)).Projects[0].DirectorType);}
    [Fact, Trait("BDD","B07")]
    public void GivenDepartmentLeadingZeros_WhenPrepared_ThenBothIdentifiersRetainZeros()
    {
        var shaped=Success(new TeacherResearchSponsorShapeTargetStage(Context()).Execute(Rules(Source())));
        var plan=Success(new TeacherResearchSponsorPrepareWriteStage(Context(),()=>new DateTime(2026,10,5,1,2,3)).Execute(shaped));
        Assert.All(plan.Rows,r=>{Assert.Equal("00123",r.DEPARTMENT_ID);Assert.Equal("00123",r.ISCED_ID);Assert.Equal(113,r.YEAR);Assert.Equal("2026/10/05 01:02:03",r.TRX_DATE);});
    }
    [Theory, Trait("BDD","B13")]
    [InlineData(false)][InlineData(true)]
    public void GivenMissingOrDuplicateHeader_WhenValidated_ThenReject(bool duplicate)
    {
        var s=Source();s=s with {Headers=duplicate?s.Headers.SetItem(0,s.Headers[1]):s.Headers.RemoveAt(0)};
        var r=new TeacherResearchSponsorValidateStage(Context()).Execute(s);
        Assert.True(r.IsError);Assert.Contains(r.Errors,e=>e.Code=="InvalidHeaders");
    }
    [Fact, Trait("BDD","B12")]
    public void GivenLargeAmounts_WhenExpanded_ThenExactWideSumWithoutOverflow()
    {
        var rows=Success(new TeacherResearchSponsorShapeTargetStage(Context()).Execute(Rules(Source("2147483647")))).Rows;
        Assert.Equal(19327352823L,rows.Sum(r=>(long)r.Amount));
    }
    [Fact]
    public void GivenEmptySource_WhenValidated_ThenRejectBeforeWriting()
    {var r=new TeacherResearchSponsorValidateStage(Context()).Execute(Source() with {Rows=[]});Assert.Contains(r.Errors,e=>e.Code=="EmptySource");}
    [Fact]
    public void GivenUtf16ProjectTooLong_WhenPrepared_ThenReject()
    {
        var s=Source();s=s with {Rows=[s.Rows[0] with {Cells=s.Rows[0].Cells.SetItem(6,new string('中',801))}]};
        var shaped=Success(new TeacherResearchSponsorShapeTargetStage(Context()).Execute(Rules(s)));
        Assert.Contains(new TeacherResearchSponsorPrepareWriteStage(Context(),()=>DateTime.Now).Execute(shaped).Errors,e=>e.Code=="TextCapacityExceeded");
    }
    [Fact]
    public void GivenSkeleton_WhenLoaded_ThenSeedInterfacesCompile()
    {Assert.True(typeof(Infrastructure.Seed.DataPipeline.IReadSourceStage<ImportRequest,TeacherResearchSponsorSource>).IsAssignableFrom(typeof(TeacherResearchSponsorReadSourceStage)));}
}

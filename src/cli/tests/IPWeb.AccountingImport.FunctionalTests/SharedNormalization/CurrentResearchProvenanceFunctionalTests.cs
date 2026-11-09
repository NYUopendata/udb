using System.Collections.Immutable;
using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;
using IPWeb.ReportImport.Cli.Queries;
using IPWeb.ReportImport.Cli.Research;

namespace IPWeb.AccountingImport.FunctionalTests;

public sealed partial class StudentInternshipInstitutionDetailFunctionalTests
{
    [Theory]
    [InlineData("research-authorization-current")]
    [InlineData("intellectual-property-current")]
    [InlineData("teacher-research-sponsor-current")]
    public void Research_current_shared_provenance_reaches_business_validation(string id)
    {
        var request=OriginalFixture();RebindDomain(request,"research",id);
        var input=new ImportRequest(request.FilePath,"標準",true,"json",request.SourceManifestPath,OutputPath:request.FilePath+".preview.json");
        IReadOnlyList<StageTrace> traces;
        if(id=="research-authorization-current") traces=new ResearchAuthorizationImporter(new EmptyResearchAuthorizationSchools(),new JsonResearchAuthorizationPersistence()).Import(input).StageTraces;
        else if(id=="intellectual-property-current") traces=new IntellectualPropertyImporter(new CurrentResearchSchools(),new JsonIntellectualPropertyPersistence()).Import(input).StageTraces;
        else traces=new TeacherResearchSponsorImporter(new CurrentResearchSchools(),new JsonTeacherResearchSponsorPersistence()).Import(input).StageTraces;
        Assert.Contains(traces,trace=>trace.Stage=="ReadSource");
        Assert.DoesNotContain(traces,trace=>trace.Stage=="Commit"); // wrong business headers are still rejected
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Research_current_tvedb_double_dash_money_is_zero_with_complete_row_warning(bool cooperative)
    {
        var source=ResearchMoneySource(cooperative,"--",false);
        var context=new AccountingSeedPipelineContext(new("fixture",null,true,"json",null));
        var state=new SpinOutWarningState();
        if(cooperative)
        {
            var result=new CooperativeApplyBusinessRulesStage(context,state).Execute(new(source));
            Assert.False(result.IsError,string.Join(";",result.Errors.Select(error=>error.Description)));
            Assert.Equal(0,Assert.Single(result.Value.Companies).FeedbackFund);
        }
        else
        {
            var result=new SpinOutApplyBusinessRulesStage(context,state).Execute(new(source));
            Assert.False(result.IsError,string.Join(";",result.Errors.Select(error=>error.Description)));
            Assert.Equal(0,Assert.Single(result.Value.Companies).Investment);
        }
        var warning=Assert.Single(state.Warnings);
        Assert.Equal("InvalidMoneyZeroed",warning.Code);Assert.Equal("--",warning.RawValue);Assert.Equal(5,warning.SourceRow);
        using var json=JsonDocument.Parse(JsonSerializer.Serialize(warning));
        Assert.Equal(source.Rows[0].Cells,json.RootElement.GetProperty("OriginalCells").EnumerateArray().Select(value=>value.GetString()));
    }

    [Theory]
    [InlineData(false,"bad",false)]
    [InlineData(true,"bad",false)]
    [InlineData(false,"--",true)]
    [InlineData(true,"--",true)]
    public void Research_other_invalid_money_and_old_profiles_remain_rejected(bool cooperative,string raw,bool old)
    {
        var source=ResearchMoneySource(cooperative,raw,old);
        var context=new AccountingSeedPipelineContext(new("fixture",null,true,"json",null));
        if(cooperative)Assert.True(new CooperativeApplyBusinessRulesStage(context,new()).Execute(new(source)).IsError);
        else Assert.True(new SpinOutApplyBusinessRulesStage(context,new()).Execute(new(source)).IsError);
    }

    private static SpinOutSource ResearchMoneySource(bool cooperative,string money,bool old)
    {
        string[] headers=cooperative?["年度","學校代碼","學校名稱","合作企業新事業部門總數","合作企業新事業部門回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"]:["年度","學校代碼","學校名稱","衍生企業數","衍生企業資本額組成之學校資源投入總金額","衍生企業回饋學校之總金額","專任教師兼職","專任教師借調","在學學生","畢業學生"];
        string[] values=cooperative?["114","0001","測試學校","1",money,"0","0","0","0"]:["114","0001","測試學校","1",money,"0","0","0","0","0"];
        return new("/技專/原件.xlsx",headers.ToImmutableArray(),[new(5,values.ToImmutableArray())],[new("0001","000000000001","測試學校","技專校院","公立",false,"CURRENT")],old);
    }
    private sealed class EmptyResearchAuthorizationSchools:IResearchAuthorizationUniversityQueryService
    {
        public ImmutableArray<ResearchAuthorizationUniversity> LoadSnapshot()=>[];
    }
    private sealed class CurrentResearchSchools:IUniversityQueryService
    {
        public UniversityKeyDto? GetUniversityKey(string id)=>new("000000000001","測試學校");
        public UniversityKeyDto? GetUniversityKeyByNormalizedId(string id)=>GetUniversityKey(id);
    }
}

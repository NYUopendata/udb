using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Student;
using IPWeb.AccountingImport.Contracts.Student;
using F = IPWeb.AccountingImport.Contracts.Student.StudentInternshipInstitutionField;

namespace IPWeb.AccountingImport.UnitTests;

public sealed class StudentInternshipInstitutionDetailTests
{
    [Fact]
    public void Detail_blank_institution_count_follows_legacy_zero_and_preserves_eight_metrics()
    {
        var result = Apply(Source("", "2"));
        Assert.Equal(0, Assert.Single(result.Rows).InstitutionCount);
        Assert.Equal(2, result.Rows[0].LaborInsurance);
    }

    [Fact]
    public void Detail_repeated_business_group_is_aggregated_before_parent_id_creation()
    {
        var source=Source("0","2");
        source=source with { Source=source.Source with { Rows=[source.Source.Rows[0],new(3,source.Source.Rows[0].Cells)] } };
        var result=Apply(source);
        Assert.Equal(4, Assert.Single(result.Rows).LaborInsurance);
    }

    [Fact]
    public void Detail_negative_metric_follows_legacy_value_not_zero_or_rejection()
    {
        Assert.Equal(-2,Assert.Single(Apply(Source("0","-2")).Rows).LaborInsurance);
    }

    [Fact]
    public void Existing_standard_profile_keeps_strict_blank_rejection()
    {
        var source=Source("", "2");source=source with {Source=source.Source with {SourceProfile=null,DataSource=null}};
        Assert.Throws<StudentInternshipInstitutionImportException>(()=>Apply(source));
    }

    private static StudentInternshipInstitutionBusinessRulesResult Apply(StudentInternshipInstitutionValidatedSourceWorkbook source)
        => new StudentInternshipInstitutionApplyBusinessRulesStage(new Schools(),new Systems()).Execute(source);
    private static StudentInternshipInstitutionValidatedSourceWorkbook Source(string institutions,string labor)
    {
        string[] cells=["114","0001","D1","系所","學士後第二專長學位學程(日間)","教育業",institutions,labor,"3","4","5","6","7","8","9"];
        var fields=Enum.GetValues<F>();
        return new(new("高教.xlsx","標準",fields.Select(x=>x.ToString()).ToArray(),[new(2,cells)],"canonical_institution_details_v1","institution-details-v1","HEDB"),fields.Select((field,index)=>(field,index)).ToDictionary(x=>x.field,x=>x.index));
    }
    private sealed class Schools:IUniversityKeyResolver {public string Mode=>"Dapper";public string Resolve(string id,int row)=>"000000000001";}
    private sealed class Systems:IEduSystemResolver {public ResolvedEduSystem Resolve(string name,int row)=>new("000174","RB6",name);}
}

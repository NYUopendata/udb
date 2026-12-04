using System.Text.Json;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;
public sealed class ReviewReportRowTests
{
    public static IEnumerable<object[]> Cases()
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-report.json")));
        foreach(var test in doc.RootElement.GetProperty("cases").EnumerateArray())yield return new object[]{test.GetProperty("name").GetString()!};
    }
    [Theory]
    [MemberData(nameof(Cases))]
    public void ProductionReportOracleRowMatchesPython(string name)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/expertise-review-report.json")));
        var root=doc.RootElement;var options=root.GetProperty("options").Deserialize<Dictionary<string,string>>()!;
        Assert.Equal(root.GetProperty("headers").Deserialize<string[]>(),ReviewReportRow.Headers);
        var test=root.GetProperty("cases").EnumerateArray().Single(x=>x.GetProperty("name").GetString()==name);
        {
            var row=test.GetProperty("row");string S(string name)=>row.GetProperty(name).GetString()!;
            var source=new ReviewCase(1,"batch","HEDB","SYS_B_TEACHER",115,"first","p115","u1","t1",S("teacher_name"),null,S("university"),S("previous"),S("current_text"),"Y","N");
            var item=new FrozenReviewCase(S("case_id"),source,new(S("previous"),S("current_text")),"","");
            Classification? classification=null;RemarkAggregate? remark=null;
            if(test.GetProperty("result") is var r&&r.ValueKind!=JsonValueKind.Null)
            {
                var probabilities=r.TryGetProperty("probabilities",out var ps)?ps.Deserialize<Dictionary<string,double>>()!:new Dictionary<string,double>();
                var probability=r.TryGetProperty("probability",out var p)&&p.ValueKind!=JsonValueKind.Null?p.GetDouble():(double?)null;
                var length=r.TryGetProperty("length_check",out var l)?new LengthCheck(2,l.GetProperty("reporting_length").GetDouble(),35,l.GetProperty("exceeded").GetBoolean()):null;
                classification=new(r.GetProperty("status").GetString()!,r.GetProperty("codes").Deserialize<string[]>()!,probabilities,probability,null,"",LengthCheck:length);
            }
            if(test.GetProperty("remark") is var n&&n.ValueKind!=JsonValueKind.Null)
            {
                bool? B(string key)=>n.GetProperty(key).ValueKind==JsonValueKind.Null?null:n.GetProperty(key).GetBoolean();
                var evidence=n.GetProperty("evidence").EnumerateArray().Select(e=>new RemarkEvidence(e.GetProperty("field").GetString()!,e.GetProperty("quote").GetString()!)).ToArray();
                remark=new(item.CaseId,n.GetProperty("status").GetString()!,[],n.GetProperty("note").GetString()!,B("category_supported"),B("needs_review")!.Value,evidence,"","",0,"");
            }
            var actual=ReviewReportRow.Create(item,S("unit"),S("university_id"),classification,remark,options);
            Assert.Equal(test.GetProperty("expected").Deserialize<string[]>(),actual.Values);
            Assert.Equal(test.GetProperty("yellow").GetBoolean(),actual.NeedsReview);
        }
    }
}

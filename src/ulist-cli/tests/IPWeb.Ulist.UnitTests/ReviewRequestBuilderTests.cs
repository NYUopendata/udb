using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
using IPWeb.Ulist.Domain.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewRequestBuilderTests
{
    private static JsonNode Oracle=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures","expertise-review-oracle.json")))!;
    private static PreparedReview Prepare(string method="choice",string remark="per-option",string current="研究甲研究乙",string context="合成準則")
    {
        var rules=new ReviewRules(1,context,new Dictionary<string,string>{{"A","無誤"},{"D","錯字"},{"Ｉ","標點"},{"K","超長"}},Oracle["standards"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>()));
        var row=new ReviewCase(1,"batch-private","HEDB","SYS_B_TEACHER",115,"first","p115","school-key","teacher-key","合成姓名","SYNTHETIC-ID","合成學校","研究甲與研究乙",current,"Y","N");
        return ReviewPreparation.Prepare(new(115,"first","all",["batch-private"],1),[row],new(1,new(method,"fixture-decision",method=="predicate"?0.8:null),new(remark,"fixture-remark"),new()),rules);
    }
    private static Classification Selected(params string[] codes)=>new("ok",codes,new Dictionary<string,double>(),null,null,"");
    [Theory]
    [InlineData("choice")]
    [InlineData("predicate")]
    public void DecisionPayloadMatchesFrozenPython(string method)
    {
        var snapshot=Prepare(method);var actual=JsonNode.Parse(ReviewRequestBuilder.Decision(snapshot,snapshot.Cases[0].CaseId))!;
        var expected=Oracle["cases"]!.AsArray().First(x=>x!["group"]!.GetValue<string>()==method)!["input"]!["payload"]!.DeepClone();
        expected["model"]="fixture-decision";
        foreach(var q in expected["questions"]!.AsArray())q!["name"]=q["name"]!.GetValue<string>().Replace("synthetic-001",snapshot.Cases[0].CaseId,StringComparison.Ordinal);
        Assert.True(JsonNode.DeepEquals(expected,actual));
    }
    [Fact]
    public void RemarkMatchesFrozenPayloadExceptApprovedTextPolicyAndModel()
    {
        var snapshot=Prepare();var actual=JsonNode.Parse(ReviewRequestBuilder.Remark(snapshot,snapshot.Cases[0].CaseId,Selected("D"),"D"))!;
        var expected=Oracle["cases"]!.AsArray().First(x=>x!["group"]!.GetValue<string>()=="remark")!["input"]!["payload"]!.DeepClone();
        expected["model"]="fixture-remark";
        expected["instructions"]=expected["instructions"]!.GetValue<string>().Replace("備註以200字內簡短指出", "備註限1至75個Unicode碼點，僅用純文字，禁止表情符號或裝飾圖案；簡短指出",StringComparison.Ordinal);
        expected["text"]!["format"]!["schema"]!["properties"]!["remark"]!["description"]="審查記錄，1至75個Unicode碼點，純文字，禁止表情符號或裝飾圖案。";
        Assert.True(JsonNode.DeepEquals(expected,actual));
    }
    [Theory]
    [InlineData("choice")]
    [InlineData("predicate")]
    [InlineData("remark")]
    public void SensitiveIdentityCannotEnterRequests(string stage)
    {
        var snapshot=Prepare(stage=="predicate"?"predicate":"choice",current:"合成姓名 SYNTHETIC-ID 合成學校 teacher-key 研究");
        var bytes=stage=="remark"?ReviewRequestBuilder.Remark(snapshot,snapshot.Cases[0].CaseId,Selected("D"),"D"):ReviewRequestBuilder.Decision(snapshot,snapshot.Cases[0].CaseId);
        var request=JsonNode.Parse(bytes)!;
        var evidence=stage=="remark"?request["input"]![0]!["content"]!.GetValue<string>():request["questions"]![0]!["instructions"]!.GetValue<string>().Split("以下JSON",StringSplitOptions.None)[1];
        foreach(var marker in new[]{"合成姓名","SYNTHETIC-ID","合成學校","teacher-key","batch-private","school-key"})Assert.DoesNotContain(marker,evidence);
        Assert.Contains("研究",evidence);
        Assert.Equal(new[]{"current_expertise","previous_expertise"},JsonNode.Parse(stage=="remark"?request["input"]![0]!["content"]!.GetValue<string>():evidence[(evidence.IndexOf('\n')+1)..])!.AsObject().Select(x=>x.Key).Where(k=>k!="selected_category").Order());
    }
    [Fact]
    public void KOnlyAppearsInLocalRemarkEvidence()
    {
        var snapshot=Prepare(current:new string('文',36),context:"A：保留\nK：移除機密K\n字數內容\nD：保留D\n");
        var decision=JsonNode.Parse(ReviewRequestBuilder.Decision(snapshot,snapshot.Cases[0].CaseId))!;
        Assert.DoesNotContain("移除機密K",decision["input"]!.GetValue<string>());
        Assert.DoesNotContain(decision["questions"]![0]!["choices"]!.AsArray(),x=>x!["value"]!.GetValue<string>()=="K");
        var request=JsonNode.Parse(ReviewRequestBuilder.Remark(snapshot,snapshot.Cases[0].CaseId,Selected("D","K"),"K"))!;
        var evidence=JsonNode.Parse(request["input"]![0]!["content"]!.GetValue<string>())!;
        Assert.Equal(36,evidence["local_length_check"]!["reporting_length"]!.GetValue<double>());
        Assert.True(evidence["local_length_check"]!["exceeded"]!.GetValue<bool>());
        Assert.Equal("K",evidence["selected_category"]!["code"]!.GetValue<string>());
        Assert.DoesNotContain("移除機密K",request["instructions"]!.GetValue<string>());
    }
    [Theory]
    [InlineData("single","ok","D,K","D")]
    [InlineData("per-option","error","D","D")]
    [InlineData("per-option","refusal","REVIEW","REVIEW")]
    [InlineData("per-option","ok","D","A")]
    [InlineData("per-option","ok","UNKNOWN","UNKNOWN")]
    [InlineData("per-option","ok","K","K")]
    public void InvalidRemarkJobProducesNoRequest(string method,string status,string codes,string selected)
    {
        var snapshot=Prepare(remark:method);
        Assert.Throws<ArgumentException>(()=>ReviewRequestBuilder.Remark(snapshot,snapshot.Cases[0].CaseId,Selected(codes.Split(',')) with{Status=status},selected));
    }
    [Fact]
    public void TeacherKeyIsRedactedBeforeSnapshotHashAndQuotedEvidenceValidation()
    {
        var snapshot=Prepare(current:"teacher-key 研究");
        Assert.Equal("[已隱去] 研究",snapshot.Cases[0].ApiInput.CurrentExpertise);
        Assert.Equal("teacher-key 研究",snapshot.Cases[0].Source.CurrentText);
        Assert.Equal(ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(snapshot.Cases[0].ApiInput)),snapshot.Cases[0].ApiInputHash);
    }
    public static IEnumerable<object[]> ContextCases()=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures","expertise-review-context.json")))!["cases"]!
        .AsArray().Select(x=>new object[]{x!["name"]!.GetValue<string>(),x["input"]!.GetValue<string>(),x["expected"]!.GetValue<string>()});
    [Theory]
    [MemberData(nameof(ContextCases))]
    public void ContextProjectionMatchesFrozenPython(string name,string input,string expected)
    {
        _=name;Assert.Equal(expected,ReviewRequestBuilder.WithoutLengthRule(input));
    }
    [Fact]
    public void OldUnredactedSnapshotIsRejectedWithoutMutation()
    {
        var original=Prepare(current:"teacher-key 研究");var item=original.Cases[0];
        var oldInput=new ReviewApiInput(item.ApiInput.PreviousExpertise,"teacher-key 研究");
        var old=original with{Cases=Array.AsReadOnly(new[]{item with{ApiInput=oldInput,ApiInputHash=ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(oldInput))}})};
        var before=ReviewPreparation.CanonicalJson(old);
        Assert.Equal("ExpertiseReview.ApiInputNotRedacted",Assert.Throws<ArgumentException>(()=>ReviewRequestBuilder.Decision(old,item.CaseId)).Message);
        Assert.Equal(before,ReviewPreparation.CanonicalJson(old));
    }
    [Theory]
    [InlineData("choice")]
    [InlineData("predicate")]
    public void SameFrozenInputMakesSameRequestAndNeverAddsSourceIdentifiers(string method)
    {
        var snapshot=Prepare(method,current:" 研究𠀀\n");var id=snapshot.Cases[0].CaseId;
        var bytes=ReviewRequestBuilder.Decision(snapshot,id);
        Assert.Equal(bytes,ReviewRequestBuilder.Decision(snapshot,id));
        var request=JsonNode.Parse(bytes)!;
        Assert.Equal(new[]{"input","model","questions"},request.AsObject().Select(x=>x.Key).Order());
        foreach(var q in request["questions"]!.AsArray())
        {
            var instructions=q!["instructions"]!.GetValue<string>();
            var content=JsonNode.Parse(instructions[(instructions.LastIndexOf("\n",StringComparison.Ordinal)+1)..])!;
            Assert.Equal(" 研究𠀀\n",content["current_expertise"]!.GetValue<string>());
        }
    }
    [Theory]
    [InlineData("single")]
    [InlineData("per-option")]
    public void RemarkContainsOnlySelectedOptionAndNoModelProbabilities(string method)
    {
        var snapshot=Prepare(remark:method);var classification=Selected("D") with{Probability=0.91,Confidence=0.82,Note="不外送的分類備註"};
        var request=JsonNode.Parse(ReviewRequestBuilder.Remark(snapshot,snapshot.Cases[0].CaseId,classification,"D"))!;
        var evidence=JsonNode.Parse(request["input"]![0]!["content"]!.GetValue<string>())!;
        Assert.Equal(new[]{"current_expertise","previous_expertise","selected_category"},evidence.AsObject().Select(x=>x.Key).Order());
        Assert.Equal("D",evidence["selected_category"]!["code"]!.GetValue<string>());
        Assert.False(request["store"]!.GetValue<bool>());Assert.True(request["text"]!["format"]!["strict"]!.GetValue<bool>());
        Assert.DoesNotContain("不外送的分類備註",request.ToJsonString());
    }
    [Fact]
    public void NewProtocolHasDifferentRunKeyAndOldRequestsAreNotSilentlyUpgraded()
    {
        var snapshot=Prepare();var settings=ReviewPreparation.ParseSettings(snapshot.SettingsJson);
        Assert.Equal(2,settings.ProtocolVersion);
        var oldSettings=settings with{ProtocolVersion=1};var oldJson=ReviewPreparation.CanonicalJson(oldSettings);
        var oldKey=ReviewPreparation.Hash(ReviewPreparation.CanonicalJson(new{SchemaVersion=1,
            Scope=JsonSerializer.Deserialize<JsonElement>(snapshot.ScopeJson),snapshot.InputHash,snapshot.RulesHash,SettingsHash=ReviewPreparation.Hash(oldJson)}));
        Assert.NotEqual(oldKey,snapshot.RunKey);
        Assert.Equal(1,ReviewPreparation.ParseSettings(oldJson).ProtocolVersion);
        var old=snapshot with{SettingsJson=oldJson,SettingsHash=ReviewPreparation.Hash(oldJson),RunKey=oldKey};
        Assert.Equal("ExpertiseReview.ProtocolUnsupported",Assert.Throws<ArgumentException>(()=>ReviewRequestBuilder.Decision(old,old.Cases[0].CaseId)).Message);
        Assert.Equal("ExpertiseReview.ProtocolUnsupported",Assert.Throws<ArgumentException>(()=>ReviewRequestBuilder.Remark(old,old.Cases[0].CaseId,Selected("D"),"D")).Message);
        var rules=JsonSerializer.Deserialize<ReviewRules>(snapshot.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!;
        var restored=ReviewPreparation.Prepare(new(115,"first","all",["batch-private"],1),snapshot.Cases.Select(x=>x.Source),oldSettings,rules);
        Assert.Equal(oldKey,restored.RunKey);
    }
    [Fact]
    public async Task OldProtocolCannotPrepareThroughProductionEntryEvenWithoutDatabase()
    {
        var snapshot=Prepare();var settings=ReviewPreparation.ParseSettings(snapshot.SettingsJson) with{ProtocolVersion=1};
        var rules=JsonSerializer.Deserialize<ReviewRules>(snapshot.RulesJson,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase})!;
        Assert.Equal("ExpertiseReview.ProtocolUnsupported",(await Assert.ThrowsAsync<ArgumentException>(()=>new SqlReviewPreparationService("invalid-connection")
            .PrepareAsync(new(115,"first","all",["batch-private"],1),settings,rules,"test"))).Message);
    }
}

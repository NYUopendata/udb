using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Domain.ExpertiseReview;
using IPWeb.Ulist.Infrastructure.ExpertiseReview;
namespace IPWeb.Ulist.UnitTests;

public sealed class ReviewResponseParserTests
{
    private static JsonNode Oracle=>JsonNode.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures","expertise-review-oracle.json")))!;
    public static IEnumerable<object[]> Cases()=>Oracle["cases"]!.AsArray()
        .Where(x=>x!["group"]!.GetValue<string>() is "choice" or "predicate" or "remark" or "threshold")
        .Select(x=>new object[]{x!["group"]!.GetValue<string>(),x["name"]!.GetValue<string>(),x.ToJsonString()});
    private static JsonElement Element(JsonNode value)=>JsonSerializer.SerializeToElement(value);
    private static string[] Strings(JsonNode? value)=>value?.AsArray().Select(x=>x!.GetValue<string>()).ToArray()??[];
    [Theory]
    [MemberData(nameof(Cases))]
    public void FrozenPythonWireResultsMatchExceptApprovedRemarkLimits(string group,string name,string json)
    {
        _=name;var item=JsonNode.Parse(json)!;var input=item["input"]!;var expected=item["expected"]!;
        if(group=="remark" && name is "200-codepoints" or "201-codepoints" or "200-nonbmp" or "empty-note")
            expected=JsonNode.Parse("{\"error\":\"Responses備註須為1至75字。\"}")!;
        object Act()
        {
            if(group=="threshold")return ReviewResponseParser.ReadThreshold(Element(input["threshold"]!));
            var body=Encoding.UTF8.GetBytes(input["raw"]!.ToJsonString());var request=Element(input["payload"]!);
            var standards=Oracle["standards"]!.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<string>());
            return group switch
            {
                "choice"=>ReviewResponseParser.Choice(body,request,standards),
                "predicate"=>ReviewResponseParser.Predicate(body,request,ReviewResponseParser.ReadThreshold(Element(input["threshold"]!)),standards),
                _=>ReviewResponseParser.Remark(body,request)
            };
        }
        if(expected["error"] is not null)
        {
            Assert.Equal(expected["error"]!.GetValue<string>(),Assert.Throws<ReviewResponseFormatException>(Act).Message);return;
        }
        var result=Act();var value=expected["value"]!;
        if(group=="threshold"){Assert.Equal(input["threshold"]!.GetValue<double>(),Assert.IsType<double>(result));return;}
        if(result is Classification c)
        {
            Assert.Equal(value["status"]!.GetValue<string>(),c.Status);
            Assert.Equal(value["codes"] is null?new[]{value["code"]!.GetValue<string>()}:Strings(value["codes"]),c.Codes);
            var probabilities=value["probabilities"]?.AsObject().ToDictionary(x=>x.Key,x=>x.Value!.GetValue<double>())??[];
            Assert.Equal(probabilities.OrderBy(x=>x.Key),c.Probabilities.OrderBy(x=>x.Key));
            Assert.Equal(value["probability"]?.GetValue<double>(),c.Probability);Assert.Equal(value["confidence"]?.GetValue<double>(),c.Confidence);
            Assert.Equal(value["note"]!.GetValue<string>(),c.Note);Assert.Equal(value["needs_review"]?.GetValue<bool>()??false,c.NeedsReview);
            Assert.Equal(Strings(value["review_reasons"]),c.ReviewReasons??[]);Assert.Equal(Strings(value["refused_codes"]),c.RefusedCodes??[]);
            Assert.Null(c.LengthCheck);Assert.Null(c.ModelResult);Assert.Null(c.ClassificationSource);Assert.Null(c.CodeSources);
        }
        else
        {
            var r=Assert.IsType<RemarkResult>(result);
            Assert.Equal(value["status"]!.GetValue<string>(),r.Status);Assert.Equal(value["note"]!.GetValue<string>(),r.Note);
            Assert.Equal(value["category_supported"]?.GetValue<bool>(),r.CategorySupported);Assert.Equal(value["needs_review"]!.GetValue<bool>(),r.NeedsReview);
            Assert.Equal(value["evidence"]!.AsArray().Select(e=>new RemarkEvidence(e!["field"]!.GetValue<string>(),e["quote"]!.GetValue<string>())),r.Evidence);
        }
    }
    private static JsonNode Input(string group)=>Oracle["cases"]!.AsArray().First(x=>x!["group"]!.GetValue<string>()==group && x["name"]!.GetValue<string>()=="ok")!["input"]!.DeepClone();
    [Theory]
    [InlineData("{", "API回傳非JSON。")]
    [InlineData("null", "Responses未完成備註生成；請重試或人工確認。")]
    [InlineData("{\"status\":\"incomplete\"}", "Responses未完成備註生成；請重試或人工確認。")]
    [InlineData("{\"status\":\"completed\",\"output\":null}", "Responses輸出格式錯誤。")]
    [InlineData("{\"status\":\"completed\",\"output\":[null]}", "Responses輸出格式錯誤。")]
    [InlineData("{\"status\":\"completed\",\"output\":[{\"type\":\"message\"}]}", "Responses訊息未完成。")]
    [InlineData("{\"status\":\"completed\",\"output\":[{\"type\":\"message\",\"status\":\"completed\",\"content\":[null]}]}", "Responses內容格式錯誤。")]
    [InlineData("{\"status\":\"completed\",\"output\":[]}", "Responses未回傳唯一備註。")]
    public void InvalidEnvelopeIsRejectedWithSafeMessage(string raw,string error)
        =>Assert.Equal(error,Assert.Throws<ReviewResponseFormatException>(()=>ReviewResponseParser.Remark(Encoding.UTF8.GetBytes(raw),Element(Input("remark")["payload"]!))).Message);

    [Theory]
    [InlineData("length", "Responses備註須為1至75字。")]
    [InlineData("emoji", "Responses備註不得含表情符號。")]
    [InlineData("bool", "Responses備註型別錯誤。")]
    [InlineData("extra", "Responses備註欄位不符。")]
    [InlineData("evidence", "Responses引用格式錯誤。")]
    [InlineData("json", "Responses備註不是JSON。")]
    [InlineData("multiple", "Responses未回傳唯一備註。")]
    public void InvalidGeneratedRemarkCannotBecomeSuccess(string variant,string error)
    {
        var input=Input("remark");var raw=input["raw"]!;var content=raw["output"]![0]!["content"]!.AsArray();
        var text=JsonNode.Parse(content[0]!["text"]!.GetValue<string>())!;
        switch(variant)
        {
            case "length":text["remark"]=new string('字',76);break;
            case "emoji":text["remark"]="需確認😀";break;
            case "bool":text["needs_review"]=1;break;
            case "extra":text["extra"]="private-marker";break;
            case "evidence":text["evidence"]![0]!["extra"]=true;break;
        }
        content[0]!["text"]=variant=="json"?"{private-marker":text.ToJsonString();
        if(variant=="multiple")content.Add(content[0]!.DeepClone());
        var ex=Assert.Throws<ReviewResponseFormatException>(()=>ReviewResponseParser.Remark(Encoding.UTF8.GetBytes(raw.ToJsonString()),Element(input["payload"]!)));
        Assert.Equal(error,ex.Message);Assert.Null(ex.InnerException);Assert.DoesNotContain("private-marker",ex.ToString());
    }
    [Fact]
    public void SeventyFiveTextCodePointsParseUnchangedAndNonMessageOutputIsIgnored()
    {
        var input=Input("remark");var raw=input["raw"]!;var content=raw["output"]![0]!["content"]![0]!;
        var text=JsonNode.Parse(content["text"]!.GetValue<string>())!;var note=string.Concat(Enumerable.Repeat("𠀀",75));
        text["remark"]=note;content["text"]=text.ToJsonString();raw["output"]!.AsArray().Insert(0,JsonNode.Parse("{\"type\":\"reasoning\"}"));
        Assert.Equal(note,ReviewResponseParser.Remark(Encoding.UTF8.GetBytes(raw.ToJsonString()),Element(input["payload"]!)).Note);
    }
    [Fact]
    public void InvalidUtf8IsRejectedWithoutReplacementOrRawError()
        =>Assert.Equal("API回傳非JSON。",Assert.Throws<ReviewResponseFormatException>(()=>ReviewResponseParser.Remark(new byte[]{0xff},Element(Input("remark")["payload"]!))).Message);
    [Theory]
    [InlineData("choice", "[]", "API回傳必須為JSON物件。")]
    [InlineData("choice", "{\"answers\":[null]}", "API答案數量或案例識別不符。")]
    [InlineData("choice", "{\"answers\":[{\"name\":\"synthetic-001\",\"type\":\"predicate\"}]}", "預期choice答案。")]
    [InlineData("predicate", "null", "predicate答案數量、順序或識別不符。")]
    public void InvalidDecisionEnvelopeCannotProduceClassification(string method,string raw,string error)
    {
        var input=method=="choice"?Input("choice"):Oracle["cases"]!.AsArray().First(x=>x!["group"]!.GetValue<string>()=="predicate")!["input"]!;
        var request=Element(input["payload"]!);var bytes=Encoding.UTF8.GetBytes(raw);
        Assert.Equal(error,Assert.Throws<ReviewResponseFormatException>(()=>method=="choice"
            ?ReviewResponseParser.Choice(bytes,request,new Dictionary<string,string>())
            :ReviewResponseParser.Predicate(bytes,request,0.8,new Dictionary<string,string>())).Message);
    }
    [Theory]
    [InlineData("confidence-bool", "機率值格式不合法。")]
    [InlineData("confidence-null", "機率值格式不合法。")]
    [InlineData("distribution-object", "API機率分布格式錯誤。")]
    public void InvalidChoiceDistributionOrConfidenceIsRejected(string variant,string error)
    {
        var input=Input("choice");var answer=input["raw"]!["answers"]![0]!;
        if(variant=="distribution-object")answer["probabilities"]=new JsonObject();
        else answer["confidence"]=variant=="confidence-bool"?JsonValue.Create(true):null;
        Assert.Equal(error,Assert.Throws<ReviewResponseFormatException>(()=>ReviewResponseParser.Choice(
            Encoding.UTF8.GetBytes(input["raw"]!.ToJsonString()),Element(input["payload"]!),new Dictionary<string,string>())).Message);
    }
}

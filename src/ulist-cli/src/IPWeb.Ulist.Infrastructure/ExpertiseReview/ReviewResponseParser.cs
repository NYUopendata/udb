using System.Text;
using System.Text.Json;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed class ReviewResponseFormatException(string message) : Exception(message);

public static class ReviewResponseParser
{
    private static ReviewResponseFormatException Error(string message)=>new(message);
    private static JsonElement Get(JsonElement value,string key)=>value.ValueKind==JsonValueKind.Object&&value.TryGetProperty(key,out var found)?found:default;
    private static string? Text(JsonElement value)=>value.ValueKind==JsonValueKind.String?value.GetString():null;
    private static JsonDocument Parse(ReadOnlyMemory<byte> body)
    {
        try{return JsonDocument.Parse(new UTF8Encoding(false,true).GetString(body.Span));}
        catch(Exception ex) when(ex is JsonException or DecoderFallbackException){throw Error("API回傳非JSON。");}
    }
    private static double Probability(JsonElement value)
    {
        if(value.ValueKind!=JsonValueKind.Number || !value.TryGetDouble(out var number) || !double.IsFinite(number) || number<0 || number>1)
            throw Error("機率值格式不合法。");
        return number;
    }
    public static double ReadThreshold(JsonElement value)
    {
        if(value.ValueKind!=JsonValueKind.Number || !value.TryGetDouble(out var number) || !double.IsFinite(number) || number<=0.5 || number>1)
            throw Error("predicate門檻須大於0.5且不超過1。");
        return number;
    }
    private static JsonElement[] Questions(JsonElement request)
    {
        var questions=Get(request,"questions");
        if(questions.ValueKind!=JsonValueKind.Array || questions.GetArrayLength()==0)throw Error("ExpertiseReview.RequestInvalid");
        var result=questions.EnumerateArray().ToArray();
        if(result.Any(q=>string.IsNullOrEmpty(Text(Get(q,"name")))))throw Error("ExpertiseReview.RequestInvalid");
        return result;
    }
    public static Classification Choice(ReadOnlyMemory<byte> body,JsonElement request,IReadOnlyDictionary<string,string> standards)
    {
        using var doc=Parse(body);var raw=doc.RootElement;var questions=Questions(request);
        if(raw.ValueKind!=JsonValueKind.Object)throw Error("API回傳必須為JSON物件。");
        var answers=Get(raw,"answers");
        if(answers.ValueKind!=JsonValueKind.Array || answers.GetArrayLength()!=1 || answers[0].ValueKind!=JsonValueKind.Object
            || Text(Get(answers[0],"name"))!=Text(Get(questions[0],"name")))throw Error("API答案數量或案例識別不符。");
        var answer=answers[0];var type=Text(Get(answer,"type"));
        if(type=="refusal")return new("refusal",["REVIEW"],new Dictionary<string,double>(),null,null,"API拒絕判定，需人工確認。");
        if(type!="choice")throw Error("預期choice答案。");
        var choices=Get(questions[0],"choices");
        if(questions.Length!=1 || choices.ValueKind!=JsonValueKind.Array)throw Error("ExpertiseReview.RequestInvalid");
        var allowed=choices.EnumerateArray().Select(x=>Text(Get(x,"value"))).ToHashSet(StringComparer.Ordinal);
        if(allowed.Contains(null)||allowed.Count==0)throw Error("ExpertiseReview.RequestInvalid");
        var code=Text(Get(answer,"choice"));
        if(code is null || !allowed.Contains(code))throw Error("API回傳未知錯誤類別。");
        var distribution=Get(answer,"probabilities");
        if(distribution.ValueKind==JsonValueKind.Undefined)throw Error("API機率選項不完整或重複。");
        if(distribution.ValueKind!=JsonValueKind.Array || distribution.EnumerateArray().Any(x=>x.ValueKind!=JsonValueKind.Object))throw Error("API機率分布格式錯誤。");
        var entries=distribution.EnumerateArray().ToArray();
        if(entries.Length!=allowed.Count || !allowed.SetEquals(entries.Select(x=>Text(Get(x,"value")))))throw Error("API機率選項不完整或重複。");
        var probabilities=entries.ToDictionary(x=>Text(Get(x,"value"))!,x=>Probability(Get(x,"probability")),StringComparer.Ordinal);
        if(Math.Abs(probabilities.Values.Sum()-1)>0.01)throw Error("API機率總和不等於1。");
        return new("ok",[code],new Dictionary<string,double>(),probabilities[code],Probability(Get(answer,"confidence")),standards.GetValueOrDefault(code,"請依選項定義人工複核。"));
    }
    public static Classification Predicate(ReadOnlyMemory<byte> body,JsonElement request,double threshold,IReadOnlyDictionary<string,string> standards)
    {
        if(!double.IsFinite(threshold)||threshold<=0.5||threshold>1)throw Error("predicate門檻須大於0.5且不超過1。");
        using var doc=Parse(body);var questions=Questions(request);var answers=Get(doc.RootElement,"answers");
        if(answers.ValueKind!=JsonValueKind.Array || answers.GetArrayLength()!=questions.Length)throw Error("predicate答案數量、順序或識別不符。");
        var parsed=new List<PredicateAnswer>();
        // Validate all identities before interpreting any probability, as in the frozen parser.
        for(var i=0;i<questions.Length;i++)
            if(answers[i].ValueKind!=JsonValueKind.Object || Text(Get(answers[i],"name"))!=Text(Get(questions[i],"name")))throw Error("predicate答案數量、順序或識別不符。");
        foreach(var answer in answers.EnumerateArray())
        {
            var name=Text(Get(answer,"name"))!;var index=name.LastIndexOf("__",StringComparison.Ordinal);var code=name[(index<0?0:index+2)..];
            var type=Text(Get(answer,"type"));
            if(type=="refusal"){parsed.Add(new(code,null,true));continue;}
            if(type!="predicate")throw Error("預期predicate答案。");
            parsed.Add(new(code,Probability(Get(answer,"probability"))));
        }
        if(parsed.Select(x=>x.Code).Distinct(StringComparer.Ordinal).Count()!=parsed.Count)throw Error("ExpertiseReview.RequestInvalid");
        return ExpertiseReviewRules.EvaluatePredicates(parsed,threshold,standards);
    }
    public static RemarkResult Remark(ReadOnlyMemory<byte> body,JsonElement request)
    {
        using var doc=Parse(body);var raw=doc.RootElement;
        if(Text(Get(raw,"status"))!="completed")throw Error("Responses未完成備註生成；請重試或人工確認。");
        var output=Get(raw,"output");
        if(output.ValueKind!=JsonValueKind.Array)throw Error("Responses輸出格式錯誤。");
        var texts=new List<JsonElement>();
        foreach(var message in output.EnumerateArray())
        {
            if(message.ValueKind!=JsonValueKind.Object)throw Error("Responses輸出格式錯誤。");
            if(Text(Get(message,"type"))!="message")continue;
            var content=Get(message,"content");
            if(Text(Get(message,"status"))!="completed" || content.ValueKind!=JsonValueKind.Array)throw Error("Responses訊息未完成。");
            foreach(var item in content.EnumerateArray())
            {
                if(item.ValueKind!=JsonValueKind.Object)throw Error("Responses內容格式錯誤。");
                if(Text(Get(item,"type"))=="refusal")return new("refusal","Responses拒絕生成備註，需人工確認。",null,true,[]);
                if(Text(Get(item,"type"))=="output_text")texts.Add(Get(item,"text"));
            }
        }
        if(texts.Count!=1 || Text(texts[0]) is not string text)throw Error("Responses未回傳唯一備註。");
        JsonDocument parsed;
        try{parsed=JsonDocument.Parse(text);}catch(JsonException){throw Error("Responses備註不是JSON。");}
        using(parsed)
        {
            var value=parsed.RootElement;
            if(!Fields(value,["remark","category_supported","needs_review","evidence"]))throw Error("Responses備註欄位不符。");
            var note=Text(Get(value,"remark"));
            try{ExpertiseRemarkRules.ValidateGeneratedNote(note!);}catch(ArgumentException ex){throw Error(ex.Message);}
            var supported=Get(value,"category_supported");var review=Get(value,"needs_review");var evidence=Get(value,"evidence");
            if(supported.ValueKind is not (JsonValueKind.True or JsonValueKind.False) || review.ValueKind is not (JsonValueKind.True or JsonValueKind.False)
                || evidence.ValueKind!=JsonValueKind.Array)throw Error("Responses備註型別錯誤。");
            var input=Get(request,"input");
            if(input.ValueKind!=JsonValueKind.Array || input.GetArrayLength()!=1 || Text(Get(input[0],"content")) is not string dataText)throw Error("ExpertiseReview.RequestInvalid");
            JsonDocument data;
            try{data=JsonDocument.Parse(dataText);}catch(JsonException){throw Error("ExpertiseReview.RequestInvalid");}
            using(data)
            {
                var previous=Text(Get(data.RootElement,"previous_expertise"));var current=Text(Get(data.RootElement,"current_expertise"));
                var code=Text(Get(Get(data.RootElement,"selected_category"),"code"));
                if(previous is null || current is null || code is null)throw Error("ExpertiseReview.RequestInvalid");
                var quotes=new List<RemarkEvidence>();
                foreach(var e in evidence.EnumerateArray())
                {
                    if(!Fields(e,["field","quote"]))throw Error("Responses引用格式錯誤。");
                    var field=Text(Get(e,"field"));var quote=Text(Get(e,"quote"));
                    if(field is null || quote is null)throw Error("Responses引用不在原文中，需人工確認。");
                    quotes.Add(new(field,quote));
                }
                try{return ExpertiseRemarkRules.Validate(code,previous,current,note!,supported.GetBoolean(),review.GetBoolean(),quotes);}
                catch(ArgumentException ex){throw Error(ex.Message);}
            }
        }
    }
    private static bool Fields(JsonElement value,string[] expected)=>value.ValueKind==JsonValueKind.Object
        && value.EnumerateObject().Select(p=>p.Name).ToHashSet(StringComparer.Ordinal).SetEquals(expected);
}

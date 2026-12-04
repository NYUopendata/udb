using System.Text;
using System.Text.Json;
using IPWeb.Ulist.Domain.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

// Frozen Python 096546cfc remark semantics. Never used by current generation or manual entry.
internal static class LegacyPythonRemarkParser
{
    internal static RemarkResult Parse(JsonElement raw,JsonElement request)
    {
        if(Text(Get(raw,"status"))!="completed")throw Error("Responses未完成備註生成；請重試或人工確認。");
        var output=Get(raw,"output");if(output.ValueKind!=JsonValueKind.Array)throw Error("Responses輸出格式錯誤。");
        var texts=new List<JsonElement>();
        foreach(var message in output.EnumerateArray())
        {
            if(message.ValueKind!=JsonValueKind.Object)throw Error("Responses輸出格式錯誤。");
            if(Text(Get(message,"type"))!="message")continue;
            var content=Get(message,"content");
            if(Text(Get(message,"status"))!="completed"||content.ValueKind!=JsonValueKind.Array)throw Error("Responses訊息未完成。");
            foreach(var item in content.EnumerateArray())
            {
                if(item.ValueKind!=JsonValueKind.Object)throw Error("Responses內容格式錯誤。");
                if(Text(Get(item,"type"))=="refusal")return new("refusal","Responses拒絕生成備註，需人工確認。",null,true,[]);
                if(Text(Get(item,"type"))=="output_text")texts.Add(Get(item,"text"));
            }
        }
        if(texts.Count!=1||Text(texts[0]) is not string text)throw Error("Responses未回傳唯一備註。");
        JsonDocument doc;try{doc=JsonDocument.Parse(text);}catch(JsonException){throw Error("Responses備註不是JSON。");}
        using(doc)
        {
            var value=doc.RootElement;
            if(!Fields(value,["remark","category_supported","needs_review","evidence"]))throw Error("Responses備註欄位不符。");
            var note=Text(Get(value,"remark"));
            if(note is null||Blank(note)||note.EnumerateRunes().Count()>200)throw Error("Responses備註須為1至200字。");
            var supported=Get(value,"category_supported");var review=Get(value,"needs_review");var evidence=Get(value,"evidence");
            if(supported.ValueKind is not (JsonValueKind.True or JsonValueKind.False)||review.ValueKind is not (JsonValueKind.True or JsonValueKind.False)
                ||evidence.ValueKind!=JsonValueKind.Array)throw Error("Responses備註型別錯誤。");
            using var data=JsonDocument.Parse(request.GetProperty("input")[0].GetProperty("content").GetString()!);
            var input=data.RootElement;var quotes=new List<RemarkEvidence>();
            foreach(var item in evidence.EnumerateArray())
            {
                if(!Fields(item,["field","quote"]))throw Error("Responses引用格式錯誤。");
                var field=Text(Get(item,"field"));var quote=Text(Get(item,"quote"));
                if(field is not ("previous_expertise" or "current_expertise")||quote is null||Blank(quote)
                    ||!input.GetProperty(field).GetString()!.Contains(quote,StringComparison.Ordinal))throw Error("Responses引用不在原文中，需人工確認。");
                quotes.Add(new(field,quote));
            }
            var code=input.GetProperty("selected_category").GetProperty("code").GetString();
            if((!supported.GetBoolean()||code=="REVIEW")&&!review.GetBoolean())throw Error("Responses備註缺少必要的人工確認標記。");
            if(supported.GetBoolean()&&code is not ("A" or "REVIEW")&&!(code=="B"&&Blank(input.GetProperty("current_expertise").GetString()!))
                &&!quotes.Any(q=>q.Field=="current_expertise"))throw Error("Responses支持錯誤類別但未引用今年原文。");
            return new("ok",note,supported.GetBoolean(),review.GetBoolean(),quotes.AsReadOnly());
        }
    }
    private static bool Blank(string value)=>value.EnumerateRunes().All(r=>Rune.IsWhiteSpace(r)||r.Value is >=0x1c and <=0x1f);
    private static bool Fields(JsonElement value,string[] fields)=>value.ValueKind==JsonValueKind.Object
        &&value.EnumerateObject().Select(p=>p.Name).ToHashSet(StringComparer.Ordinal).SetEquals(fields);
    private static JsonElement Get(JsonElement value,string name)=>value.ValueKind==JsonValueKind.Object&&value.TryGetProperty(name,out var result)?result:default;
    private static string? Text(JsonElement value)=>value.ValueKind==JsonValueKind.String?value.GetString():null;
    private static ReviewResponseFormatException Error(string message)=>new(message);
}

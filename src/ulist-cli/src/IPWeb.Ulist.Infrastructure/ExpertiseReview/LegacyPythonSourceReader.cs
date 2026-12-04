using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using IPWeb.Ulist.Application.ExpertiseReview;
namespace IPWeb.Ulist.Infrastructure.ExpertiseReview;

public sealed record LegacyPythonSourceCase(string CaseId,LegacyPythonCase? Mapping,string? Error);
public sealed record LegacyPythonSourceSnapshot(JsonElement Prepared,JsonElement Run,ReviewDecisionSettings Decision,
    string RulesHash,ReadOnlyCollection<LegacyPythonSourceCase> Cases);
public sealed class LegacyPythonSourceReader(string root)
{
    private readonly ReviewArtifactStore artifacts=new(root);
    private static readonly HashSet<string> Codes=["A","B","C","D","E","F1","F2","F3","G","H","Ｉ","J","K"];
    public async Task<LegacyPythonSourceSnapshot> ReadAsync(LegacyPythonManifest manifest,CancellationToken ct=default)
    {
        var prepared=await artifacts.ReadAsync(manifest.Prepared,ct);var run=await artifacts.ReadAsync(manifest.Run,ct);
        try
        {
            using var pdoc=JsonDocument.Parse(prepared);using var rdoc=JsonDocument.Parse(run);
            var p=pdoc.RootElement;var r=rdoc.RootElement;
            // Reject duplicate members throughout both documents before interpreting or hashing them.
            LegacyPythonJson.Canonical(p);LegacyPythonJson.Canonical(r);
            if(Text(p,"profile")!="production"||p.GetProperty("context_version").GetInt32()!=1||p.GetProperty("year").GetInt32()<=0
                ||p.GetProperty("baseline").ValueKind!=JsonValueKind.Null||Text(r,"mode")!="openai"||r.GetProperty("method_version").GetInt32()!=1)throw Invalid();
            var model=Text(r,"model");var method=Text(r,"method");var settings=r.GetProperty("settings");
            if(!Token(model)||model.Length>200||method is not ("choice" or "predicate")||settings.ValueKind!=JsonValueKind.Object
                ||!DateTimeOffset.TryParse(Text(r,"started_at"),CultureInfo.InvariantCulture,DateTimeStyles.None,out var started)||started.Offset!=TimeSpan.Zero)throw Invalid();
            double? threshold=null;
            if(method=="choice"){if(settings.EnumerateObject().Any())throw Invalid();}
            else
            {
                if(settings.EnumerateObject().Select(x=>x.Name).ToArray() is not ["threshold"])throw Invalid();
                threshold=settings.GetProperty("threshold").GetDouble();if(!double.IsFinite(threshold.Value)||threshold<=.5||threshold>1)throw Invalid();
            }
            var samples=p.GetProperty("samples").EnumerateArray().ToArray();
            if(samples.Length!=p.GetProperty("pending_count").GetInt32())throw Invalid();
            var ids=samples.Select(x=>Text(x,"case_id")).ToArray();
            if(!ids.SequenceEqual(Enumerable.Range(1,samples.Length).Select(i=>"case_"+i.ToString("D5",CultureInfo.InvariantCulture)))
                ||manifest.Cases.Select(c=>c.CaseId).Distinct(StringComparer.Ordinal).Count()!=manifest.Cases.Count
                ||!ids.ToHashSet(StringComparer.Ordinal).SetEquals(manifest.Cases.Select(c=>c.CaseId)))throw Invalid();
            var options=p.GetProperty("options");var standards=p.GetProperty("standards");
            if(string.IsNullOrWhiteSpace(Text(p,"context"))||options.ValueKind!=JsonValueKind.Object||standards.ValueKind!=JsonValueKind.Object
                ||Text(options,"A")!="填報資料無誤"||string.IsNullOrWhiteSpace(Text(standards,"REVIEW")))throw Invalid();
            foreach(var option in options.EnumerateObject())
                if(!Codes.Contains(option.Name)||string.IsNullOrWhiteSpace(option.Value.GetString())||string.IsNullOrWhiteSpace(Text(standards,option.Name)))throw Invalid();
            var batches=p.GetProperty("batch_ids");var operation=p.GetProperty("operation_id");
            var batchMode=batches.ValueKind==JsonValueKind.Array;string[] batchIds=[];
            if(batchMode)
            {
                batchIds=batches.EnumerateArray().Select(x=>x.GetString()!).ToArray();
                if(operation.ValueKind!=JsonValueKind.Null||batchIds.Length==0||batchIds.Any(x=>!Token(x))
                    ||batchIds.Distinct(StringComparer.Ordinal).Count()!=batchIds.Length
                    ||Text(p,"source") is not ("ULIST_IMPORT_ROW_MAP/QC_TEACHER_EXPERTISE" or "ULIST_EXPERTISE_ROW_MAP/QC_TEACHER_EXPERTISE"))throw Invalid();
            }
            else if(batches.ValueKind!=JsonValueKind.Null||!Token(operation.GetString())
                ||Text(p,"source")!="ULIST_EXPERTISE_ROW_MAP/QC_TEACHER_EXPERTISE")throw Invalid();
            var native=JsonNode.Parse(prepared)!.AsObject();
            var rows=new JsonArray();foreach(var sample in native["samples"]!.AsArray())
            {var row=sample!.DeepClone().AsObject();row.Remove("case_id");rows.Add(row);}
            var source=new JsonObject{{"operation_id",native["operation_id"]?.DeepClone()},{"rows",rows}};
            if(Digest(source)!=Text(p,"source_hash"))throw Invalid();
            var configuration=new JsonObject{{"prepared",native.DeepClone()},{"mode","openai"},{"model",model},{"protocol_version",1},{"length_check_version",2}};
            if(method=="predicate")
            {
                configuration["method"]=new JsonObject{{"name",method},{"version",1}};
                configuration["settings"]=JsonNode.Parse(settings.GetRawText());
            }
            if(Digest(configuration)!=Text(r,"signature"))throw Invalid();
            var ruleData=new JsonObject();foreach(var key in new[]{"context","context_version","options","standards"})ruleData[key]=native[key]!.DeepClone();
            var cases=samples.Select(sample=>ReadCase(sample,p.GetProperty("year").GetInt32(),batchMode,batchIds)).ToArray();
            ct.ThrowIfCancellationRequested();
            return new(p.Clone(),r.Clone(),new(method,model,threshold),Digest(ruleData),Array.AsReadOnly(cases));
        }
        catch(Exception ex) when(ex is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or OverflowException or ArgumentException)
        {throw Invalid();}
    }
    private static LegacyPythonSourceCase ReadCase(JsonElement row,int year,bool batchMode,string[] batches)
    {
        var id=Text(row,"case_id");
        try
        {
            var qc=Text(row,"qc_key");var teacher=Text(row,"teacher_key");var school=Text(row,"university_id");
            var previous=Text(row,"previous");var current=Text(row,"current_text");
            var table=Optional(row,"target_table");var provider=Optional(row,"provider");var batch=Optional(row,"batch_id");
            var period=Optional(row,"current_period_key");var sourceRow=Optional(row,"source_row_id");
            if(!Token(qc)||!Token(teacher)||!Token(school)||row.GetProperty("year").GetInt32()!=year||previous is null||current is null
                ||table is not (null or "SYS_B_TEACHER" or "SYS_B_TEACHER_WRONG")||provider is not (null or "HEDB" or "TVEDB")
                ||period is not null&&!Token(period)||sourceRow is not null&&!Token(sourceRow)
                ||batchMode&&(table is null||provider is null||batch is null||!batches.Contains(batch,StringComparer.Ordinal))
                ||!batchMode&&(period is null||sourceRow is null))throw Invalid();
            return new(id,new(id,qc,teacher,year,school,previous,current,table,period,provider,batch,sourceRow),null);
        }
        catch(Exception ex) when(ex is InvalidDataException or KeyNotFoundException or InvalidOperationException or FormatException)
        {return new(id,null,"SourceIncomplete");}
    }
    private static string Digest(JsonNode value)
    {using var doc=JsonDocument.Parse(value.ToJsonString());return ReviewPreparation.Hash(LegacyPythonJson.Canonical(doc.RootElement));}
    private static string Text(JsonElement value,string name)=>value.GetProperty(name).GetString()!;
    private static string? Optional(JsonElement value,string name)=>value.TryGetProperty(name,out var item)?item.GetString():null;
    private static bool Token(string? value)=>!string.IsNullOrWhiteSpace(value)&&value==value.Trim()&&!value.Any(char.IsControl);
    private static InvalidDataException Invalid()=>new("ExpertiseReview.LegacySourceInvalid");
}
